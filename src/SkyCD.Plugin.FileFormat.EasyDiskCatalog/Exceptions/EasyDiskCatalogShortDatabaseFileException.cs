namespace SkyCD.Plugin.FileFormat.EasyDiskCatalog.Exceptions;

public sealed class EasyDiskCatalogShortDatabaseFileException(long length)
    : EasyDiskCatalogCorruptException($"database file is only {length} bytes and cannot hold a database header.");
