using Adobe.Fresco.Fix.Interop;

namespace Adobe.Fresco.Fix.Test;

[TestClass]
[OSCondition(OperatingSystems.Windows)]
public sealed class RunningProcessTests
{
    private static readonly string s_currentExecutable = Path.GetFileName(Environment.ProcessPath!);

    [TestMethod]
    public void TryOpen_MatchingExecutable_ReturnsRunningProcess()
    {
        using RunningProcess? process = RunningProcess.TryOpen(Environment.ProcessId, s_currentExecutable.ToUpperInvariant());

        Assert.IsNotNull(process);
        Assert.AreEqual(Environment.ProcessId, process.Id);
        Assert.IsFalse(process.HasExited);
    }

    [TestMethod]
    public void ApplicationId_NotPackaged_ReturnsNull()
    {
        using RunningProcess? process = RunningProcess.TryOpen(Environment.ProcessId, s_currentExecutable);

        Assert.IsNull(process!.ApplicationId);
    }

    [TestMethod]
    public void TryOpen_DifferentExecutable_ReturnsNull() =>
        Assert.IsNull(RunningProcess.TryOpen(Environment.ProcessId, "Fresco.exe"));

    [TestMethod]
    public void TryOpen_InvalidIdentifier_ReturnsNull() => Assert.IsNull(RunningProcess.TryOpen(-1, "Fresco.exe"));

    [TestMethod]
    public void FindAll_CurrentExecutable_IncludesCurrentProcess()
    {
        List<RunningProcess> processes = RunningProcess.FindAll(s_currentExecutable);

        Assert.Contains(Environment.ProcessId, processes.Select(process => process.Id));
        processes.ForEach(process => process.Dispose());
    }
}
