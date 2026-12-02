# T053 — Reusable APK archive, organized Me assets and relationship navigation

Approved scope: save reusable APKs locally in the project; import the Me artwork
from those APKs into organized src assets; implement the T052 first functional
slice (Me social counters open read-only relationship lists). Existing purchases,
memberships, gameplay and other backend-gated destinations remain separate tasks.

Pre-implementation references inspected: ME-NEW-01
`me/Screenshot_2026-10-28-16-11-26-148_com.voicemaker.android.jpg.jpeg`, historical074
`WhatsApp Image 2026-10-18 at 14.46.55 (17).jpeg`, and historical083
`WhatsApp Image 2026-10-18 at 14.46.56 (1).jpeg`, all under reference_screenshots.
IDs verified through current Me docs/historical Git index, not the missing current
screen index. Original sources unchanged. APK candidate contact sheet inspected.

Screen specification: preserve Me hierarchy/spacing, use native original Me art
with its existing transparency/backgrounds, make counters accessible buttons.
Pushed relationship screen has back/title, three relationship tabs, explicit demo
notice and a virtualized read-only people list. Reuse repository paging and profile
navigation. Support loading, retry, empty, refresh and failed-next-page states;
no greeting/follow mutations. Default invalid route filters to Following. Back
returns to Me without replacing its mounted dashboard.

SDK58 read from package.json. Official versioned SDK/Image docs and Router
navigation/llms index read before Expo/RN edits. No dependencies planned.
User's explicit T053 asset request supersedes ADR0012's earlier research-only
import restriction for this selected Me asset set; preserve the original archive.
The five missing root context documents remain recorded in the final report.

## 1. Task and scope

Completed the requested reusable APK archive and selected Me asset integration,
plus the first functional slice proposed in T052: relationship-counter navigation.
No whole-app rewrite or attempt to implement all Me/backend destinations in one run.

Five byte-verified APKs are at `reference_apks/sugo-2.52.0.2/`, with manifest;
272,540,530 bytes total. APK_INDEX.md and AGENTS.md document future reuse without
the phone. Existing research copies remain intact. The archive is gitignored.

Selected artwork is organized under `src/assets/sugo/me/`:
membership, tools, menu and common. Fourteen original PNGs retain exact bytes.
Store's decoded Android vector produces one SVG and one72px PNG (existing Resvg),
both labelled derived.16 image/SVG files total43,156 bytes. A static registry and
provenance record every source APK/ZIP path/hash; no full-catalog dynamic imports.
Existing portraits/game crops retain their own provenance and locations.

Me now uses original illustrations, menu icons, coin and expansion arrows. Original
tool art includes its surfaces, so approximation backgrounds were removed. Source
membership canvases render at60dp, with48dp layout space for visible artwork so
labels fit beside transparent margins. Following/Friends/Followers open matching
read-only lists; tab switching, profile opening, retry/empty/loading/refresh and
next-page behavior reuse the existing data seam. Demo data is labelled explicitly.

## 2. Reference screens inspected

Originals opened before implementation, all under reference_screenshots:

- ME-NEW-01: `me/Screenshot_2026-10-28-16-11-26-148_com.voicemaker.android.jpg.jpeg`.
- Historical074: `WhatsApp Image 2026-10-18 at 14.46.55 (17).jpeg`.
- Historical083: `WhatsApp Image 2026-10-18 at 14.46.56 (1).jpeg`.

Historical083 mapping read from Git HEAD; current root index remains missing.
Candidate original membership/tool and imported menu contact sheets visually
inspected; source PNGs and original screenshots unchanged.

## 3. Files changed

- AGENTS.md, .gitignore, docs/asset-research/APK_INDEX.md.
- src/assets/sugo/me/:14 originals, derived SVG/PNG, registry, provenance, README.
- Me components: me-art, me-tools-card, me-menu-card, me-wallet-card, me-games-card,
  me-stats; Me route/root stack; PeopleRow adds opt-in readOnly without changing
  existing greeting/video behavior for other directories.
- New src/app/me/relationships.tsx, me-relationships-screen.tsx, core/contacts.ts.
- Existing Me/PeopleRow tests; new relationship-screen and filter-parser tests.
- tools/verify-me-apk-assets.py; docs/screens/me.md; ADR0012 and memory below.
- Local archive and .expo/qa/T053 browser evidence are gitignored.

## 4. Acceptance criteria

- PASS: five APK hashes/byte lengths verified; stable path and future-use index.
- PASS: selected originals organized in src and used on Me; source bytes retained.
- PASS: all three counters open the matching read-only filter; profile/Back work.
- PASS: demo data is explicit; no greeting/call/follow/purchase mutations added.
- PASS: loading, initial retry, empty and next-page error retention covered.
- PASS:16 final browser checks, including membership sizing/full label fit and
  no horizontal overflow at390x844.
- NOT TESTED: physical Android/iOS, large text/RTL/TalkBack, production backend,
  release/EAS build. Existing financial and other destination gates remain.

## 5. Verification evidence

- `python tools/verify-me-apk-assets.py`:5 APKs/14 original PNGs/2 derived files
  PASS. Original PNGs compared byte-for-byte against entries in the saved APKs.
  Archive ignore rule checked with `git check-ignore`.
- `npm.cmd run typecheck`, `npm.cmd run lint`: PASS. Initial generated route types,
  src-assets alias precedence and strict null footer errors corrected; Expo CLI
  regenerated route types normally. No generated file manually edited.
- `npm.cmd test -- --runInBand`:55 suites/410 tests PASS138.032s.
- Focused four-suite Me/relationship/PeopleRow/parser run:29 tests PASS25.185s;
  follow-up run29 PASS47.301s. Includes selected tab/repository paging, navigation,
  safe filter parsing, initial/next-page errors, retry and read-only row behavior.
- Existing Prettier applied to changed TS/TSX; no dependency/config/native upgrade.
- Browser harness: `node .expo/qa/T053/verify.mjs` against Expo web preview at
  http://localhost:8084. Fresh isolated Chrome profile,390x844 viewport.
  Earlier harness host/serialization/scope errors corrected; one owned CI-mode
  preview restarted to inspect final file changes. App behavior was not weakened
  to pass QA. Final result:16 checks PASS/exit0. Me artwork loads, original images
  render at60dp, Aristocracy fits, all three routes/tabs/profile/Back work, and
  returning preserves game expansion. qa.json and screenshots saved locally.
- Final `git diff --check`: PASS (existing CRLF notices only). Archive/assets
  verifier rerun PASS. Final typecheck/lint PASS after integration; follow-up
  four-suite test run29 PASS47.301s. Last wrapper adjustment is visually verified.
- SDK58 and versioned Image docs, llms index and Router navigation read before API
  edits: [SDK58](https://docs.expo.dev/versions/v58.0.0/),
  [Image](https://docs.expo.dev/versions/v58.0.0/sdk/image/),
  [Router navigation](https://docs.expo.dev/router/basics/navigation/).

## 6. Visual review

Rendered the actual app in mobile-sized Chrome. Inspected Me and Following,
Friends, Followers captures under .expo/qa/T053; original art loads and profiles
open. Initial larger medal cramped the Aristocracy label; preserved the60dp
source image and adjusted transparent layout occupancy to48dp. Final Me capture
opened again: full Aristocracy label, original illustrations and sections fit.
This is web-device emulation, not a physical phone claim.

## 7. Code review

Reviewed targeted source edits in the existing dirty tree; unrelated work retained.
Thin route validates parameters and handles deep-link Back fallback; shared view
uses existing paging and components. No financial/social mutations or backend
authority invented. Opt-in PeopleRow readOnly preserves other call/greeting flows.
Native buttons/tab states,44dp counter targets and logical list padding retained.
Only15 PNGs statically bundled; no APK/DEX/binary Android XML in runtime imports.
No original portraits/screenshot content relabelled as APK resources. Full EAS
bundle-size measurement and native image parity remain untested.

## 8. Memory updated

docs/ai-memory/PROJECT_STATUS.md, WORK_LOG.md, KNOWN_ISSUES.md,
ARCHITECTURE_DECISIONS.md; cross-linked ADR0012 T053 addendum. AGENTS.md now provides
the durable source/archive index requested by the user.

## 9. Known issues and assumptions

This is the first bounded Me slice. Remaining Me actions/backend flows are separate
tasks. Contacts are sample users, not a real relationship graph, and Me's supplied
preview counters are not inferred from those samples. Source art import follows
the user's latest explicit request, superseding the older selected-art restriction.

Missing root docs remain: README_AI_START_HERE.md, MASTER_AI_CODING_PROMPT.md,
sugo_inspired_app_architecture_and_flows.md, sugo_screen_by_screen_analysis.md,
REPEATABLE_TASK_GATE_PROMPT.md. No contents/mappings invented. main/base6838d61;
no commit/push, purchases/messages, original-source deletion or phone changes.

## 10. Next proposed task

Analyze and implement the Me Visitors destination as one separately approved slice.

## 11. Approval gate

Stop after this bounded implementation for review before another Me destination,
per repository AGENTS.md. No subsequent feature work starts automatically.
