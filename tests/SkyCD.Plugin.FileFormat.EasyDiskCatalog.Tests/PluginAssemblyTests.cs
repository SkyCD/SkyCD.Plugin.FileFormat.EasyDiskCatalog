using SkyCD.SDK.Capabilities;
using SkyCD.SDK.Services;
using Xunit;

namespace SkyCD.Plugin.FileFormat.EasyDiskCatalog.Tests;

public sealed class PluginAssemblyTests
{
    [Fact]
    public void AssemblyExposesPluginCapabilities()
    {
        var assembly = System.Reflection.Assembly.Load("SkyCD.Plugin.FileFormat.EasyDiskCatalog");

        Assert.Contains(assembly.GetExportedTypes(), type =>
            !type.IsAbstract && type.IsAssignableTo(typeof(IPluginCapability)) &&
            type.GetConstructor([typeof(IPluginTemporaryFileService)]) is not null);
    }
}
