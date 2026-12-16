[![License](https://img.shields.io/github/license/SkyCD/SkyCD.Plugin.FileFormat.EasyDiskCatalog?style=flat-square)](LICENSE)
[![Latest release](https://img.shields.io/github/v/release/SkyCD/SkyCD.Plugin.FileFormat.EasyDiskCatalog?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.EasyDiskCatalog/releases)
[![Build status](https://img.shields.io/github/actions/workflow/status/SkyCD/SkyCD.Plugin.FileFormat.EasyDiskCatalog/nuget.yml?branch=main&style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.EasyDiskCatalog/actions/workflows/nuget.yml?branch=main)
[![Downloads](https://img.shields.io/github/downloads/SkyCD/SkyCD.Plugin.FileFormat.EasyDiskCatalog/total?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.EasyDiskCatalog/releases)
[![SkyCD v3.0+](https://img.shields.io/badge/SkyCD-v3.0%2B-blue?style=flat-square)](https://github.com/SkyCD/SkyCD/releases)

# Easy Disk Catalog Maker

This plugin lets SkyCD open the catalogs written by
[Easy Disk Catalog Maker](https://rbsoft.org/downloads/easy-disk-catalog-maker/), a program for
[Windows](https://www.microsoft.com/en-us/windows) that keeps one file listing everything you had
catalogued on your drives and discs. With it installed, those files appear in SkyCD as an ordinary
catalog: you can browse the discs, folders and files it recorded, search for entries, and see the
details it stored, such as sizes, dates, the categories and locations you assigned, and the records
of discs you lent out. Importing is one way only: SkyCD never changes the original file and cannot
save this format back.

## Installation

### From the SkyCD marketplace (recommended)

1. Open SkyCD and go to **Options → Plugins**.
2. Search for "Easy Disk Catalog Maker" in the marketplace and choose **Install**.
3. SkyCD activates the plugin; restart is not required.

### Manual installation

1. Download the latest `SkyCD.Plugin.FileFormat.EasyDiskCatalog.<version>.nupkg` from the
   [releases page](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.EasyDiskCatalog/releases).
2. A `.nupkg` file is a ZIP archive: extract it and copy everything from `lib/net10.0/` (the plugin
   assembly, its `.deps.json`, the database reader libraries it bundles, and the `runtimes/` folder
   that holds the database library for your operating system) into a new folder under your SkyCD
   plugin folder (set under **Options → Plugins → Plugin folder**). The package carries no copy of
   the SkyCD SDK assembly, because SkyCD provides that one itself.
3. In **Options → Plugins**, rescan the plugin folder if SkyCD does not pick the plugin up.

The same package is published to the SkyCD GitHub Packages feed, and the marketplace feed lists
every released version, so the marketplace route is the simplest one.

## Opening a catalog

Choose **File → Open…** (`Ctrl+O`), set the file type list to
**Easy Disk Catalog Maker Catalog (\*.edcdb)** or **All supported files**, and pick a catalog file,
for example `Backup 2024.edcdb`. SkyCD loads it as a catalog. The plugin adds no settings page and
no window of its own.

## What this plugin supports

Imported from each catalog file:

- **Discs**: every disc in the catalog becomes a top level entry named after it, for example
  `Backup 2024`.
- **Folders and files** on those discs, keeping the nesting and the sizes the catalog recorded. A
  file that sits directly on the disc becomes a child of the disc entry.
- **Details on a disc**: `Comment` for your own note, `Label`, `DiskType`, `SerialNumber`,
  `DriveLetter`, `FileSystem`, `ComputerName`, `ScanDate`, and the recorded `TotalSize`, `FreeSpace`
  and `Capacity`. `Category` and `Location` hold the full names you assigned, for example
  `Software / Games` and `Home / Shelf A`.
- **Details on a folder or file**: `Alias`, `FormatType`, `OriginalPath`, `Comment`, `Created`,
  `Modified` and `Accessed` when the catalog recorded them, plus `Attributes` listing which of
  encrypted, read-only, hidden, system, archive and compressed were set.
- **Details on a file**: `Crc32` as a number when the program had calculated a checksum,
  `ExtractedMetadata` for the extra details it stored, for example `Author: Admin`, and
  `PreviewReference`, `PreviewStatus` and `PreviewFile` when a preview image exists in the folder
  next to the catalog file whose name is the catalog file name with ` Previews` added, for example
  `Backup 2024 Previews`. `PreviewStatus` is `found`, `missing`, or `unresolved` when that folder is
  not there.
- **Lending records**: on the disc a loan belongs to, `Loan.Contact`, `Loan.StartDate`,
  `Loan.ReturnDate`, `Loan.Comment` and `Loan.Status` describe the loan that is still open, and
  `LoanHistory` lists every loan with the borrower and whether the disc came back.
- **Borrower list**: `ContactDirectory` on the first disc entry names up to 50 people with their
  phone numbers, email address and postal address, and reports how many more the catalog holds.
- **Anything else the catalog stores**: a column or table the plugin does not recognise is still
  carried into SkyCD, under `Extension.<column name>` on the entry it belongs to and under
  `ExtensionTables` on the disc entry.

Not supported:

- **Saving back**: SkyCD cannot write or export this format. The plugin opens the file read-only, so
  the original never changes.
- **Other layouts**: the plugin reads the layout Easy Disk Catalog Maker 1.7 produces. A file that
  does not carry a catalog is reported as unsupported instead of imported as an empty catalog.
- **Files it cannot open**: a file too small to be a catalog, or one the plugin cannot read, produces
  an error message instead of a half imported catalog.
- **Preview images**: only the reference to the image and whether it was found are imported. The
  image files stay where they are.
- **Records without a name**: a disc, folder or file with no name is skipped rather than imported
  under a blank name.
- **Very long text**: a stored note or extra detail longer than 8192 characters is cut short and
  marked as truncated.

## Contributing

- Report bugs and request features through [GitHub Issues](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.EasyDiskCatalog/issues).
- To fix a bug or add a feature, fork the repository and open a pull request against `main`.
- Development setup: the current .NET SDK, at the version pinned in `global.json`. The plugin and
  its tests build from the published `SkyCD.SDK` and `SkyCD.Testing` packages, so no SkyCD checkout
  is needed. Restore needs access to the SkyCD GitHub Packages feed configured in `NuGet.Config`.
- Build and test. The repository has no solution file, so build the projects directly:

      dotnet build src/SkyCD.Plugin.FileFormat.EasyDiskCatalog/SkyCD.Plugin.FileFormat.EasyDiskCatalog.csproj -c Release
      dotnet test tests/SkyCD.Plugin.FileFormat.EasyDiskCatalog.Tests/SkyCD.Plugin.FileFormat.EasyDiskCatalog.Tests.csproj -c Release

  Most tests write their own synthetic catalog files, so running them needs no Easy Disk Catalog
  Maker installation. One test reads `tests/SkyCD.Plugin.FileFormat.EasyDiskCatalog.Tests/Fixtures/skycd.edcdb`,
  a real catalog contributed to a SkyCD issue; the
  [fixture notes](tests/SkyCD.Plugin.FileFormat.EasyDiskCatalog.Tests/Fixtures/README.md) describe
  where it came from.

Licensed under [MIT](LICENSE). Bundled dependencies keep their own licenses.