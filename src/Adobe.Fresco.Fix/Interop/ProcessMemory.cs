using System.ComponentModel;
using System.Runtime.CompilerServices;
using Microsoft.Win32.SafeHandles;

namespace Adobe.Fresco.Fix.Interop;

/// <summary>
/// Reads and writes the memory of another process.
/// </summary>
internal sealed class ProcessMemory : IDisposable
{
    private const int PageSize = 4096;
    private const int MaxModuleNameLength = 260;

    private const ProcessAccessRights RequiredAccess =
        ProcessAccessRights.VirtualMemoryOperation | ProcessAccessRights.VirtualMemoryRead |
        ProcessAccessRights.VirtualMemoryWrite | ProcessAccessRights.QueryInformation |
        ProcessAccessRights.SuspendResume;

    private readonly SafeProcessHandle _process;

    private ProcessMemory(SafeProcessHandle process) => _process = process;

    /// <summary>
    /// Opens a process for reading and writing.
    /// </summary>
    /// <param name="processId">Identifier of the target process.</param>
    /// <returns>An accessor that must be disposed.</returns>
    /// <exception cref="Win32Exception">Access was denied or the process has exited.</exception>
    internal static ProcessMemory Open(int processId)
    {
        SafeProcessHandle handle = Kernel32.OpenProcess(RequiredAccess, inheritHandle: false, processId);
        if (!handle.IsInvalid)
        {
            return new ProcessMemory(handle);
        }

        Win32Exception exception = new();
        handle.Dispose();
        throw exception;
    }

    /// <summary>
    /// Finds a loaded module by file name.
    /// </summary>
    /// <param name="fileName">File name, compared without case.</param>
    /// <returns>The module location, or <see langword="null"/> if it is not loaded.</returns>
    /// <exception cref="Win32Exception">The module list could not be read.</exception>
    internal ModuleLocation? FindModule(string fileName)
    {
        Span<char> name = stackalloc char[MaxModuleNameLength];
        foreach (nint module in GetModules())
        {
            int length = (int)Kernel32.GetModuleBaseName(_process, module, name, MaxModuleNameLength);
            if (!name[..length].Equals(fileName, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            uint size = (uint)Unsafe.SizeOf<Kernel32.ModuleInformation>();
            return Kernel32.GetModuleInformation(_process, module, out Kernel32.ModuleInformation information, size)
                ? new ModuleLocation(information.BaseAddress, (int)information.ImageSize)
                : throw new Win32Exception();
        }

        return null;
    }

    /// <summary>
    /// Copies a memory range. Unreadable pages are returned as zeros.
    /// </summary>
    /// <param name="address">Start address in the target process.</param>
    /// <param name="size">Number of bytes to copy.</param>
    /// <returns>A buffer of exactly <paramref name="size"/> bytes.</returns>
    internal byte[] Read(nint address, int size)
    {
        byte[] buffer = new byte[size];
        if (TryRead(address, buffer))
        {
            return buffer;
        }

        for (int offset = 0; offset < size; offset += PageSize)
        {
            _ = TryRead(address + offset, buffer.AsSpan(offset, Math.Min(PageSize, size - offset)));
        }

        return buffer;
    }

    /// <summary>
    /// Writes code bytes and flushes the instruction cache.
    /// </summary>
    /// <param name="address">Destination address in the target process.</param>
    /// <param name="code">Bytes to write.</param>
    /// <exception cref="Win32Exception">The memory could not be written.</exception>
    internal void WriteCode(nint address, ReadOnlySpan<byte> code)
    {
        nuint size = (nuint)code.Length;
        if (!Kernel32.WriteProcessMemory(_process, address, code, size, out nuint written) || written != size)
        {
            throw new Win32Exception();
        }

        _ = Kernel32.FlushInstructionCache(_process, address, size);
    }

    /// <summary>
    /// Runs an action while every thread of the target process is suspended.
    /// </summary>
    /// <param name="action">Work to perform. The process always resumes afterwards.</param>
    /// <exception cref="InvalidOperationException">The process could not be suspended.</exception>
    internal void RunSuspended(Action action)
    {
        if (Ntdll.NtSuspendProcess(_process) != 0)
        {
            throw new InvalidOperationException("The process could not be suspended.");
        }

        try
        {
            action();
        }
        finally
        {
            _ = Ntdll.NtResumeProcess(_process);
        }
    }

    /// <inheritdoc/>
    public void Dispose() => _process.Dispose();

    private ReadOnlySpan<nint> GetModules()
    {
        nint[] modules = [];
        while (true)
        {
            uint size = (uint)(modules.Length * nint.Size);
            if (!Kernel32.EnumProcessModules(_process, modules, size, out uint needed, Kernel32.ListModules64Bit))
            {
                throw new Win32Exception();
            }

            if (needed <= size)
            {
                return modules.AsSpan(0, (int)needed / nint.Size);
            }

            modules = new nint[needed / nint.Size];
        }
    }

    private bool TryRead(nint address, Span<byte> buffer) =>
        Kernel32.ReadProcessMemory(_process, address, buffer, (nuint)buffer.Length, out nuint read)
        && read == (nuint)buffer.Length;
}
