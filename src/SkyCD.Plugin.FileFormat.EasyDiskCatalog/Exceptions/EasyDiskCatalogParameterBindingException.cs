using System.Collections.Generic;
using SkyCD.SDK.Localization;

namespace SkyCD.Plugin.FileFormat.EasyDiskCatalog.Exceptions;

public sealed class EasyDiskCatalogParameterBindingException(int parameterIndex, int rc)
    : EasyDiskCatalogCorruptException($"cannot bind query parameter {parameterIndex} (result code {rc})."), IExceptionTranslationArguments
{
    public IReadOnlyList<object> TranslationArguments { get; } = [parameterIndex, rc];
}
