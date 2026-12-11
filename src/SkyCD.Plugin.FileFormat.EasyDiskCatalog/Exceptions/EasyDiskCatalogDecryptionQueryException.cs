namespace SkyCD.Plugin.FileFormat.EasyDiskCatalog.Exceptions;

public sealed class EasyDiskCatalogDecryptionQueryException(string action, string detail)
    : EasyDiskCatalogDecryptionException($"{action}: {detail}");
