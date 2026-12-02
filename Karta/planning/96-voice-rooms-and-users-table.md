# 96 — Voice Rooms and Users table (10.6.5 source candidate)

Date: 2026-12-02. Parent 545ebd1616cdc34ad7e8b8e4dfd7f16eb69b1f25. Runtime 10.6. User reviewed 10.6.4 via screenshots: grouped Store form, fixed save controls during scroll, wide Users list and details. Wide Users identity was visually far from avatar. User authorized room module and layout polish; screenshots are not proof of all interactions or blanket approval.

## Research
Read memory/status, report 95, editor sources, SocialPreviewState and catalog keys. Reopened SUGO room Keep/Exit screenshot (2026-11-30 00.04.07 (1)) for activity versus participant exit; not a dashboard template. Existing PreviewRoom.TrySetClosed permits owner-only admission changes, separate from presence. Reviewed official [Unity 6000.3 element management](https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/uielements/uie-structure-ui/uie-best-practices-for-managing-elements), [performance](https://docs.unity.com/en-us/engine/6000.3/manual/best-practice-guides/bpg-uiad-index/optimizing-performance) and [Stream room vs application roles](https://getstream.io/chat/docs/node/chat-permission-policies/). Retain fixed-height ListView and class-based responsive layout. No SDK or third-party artwork.

## Delivered
- Rooms route: three fictional rooms, existing garden/moon/ocean background keys also used as sample covers, search room/ID/owner, activity/privacy filters, level, member and mic counts. No audio or runtime coupling.
- Detail: background, owner presence, members/present counts, ten numbered mic slots/occupant tooltips, read-only roster (Owner, Super Admin, Admin, Member, Visitor), history. Counts derive from roster; visitors excluded from membership. Live/Idle is demo presence, Open/Closed is admission. Moon remains live with owner away. No role changes or bans.
- Explicit owner-only local close/reopen admission with reason and confirmation; unavailable while owner away. Existing occupants, positions, roles and other rooms unchanged. Owner-present restriction is a demo decision, not a new runtime policy. Session resets on window rebuild/close.
- Users: 64-unit virtual rows, identity beside avatar, level/VIP/coins/diamonds/status columns and header. Actual browser width below 670 switches to compact summary. Selection, filters, mock data, moderation unchanged. Rooms uses existing Lucide mic. Store unchanged.
- Extended native probe for room route/model; new output directory. No binary assets, runtime files, existing GUIDs, packages/settings changed.

## Review and limitations
Source-only invariant review; existing Artwork contract and user transition unchanged. Unity compilation, native probes, layout, performance, device tests NOT RUN. Header alignment/scrollbars and small-docked four-item navigation require native inspection. Demo inventory/room roles are not real entitlements. Existing backgrounds used as mock covers, not a new cover catalog.

## Local walkthrough
Pull develop. Users: verify left alignment, columns and header at wide width; resize through 670 browser units and narrow back flow; search, filter, suspend/restore. Rooms: select Garden, Moon, Ocean; compare counts/roles/mic slots and owner-away live example. Search/filter and empty recovery. Garden close admission with reason, cancel/confirm, inspect unchanged occupancy and history, reopen. Moon/Ocean owner-away actions disabled. Resize/dock/light theme; check scroll and navigation. Reopen to verify session reset. Recheck Artwork and Store. Native probe not executed here.
