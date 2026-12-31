using System.ComponentModel;
using System.IO.Compression;
using Adobe.Fresco.Fix.Updates;

namespace Adobe.Fresco.Fix.Test;

[TestClass]
[OSCondition(OperatingSystems.Windows)]
public sealed class UpdateInstallerTests
{
    // Small Windows program that ends at once with exit code 1 when it receives an option.
    private static readonly string s_workingProgram = Path.Combine(Environment.SystemDirectory, "hostname.exe");

    private string _directory = null!;
    private string _executable = null!;

    [TestInitialize]
    public void CreateInstallation()
    {
        _directory = Directory.CreateTempSubdirectory("FrescoFix").FullName;
        _executable = Path.Combine(_directory, "FrescoFix.exe");
        File.WriteAllText(_executable, "current");
    }

    [TestCleanup]
    public void DeleteInstallation() => Directory.Delete(_directory, recursive: true);

    [TestMethod]
    public void Install_WorkingExecutable_ReplacesCurrentOne()
    {
        byte[] program = File.ReadAllBytes(s_workingProgram);
        UpdateInstaller installer = new(_executable);

        installer.Install(CreateArchive("FrescoFix.exe", program));

        Assert.AreSequenceEqual(program, File.ReadAllBytes(_executable));
        Assert.AreEqual("current", File.ReadAllText(Path.Combine(_directory, "FrescoFix.old.exe")));

        installer.DeleteLeftovers();
        Assert.HasCount(1, Directory.GetFiles(_directory));
    }

    [TestMethod]
    public void Install_ExecutableDoesNotStart_KeepsCurrentOne()
    {
        _ = Assert.ThrowsExactly<Win32Exception>(
            () => new UpdateInstaller(_executable).Install(CreateArchive("FrescoFix.exe", [1, 2, 3])));

        Assert.AreEqual("current", File.ReadAllText(_executable));
    }

    [TestMethod]
    public void Install_ArchiveWithoutExecutable_KeepsCurrentOne()
    {
        _ = Assert.ThrowsExactly<InvalidDataException>(
            () => new UpdateInstaller(_executable).Install(CreateArchive("other.txt", [1])));

        Assert.AreEqual("current", File.ReadAllText(_executable));
    }

    private static byte[] CreateArchive(string name, byte[] contents)
    {
        using MemoryStream archive = new();
        using (ZipArchive zip = new(archive, ZipArchiveMode.Create, leaveOpen: true))
        using (Stream entry = zip.CreateEntry(name).Open())
        {
            entry.Write(contents);
        }

        return archive.ToArray();
    }
}
