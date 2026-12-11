namespace SkyCD.Plugin.FileFormat.EasyDiskCatalog.Exceptions;

public sealed class EasyDiskCatalogDatabaseOpenException(int rc)
    : EasyDiskCatalogCorruptException($"cannot open database file (result code {rc}).");
