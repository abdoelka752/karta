# 102 ? Full Person Profile engineering and integration review

2026-12-02. Task ENG-PROFILE-001; reviewed fresh remote develop `290ebfd67e6958aadb33b8217089f7bc3e0bdeff`. Studio10.6.7 remains paused; runtime10.6. User authorizes collaborative engineering setup and technical review, not an independent visual replacement or production backend.

## Verified source and preview
Inspected reports99/100/101, actual HTML101, project memory/status/AGENTS and targeted runtime methods: SocialPreviewState (model/Contact), SocialWireframe (PersonWire/FriendsWire/InvitePlay/OpenConversation/ConversationWire), AccountReference (identity/level), JalsaApp.Show (header/scroll/rebuild), RoomSeats (participant avatar route), RoomPremiumArtwork (tier/animation detach). Actual wide Chrome render is [saved](ai-collaboration/profile-review-101-wide.png); it resolves existing relative asset paths. Four static studies: owner expanded, visitor nonfriend, compact and Honor. This is an English browser study, not Unity proof. Small white glyphs are hard to see on pale material; flag for frontend correction. Demo avatar enlargement is soft. Native touch sizes/contrast ratios were not measured.

## Boundary recommendation ? proposal, not implemented API
Reuse existing local fixtures via a small presentation adapter; do not create a duplicate account store or generic repository framework. Keep the following concepts separate and introduce actual types only when the frontend contract is agreed:

| Concept | Minimal contract | Important mapping |
| --- | --- | --- |
| Profile target | stable personId + self/contact/unsupported result | Self P1 -> SelfProfile; contacts -> People.TryGetValue; room demos -> explicitly unsupported or approved read-only view. Never default to social.Contact. |
| Public profile snapshot | target ID, display name/bio/avatar key, nullable five metrics, optional owned-room ID | Missing ID has no Copy action; internal fixture IDs stay labelled Demo, not authenticated public identifiers. No wallet/private account fields. |
| Media | optional actual-photo references, selected key, source/availability | One avatar fallback is not a gallery album. No phone picker/upload/share/audio service. |
| Collections | availability (unavailable/known), entries and known nullable count | Empty list means empty only when known; no trophies/gifts/partner entitlement invented from a placeholder image. |
| Viewer action state | self, following, followsYou, blocked, canMessage, canInvite | Derive from existing state; snapshot for display, re-evaluate original guards on action. Room role never means global profile authority. |
| Profile view state | personId, selected tab, per-tab offset, caller route/context | Keep outside view callbacks; validate target on return, reset on person change. Limit cache to current/recent targets rather than unbounded history. |
| Local commands | follow toggle, block toggle, open DM, invite, room navigation | Delegate existing guarded actions; no backend implementation. Owner edit fields/validation await design agreement. |

If asynchronous services are added later, use target/request identity and cancellation to discard stale results; do not start a new async service architecture now. Shared snapshot/action boundary can later adapt authenticated data without view-owned permissions or fixtures.

## Existing interaction matrix to retain
| Viewer/target | Follow | Message | Game invitation | Other |
| --- | --- | --- | --- | --- |
| Self | absent | absent | absent | edit proposal only; account level/VIP tools stay separate |
| Nonblocked nonfriend | toggle following | existing locked conversation explanation, no send | absent/disabled | owned room uses existing admission gate |
| Nonblocked mutual follow | toggle following | existing local conversation | existing guarded invite | unfollow while open must lock send/invite |
| Blocked | disabled | locked, no composer/send | unavailable | existing unblock allowed; do not invent blocked-profile privacy policy |
| Missing/unsupported target | absent | absent | absent | unavailable + safe Back; no unrelated person's data |

Friend is currently mutual-follow, not a new accepted-friendship database. Relationships tab scope/public visibility needs frontend/product clarification: displaying a person's private contact list is not authorized. Room moderation remains inside existing room UI.

## Geometry, lifecycle and integration seams
- Keep UiRoute.Profile as Account dashboard. A full self-profile entry must not redirect the level tile. Decide a dedicated self-profile route or explicit target-aware full-profile route before adding enum values; update title/localization/route preview coverage accordingly.
- Scope special header/scroll/footer to the full-profile surface. Show currently resets every screen's offset and recreates the visual tree. Do not globally remove reset or introduce nested vertical ScrollViews to implement sticky tabs.
- Preserve call context from Friends/room/DM; generic current header Back goes Home. Define no Back loop between conversation and profile. Use existing room navigation lifecycle, not direct room-state mutation.
- Unregister scroller/geometry callbacks and pause schedules on detach. Avoid continuous layout rebuilds; fixed geometry + threshold hysteresis from101 is a candidate, not verified implementation. Retain original frame fallback, aperture and detach behavior.
- Reuse shared catalog/theme/portrait/five chip keys. No media imports, art retirement, .meta changes or room mini-profile restyle. Native RTL should mirror once; numeric IDs remain LTR. Unknown count is not zero.

## Tests performed and limits
PASS: fresh fetch/fast-forward, incoming diff review; installed Unity6000.3.29f1 API source binding via tooling/check-ui-source.ps1. Existing warnings: StudioRoomsPanel.visible CS0108, StudioUsersPanel.visible CS0108, RoomPhotoPicker.roomPhotoPicking CS0649. No package compatibility conclusion from this standalone source check. PASS: actual1700x1200 local HTML screenshot, asset display visually reviewed. Narrow screenshot attempt clipped and effective CSS viewport unmeasured; excluded from responsive evidence.
NOT RUN: Unity native render/control tests, Android/export/touch/keyboard/safe areas, RTL/FR, frame animation, performance/accessibility. No runtime changes or new tests added; avoid tests that merely duplicate an unimplemented contract. Future authorized implementation needs all101 size/state tests and existing room/DM regression checks.

Pre-existing package changes (AI Assistant2.23.0-pre.1 and Inference2.6.1 with transitive dependencies) were preserved, not adopted, installed or committed by this task. Fingerprints are in the evidence JSON. No new SDK/engine/services.

## Delivery / next owner
Collaboration files in planning/ai-collaboration establish roles, branch workflow, issue IDs and requested actions. ChatGPT: address PROFILE-01..06 in the design and return scoped source SHA; user visual/implementation gate remains. Codex: review/integrate authorized frontend diff, compile and run appropriate native/screenshots later. No dashboard resumption or production backend. See CODEX_HANDOFF for exact next step and source checkpoint.
