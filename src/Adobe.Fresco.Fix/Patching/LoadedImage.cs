using System.Buffers.Binary;
using System.Reflection.PortableExecutable;
using System.Text;

namespace Adobe.Fresco.Fix.Patching;

/// <summary>
/// Read-only view of an x64 module in its in-memory layout, where offsets equal RVAs.
/// </summary>
internal sealed class LoadedImage
{
    private const int ImportDescriptorSize = 20;
    private const int DelayImportDescriptorSize = 32;
    private const int RuntimeFunctionSize = 12;

    private readonly byte[] _bytes;
    private readonly PEHeader _header;

    /// <summary>
    /// Parses a module copied from memory.
    /// </summary>
    /// <param name="bytes">Complete module image.</param>
    /// <exception cref="BadImageFormatException">The bytes are not an x64 module.</exception>
    internal LoadedImage(byte[] bytes)
    {
        using MemoryStream stream = new(bytes, writable: false);
        PEHeaders headers = new(stream, bytes.Length, isLoadedImage: true);
        if (headers.CoffHeader.Machine != Machine.Amd64 || headers.PEHeader is not { Magic: PEMagic.PE32Plus } header)
        {
            throw new BadImageFormatException("The module is not an x64 image.");
        }

        _bytes = bytes;
        _header = header;
        CodeRanges =
        [
            .. headers.SectionHeaders
                .Where(section => section.SectionCharacteristics.HasFlag(SectionCharacteristics.MemExecute))
                .Select(section => section.VirtualAddress..Math.Min(bytes.Length, section.VirtualAddress + section.VirtualSize)),
        ];
    }

    // VS_FIXEDFILEINFO.dwSignature
    private static ReadOnlySpan<byte> FixedFileInfoSignature => [0xBD, 0x04, 0xEF, 0xFE];

    /// <summary>
    /// Gets the image contents.
    /// </summary>
    internal ReadOnlySpan<byte> Bytes => _bytes;

    /// <summary>
    /// Gets the executable sections.
    /// </summary>
    internal IReadOnlyList<Range> CodeRanges { get; }

    /// <summary>
    /// Reads a little-endian 32-bit integer.
    /// </summary>
    /// <param name="rva">Address to read.</param>
    /// <returns>The value at <paramref name="rva"/>.</returns>
    internal int ReadInt32(int rva) => BinaryPrimitives.ReadInt32LittleEndian(Bytes[rva..]);

    /// <summary>
    /// Checks for a byte sequence.
    /// </summary>
    /// <param name="rva">Address to compare.</param>
    /// <param name="expected">Expected bytes.</param>
    /// <returns><see langword="true"/> if the bytes match.</returns>
    internal bool Matches(int rva, ReadOnlySpan<byte> expected) =>
        rva >= 0 && rva <= _bytes.Length - expected.Length && Bytes.Slice(rva, expected.Length).SequenceEqual(expected);

    /// <summary>
    /// Reads the file version from the version resource.
    /// </summary>
    /// <returns>The version, or 0.0.0.0 if the module does not have one.</returns>
    internal Version GetFileVersion()
    {
        int resource = Bytes.IndexOf(FixedFileInfoSignature);
        if (resource < 0)
        {
            return new Version(0, 0, 0, 0);
        }

        int high = ReadInt32(resource + 8);
        int low = ReadInt32(resource + 12);
        return new Version(high >>> 16, high & 0xFFFF, low >>> 16, low & 0xFFFF);
    }

    /// <summary>
    /// Finds the import address table slot of a function, in normal and delay-loaded imports.
    /// </summary>
    /// <param name="functionName">Exported name of the function.</param>
    /// <returns>The slot RVA, or <see langword="null"/> if the function is not imported.</returns>
    internal int? FindImportSlot(string functionName)
    {
        int table = _header.ImportTableDirectory.RelativeVirtualAddress;
        for (int entry = table; table != 0 && ReadInt32(entry + 12) != 0; entry += ImportDescriptorSize)
        {
            if (FindThunk(names: ReadInt32(entry), slots: ReadInt32(entry + 16), functionName) is { } slot)
            {
                return slot;
            }
        }

        table = _header.DelayImportTableDirectory.RelativeVirtualAddress;
        for (int entry = table; table != 0 && ReadInt32(entry + 4) != 0; entry += DelayImportDescriptorSize)
        {
            if (FindThunk(names: ReadInt32(entry + 16), slots: ReadInt32(entry + 12), functionName) is { } slot)
            {
                return slot;
            }
        }

        return null;
    }

    /// <summary>
    /// Finds the function that contains an address, using the exception table.
    /// </summary>
    /// <param name="rva">Address inside the function.</param>
    /// <returns>The function bounds, or <see langword="null"/> if none contains the address.</returns>
    internal Range? FindFunction(int rva)
    {
        DirectoryEntry table = _header.ExceptionTableDirectory;
        int end = table.RelativeVirtualAddress + table.Size;
        for (int entry = table.RelativeVirtualAddress; entry + RuntimeFunctionSize <= end; entry += RuntimeFunctionSize)
        {
            int functionStart = ReadInt32(entry);
            int functionEnd = ReadInt32(entry + 4);
            if (rva >= functionStart && rva < functionEnd)
            {
                return functionStart..functionEnd;
            }
        }

        return null;
    }

    private int? FindThunk(int names, int slots, string functionName)
    {
        if (names == 0)
        {
            return null;
        }

        int offset = 0;
        long thunk = ReadInt64(names);
        while (thunk != 0)
        {
            // Negative values import by ordinal. Names follow a two-byte hint.
            if (thunk > 0 && thunk < _bytes.Length - 2 && ReadName((int)thunk + 2) == functionName)
            {
                return slots + offset;
            }

            offset += sizeof(long);
            thunk = ReadInt64(names + offset);
        }

        return null;
    }

    private long ReadInt64(int rva) => BinaryPrimitives.ReadInt64LittleEndian(Bytes[rva..]);

    private string ReadName(int rva)
    {
        ReadOnlySpan<byte> text = Bytes[rva..];
        int length = text.IndexOf((byte)0);
        return Encoding.ASCII.GetString(length < 0 ? text : text[..length]);
    }
}
