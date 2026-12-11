using System.Collections.Generic;
using SkyCD.SDK.Localization;

namespace SkyCD.Plugin.FileFormat.EasyDiskCatalog.Exceptions;

public sealed class EasyDiskCatalogRejectedKeyException(int rc)
    : EasyDiskCatalogDecryptionException($"key rejected (result code {rc})."), IExceptionTranslationArguments
{
    public IReadOnlyList<object> TranslationArguments { get; } = [rc];
}
