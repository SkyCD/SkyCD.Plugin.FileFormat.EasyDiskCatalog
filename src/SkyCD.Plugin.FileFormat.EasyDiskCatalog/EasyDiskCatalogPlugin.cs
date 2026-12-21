using SkyCD.SDK.FileSystem.Temporary;
using SkyCD.SDK.Database.Catalog;
using SkyCD.SDK.Database.Catalog.Items;
using System;
using System.IO;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.FileFormats;
using SkyCD.SDK.FileFormats.Detection;
using SkyCD.SDK.FileFormats.Reading;
using SkyCD.Plugin.FileFormat.EasyDiskCatalog.Parsing;

namespace SkyCD.Plugin.FileFormat.EasyDiskCatalog;

/// <summary>
/// File format capability plugin for importing Easy Disk Catalog Maker 1.7 catalogs
/// (*.edcdb). The legacy System.Data.SQLite password-protected SQLite format is decoded
/// through the isolated SQLite3 Multiple Ciphers codec bundled with this plugin.
/// Databases are always opened read-only and are never migrated, vacuumed or re-keyed.
/// </summary>
public sealed class EasyDiskCatalogPlugin(ITemporaryFileService temporaryFiles) : IFileReaderCapability, IContentAwareFileFormatCapability
{
    public FileFormatDescriptor SupportedFormat =>
        new(
            FormatId: "edcdb",
            DisplayName: "Easy Disk Catalog Maker Catalog (*.edcdb)",
            Extensions: [".edcdb"],
            MimeTypes: ["application/x-edcdb", "application/x-sqlite3"],
            CanRead: true,
            CanWrite: false);

    /// <summary>
    /// Inspects the stream content to verify it is an Easy Disk Catalog database.
    /// Preserves the stream position. Never requires the original application.
    /// </summary>
    public bool CanHandleContent(Stream stream, string? fileName = null)
    {
        if (!stream.CanRead || !stream.CanSeek)
        {
            return false;
        }

        var initialPosition = stream.Position;
        try
        {
            stream.Position = 0;
            using var temporary = temporaryFiles.CopyFromAsync(stream, "catalog.db").GetAwaiter().GetResult();
            using var database = EasyDiskCatalogReader.OpenDatabase(temporary.Path);
            var tables = database.ReadTableNames();
            return tables.Contains("Disks")
                && tables.Contains("Folders")
                && tables.Contains("Files");
        }
        catch
        {
            return false;
        }
        finally
        {
            if (stream.CanSeek)
            {
                stream.Position = initialPosition;
            }
        }
    }

    public async Task ReadAsync(string sourcePath, ICatalog catalog, CancellationToken cancellationToken = default)
    {
        var metadata = new Dictionary<string, object?>(StringComparer.Ordinal);
        await catalog.Items.ReplaceAsync(ReadRecordsAsync(sourcePath, metadata, cancellationToken), cancellationToken);
        foreach (var (name, value) in metadata)
        {
            catalog.Properties[name] = value;
        }
    }

    private static async IAsyncEnumerable<CatalogItem> ReadRecordsAsync(string path,
        Dictionary<string, object?> metadata, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var document = await Task.Run(() => EasyDiskCatalogReader.Parse(path, cancellationToken: cancellationToken),
            cancellationToken).ConfigureAwait(false);
        foreach (var row in document.Rows)
        {
            cancellationToken.ThrowIfCancellationRequested();
            yield return new CatalogItem((string)row["id"]!, (string)row["name"]!, row["type"] switch
            {
                "media" => CatalogItemKind.Media,
                "folder" => CatalogItemKind.Folder,
                _ => CatalogItemKind.File
            })
            {
                ParentId = (string?)row["parentId"],
                Size = (long)row["size"]!,
                ChildrenCount = (long)row["childrenCount"]!,
                Properties = new SkyCD.SDK.Database.Catalog.Properties.PropertiesCollection((Dictionary<string, object?>)row["properties"]!)
            };
        }

        metadata["importSummary"] = document.Summary;
    }
}
