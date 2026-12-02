# Patch 10.4.1 — Compact mention and room action audit

Base: 10.4. User requested replacing chat reply with a profile Mention action, fixing the ambiguous lock in person menu, and auditing duplicate controls before implementation. Previous user-approved 10.3.1 rank UI, room artwork, five metric chips, tier frames, game rules, Input System and Android remain unchanged.

## Audit and decisions
| Area | Prior redundant controls | Canonical action |
| --- | --- | --- |
| Chat | Per-message reply/quote and typed @ suggestion plus avatar profile | Profile footer Mention only; avatar remains profile entry, pencil decorative, no reply or suggestion UI |
| Settings | Toolbar gear, details gear, Tools management tile | Toolbar gear only; cover/name/bio/privacy rows open their specific field in existing editor; privacy read-only for non-owner |
| Participants | Audience overflow click, count, Tools viewers twice | Single audience count button, passive +N text; registered members remain distinct |
| Sharing | Details and Tools | Details share only (native share remains preview) |
| Games | Lobby game grid and Tools picker | Existing lobby grid only; exact seat invite and quick invite remain intentionally distinct |
| Mic | Person menu lock + mic settings, repeated guest voice links | Lock is seat property only; short tap occupied seat opens profile; authorized long hold or explicit gear in staff Tools opens seat settings, including occupied seat; invite picker only on empty seats. Self join direct, no extra self join menu. |
| Restrictions | Owner/Super Admin Settings + Tools | Settings for Owner/Super Admin; Tools only for Admin who cannot open Settings. |
| Voice | Personal mic, room listening, listener-only mute, admin mute | Distinct scopes retained; room listening updates its existing button and toolbar status in place. |
| Tools | Three tabs with repeated links | Single compact menu for listening/music and permission-gated mic controls/restrictions. |

The explicit mic settings gear is an intentional accessibility alternative to long press, not a second visible action on the same screen. Profile More only visible if there is a room action; no placeholder lock in person options. Existing follow/private chat/game buttons are different actions. Known preview-only features such as gift, music, native share, local consent and moderation test fixtures are retained, not represented as real online functions. No broad rewrite of non-room screens.

## Mention behavior
- Four compact footer actions: Follow, Mention, private message, game invitation. Existing text assets and outline icons; a new native @ glyph. No new textures. Same height footer and 5 metric chips/carousel.
- Selecting Mention closes existing profile, preserves per-room draft, sets one stable participant ID, paints a yellow non-clickable @display-name prefix beside native TextField, and focuses input. X removes mention without losing body. A different profile mention replaces old target, not append duplicate chips.
- Send validates actor/target presence, rejects self/absent targets, uses immutable ID/display-name snapshot, plain message body, no reply. Combined prefix + message <= 300 UTF-16 units; 750ms/5s anti-spam retained, dedup based on target ID and body. Manual @ typed in text stays literal, not an actionable link. Sent prefix opens the currently available person's mini profile; unavailable target gives toast. Labels disable rich text on user content. No route redraw for send; history cap 60. Legacy pure-model reply API kept for compatibility but no runtime room UI entry invokes it.
- No actual network, delivery, audio or persistent notifications. Native keyboard and mixed Arabic/Latin layout require on-device verification. Sent tag and text are adjacent layout elements, may wrap onto separate lines when narrow. Role invitations unaffected.

## Research
Unity 6.3 runtime focus and events: https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/uielements/uie-support-for-runtime-ui/uie-render-runtime-ui/uie-runtime-event-system ; layout events: https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/uielements/uie-events/reference/uie-layout-events ; rich text opt-out: https://docs.unity.cn/6000.3/Documentation/ScriptReference/UIElements.ToolbarButton.html . Native TextField retained rather than attempting rich text spans in editable content.

## QA
Source review and ZIP validation only. No C# compiler, Unity runtime, Android build or device run in this environment. Added executable specification group for stable target, equal display names, invalid/self mention, body/rate limits and typed @ literal; updated existing UiReviewCapture paths and assertions for mention, cancelled drafts, dedup, occupied mic lock. Run them locally. Test 360/390/430, AR/FR/EN, long names, existing draft, cancel, send and tap yellow prefix, target leaves, switching rooms, native keyboard, owner/admin/visitor settings access, occupied/vacant lock, mic invitations, role consent, game selection, share and scroll. No claim that every duplicate interaction is gone across all routes; audited room route and its visible drawers, not all app navigation or backend. The reported ambiguous lock was interpreted as person menu mic-seat lock; if user meant another lock, reproduce separately.
