namespace SkyCD.Plugin.FileFormat.EasyDiskCatalog.Exceptions;

public sealed class EasyDiskCatalogParameterBindingException(int parameterIndex, int rc)
    : EasyDiskCatalogCorruptException($"cannot bind query parameter {parameterIndex} (result code {rc}).");
