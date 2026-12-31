namespace Adobe.Fresco.Fix.Patching;

/// <summary>
/// Fatal checks in the input module that FrescoFix disables.
/// </summary>
internal enum PatchKind
{
    /// <summary>
    /// GetRawPointerDeviceData failed because the pointer no longer exists. This is the reported crash.
    /// </summary>
    RawPointerData,

    /// <summary>
    /// ClientToScreen failed. Execution continues with a zero offset, as in Windows App SDK 2.x.
    /// </summary>
    ClientToScreen,

    /// <summary>
    /// A pointer left before DirectManipulation decided who owns it. The pointer is then discarded.
    /// </summary>
    ManipulationResponse,
}
