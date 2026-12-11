# Easy Disk Catalog Maker fixture

`skycd.edcdb` is the unmodified database attached to
[SkyCD issue #2805](https://github.com/SkyCD/SkyCD/issues/2805). It was created for SkyCD on
2026-12-11 by Easy Disk Catalog Maker 1.7.0 on Windows 11 x64. The issue author granted
redistribution permission. The scanned NTFS tree, disk comment and contact details are synthetic.
The original application also recorded the fixture creation machine's computer name in the disk
metadata.

The 1,085,440-byte RC4-encrypted database contains one fixed NTFS disk named `skycd-source`,
159 folders, 4,861 files, and one record each for category, location and contact. The disk has no
assigned category or location. The location record is named `New LocationStorage Room A`, as
created by the application. The loan table and sibling previews directory were empty. The previews
directory was omitted from the attachment.

The reader opens the fixture using the first page-size candidate (4096, codec default). The
synthetic fixtures in `EasyDiskCatalogFixture.cs` cover plaintext input, loans and preview
references.

SHA-256: `004fef907bdbdd9af6b0ee7b25e9824931e290732c965d24f4daf57c21f47acc`
