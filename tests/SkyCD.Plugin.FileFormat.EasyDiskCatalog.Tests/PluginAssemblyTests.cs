using SkyCD.Testing;
using Xunit;

namespace SkyCD.Plugin.FileFormat.EasyDiskCatalog.Tests;

public sealed class PluginAssemblyTests
{
    [Fact]
    public void AssemblyExposesPluginCapabilities()
    {
        var metadata = PluginAssemblyMetadata.Inspect(System.Reflection.Assembly.Load("SkyCD.Plugin.FileFormat.EasyDiskCatalog"));

        Assert.NotEmpty(metadata.CapabilityTypes);
    }
}
