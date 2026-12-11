using System.Collections.Generic;
using SkyCD.SDK.Localization;

namespace SkyCD.Plugin.FileFormat.EasyDiskCatalog.Exceptions;

public sealed class EasyDiskCatalogMissingDatabaseFileException(string filePath)
    : EasyDiskCatalogCorruptException($"database file '{filePath}' does not exist."), IExceptionTranslationArguments
{
    public IReadOnlyList<object> TranslationArguments { get; } = [filePath];
}
