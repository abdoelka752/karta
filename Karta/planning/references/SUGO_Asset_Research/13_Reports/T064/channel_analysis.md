# Channel analysis — T064

Date:2026-11-02. Evidence describes observed package/build/static definitions,
not every regional installation or server experiment. Source configuration is
public and preserved by SHA-256; no authenticated configuration was queried.

## Device and installed builds

- Main package `com.voicemaker.android`: installed, SUGO2.52.0.2/code327;
  installer `com.android.vending`, primary ABIarm64-v8a. AndroidAPI34,
 1080×2400 physical display,450dpi, localeen-US. No settings changed.
- AAPT2 confirms the archived base label SUGO and version2.52.0.2/code327.
  Existing Apktool manifest confirms `com.web.WebViewActivity` and required splits.
- Five installed splits all match the saved SHA-256 archive:base,ARM64,xxhdpi,
  Unity feature and Unity feature ARM64.8,625 ZIP entries indexed by archive hash;
  originals reused, no redundant pull or full re-decode. The Unity feature is a
  real installed split; it does not prove that membership is a Unity view.
- `com.fiya.android`: not installed. No Lite APK supplied in reference_apks.
  Its actual graphics/version/installer/runtime cannot be verified here. No APK
  downloaded from an unofficial mirror or installed as part of this task.

Evidence: ignored `SUGO_Asset_Research/13_Reports/T064/device.json`, per-hash entry
indices under `13_Reports/apk-entry-index/`, saved archive manifest, AAPT2 result
recorded in extraction_report. Device metadata is selected, not a full account dump.

## Actual channel definitions

Published main bundle reads `/channelConfig.json` and uses the matching entry's
`channelId` to set the document's `data-channel` attribute. Selection can use
user-agent regex, explicit route args, host checks or platform-info checks. This
is evidence of channel selection mechanisms, not proof of an A/B experiment.

Preserved public file:
https://web-app.voicemaker.media/channelConfig.json

SHA-256 `ab4ed1359494ba6661ffb55feabf0082c96f6cb2b0079a4528598a31ee96f56c`,
5,780bytes. Content-addressed original and filtered evidence in
`SUGO_Asset_Research/13_Reports/T064/channels.json`. Source code association:
https://web-app.voicemaker.media/js/main.8134c12d.js (preserved T062 document graph).

| App name in configuration | Actual channelId | Declared selection evidence |
| --- | --- | --- |
| SUGO | sugo | SUGO regex excluding Lite/Chat; fallback definition also present |
| SUGO Lite | sugo-lite | SUGOLite regex or lite argument |
| Dobi | dobi | Dobi regex, dobi argument or getdobi host |
| Toki | toki | Toki regex, toki argument or tokiapp host |
| SUGO Group | sugo-group | SUGOGroup regex, group argument or voicelitehub host |
| SUGO Chat | sugo-chat | SUGOChat regex, chat argument or joinsugochat host |
| SUGO Web | sugo-web | SUGOWEB regex, web argument or platform-info condition |

All seven definitions are Confirmed as public configuration entries. Only main
SUGO was observed live. The active runtime channel attribute itself was not read:
release WebView debugging was unavailable. Main's observed default header agrees
with the sugo/default presentation, but this does not establish a direct channelId
read or justify assigning every asset to one channel.

## Where the other icons belong

CSS explicitly scopes `inline-33f7b099eec3.png` (help) and
`inline-4ac17937382a.png` (records) to `:root[data-channel=dobi]`. Their bytes remain
in the catalog. This is Confirmed source-channel association and Probable live
appearance because Dobi was not installed/observed. They are not discarded or
relabeled as Lite. Default main header resources remain the selected T063 files.

Recovered SVG rail variants also have distinct first/center/last/active selectors.
These are position/state variants, not automatically separate channels. Disabled
VIP/SVIP card surfaces remain disabled-state resources. Membership hero colors
vary by level; SVIP1 green versus SVIP7 red was actually observed. No language/
region/experiment explanation is invented for these state differences.

## Typography and limitations

Two newly preserved embedded fonts declare `vant-icon` and `swiper-icons` in the
source. They are icon fonts, not proof of the app's exact body/display font. They
remain research-only; licensing is unverified. Different current benefit totals/
store inventory despite the same APK version show that APK version alone does
not pin H5 content. Distribution-channel/region/A-B behavior beyond these concrete
declarations remains Unresolved.
