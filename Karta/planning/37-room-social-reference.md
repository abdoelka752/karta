# Room social reference — 2026-11-30

Table geometry, play input and footer mic behavior are superseded by [the enclosing-table/drag/seat revision](38-enclosed-table-drag-and-seats.md). This document retains the preceding garden-shell history.

## Deliverable and reference analysis

User explicitly requested the supplied room design: a continuous garden background; compact transparent header with a room picture/name/ID and simple white controls; round microphone avatars; a dark packed audience strip; chat rendered over the scene; and an input/white-icon row at the bottom. Keep the game inside the room.

This revision supersedes the light room shell in [the preceding layout](36-ronda-seats-and-room-cleanup.md). The original Ronda rules, larger separate playing surface, fanned local hand, two/four-seat practice and private hands remain. Home, account and their approved painted kit retain their styles.

The reference uses many more seats, decorative crowns, real faces, VIP/contribution labels, gift-win tickers, ranking and promotional banners. We retain the agreed ten microphones and table-first priority. The shell uses original neutral avatar placeholders and a generated garden; no reference person's photo, identity or private text is copied, and no live-looking VIP, winnings or standings are invented. The gift icon is a descriptive preview, without delivery or economy actions.

## Changes

- `UI/Room/RoomSocial.uss` scopes the full garden backdrop, subtle shade, transparent header, white toolbar and compact dark audience/chat surfaces to room/game routes. A new stylesheet does not overwrite the Home art.
- `RoomGlyph.cs` draws original white line icons and neutral avatar placeholders with Painter2D. Header: room cover, name/ID, calendar, owner settings or visitor follow heart, and one exit trigger. The visitor heart and local permission gates retain their behavior.
- `RoomWireframe.cs` keeps the game largest, followed by ten mic circles, then the packed spectator strip and chat. Speaking preview has a violet/cyan ring. Up to ten spectators appear, exact overflow stays `+N`, and the count/full-list entry is available to anyone. The strip count reads session fixtures, not a presence service.
- `RoomSocialChrome.cs` renders an inline300-character TextField, pencil/focus entry, local mic, private-message sheet, tools and gift-preview icon. A nonempty draft reveals the preview-send icon. Native text and all labels remain localized. Local draft submissions are explicitly tagged; history is bounded to20 per room, and drafts stay isolated by room. They do not send, persist on disk or contact anyone. Same-route redraw retains input value/focus, including game redraws; mobile keyboard behavior requires device validation.
- Calendar opens the same existing daily-task preview. Gift opens descriptive information only. Keep/Exit retain one pair of choices, floating card/drag/restore/X and left-edge swipe.
- [Original garden source, exact prompt and manifest](artwork/room-v1/README.md) are retained. Texture import bounds match the existing native asset approach. No SDK, dependency, server or audio service was added.

## Acceptance and evidence

Acceptance: garden and line controls on every room/game route, readable Darija/mixed numbers/French/English, game→mics→audience→chat without overlap at360/390/430, visible footer and community/hand separation, working local draft isolation/focus, unchanged room/mic/exit gates.

**PASS:** source binding and actual Unity6000.3.29f1 editor compilation; **107 native captures / 98 local UI checks**, Darija/French/English, logical widths360/390/430. Checks require a room garden asset and line controls, game→mic→audience→chat geometry, input width≥80px/height≥35px and containment in its footer. Additional behavior coverage: empty draft, mixed Arabic/numbers, focus/value after redraw, room isolation, tagged local submission, task/gift entry and microphone permissions. Existing play/capture, private chat gates, minimize/restore/drag/X and swipe checks still pass. [Evidence](ui-evidence/verification-result.json).

Visually reviewed the two/four-seat Ronda captures, selected/crowded table, inline empty and typed Arabic/French input, audience overflow/list, visitor header and exit choices, plus all six other game tables. The initial input spacing/cream background defect was corrected after screenshot review; field-width checks were added. Hez2's face-down label received its own dark surface/high-contrast text after the shared white-label change. Existing preview layouts for the other six games are retained.

[Four seats at360](ui-evidence/Darija-Ronda-FourPlayers-360.png) · [Arabic draft](ui-evidence/Darija-Ronda-ComposerDraft-390.png) · [French draft](ui-evidence/French-Ronda-ComposerDraft-390.png) · [Local preview message](ui-evidence/Darija-Ronda-ChatPreview-390.png) · [Gallery](ui-evidence/index.html).

The shared rules have not changed in this visual revision; prior38 rule/practice groups and500 complete rounds/18000 replay moves remain the last rules evidence, not freshly rerun gameplay tests.

Device touch, overlapping-card usability, software keyboard, cutouts, screen readers, GPU/RAM/FPS and Android/iPhone export remain **NOT TESTED**. Local draft and voice state do not establish actual delivery, audio, background playback, server permissions or persistence.

## Next task

User review of the new room captures, then actual Android touch/keyboard/readability/build/performance verification. No automatic backend, gift economy or additional reference features.
