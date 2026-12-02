# T065 - Runtime graphics loading architecture

2026-11-03. Research of supplied SUGO2.52.0.2, not a design for copying its
implementation. No APK source is imported into LETGO. Confirmed means evidence
at the stated layer; a library's presence does not prove a particular screen uses it.

## Membership page and theme resources

The saved public membership bundle renders the page with WebView HTML/CSS/images.
`vip-home.pretty.js` is a local readable derivative of the preserved source graph.
Theme properties include `svipTheme.pageBackgroundColor`, `backgroundCutout`,
`staticImage`, `medalBottom` and `rewardBottom`. The active privilege shelf reads
`svipConfig[curIndex].svipTheme.rewardBottom`; locked and active states differ.
These are runtime configuration fields, not necessarily files bundled in the APK.

The preserved public `118.b30e2d45.js` and `24.ba18bd91.js` declare the path
`/api/svip/config` alongside `/api/svip/detail` and points-mall routes. This is
static loading-contract evidence only: no authenticated API was queried and no
runtime theme response or target URL was recovered. Do not guess URLs/credentials.

Source-channel definitions remain the seven published T064 entries; channel
selection is distinct from tier, theme state and live configuration. Main SUGO
only was observed. Current SVIP7 has33 benefits; this is not a server contract.

## WebView to native preview bridge

The saved public preview code sends `h5_previewEffect` with type4, `filePath`
from `mp4` and `fileMD5` from `mp4Md5`. Android class
`com.web.AppWebViewJsBridge.h5_previewEffect` dispatches on type:

| Type | Parameters | Native destination |
| --- | --- | --- |
| 1 | filePath, fileMD5 | EffectCarShowDialog, car_show tag |
| 2 | fid, dynamicFid; optional multiple previewList | PreviewAvatarDialog, mode2 |
| 3 | fid, dynamicFid | PreviewAvatarDialog, mode3 |
| 4 | filePath, fileMD5 | EffectCarShowDialog, rocket_box tag |

This explains why the browser image URL alone may not contain the playable effect.
The inspected Store preview's specific input IDs and renderer are still unconfirmed;
no claim that it uses type4 or that every effect is an MP4. Native code dispatches
on the UI thread and retains ordinary preview dialogs. Dynamic parameters were
not captured or reconstructed from account state.

Further targeted decompilation confirms `PreviewAvatarDialog` holds
`LibxFrescoImageView` fields for avatar, frame and background. It passes fid and
dynamicFid into `wn8.c`. `EffectCarShowDialog.T0` resolves its supplied MD5 into
an effect location with `ug3.b`, constructs an effect via `cw2.d` and uses
`EffectAnimView`. Thus native frame/background previews and packaged effect
playback have different concrete paths. No dynamic fid or MD5 for the observed
Store item was recovered, so this remains a source-level chain rather than an
identified original file.

## Native image/resource path

Previously decompiled `com.download.service.DownloadNetImageResKt.d` takes a fid,
asks `km.h(fid)` for a remote location, checks `tg3.q()+fid`, and returns a local
URI when present or starts a download with remote fallback. `tg3.q()` maps to
the external netImage directory. This path does not justify searching chat/photo
caches, and a fid is not necessarily a content digest.

Confirmed defined classes include `com.common.base.image.loader.fresco.FrescoImage`,
`libx.android.image.fresco.controller.FrescoUriParse`, `DisplayFrescoImage`,
`FetchFrescoImage` and imagepipeline components. FrescoImage carries URI, default
URI, display options, ImageFetcher and listener. FrescoUriParse handles file://,
res:// and URL URIs. These are concrete loader contracts, not assumed library use.

`com.squareup.picasso.Picasso` is also defined. The targeted class/type search
found no Glide/Coil classes; this is not proof that all obfuscated implementations
are absent. BitmapFactory/ImageDecoder and Android drawable infrastructure occur
in the APK; their presence alone does not identify the membership renderer.

## Animation, video and cache systems

- PAG: `org.libpag.PAGView`/`PAGDiskCache` defined; native libraries and77 original
  PAG compositions already cataloged. `PagCacheMode` explicitly defines double,
  all-buffer and global-LRU modes. Cache output need not be a standalone source.
- SVGA: `SVGAParser` and `SVGACache` defined. Parser has HTTP URL loading and
  HttpResponseCache support; SVGACache computes **MD5 of URL.toString() UTF-8**
  for its URL cache key. Its configured directory is private context.cacheDir/svga;
  that directory was not accessed. No actual target URL/cache-key pair was recovered.
- Lottie: classes and58 preserved JSON compositions confirm availability; not
  proof the SVIP7 hero uses Lottie.
- Gift effects: `EffectAnimView` delegates playback to `EffectAnimPlay`, whose
  coroutine paths include SVGA rendering and effect-folder MP3 discovery.
- `SVIPEnterView` has tier-specific native image paths and text gradients. This
  is room entrance decoration, not proof of membership hero/shelf identity.
- Video/shaders: static bridge establishes an MP4 preview mechanism; existing
  Guard.mp4 and Unity shader objects are separate evidence. No VAP/shader-alpha
  renderer is assigned to the observed frame without a call-chain match.
- Networking: OkHttpClient and Retrofit defined, while SVGA also has its own
  URLConnection loader. Their presence does not reveal encrypted payloads.

## Unity and module resources

Five supplied Unity bundles decode as Unity2022.3.62f2. Expanded signature analysis
also identifies122 standalone serialized files in the existing split resources.
Together127 sources contain4,422 objects, including85 Texture2D,35 Sprite,
21 Material,54 Shader,6 ComputeShader,13 Mesh and3 AnimationClip objects.

The first five bundles contain a boot TableSO, an Addressables catalog, two font
bundles and materials. Their two font textures are0x0 empty placeholders; embedded
Noto Sans Arabic SemiBold and Roboto Bold font bytes are present. This proves font
availability for Unity, not use or licensing for WebView/body typography.

Addressables catalog contains3,476 internal IDs, including game resources and
localhost:8889 paths. Localhost denotes a device-local resolution endpoint, not a
public CDN to fetch from the workstation. Keyword matches are game monster
entrance images and a game lantern badge; none proves the missing SVIP7 artwork.
The local server-to-remote source mapping remains unresolved.

Expanded exports include75 textures,35 sprites,10 font payloads and3 TextAssets.
Visually inspected contact sheet shows Unity built-in/debugger controls, font/
watermark material and splash resources; no matching SVIP7/Store frame art.
The textures and sprites can overlap;110 exports are not110 unique new source files.
1,602 MonoBehaviour objects have parser read-size errors; their managed fields
are not fully decoded. GameObject/component and transform links are recorded;
no SpriteAtlas object occurs in these127 sources. No full-runtime coverage claim.

## Reproducible evidence

Research outputs in `SUGO_Asset_Research/13_Reports/T065/`:
`dex-types.json`, `loader-identifiers.json`, `classes/source-hashes.json`,
`classes/evidence.json`, `h5-loading-contexts.json`, `theme-source-contexts.json`,
`unity-expanded/unity-report.json`, `unity/target-analysis.json`, and runtime events.
Source class derivatives remain ignored research files, never app dependencies.

Decoder consulted: [UnityPy official repository](https://github.com/K0lb3/UnityPy),
MIT, tested1.25.4 in an isolated research directory. Android diagnostics follow
[official ADB documentation](https://developer.android.com/tools/adb).
