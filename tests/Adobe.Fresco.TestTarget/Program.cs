using Adobe.Fresco.TestTarget;

// Maps a module without running its code, so that tests can patch a separate process.
if (args is not [string modulePath] || NativeMethods.LoadLibraryEx(modulePath, 0, NativeMethods.DontResolveDllReferences) == 0)
{
    Console.WriteLine("failed");
    return 1;
}

Console.WriteLine("ready");
_ = Console.ReadLine();
return 0;
