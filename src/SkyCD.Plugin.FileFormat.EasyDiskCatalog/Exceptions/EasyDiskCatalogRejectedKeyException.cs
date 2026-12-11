namespace SkyCD.Plugin.FileFormat.EasyDiskCatalog.Exceptions;

public sealed class EasyDiskCatalogRejectedKeyException(int rc)
    : EasyDiskCatalogDecryptionException($"key rejected (result code {rc}).");
