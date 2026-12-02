# 103 ? Full Profile engineering integration

Date2026-12-02; task ENG-PROFILE-003. Frontend source f3d8fe711246b44b8b9a6986dc2a58c33d14e6f2; engineering source integration55dadd1c. User explicitly authorizes integration/tests without another approval. Same Downloads Unity project/scene6000.3.29f1. Studio remains paused, main untouched.

## Implemented integration
- Merged supplied frontend component, stylesheet and five original Honor SVG layers. Preserved ChatGPT handoff, resolved its add/add placeholder conflict. No artwork bytes regenerated or removed; keys registered in shared catalog for later Replace.
- Added FullProfile self route at end of enum, preserving old route IDs. Existing PersonProfile uses the shared surface. Account dashboard and level tool remain distinct. Existing Mini Profile appearance/carousel/permissions retained; its supported self/contact avatar action opens full profile. Missing identities render unavailable instead of indexing Contact.
- Scoped return-to-caller navigation, self/contact resolution, local name/bio edit and guarded follow/block/unblock/chat/invite/owned-room callbacks. No upload/gallery/payment/server service, public contact graph or invented wallet/inventory. Null metrics remain unavailable.
- View state preserves selected tab and per-tab offsets. Suspend outgoing scroll callbacks and restore only after stable geometry; pause restore scheduler on detach. No global scroll reset changes.
- Corrected scoped stylesheet specificity against unified theme so supplied frontend colors/buttons render as authored; no independent redesign. User package changes preserved and excluded.

## Actual validation so far
- PASS installed-Unity API source binding, three existing warnings. PASS player-preprocessor binding excluding Editor source, one existing RoomPhotoPicker warning. Not Android/IL2CPP build.
- Focused native Unity run [20261202-170644-019](ui-evidence-runs/20261202-170644-019/unity-ui-review.json): PASS78 actual captures,151 checks,zero errors. Covers4portrait sizes360x740/360x800/390x844/430x932, all3languages, self/friend/nonfriend/blocked/missing/Honor,4appearance tiers and additional compact/Relations screenshots. Native control submit tests exercise account entry, level separation, local edit, follow/block/unblock, locked and allowed DM, stale invite/follow guards, same-tab/offset conversation return, room return and missing target, all5SVG imports. Capture dimensions are2x logical size. No real contact data.
- Earlier focused runs165507 and165912 each failed one scroll-return check; retained locally as diagnosis, superseded by passing170644 run. Styling specificity issue corrected before passing screenshots. No failed state relabelled PASS.
- Actual images inspected: English visitor, compact Honor, Relations; Darija self/Honor. Compact-header and footer render timing merits frontend review; screenshots are engineering evidence, not final visual approval.
- Broad app regression is running separately; not yet claimed PASS. Existing generic-header expectations need to recognize the specialized full-profile header rather than requiring global header controls. Will record final result below.
- NOT RUN Android/export/device/touch/keyboard/cutout/screen reader/performance, exhaustive animation playback. Source and editor render do not establish those.

## Frontend review requests
Keep visual decisions with ChatGPT. Review the actual expanded and compact composition, large no-photo fallback, copy-ID28-unit target, tab/button corner details inherited from shared controls, shelf spacing and low-resolution avatar enlargement. Honor/gift collection details and media remain unavailable; owner name/bio editor is a minimal local sheet. Do not infer real ownership/VIP/levels from appearance. No visual correction requested here authorizes backend/economy work.

## Next
Complete broad regression, review source preservation and exact remaining failures, publish evidence/handoff and integrate reviewed compatible work into develop. Final SHA is the commit containing completed handoff; source-integration SHA above remains immutable.

## Native portrait compatibility follow-up
Final focused run171453-627: PASS78captures/155checks/zeroerrors, including4new pixel checks that portrait apertures render instead of blank white. Rounded native Image clipping was replaced with a rounded background VisualElement using the same texture and frame, preserving artwork. Fixed native settling time for capture. [Final profile gallery](ui-evidence-runs/20261202-171453-627/index.html). Earlier170644 screenshots are retained historical evidence, superseded for portrait rendering. First broad run170854 completed349captures/325interaction checks;18failures exclusively from the obsolete generic-header assertion. Updated that assertion to verify actual fp-top material, keeping all other assertions. Final broad rerun pending.

## Final reviewed result
Final broad native run171542-979: PASS349captures/325checks/0errors after correcting the specialized-header assertion. Same actual source as focused78/155 run. [Broad report and representative captures](ui-evidence-runs/20261202-171542-979/index.html); complete raw broad run retained in local ignored diagnostics, published subset explicitly documented. [Preservation proof](ai-collaboration/profile-integration-evidence.json): all backed-up font assets byte-identical; supplied5SVG bytes unchanged; no committed package/settings/domain/test changes; two pre-existing local package hashes match. Native importer changed only empty-field whitespace in five new SVG metadata files; GUIDs unchanged. Source compiles with and without UNITY_EDITOR (three/one existing warnings). Android and physical-device evidence remain NOT RUN. No independent visual redesign/art generation/services. Technical integration approved for develop; frontend visual polish remains review work, not a technical integration blocker.
