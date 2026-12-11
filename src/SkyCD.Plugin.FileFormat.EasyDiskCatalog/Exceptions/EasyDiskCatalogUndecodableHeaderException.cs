namespace SkyCD.Plugin.FileFormat.EasyDiskCatalog.Exceptions;

public sealed class EasyDiskCatalogUndecodableHeaderException()
    : EasyDiskCatalogDecryptionException("no page-size candidate decoded the catalog header");
