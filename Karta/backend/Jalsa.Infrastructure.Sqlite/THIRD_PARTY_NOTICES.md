# Dependency inventory (local backend build)

Verified2026-12-04 from restored NuGet nuspec metadata and lock files:

| Package | Version | License |
| --- | --- | --- |
| Microsoft.Data.Sqlite |10.0.15|MIT|
| Microsoft.Data.Sqlite.Core |10.0.15|MIT|
| SQLitePCLRaw.bundle_e_sqlite3 |2.1.13|Apache-2.0|
| SQLitePCLRaw.core |2.1.13|Apache-2.0|
| SQLitePCLRaw.lib.e_sqlite3 |2.1.13|Apache-2.0|
| SQLitePCLRaw.provider.e_sqlite3 |2.1.13|Apache-2.0|

Sources: https://www.nuget.org/packages/Microsoft.Data.Sqlite/10.0.15 and corresponding NuGet package metadata; https://github.com/ericsink/SQLitePCL.raw . Native SQLite engine reports3.53.3. SQLite itself is public domain: https://www.sqlite.org/copyright.html . Framework runtime/SDK are separately installed Microsoft tools.

No downloaded binaries are committed/distributed in this stage. Preserve upstream license/copyright/NOTICE content in any future packaged server distribution. This inventory is not a release licensing/compliance review. Current NuGet direct/transitive advisory scan reports no known vulnerable packages; see planning/backend/sqlite-package-audit.json, not a security certification.
