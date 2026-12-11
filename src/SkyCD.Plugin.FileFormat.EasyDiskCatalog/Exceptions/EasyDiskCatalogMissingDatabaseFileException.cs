namespace SkyCD.Plugin.FileFormat.EasyDiskCatalog.Exceptions;

public sealed class EasyDiskCatalogMissingDatabaseFileException(string filePath)
    : EasyDiskCatalogCorruptException($"database file '{filePath}' does not exist.");
