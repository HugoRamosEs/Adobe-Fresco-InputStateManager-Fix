namespace Adobe.Fresco.Fix.Interop;

/// <summary>
/// Position of a module in the memory of a process.
/// </summary>
/// <param name="BaseAddress">Address of the first byte.</param>
/// <param name="Size">Size of the module in bytes.</param>
internal readonly record struct ModuleLocation(nint BaseAddress, int Size);
