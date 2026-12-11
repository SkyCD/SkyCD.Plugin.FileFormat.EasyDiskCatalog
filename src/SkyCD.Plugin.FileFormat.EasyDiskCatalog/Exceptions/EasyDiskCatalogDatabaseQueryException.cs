using System.Collections.Generic;
using SkyCD.SDK.Localization;

namespace SkyCD.Plugin.FileFormat.EasyDiskCatalog.Exceptions;

public sealed class EasyDiskCatalogDatabaseQueryException(string action, int rc, string detail)
    : EasyDiskCatalogCorruptException($"{action} (result code {rc}): {detail}"), IExceptionTranslationArguments
{
    public IReadOnlyList<object> TranslationArguments { get; } = [rc];
}
