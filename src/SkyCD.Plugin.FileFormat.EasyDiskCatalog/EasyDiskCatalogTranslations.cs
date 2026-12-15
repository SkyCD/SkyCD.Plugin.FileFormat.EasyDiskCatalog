using SkyCD.SDK.Services;
using System;
using SkyCD.SDK.Capabilities;
using SkyCD.SDK.Localization;

namespace SkyCD.Plugin.FileFormat.EasyDiskCatalog;

public sealed class EasyDiskCatalogTranslations : IPluginCapability
{
    public EasyDiskCatalogTranslations(ITranslationService registry)
    {
        ArgumentNullException.ThrowIfNull(registry);
        registry.RegisterCatalog(new EmbeddedTranslationCatalog(typeof(EasyDiskCatalogTranslations).Assembly,
            "SkyCD.Plugin.FileFormat.EasyDiskCatalog.Translations."));
    }
}
