# T066 - SVIP7 hero graphics pipeline findings

2026-11-03. One target investigation. No new original hero resource recovered,
no product UI work, no full visual-match claim. Static contracts and observed
pixels are distinguished from unknown runtime values.

## Main findings

1. The inspected SVIP component receives its config from **GET /api/svip/detail**,
   not the separately declared /api/svip/config route. Webpack36828.sJ resolves
   to detail;79282.b requests through proxyMaker and mc.request. The response ref's
   `data.value.config` becomes the carousel entries. No account API was queried.
2. On Android the foreground hero uses the selected entry's **dynamicImage**.
   **staticImage** is the old-iOS fallback, with300x300 image transformation.
   Earlier generic references to staticImage as the current hero are superseded.
3. The composition has independently declared inputs:
   `svipTheme.backgroundCutout`, modern-branch `svipTheme.medalBottom`,
   `dynamicImage`, page background color, and text/control overlays. These are
   source field names; their actual SVIP7 values remain **unknown**.
4. The shared URL helper is Webpack39430.xn. A string containing `https://`
   passes through. Otherwise it joins the image origin/path and adds
   `?x-oss-process=image/format,webp`; optional resize/quality flags differ by use.
   This models published behavior only, not a production URL validator.
5. Webpack19669.G selects `__SG_DYNAMIC_DOMAIN__.config.imageOrigin` when set,
   otherwise an oss-image origin derived from the page host suffix via96169.YY.
   Public page host implies the voicemaker.media fallback; the phone's actual
   runtime override and exact hero URL were not read.
6. Source renderList assigns image/background sources across carousel entries.
   The inspected onSlideChange handlers update activeIndex and layout. Images
   can already be instantiated before a tier switch; **no new download on a warm
   swipe does not establish asset absence**. No cold-cache test was performed.

The fresh public entry still declares main.8134c12d.js and the preserved common
bundle versions. This strengthens source relevance but does not prove the exact
phone WebView document version or which legacy/modern source branch is active.

## Lifecycle and confidence

| Stage | Evidence | Limit |
| --- | --- | --- |
| UI action/state | Direct swipe from visually confirmed6 to7; after image confirmed7 | Ordinary warm navigation |
| Configuration | detail response ref populates config entries | Runtime response not captured |
| Identifier | dynamicImage/backgroundCutout/medalBottom fields traced | Actual values unknown |
| URL builder |39430.xn +19669.G +96169.YY | Exact current origin/URL unknown |
| Source/storage | Remote image/config contract; existing103literal resource URLs cataloged | None assigned to this hero |
| Decoder | H5 img/CSS rendering; actual com.web.WebViewActivity and Google WebView156.0.8078.47 | Target encoding unknown; no live DOM call instrumentation |
| Renderer | CSS background, pedestal image, animated foreground, overlay controls | Exact modern/legacy branch not directly inspected |
| Pixels | Confirmed SVIP7 screenshots/video;16sampled frames from prior confirmed clip | Capture is not an original asset |

The graph retains the identifier/URL gaps. No path through those gaps becomes a
confirmed original-file mapping. PAG/SVGA/Unity availability elsewhere does not
assign them to this H5 hero.

## Runtime observation and practical limits

The first manually timed clip stayed on6 and is excluded as transition evidence.
The later controlled swipe was issued3seconds after starting guarded recording
and diagnostic observation;6before/7after verified visually. The bounded probe
retained0selected theme identifiers. It discarded raw logs and did not count raw
lines in that earlier version, so its exact log coverage remains unmeasured.
A separate UID-filtered transport test returned0 with3nonmarker lines discarded,
no permission/option error. This is transport evidence, not recovered asset data.

The installed package is2.52.0.2/code327, not debuggable; no WebView devtools socket
was present. No authorized debug build was available. Frida/Layout Inspector/
RenderDoc/AGI attachment was therefore not attempted. PCAPdroid was absent; no
VPN/certificate/proxy was installed. Perfetto could correlate rendering timing
but would not supply image URLs/textures, so it was not selected. Native binary
analysis would not resolve missing server input fields at this stage; Ghidra was
not used. No private cache/API replay, protection bypass or credential collection.

## Interpretable visual tests

OpenCV5.0.0 in an isolated research environment sampled16time-indexed frames of
the existing8.043second confirmed SVIP7 clip. Phase correlation estimated small
translation only, accepting shifts under3pixels with response>.5. Temporal
median/deviation split the region into estimates of stable/moving pixels.
At threshold10/255,26.83%of the selected hero region varies. Motion concentrates
around dragon/flames; much of the pedestal remains stable. This supports layered
visual behavior but does not recover alpha, independent textures or a full cycle.

Six existing same-tier/related candidates were compared as whole images and2x2
subregions across four scales, including alpha masks where present. Comparison
uses the median and three real target phases; the animated candidate also uses
three source phases, avoiding a rejection based only on a blurred median/thumbnail.
Results expose original crop coordinates, scale, phases, grayscale correlation and
edge overlap. Best edge overlap among reported candidates is about.179. An
unrelated candidate scores.984 in grayscale but only.046edge overlap:
**high similarity alone is not a match**.
No candidate has source/geometry evidence sufficient to map it to the hero.

One known animated candidate was sampled with its declared2.976second cycle and
infinite-loop flag, without stretching its timing to fit the hero. Its scalar
motion distance is.04737over15intervals. Different compositing backgrounds and
geometry prevent interpreting that number as identity. Original cycle lengths,
sampling times and limitations remain in vision/vision-evidence.json.

## Independent reconstruction specification

This is an independently authored replacement specification, **not extracted
artwork or a verified identical animation**. No reconstruction is generated/imported
in this task. Reference observations are targets for review, not source pixels to ship.

- Keep a viewport-relative hero with three art slots: a deep red textured arch/
  glow background, a separate pedestal at the lower right, and an independently
  animated gold/red dragon crest. Separate text/status/control overlays.
- Match the observed silhouette and placement: arch occupies the right half;
  crest sits inside its upper opening; pedestal supports it at the lower edge.
  Preserve a clear left column for avatar, requirement and Recharge control.
- Source CSS background is top-left aligned,100%viewport width, no repeat. The
  modern pedestal rule is45.333vw by58.667vw, positioned right:-1.067vw and
  top:26.667vw within its containing block, z-index5. This is static source
  geometry, not proof of the exact current containing-block dimensions.
- Use original compatible vector/painted geometry for the arch and pedestal;
  use a permitted independently created foreground. Do not crop screen captures
  into production assets or label generated art as recovered originals.
- Animate dragon/flame highlights within the foreground region while retaining
  stable support geometry. Cycle duration and alpha/composition remain unverified;
  choose new timing explicitly and validate against multiple recorded phases.
- Review static silhouette, light/shadow placement, spacing, color, alpha edges,
  frame pacing and each layer separately on the phone. No full-match declaration
  until a real implementation has been rendered and compared.

## Reproducible outputs and tool choices

The eight requested deliverables are in this directory. Full local captures,
source modules, diagnostic counters and visual comparisons remain under ignored
SUGO_Asset_Research/13_Reports/T066/. New tools reuse the existing catalog/detector;
no APK re-extraction, Unity re-export or full-directory asset rescan occurred.

Primary documentation consulted: [OpenCV template matching](https://docs.opencv.org/4.13.0/d4/dc6/tutorial_py_template_matching.html)
and [thresholding](https://docs.opencv.org/4.13.0/d7/d4d/tutorial_py_thresholding.html).
Optional installed/tested wheels:opencv-python-headless5.0.0.93 and NumPy2.5.4,
Python3.13/WindowsAMD64, isolated from Expo and existing Unity tooling. Basic APIs
were exercised in real analysis and synthetic geometry/motion tests.
