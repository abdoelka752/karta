# Patch 10.2.6 — compact unified room artwork

Base: 10.2.5.1 plus user native screenshots (eight views).

## Visual audit
- Mini profile: old mini10-card textures and flat chips visibly mismatched the approved mic artwork. Replace only surfaces; preserve five icon/number chips, carousel, all four frames, motion, controls and live data. Strengthen existing fading header slightly (opacity .46).
- Invite list: three lines and tall cards waste space. Use a 64-unit, two-line shared person row; retain full avatar/frame, name, ID and actual level/VIP when present. Spectator context is supplied by the mic picker; role/status remains in row tooltip. Keep 44-unit button and native scroll. Game-seat picker uses same row and scroll, existing IDs and acceptance flow preserved.
- Details: formerly cream and gray panels and flat Share button now use approved mic surface/primary art. Shared utility and tool surfaces use same palette. Room detail awards and level use the same outline-icon medallions as profile cards; room detail spectator faces use existing tier frames. Destructive actions remain distinguishable.

## Art provenance
8 new PNG derivatives from approved JalsaMicArt/invite-button.png and row-surface.png, alpha retained. Recolor lighting-preserving material for chips and cards; no new AI image generation needed for this slice; retain original frame/crest assets and original icons. No baked text or numbers. New meta GUIDs.

## Engineering
Unity 6.3 9-slice reference: https://docs.unity.cn/6000.3/Documentation/Manual/UIB-styling-ui-backgrounds.html ; use px slice-scale values. Existing ScrollView retained (not virtualized; large-list native performance untested). No new package. No roster, role, invite expiry, notification, chat, game logic, font or Input System changes.

## Native acceptance (not run here)
- Import with no warnings/errors; all four mini profiles; chips icon+value only, new art loads, horizontal carousel still works.
- Check AR/FR/EN, 360/390/430 logical width, long names/IDs and all rows reachable by scroll, two-line layout and 44px action. Mic picker sends competing invites without closing or reserving. Game picker scrolls and existing 60-second invitation flow works.
- Verify room details, settings, Tools, person options, and switch update without rebuilding. Verify real phone touch, clipping, contrast and performance with many spectators.

Static review only. Unity compiler/import/render/runtime and device verification NOT RUN. Local simulation remains unchanged.
