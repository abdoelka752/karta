# Patch 10.4.5 — flush background gallery and strict role gate (2026-12-01)

Apply over 10.4.4. The user screenshot shows vertical padding bars caused by fixed 218px cards and contained portrait images. Replace the fixed height with Unity 6.3 native `aspect-ratio: 0.45` (9:20), auto height, three equal 32.5% columns, space-between, and edge-to-edge absolute preview. No padding or separate tinted card behind the image. Keep contain (no stretch/crop), rounded corners, lock and green selection indicator; no image labels, shadows or new artwork. Original garden (841:1870) and five placeholders (432:960) have essentially the same ratio. Future backgrounds should use 9:20. Keep the outer drawer height/scroll independent from content geometry. No GeometryChangedEvent sizing.

Permission: the earlier guard already restricted staff at or above SuperAdmin. Make Owner/SuperAdmin an explicit allow-list, retaining ActiveRoomStaff checks (same active room, not absent/restricted), at Tools visibility, gallery entry and selection. Stale selection after revocation fails closed and refreshes availability. Admin, Member, Visitor cannot change. Applies to room theme background only; cover/banner logic unchanged. No new entry point, progression system, persistence, backend, Unity settings or assets.

Editor regression checks added for six card/preview bounds and 9:20 ratios, visitor/member/admin tool absence, accepted SuperAdmin tool visibility and change, revocation while gallery open. Static review only; editor and device runtime/compile NOT RUN. Local simulation permissions are not a server authorization boundary.

Reference: https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/uielements/uie-uss/properties/supported-properties (native aspect-ratio, automatic dimensions).
