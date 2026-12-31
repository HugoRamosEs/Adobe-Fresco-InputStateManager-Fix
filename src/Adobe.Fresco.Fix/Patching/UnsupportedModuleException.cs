namespace Adobe.Fresco.Fix.Patching;

/// <summary>
/// The input module does not have the expected code, so nothing was modified.
/// </summary>
/// <param name="message">Why the module is not supported.</param>
/// <param name="innerException">Original error, if any.</param>
public sealed class UnsupportedModuleException(string message, Exception? innerException = null)
    : Exception(message, innerException);
