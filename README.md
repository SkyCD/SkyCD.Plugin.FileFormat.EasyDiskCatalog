# Easy Disk Catalog Maker plugin for SkyCD

Import Easy Disk Catalog Maker 1.7 databases (.edcdb).

[Visit the Easy Disk Catalog Maker project](https://rbsoft.org/downloads/easy-disk-catalog-maker/changelog.html).

## Install and use

Open the plugin marketplace in SkyCD 3 Options, search for **Easy Disk Catalog Maker**, and install the plugin. Select the catalog or report you want to import in SkyCD. Use the original application to export a report if your catalog version needs one.

## Run the tests

With the .NET 10 SDK and read access to the SkyCD GitHub Packages NuGet source, run:

    dotnet test tests/SkyCD.Plugin.FileFormat.EasyDiskCatalog.Tests/SkyCD.Plugin.FileFormat.EasyDiskCatalog.Tests.csproj -c Release

## License

[MIT](LICENSE). The [original SkyCD notice](NOTICE-SkyCD-BSD-2-Clause.txt) applies to code extracted from SkyCD. Bundled dependencies retain their own licenses.
