# Room garden V1

Original backdrop made with the built-in **imagegen** tool,2026-11-30. The user's supplied SUGO screenshot guides the garden mood and transparent room composition. Its people, identities, messages, logos and artwork are not extracted or imported.

- [Master](background-master.png):841×1870 RGB, unchanged generated source.
- Runtime copy: `tooling/unity-smoke-test/Assets/JalsaFamily/Resources/JalsaRoomV1/garden.png`, identical bytes.
- [Exact prompt](prompt.txt) and [manifest](manifest.json) preserve provenance. No CLI/API billing path was used.
- Unity importer limits the runtime texture to1024px, NPOT unchanged, clamp/bilinear, no mipmaps or readable CPU copy. This is an asset/import bound, not measured phone memory or performance.
- Room icons and neutral avatars are original native `RoomGlyph.cs` paths. They have no bitmap sheet or borrowed profile photos. The existing painted Home kit is retained separately.

Room captions, input, counts and game state remain native/localized. See [implementation and verification](../../37-room-social-reference.md).
