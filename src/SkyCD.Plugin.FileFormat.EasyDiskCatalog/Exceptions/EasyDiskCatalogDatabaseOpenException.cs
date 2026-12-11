using System.Collections.Generic;
using SkyCD.SDK.Localization;

namespace SkyCD.Plugin.FileFormat.EasyDiskCatalog.Exceptions;

public sealed class EasyDiskCatalogDatabaseOpenException(int rc)
    : EasyDiskCatalogCorruptException($"cannot open database file (result code {rc})."), IExceptionTranslationArguments
{
    public IReadOnlyList<object> TranslationArguments { get; } = [rc];
}
