# Generated Home artwork and icon navigation

2026-11-30. User requested focus on Home: illustrated background, generated Arabic brand logo replacing the plain title, seven game banners, temporary generic event artwork and larger bottom-tab icons without visible text. This authorizes direct implementation in the current Unity UI.

## Deliverable

Ten assets generated separately with built-in image_gen, using the actual retained Rush Royale Interface board and current Reference V2 icon sheet as visual references. [Masters, exact prompts and registry](artwork/home-v1/README.md). The original Arabic wordmark reads «جلسة فاميلي». It is a fixed brand mark across languages; other route headers remain live text.

Each game has a distinct illustration and color composition. Native localized title labels are composed over the artwork rather than baked into a single-language raster. Names remain readable and switch with Darija/French/English. The seven routes, small Daily Tasks button and Events entry retain their existing local actions; no Rooms/Practice content shortcuts are reintroduced. Illustrated Spanish-style card props and perspective boards are discovery artwork, not approved card faces, legal positions or authoritative rule diagrams. Parchisi artwork visibly contains two dice.

Home uses the new background with a quiet central field. The logo is framed by profile/settings controls; a compact utility row leads to event art, then the game grid. Event art is a reusable placeholder with no date, countdown, live registration or reward claim. The detail sheet remains the existing empty event preview.

Shared bottom navigation uses34px icons in at least44px targets. Visible labels are hidden, but localized labels remain in the tree and button tooltips preserve their names. Selected Home uses a colored indicator. This is not native screen-reader support: Unity requires an AccessibilityHierarchy/AccessibilityNodes for that, which remains unimplemented and untested. The earlier commentary about retained accessibility names means retained semantic strings, not certified screen-reader behavior.

## Engineering/research

Checked2026-11-30: Unity6000.3 [background images](https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/uielements/uie-uss/properties/uib-styling-ui-backgrounds), [background sizing](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/uielements/backgroundsizetype), and [screen-reader setup](https://docs.unity.com/en-us/engine/6000.3/manual/accessibility/screen-readers-get-started). Use native backgrounds/logo Image, clipped rounded banners and live text; tooltip metadata alone is not an accessibility tree. No new package, service or engine version.

Masters remain full-resolution. Offline proportional derivatives bound background to576×1024, logo to512×512, event to768×256 and game art to512×320. Registry records actual sizes/source/output hashes and about7.9MiB raw RGBA texture storage; this is a byte calculation, not measured app/device memory. Scoped importer preserves NPOT dimensions, alpha, bilinear/clamp, no mipmaps/readback and uncompressed max1024. No runtime resizing/generation.

## Verification

PASS:10 master-preserving runtime exports and C# binds to installed Unity6000.3.29f1 references. [Art/import verification](artwork/home-v1/verification-result.json) passes source/runtime hashes, actual dimensions, logo alpha and import metadata. Native capture marker: `Jalsa Home artwork V1 + reference icons V2`. Capture checks require named logo/background, seven named banner resources and event art; navigation checks require hidden labels, retained names and larger icons/targets.

Integration review caught two real issues: initial UXML imported before the new stylesheet/background existed, and rounded overflow clipping produced white panels despite valid textures. Setup now reimports this stylesheet and shell after dependencies; Home avoids nested rounded overflow clipping and rounds title-strip backgrounds directly. A renderer pixel-sampling check detects mostly white blank banners in base Home captures. Chess uses the same banner proportions as the others rather than stretching across the full row.

Fresh renderer verification PASS:83 captures/23 routes and59 local event/state checks, with zero blank Home panels. Reviewed Home at360/390, French and English390 full-size, and430 plus shared navigation in the contact sheet. Logo spelling, seven labels, artwork visibility and icon-only tabs were inspected. [Darija Home](ui-evidence/Darija-Home-390.png), [comparison](ui-evidence/home-art-v1-review.png), [native report](ui-evidence/unity-ui-review.json), [gallery](ui-evidence/index.html). Minor final title-corner styling is followed by the same renderer review. This verifies integration, not universal age appeal or production/device quality.

NOT TESTED: physical phone, cutouts/touch, native screen readers, GPU/RAM/FPS on the user's weak device, Android/iPhone export or live services. No gameplay/backend/economy changes.
