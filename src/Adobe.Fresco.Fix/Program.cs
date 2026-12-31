using System.Globalization;
using System.Runtime.InteropServices;
using Adobe.Fresco.Fix.Commands;

[assembly: DefaultDllImportSearchPaths(DllImportSearchPath.System32)]

return args switch
{
    [] => MonitorCommand.Run(),
    [ProtectCommand.Option, string id] when int.TryParse(id, NumberStyles.None, CultureInfo.InvariantCulture, out int processId) =>
        ProtectCommand.Run(processId),
    ["--status"] => StatusCommand.Run(),
    _ => HelpCommand.Run(),
};
