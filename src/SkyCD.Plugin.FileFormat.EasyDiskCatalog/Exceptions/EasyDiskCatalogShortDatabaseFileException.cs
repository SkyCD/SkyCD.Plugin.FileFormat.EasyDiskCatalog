using System.Collections.Generic;
using SkyCD.SDK.Localization;

namespace SkyCD.Plugin.FileFormat.EasyDiskCatalog.Exceptions;

public sealed class EasyDiskCatalogShortDatabaseFileException(long length)
    : EasyDiskCatalogCorruptException($"database file is only {length} bytes and cannot hold a database header."), IExceptionTranslationArguments
{
    public IReadOnlyList<object> TranslationArguments { get; } = [length];
}
