using Adobe.Fresco.Fix.Diagnostics;

namespace Adobe.Fresco.Fix.Test;

[TestClass]
public sealed class FileLogTests
{
    [TestMethod]
    public void Write_NewFile_AppendsLinesWithVersion()
    {
        string directory = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        FileLog log = new(Path.Combine(directory, "test.log"));

        log.Write("first");
        log.Write("second");

        string[] lines = File.ReadAllLines(log.Path);
        Directory.Delete(directory, recursive: true);
        Assert.HasCount(2, lines);
        Assert.EndsWith($" [{ProductInfo.Version}] first", lines[0]);
        Assert.EndsWith($" [{ProductInfo.Version}] second", lines[1]);
    }
}
