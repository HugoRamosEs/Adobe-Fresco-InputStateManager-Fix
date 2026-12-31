using Adobe.Fresco.Fix.Patching;

namespace Adobe.Fresco.Fix.Test;

[TestClass]
[OSCondition(OperatingSystems.Windows)]
public sealed class PatchLocatorTests
{
    [TestMethod]
    [DataRow(InputModuleFixture.FrescoSdkVersion, "10.0.22624.1040", 0x9A9A, 0x9E79, 0xD0D4)]
    [DataRow(InputModuleFixture.LatestSdkVersion, "10.0.22624.1070", 0x9AEA, 0x9EC9, 0xD124)]
    public void Locate_OfficialModule_FindsEveryCheck(
        string sdkVersion, string moduleVersion, int rawPointerData, int clientToScreen, int manipulationResponse)
    {
        PatchReport report = PatchLocator.Locate(InputModuleFixture.ReadImage(sdkVersion));

        PatchSite[] expected =
        [
            new(PatchKind.RawPointerData, rawPointerData, IsApplied: false),
            new(PatchKind.ClientToScreen, clientToScreen, IsApplied: false),
            new(PatchKind.ManipulationResponse, manipulationResponse, IsApplied: false),
        ];
        Assert.AreSequenceEqual(expected, report.Sites);
        Assert.AreEqual(Version.Parse(moduleVersion), report.ModuleVersion);
        Assert.IsFalse(report.IsProtected);
    }

    [TestMethod]
    public void Locate_PatchedModule_ReportsChecksAsApplied()
    {
        byte[] image = InputModuleFixture.ReadImage(InputModuleFixture.FrescoSdkVersion);
        foreach (PatchSite site in PatchLocator.Locate(image).Sites)
        {
            PatchLocator.DisabledJump.CopyTo(image.AsSpan(site.Rva));
        }

        PatchReport report = PatchLocator.Locate(image);

        Assert.HasCount(3, report.Sites);
        Assert.IsTrue(report.IsProtected);
    }

    [TestMethod]
    public void Locate_JumpTargetIsNotFatalStub_Throws()
    {
        byte[] image = InputModuleFixture.ReadImage(InputModuleFixture.FrescoSdkVersion);
        int jump = PatchLocator.Locate(image).Sites[0].Rva;
        image[jump + 2] ^= 0xFF;

        _ = Assert.ThrowsExactly<UnsupportedModuleException>(() => PatchLocator.Locate(image));
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(64)]
    [DataRow(4096)]
    public void Locate_NotAModule_Throws(int size) =>
        _ = Assert.ThrowsExactly<UnsupportedModuleException>(() => PatchLocator.Locate(new byte[size]));

    [TestMethod]
    public void Locate_TruncatedModule_Throws()
    {
        byte[] image = InputModuleFixture.ReadImage(InputModuleFixture.FrescoSdkVersion);

        _ = Assert.ThrowsExactly<UnsupportedModuleException>(() => PatchLocator.Locate(image[..0x5000]));
    }
}
