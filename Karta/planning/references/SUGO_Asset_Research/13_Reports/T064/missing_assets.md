# Missing assets and investigation history — T064

This is the reviewed investigation history. The executable export also generates
`SUGO_Asset_Research/13_Reports/T064/missing_assets.md` from the structured mappings.
No missing original is replaced with an unrelated graphic or screenshot crop.

| Resource | Current status | Investigated evidence / limitation |
| --- | --- | --- |
| SVIP7 hero/pedestal | Unresolved | Actual main SVIP7 observed; static graph names runtime theme fields but lacks actual URLs. APK/resources/native upgrade art inspected; upgrade dialog image is a different composition. |
| Active SVIP7 benefit shelf | Unresolved | Source rewardBottom is runtime-supplied. Disabled2ff993d2.png is confirmed wrong state. No matching new original after SVIP navigation. |
| SVIP7 badge/frame/entry/vehicle/bubble | Unresolved | Badge animation visibly opened in official preview. Allowlisted cache before/after remains unchanged; no filtered static URL hints. Visible does not mean recovered. |
| New gold/blue Store frame | Unresolved | General Store listing and full preview opened without buying/equipping. Two cache paths changed; one unsupported runtime blob excluded, the other matches a known room-invite PAG. Neither proves frame source recovery. |
| Exact body/rail fonts | Unresolved | Two icon fonts recovered. Their CSS families are vant-icon/swiper-icons, not body/display-font evidence. Existing native font files likewise do not prove matching typography. |
| Lite and other channels' live graphics | Unresolved | Main-only installed; seven public channel definitions recovered. No Lite/Dobi runtime used. |
| Rewards/profile/live-room mappings | Not freshly tested | Canonical APK/cache inventory includes gifts, profiles, rooms and Unity bundles. This run walked membership/Store previews; no live room joined and no rewards claimed. |

## Methods actually attempted

1. Revalidated every installed split by SHA-256; reused all five unchanged APKs.
   Indexed8,625 archive entries, checked non-res/assets headers for additional
   visual signatures: none. Reused existing Apktool/JADX decoded resources/AAPT2.
2. Revisited the static graph's omitted formats, rather than treating142 images as
   complete. Recovered15SVGs and2icon fonts (35,383bytes). A whitespace-prefixed
   font data URI required a parser correction. Incremental repeat:0new files.
3. Found and preserved public channelConfig.json, establishing real channel names/
   identifiers and selection rules. Dobi/Lite are distinct entries.
4. Actual VIP and SVIP1/7 views plus badge preview/Store/full frame preview captured
   before/after. Some early H5 text taps were ignored and stayed on VIP; labels were
   corrected and those snapshots are not SVIP evidence. User manual taps enabled
   confirmed SVIP/badge/Store states; swipes selected tiers normally.
5. Compared allowlisted original cache/animation-package inventories. Actual SVIP7
   and badge preview:0new hashes. Store/full frame:0new preserved hashes;38→40
   inventory paths, with excluded runtime data and known PAG. The latter visually
   shows floating pink hearts, not the frame; no false mapping made.
6. Inspected app-specific external directory names, ordinary accessible visual
   files and SUGO-only diagnostic logs filtered in memory for approved static URLs.
   No URLs found; raw logs/account data not saved. Release WebView debug socket
   absent; did not enable it, intercept TLS, replay credentials or read private
   WebView storage. Known animation ZIP layouts inspected via existing collector.
7. Rendered15 separate SVG previews and a contact sheet; normalized screenshot
   region comparison is diagnostic only. Two visually/source-confirmed SVGs were
   integrated; other recovered resources stay in research.

## Next useful sources

An authorized original theme export/public bundle that contains the actual
SVIP7 runtime files would resolve the largest gaps. A user-supplied Lite APK can
be indexed separately if later provided; do not assume equivalent art. Keep
incremental snapshots for new preview states and record evidence before mapping.
Do not repeat these unchanged APK extractions or identical failed private-config
probes. Full Unity/SVGA internal texture decoding and every app screen remain
unverified; the inventory explicitly says “currently preserved”, not complete
coverage of every possible runtime asset.
