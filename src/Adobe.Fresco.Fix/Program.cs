using System.Globalization;
using System.Runtime.InteropServices;
using Adobe.Fresco.Fix.Commands;

[assembly: DefaultDllImportSearchPaths(DllImportSearchPath.System32)]

return args switch
{
    [] => InfoCommand.Run(),
    [ProtectCommand.Option, string id] when int.TryParse(id, NumberStyles.None, CultureInfo.InvariantCulture, out int processId) =>
        await ProtectCommand.RunAsync(processId),
    [StatusCommand.Option] => StatusCommand.Run(),
    _ => HelpCommand.Run(),
};
