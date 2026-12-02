# T052 — Me page: APK, page structure and behavior analysis

2026-10-30. Analysis only; no app implementation.

## 1. Task and scope

Analyze the saved SUGO APK and supplied screens, starting with Me, to guide an
original working implementation. Result: Me is an account dashboard combining
profile, relationships, currency/membership entry points, configurable tools/games
and account-management links. Its behavior depends on account/configuration data;
reproducing the layout alone does not reproduce the feature.

Evidence labels used below:

- **Visual**: directly visible in an original reference screenshot.
- **Static**: present in this APK's decoded resources or decompiled client code.
- **Proposal**: our implementation recommendation, not a discovered SUGO contract.
- **Unverified**: requires runtime/account/server evidence we did not obtain.

### APK and implementation structure

Analyzed `com.voicemaker.android` version **2.52.0.2**, versionCode327.
The original base APK is138,618,667 bytes; verified SHA-256:
`b74ade02f7b80f364da6da37b11cf3538d80e8293c0741a95cba6a7c81d8cd91`.
The saved five-APK installation remains intact. This task inspected the base APK;
it did not reanalyze every split or every app feature.

Six targeted classes were successfully decompiled with existing JADX1.5.6:

| Class | Role found in the client | Evidence |
|---|---|---|
| `BaseMeFragment` | Shared identity, navigation, settings/attention state and lifecycle | classes6.dex |
| `MainNewMeFragment` | Current dashboard sections, tool/game adapters and update handlers | classes6.dex |
| `MainNewMaleMeFragment` | Shared dashboard variant, scroll and guide handling | classes6.dex |
| `MainNewFemaleMeFragment` | Separate layout plus configurable Chat Growth entry/guide | classes6.dex |
| `x5` | Shared currency, membership, task, store and level navigation helper | classes5.dex |
| `v83` | Family navigation; Me calls its family-square entry | classes2.dex |

The main view is native Android XML with a vertical `NestedScrollView` and included
section layouts. Games/tools use RecyclerView adapters. Data types include
protobuf models; user/settings stores and API-result events feed the screen.
Navigation mixes native activities and configured URL destinations. One membership
helper explicitly contains a `/vip-center.html` SVIP route. This does not establish
that every configurable URL uses the same page or rendering method.

### Page hierarchy and visual specification

```text
Persistent five-tab shell: Home | Moments | Rooms | Messages | Me
Me: vertically scrolling account dashboard
  Identity: avatar, nickname, optional membership marks, profile action, attention dot
  Social counts: Following | Friends | Followers
  Wallet/membership card
    Recharge + reward marker + coin balance
    VIP/SVIP tile | Aristocracy tile
  General Tools: Diamonds/earnings | Visitors | Tasks | Family, when available
  Games: first four entries; expand when more than four
  Account menu: Event Center, Store, Backpack, My Level, Share, Support, Settings
  Conditional entries: Host Center, Agency, Verification, invitations, Chat Growth
```

**Visual:** warm pale header fading into a near-white page; white rounded cards;
dark labels and muted secondary text; gold membership surfaces; attention dots
separate from artwork; four-column tool/game rows; bottom tabs remain visible while
content scrolls. The expanded screenshot shows14 games, but an older reference
shows three. Fourteen is a captured catalogue, not a universal app constant.

**Static:** `fragment_main_me_new.xml` includes `item_me_relations.xml`,
`item_me_vip_and_recharge_and_noble.xml`, `item_me_common_function.xml` and
`item_me_games.xml`. Header resources specify16dp horizontal padding and86dp
avatar bounds. Relevant menu text styles specify16sp. These are actual decoded
values, not a complete token system; screenshots do not establish the exact font.

### Navigation and behavior map

| Me action | Client behavior found | Evidence / limits |
|---|---|---|
| Avatar/profile area | Opens own profile using signed-in user's ID | Base `resolveViewClick`, profile resource ID resolved |
| Following | Opens `RelationUsersActivity` with selection0 | Base `onClick`; Static |
| Friends | Same activity with selection1 | Static |
| Followers | Same activity with selection2 | Static |
| Recharge | Calls currency launcher; can open recharge page or configured first-charge offer dialog | Base `O0`; x5 `c`/`z`; actual purchase flow untested |
| VIP/SVIP | Shared membership launcher reads configured destination | Base `U0`; x5 `y`; no local entitlement grant |
| Aristocracy | Dedicated helper, with a configuration-dependent unavailable branch | Base `Q0`; deeper destination behavior untraced |
| Diamonds/earnings | Refreshes user currency and launches configured earnings destination | Main `b2`, EARN; x5 `l` |
| Visitors | Opens `VisitorListActivity`, invokes visitor-store handling, refreshes tool adapter | Main `b2`; exact server read/ack semantics unverified |
| Tasks | Chooses between two configured destinations using account gender in this client | Main `b2`; x5 `j`/`k`; task completion/rewards untested |
| Family | Opens `FamilySquareActivity` when the shortcut is available | Main `b2`; v83 `i`; joining/creation outside scope |
| Game tile | Reads a banner's ID/name/URL, launches shared URL handler, updates item/analytics | Main `f2`; game execution/economy untested |
| Event Center | Configured label/visibility/destination and attention state | Base `J1`, `onClick` |
| Store | Only shown with configured destination; launcher invokes an after-open callback | Base `K1`, `onClick`; x5 `t` |
| Backpack | Opens `EquipmentActivity` | Base `onClick`; ownership/equipment mutation untested |
| My Level | Wealth/charm entries share level launcher; which row is visible depends on account data | Main `F2`/`G2`/`I2`; Base `onClick`; thresholds unverified |
| Share/invite | Configured invitation page when available, otherwise share helper | Base `onClick`, `Q1`; no invitation sent here |
| Support | Calls feedback/support launcher; label/visibility can be configured | Base `resolveViewClick`, `R1`; no support message sent |
| Settings | Calls settings navigation helper | Base `resolveViewClick`; SettingActivity declared in manifest |
| Verification | Opens `AuthCenterActivity`; may show verification/reward prompts | Base `onClick`; Main `D2`; identity verification not exercised |

Activity declarations independently confirm profile, relationships, visitors,
recharge, equipment, family square, verification and settings screens exist.
Class existence and static click paths are not proof that every account can use
every feature. The profile screenshot confirms a separate owner-profile screen
with Profile, Honor, Moment and Relationships tabs; their full flows are not
analyzed in this Me-dashboard slice.

### Games and conditional sections

Main `H2` explicitly distinguishes:

- No game banners: hide the standalone game entry and game grid.
- One banner: use the standalone entry instead of the grid.
- Two to four: grid, without an expand control.
- More than four: first four when collapsed; expanded list when requested.

`c2` toggles expansion; `onMeSettingsGameBannerResult` receives banner data and
checks the expected sender. General Tools also vary: earnings requires a
configured destination; Family is guarded by configuration. Store/Event Center,
Host Center, Agency, invitation and support entries have conditional visibility.
The female-specific layout adds a configured Chat Growth entry.

**Proposal:** model availability with explicit server-provided capabilities and
typed actions. Do not automatically copy the reference app's gender branching,
hidden commercial features or arbitrary remote URL execution into our product.

### Data and state needed for a working Me page

| State group | APK evidence | Proposed ownership in our app |
|---|---|---|
| Identity | Current user ID, nickname/preview nickname, avatar/preview avatar, nickname effect | Authenticated user/profile repository |
| Social counts | Settings/user data drives three counts; list launcher receives selected relationship kind | Relationship repository; counts and paginated lists from a consistent source |
| Currency/memberships | Currency refresh and coin/VIP/noble update handlers | Server-authoritative wallet/entitlements; UI displays summaries |
| Catalogue/availability | Me settings, game-banner results, conditional tool/menu visibility | Typed capabilities/catalogue supplied by our backend |
| Attention | Visitor data, Me-tip/store/backpack/invite/support events | Explicit unread/ack state; server contract still needs design |
| Local presentation | Game expansion, scrolling, guides/dialog lifecycle | Screen-local state; never purchase/ownership authority |

Important static handlers include `onCoinUpdateEvent`, `onVipLevelUpdateEvent`,
`onVisitorDataUpdate`, `onWealthLevelUpdateEvent`, `onCharmLevelUpdateEvent`,
`onMeSettingsResult` and `onMeSettingsGameBannerResult`. On resume the base screen
refreshes identity and calls its page delegate. Consequently, returning from a
child feature can update the dashboard without rebuilding the entire app.
Exact request timing, cache invalidation, API validation and failure behavior
remain unverified; client handlers do not reveal the server implementation.

**Proposal:** keep cached display data, refresh on focus, cancel obsolete requests,
and retain independent loading/error/retry states where useful. Empty visitors,
no games, disabled features, missing avatar, expired membership and offline
refresh failures need deliberate behavior. These are requirements for our app,
not claims that each state was exercised in SUGO.

### Gaps in our current implementation

Inspected current source rather than treating the APK as our architecture:

| Area | Current app | Functional gap / next design work |
|---|---|---|
| Dashboard data | `getMe()` returns simulated `FIXTURE_ME` | No authenticated backend dashboard or live updates |
| Profile header | Routes to `/person/[id]` | Preserve owner-profile distinction and refresh after edits |
| Following/Friends/Followers | `MeStats` renders text-only views | Missing relationship-list navigation |
| Membership/diamonds | Existing `/membership/[family]`, `/aristocracy`, `/wallet/diamonds` routes | Existing presentation routes do not imply production transactions; VIP tile currently opens family `svip` |
| Recharge/tools/menu/games | Many actions call the “backend phase” toast | Missing destinations and real feature services |
| Sharing | Native share sheet with failure feedback | Reference uses a conditional invite/share model; our own invite contract is undecided |
| Games | Four-column expansion exists; fixed14-entry fixture | Missing remote catalogue, zero/one-item reference behavior and authorized launch service |
| Attention | Static fixture counts/dots | No read/ack lifecycle or account configuration contract |
| Contacts reuse | Messages already has contacts filters, paging and `listContacts()` | Reuse these patterns; current fixture is rotated sample users, not a real relationship graph |

Current fixture following/friend/follower counts are screenshot-inspired preview
values; they do not establish an underlying relationship graph. Simply making
those numbers tappable would create navigation, not production social behavior.

### Recommended first implementation slice — proposal only

Connect the three Me relationship counters to one read-only relationship-list
screen with the matching tab selected. Reuse `PeopleRow`, existing list states,
`ContactsFilter` and repository paging patterns. Keep Me scroll position when
returning; profile-row taps should reach the existing profile route.

Acceptance for that future slice: correct initial selection; tab switching;
loading/error/retry/empty/pagination; accessible counter buttons; profile opening;
Back returns correctly; fixture mode is explicit and does not claim real follows.
A real graph/count contract and follow mutations remain a separate backend task.
Do not start all Me destinations or purchases together.

## 2. Reference screens inspected

Opened these original files visually; no source image modified:

- **ME-NEW-01**: `reference_screenshots/me/Screenshot_2026-10-28-16-11-26-148_com.voicemaker.android.jpg.jpeg` — dashboard.
- **ME-NEW-02**: `reference_screenshots/me/Screenshot_2026-10-28-16-11-31-845_com.voicemaker.android.jpg.jpeg` — expanded games.
- **074**: `reference_screenshots/WhatsApp Image 2026-10-18 at 14.46.55 (17).jpeg` — lower menu.
- **ME-NEW-03**: `reference_screenshots/me/Screenshot_2026-10-28-16-11-39-734_com.voicemaker.android.jpg.jpeg` — owner-profile destination context.

ME-NEW IDs come from current `docs/screens/me.md`;074 is that document's historical
ID, not a recovered current screen index. Current inventory:134 root JPEGs,
179 JPEGs recursively. Complete filename-to-screen mapping remains unverified.

## 3. Files changed

This analysis and three memory files listed below. Gitignored research:
`13_Reports/T052-*` inventories, resource-symbol map, decompiler provenance and
evidence; `tools/T052-me-analysis/` derived Java/review copies/logs and copied DEX
inputs. No app, gallery, dependency, configuration or original-art changes.

## 4. Acceptance criteria

- PASS: actual APK read, base hash/version verified; six targeted classes decoded.
- PASS: Me hierarchy, conditional states, navigation and data dependencies mapped.
- PASS: four original references visually inspected; current app gaps inspected.
- PASS: evidence distinguished from proposals and unknown server behavior.
- NOT TESTED: fresh live SUGO navigation, all account variants, transactions,
  authenticated backend contracts, other app pages or production parity.

## 5. Verification evidence

- Read-only Python ZIP/DEX inspection:68 Me-related class candidates; targeted
  static resource fields resolved through decoded public resource IDs. Parsed
  seven relevant layouts into `13_Reports/T052-me-layouts.json`.
- Existing JADX command shape: `java -Xmx1536m -cp <jadx-1.5.6-all.jar>
  jadx.cli.JadxCLI --no-res -j 1 --single-class <class> --single-class-output
  <output.java> <classesN.dex>`. All six final returns0. Logs/provenance saved in
  `13_Reports/T052-decompilation.json` and research tools directory.
- Initial decoder startup failed with a missing temporary path. Retried using
  the existing local JADX_CONFIG_DIR/JADX_CACHE_DIR/JADX_TMP_DIR setup; all final
  decodes succeeded. No protected directory or system installation change.
- `npm.cmd run typecheck`: PASS. `npm.cmd run lint`: PASS.
- `npm.cmd test -- --runInBand`:53 suites/401 tests PASS,239.049s.
- No runtime UI/build claims: this task changes analysis documents only.

## 6. Visual review

Compared section ordering, collapsed/expanded games, typography hierarchy,
surfaces, spacing, menu entries and persistent tabs across the four originals.
Decoded layout dimensions supplement visual proportions. No new app UI rendered;
no screenshot taken from the phone during this task.

## 7. Code review

Reviewed six targeted decompilations, seven layout structures, manifest activity
declarations and current Me/data/contacts sources. Decompiled code includes
obfuscation, duplicated branches and missing cross-DEX type context; exact complex
control flow is not treated as authoritative. Original client source is not copied
into our app. Existing source/permissions/backend gates remain intact. Proposed
reuse avoids duplicating the contacts list and keeps money/entitlements on the server.

## 8. Memory updated

- `docs/ai-memory/PROJECT_STATUS.md`
- `docs/ai-memory/WORK_LOG.md`
- `docs/ai-memory/KNOWN_ISSUES.md`

No new architecture decision adopted; recommendations await approval.

## 9. Known issues and assumptions

APK evidence describes this saved version, not all releases or account cohorts.
Static presence is not runtime availability. Server logic, rewards, prices,
membership rules, traffic contracts and legal/commercial operating requirements
are not recoverable conclusions from this analysis. No production service queried,
credentials read, device settings changed or purchase/message sent.

Five mandatory root context files remain missing: `README_AI_START_HERE.md`,
`MASTER_AI_CODING_PROMPT.md`, `sugo_inspired_app_architecture_and_flows.md`,
`sugo_screen_by_screen_analysis.md`, `REPEATABLE_TASK_GATE_PROMPT.md`.
Available memory and Me docs were read; missing contents were not invented.
Dirty main/base6838d61 preserved; no commit/push.

## 10. Next proposed task

Implement Me relationship-counter navigation and one read-only relationship-list
screen as the bounded slice specified above, after approval.

## 11. Approval gate

Analysis is complete. Implementation has not started. Work stops pending approval
of the next task, per repository `AGENTS.md`: “Never automatically start the next task.”
