using System.Diagnostics;
using Adobe.Fresco.Fix.Patching;

namespace Adobe.Fresco.Fix.Test;

[TestClass]
[OSCondition(OperatingSystems.Windows)]
public sealed class InputModulePatcherTests
{
    public required TestContext TestContext { get; init; }

    [TestMethod]
    public async Task Apply_RunningProcess_ProtectsItOnce()
    {
        string directory = Directory.CreateTempSubdirectory("FrescoFix").FullName;
        string modulePath = Path.Combine(directory, InputModulePatcher.ModuleName);
        await File.WriteAllBytesAsync(
            modulePath, InputModuleFixture.ReadFile(InputModuleFixture.FrescoSdkVersion), TestContext.CancellationToken);
        byte[] original = await File.ReadAllBytesAsync(modulePath, TestContext.CancellationToken);

        using Process target = await StartTargetAsync(modulePath);
        try
        {
            Assert.IsFalse(InputModulePatcher.Inspect(target.Id)!.IsProtected);
            Assert.IsTrue(InputModulePatcher.Apply(target.Id)!.IsProtected);
            Assert.IsTrue(InputModulePatcher.Apply(target.Id)!.IsProtected);
            Assert.IsTrue(InputModulePatcher.Inspect(target.Id)!.IsProtected);
            Assert.IsFalse(target.HasExited);
        }
        finally
        {
            await target.StandardInput.WriteLineAsync();
            await target.WaitForExitAsync(TestContext.CancellationToken);
        }

        Assert.AreEqual(0, target.ExitCode);
        Assert.AreSequenceEqual(original, await File.ReadAllBytesAsync(modulePath, TestContext.CancellationToken));
        Directory.Delete(directory, recursive: true);
    }

    [TestMethod]
    public void Apply_ModuleNotLoaded_ReturnsNull() => Assert.IsNull(InputModulePatcher.Apply(Environment.ProcessId));

    private async Task<Process> StartTargetAsync(string modulePath)
    {
        string executable = Path.Combine(AppContext.BaseDirectory, "Adobe.Fresco.TestTarget.exe");
        Process process = Process.Start(new ProcessStartInfo(executable, [modulePath])
        {
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
        })!;
        Assert.AreEqual("ready", await process.StandardOutput.ReadLineAsync(TestContext.CancellationToken));
        return process;
    }
}
