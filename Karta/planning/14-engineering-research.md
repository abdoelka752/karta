## Loopback HTTP boundary -2026-12-04

Official ASP.NET10 Kestrel https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/kestrel/endpoints?view=aspnetcore-10.0 confirms IPAddress.Loopback+port0 dynamic binding (ListenLocalhost cannot use0). Explicit Listen plus PreferHostingUrls(false) and isolated in-memory configuration prevent inherited public URLs; tested actual bound endpoint. https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/kestrel/options?view=aspnetcore-10.0 documents body/header/connection limits. Application4096byte budget uses an8192byte transport backstop to return a clean413just over budget; severe Kestrel protocol rejects may close connection. https://learn.microsoft.com/en-us/aspnet/core/performance/rate-limit?view=aspnetcore-10.0 documents fixed-window queue0 and identity partition ordering, and per-instance limits rather than distributed enforcement. Use only bounded synthetic actor keys after test-session resolution; no production authentication/DDoS/TLS/WAN claim. Strict manual JSON validation handles six required fields, duplicates/unknowns/depth/types. ASP.NET runtime10.0.15 comes from pinned SDK; no new NuGet/provider install beyond existing123graph.

## Local SQLite adapter -2026-12-04

Official https://learn.microsoft.com/en-us/dotnet/standard/data/sqlite/transactions confirms single writer/serializable default and immediate versus deferred transactions; use immediate write transaction with consistent deferred reads. https://learn.microsoft.com/en-us/dotnet/standard/data/sqlite/database-errors confirms busy/locked retry bounded by command/DefaultTimeout; keep3seconds, propagate unknown outcomes without speculative success. https://learn.microsoft.com/en-us/dotnet/standard/data/sqlite/connection-strings documents private caches/FK/pooling flags. https://www.sqlite.org/atomiccommit.html describes rollback-journal atomicity and hardware assumptions; abrupt local process tests do not prove power-loss behavior. https://www.nuget.org/packages/Microsoft.Data.Sqlite/10.0.15 verifies selected stable10LTS-aligned package (11also exists; no upgrade implied), restored nativeSQLite3.53.3. Real locked build/advisory scan/local disk tests in123; no external service chosen or quota/billing activated.

## Recovery/store contract refresh -2026-12-04

Verified official PostgreSQL transaction-isolation guidance https://www.postgresql.org/docs/current/transaction-iso.html : serialization conflicts require whole-transaction retry/re-evaluation, not retrying only a failed write. Microsoft https://learn.microsoft.com/en-us/power-platform/architecture/reference-architectures/transactional-outbox-pattern : state and outbox belong in one local transaction. Implication: IRondaMatchStore CAS must atomically preserve accepted result/history and invalidation; retry reloads/revalidates with a bound. Provider-specific mechanisms, DB/version choice, schema/migrations, process/disk durability and authorization-revision atomicity remain unverified. No provider/SDK/package installation in122.

## Backend SDK setup -2026-12-04

User authorizes actual SDK installation. Official metadata https://builds.dotnet.microsoft.com/dotnet/release-metadata/10.0/releases.json confirms .NET10LTS SDK10.0.404/runtime10.0.15; support through2028-11-14. Package SHA512 verified; isolated .tools installation, exact global.json pin. Microsoft https://learn.microsoft.com/en-us/dotnet/core/tools/dotnet-build documents --artifacts-path for output/intermediates; use it to keep generated files out of Unity's local UPM package. https://learn.microsoft.com/en-us/dotnet/core/tools/global-json documents exact SDK selection with rollForward=disable. No engine upgrade/system PATH/service activation. See121and SDK test evidence for actual results; prior missing-SDK statements describe120before installation.
# Ø³Ø¬Ù„ Ø§Ù„Ø¨Ø­Ø« Ø§Ù„Ù‡Ù†Ø¯Ø³ÙŠ

# سجل البحث الهندسي

## Font comparison compiler hotfix — 2026-12-01

Verified Unity 6000.3 [TextAsset](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/TextAsset.html), [StyleColor constructor](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/UIElements.StyleColor-ctor.html) and [Color32 conversion](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/Color32-operator_Color.html). Explicit namespace and Color conversion used in Patch 09.6; no native compile claim. [Details](56-font-comparison-compile-hotfix.md).

## Ronda native table and local practice — 2026-11-30

- Verified [Unity6000.3 Painter2D](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/UIElements.Painter2D.html): vector paths can be drawn through `generateVisualContent`. Project implication: original scalable felt/rim under separate live card images and localized labels; no new image SDK or screen-sized baked mockup. Limits: native rendering review is not phone GPU/GC profiling.
- Verified [Unity6000.3 IVisualElementScheduler](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/UIElements.IVisualElementScheduler.html): scheduler is associated with an element, active while attached, with delayed execution and explicit Pause. Project implication: one650ms computer reply per local turn, cancel on navigation/disable/sheet, validate session/revision on callback, resume on return/close. Limits: this is a local practice interaction delay, not a game deadline, server clock or background service.
- Opening repair and local shuffling use no new library. Fisher–Yates with seededSystem.Random is explicitly **practice-only**; online entropy/security remains deferred. Repaired permutations are validated and retained in memory. [Implementation/evidence](35-ronda-local-practice-and-table.md).

## L01 local package/card reuse — 2026-11-30

- Verified [Unity6000.3 local package paths](https://docs.unity3d.com/6000.3/Documentation/Manual/upm-localpath.html): `file:` paths resolve from the project's `Packages` directory; forward-slash relative paths preserve portability. Applied `file:../../../packages/com.jalsafamily.rules` and confirmed actual Editor resolution, lock entry and assembly compilation. Limit: this proves local UPM consumption, not a .NET SDK/netstandard2.1 build, player export or third-party package audit.
- Reused the current C#9/netstandard2.1 compatibility research below without changing engine, framework or service choice. No SDK/service installed. Local executable rule specs use installed Roslyn and.NET8.0.10 only as a test runner; the proposed.NET10 host is still unbuilt. See [exact L01 evidence/limits](34-ronda-foundation-and-card-reuse.md).
- User-supplied card source was inspected locally:40generated redrawn PNGs,320×500, previous generation provenance retained, byte-identical import and complete rank/suit mapping. This replaces the old missing-card assumption; no third-party card download or new art generation was required. [Manifest and provenance](artwork/cards-redrawn-v1/README.md).

## Logic/backend — 2026-11-30

بحث المستخدم الجديد مكتمل في [المعمارية المقترحة](33-backend-and-logic.md)، [السجل الأولي الموثّق](backend/research.md) و[خطة القبول](backend/acceptance-plan.md). المصادر الرسمية تشمل Unity6000.3/.NET/ASP.NET/PostgreSQL/NuGet وNakama/UGS وOWASP وVivox/LiveKit؛ تاريخ الاطلاع2026-11-30، مع finding/limits/project implication لكل اختيار. API والخدمات الفعلية لاحق.

الاستنتاج المقترح: rules مستقلة C#9/netstandard2.1 مشتركة مع Unity، host على.NET10LTS، PostgreSQL18.7، بعد تجربة توافق. [لقطةNuGet](backend/nuget-candidates.json) من indexes/nuspec الرسمية تثبت نسخ المرشحات وتراخيصها ونطاق الاعتمادات؛ ماشي restore أو تدقيق ثغرات ناجح. SDK10.0.404 مرصود في [release metadata](https://builds.dotnet.microsoft.com/dotnet/release-metadata/10.0/releases.json)، لكنه غير مثبت. SignalR مقابل NativeWebSocket، والصوت، يبقاو وراء تجربة IL2CPP وهاتف. لا نصب ولا ترقية ولا حساب أو فوترة، ولا نتائج performance/security مُدعاة. النسخ الأحدث المرصودة مفصولة عن الخط المدعوم المقترح.

## Home lounge V2 — 2026-11-30

- Verified [Unity6000.3 pointer events](https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/uielements/uie-events/reference/uie-pointer-events): use native down/move/up with cancel/capture-out cleanup. Home event swipes accept horizontal intent only; vertical intent keeps scrolling and suppresses accidental opening. Arrows/dots remain available. Synthetic Editor events are not phone gesture validation.
- Verified [Unity6000.3 text effects](https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/uielements/uie-work-with-text/uie-text-effects): SDF outline/shadow effects depend on atlas padding. Use a small1px outline and native localized event titles, then inspect actual renderer output; no baked single-language headline.
- Verified official Google Fonts [Baloo Bhaijaan2 metadata](https://raw.githubusercontent.com/google/fonts/main/ofl/baloobhaijaan2/METADATA.pb) and [OFL license](https://raw.githubusercontent.com/google/fonts/main/ofl/baloobhaijaan2/OFL.txt): Arabic/Latin display family, OFL1.1 permits application bundling with license retained. Downloaded the original variable TTF and license, kept them in project Fonts; use a separate dynamic FontAsset only for event headings. No SDK, service, payment or engine upgrade. Runtime compatibility still requires renderer review; the source file binding check alone does not establish it.
- Native review showed the variable font's default weight too light for event headings. Use the author's official [static Bold700 TTF](https://raw.githubusercontent.com/EkType/Baloo2-Variable/master/fonts/ttf/BalooBhaijaan2/BalooBhaijaan2-Bold.ttf), under the same retained OFL license. No font conversion/install dependency; original variable file preserved. Latin long-title layout is reviewed separately from Arabic and its label bounds are checked against the banner.

تاريخ الاطلاع: 2026-11-29. هادي خلاصة بحث وتوصيات للمشروع، ماشي دليل دمج مكتبات أو نجاح اختبارات. نراجعو الوثائق حسب النسخة قبل التنفيذ؛ تاريخ جمع المرجع ماشي تاريخ إصدار التقنية.

| ID | المرجع الرسمي / الأولي | الخلاصة المؤثرة وحدودها | قرار المشروع |
| --- | --- | --- | --- |
| E01 | [Unity 6.3 manual](https://docs.unity.com/en-us/engine/6000.3/manual) | وثائق مرتبطة بخط 6000.3 | نبقاو على 6000.3.29f1 المثبت؛ ترقيات المحرك مهمة مستقلة بتوافق وتراجع ممكن |
| E02 | [C# compiler](https://docs.unity.com/en-us/engine/6000.3/manual/programming-environment/overview-of-dot-net-in-unity/csharp-compiler) | الوثيقة كتذكر C#9 وقيوداً، منها record serialization وinit؛ ماشي كل .NET حديث مدعوم | نتحققو من دعم الميزة قبل كتابتها؛ ما نفترضوش أحدث C# |
| E03 | [Unity UI comparison](https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/ui-system-compare) | uGUI توصية runtime العامة؛ UI Toolkit بديل مهم للواجهات الكثيرة، والجدول كيعرض اختلافات RTL والأنيميشن | اختيار UI النهائي مازال مقترحاً: نقارنو فـP4 شاشة عربية وطابلة وحركة ورقة؛ ما نخلطوش النظامين افتراضياً |
| E04 | [Profiler tools](https://docs.unity.com/en-us/engine/6000.3/manual/analysis/performance-profiling-tools) | CPU/GPU/memory وأدوات مقارنة إطارات | القياس قبل التحسين، وعلى build وجهاز مستهدف لاحقاً |
| E05 | [GC allocations](https://docs.unity.com/en-us/engine/6000.3/manual/analysis/performance-memory/managed-memory/track-garbage-collection) | GC.Alloc وcall stacks كيعينو نحددو التخصيص؛ بيانات Editor تختلف على build | نقللو التخصيص المتكرر اللي بان فالقياس؛ ما نستنتجوش أداء الهاتف من المحرر |
| E06 | [Runtime UI performance](https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/uielements/uie-support-for-runtime-ui/uie-performance-consideration-runtime) | geometry وatlas وusage hints عوامل أداء UI Toolkit | تطبق غير إذا اختير UI Toolkit وبان السبب فالتتبع |
| E07 | [Server authority](https://docs.unity.com/en-us/cloud-code/3.1.0/server-authority) | مبدأ أن السيرفر يتحقق ويحفظ الحقيقة الحساسة؛ صفحة الخدمة 3.1 تشير لـUnity6.7+ | نعتمدو المبدأ المعماري، وما نعتابروش SDK3.1 متوافقاً مع6.3 أو نختارو Cloud Code بلا بحث توافق وكلفة مستقل |
| E08 | [OWASP MASVS](https://mas.owasp.org/MASVS/) | مجموعات تخزين وهوية وشبكة ومنصة وكود وخصوصية؛ يلزم اختبار الضوابط | نخدمو threat model خاص بالأرصدة والغرف والحسابات؛ ما ندعيوش امتثالاً أو تدقيقاً من غير أدلة |
| E09 | [Android power efficiency](https://developer.android.com/games/optimize/power) | frame pacing والحرارة والطاقة جزء من جودة اللعب؛ دمج Unity متاح لإطار pacing | نفحصو إعداد Android المناسب وقت البناء؛ ما نركبوش native SDK بلا حاجة |
| E10 | [Android technical quality](https://developer.android.com/quality/technical) | الاستقرار والاستجابة وسلاسة العرض عوامل متكاملة | نقيسو التقطعات والخلفية والشبكة مع FPS، ونجددو متطلبات الإطلاق وقتها |
| E11 | [Unity game design curricular framework](https://connect-prd-cdn.unity.com/educator-hub/GameDesign_CurricularFramework_v5.pdf) | مورد تعليمي أولي مفهرس؛ يتضمن UI/UX والوضوح والإتاحة؛ ما تمت مراجعة PDF كاملاً | مرجع قراءة لاحقة لـP2/P3؛ ما نستعملوش كدليل تفصيلي ما قريناهش |
| E12 | [Game Programming Patterns — publisher sample](https://gameprogrammingpatterns.com/sample.pdf) | كتاب Robert Nystrom مرجع مبادئ، وفهرسه كيتضمن Command/State/Event Queue؛ صفحات الفصول تعذر جلبها بالأداة | قراءة لاحقة، ماشي بحث حديث ولا اعتماد كامل؛ فصل الحالة والأوامر هنا توصية هندسية خاصة بنا |

## شنو نراقبو من التقنيات

UI Toolkit وdata binding وRTL مرشحون لتبسيط الواجهات؛ uGUI مرشح لحركات الطاولة. Addressables مرشح ملي يبان احتياج تحميل/ذاكرة، ماشي اعتماد مسبق. Jobs/Burst/DOTS مؤجلة حتى قياس حمل حسابي يبررها. اختيار backend والصوت/authentication/IAP والإعلانات باقي بلا SDK معتمد ولا حساب سحابي مفعّل.

لكل اعتماد لاحق نسجلو: version، supported Unity/platforms، license، RAM/build impact، free quota، متى الخدمة كتوقف أو كتولي مؤدى عنها، وكيفاش نبدلو المزوّد. هاد البنود ما زال ما تحسموش بهاد البحث العام.

## قالب إضافة بحث

تنفيذUI،2026-11-29: اختيرUI ToolkitبعدمراجعةATGواتجاهالنصلإصدار6000.3. خطNoto Sans ArabicمنGoogleFonts/OFL. الأيقونات والرقع أصلية مرسومة بالكود؛ لاSDKخدماتجديد. حُذفتحزمAIوMultiplayerCenterالافتراضيةغيرالمستعملةلتخفيفالتجميع. [تفاصيل القرار والروابط](15-unity-ui.md). فحصC#المستقلومراجعةRendererداخلGUIمنفصلانعلىAndroidوالأداءعلىالهاتف.

تحديثP1للألعاب السبعة،2026-11-29: القواعد تكملات كدفعة وثائقية واحدة حسب طلب المستخدم، مع [مراجعة الدفعة](rules/batch-review.md)، ومصادر رسمية للبارشيسي وFMJDومرجعFIDE2023. كينزا جزئية التوثيق، وخريطة البارشيسي مازال ما تثبتاتش؛94مثال قبول مخططاً لا يساوي94اختباراً ناجحاً. ما تكرر حتى تثبيت أوترقية تقنية بهاد الجولة.

بحث القواعد P1 — الروندا،2026-11-29: مقارنة خمسة مراجع واختيار نسخة بإذن المستخدم، مع تكييفات رقمية موسومة و26مثال قبول؛ [السجل المتخصص](rules/ronda-research.md). APIsما تبدلاتش، لذلك ما تكرر حتى بحث عام فـUnityبهاد المهمة.

السؤال → رابط رسمي وإصدار وتاريخ اطلاع → خلاصة قصيرة → حدود الدليل → القرار المقترح وأثره → تجربة/اختبار الحسم → موعد إعادة الفحص عند التغيير.

## 2026-11-29 — Social wireframe follow-up

Official Unity 6000.3 [element management guidance](https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/uielements/uie-structure-ui/uie-best-practices-for-managing-elements) recommends keeping the visual-element count low and using ListView for larger collections. [Runtime UI performance guidance](https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/uielements/uie-support-for-runtime-ui/uie-performance-consideration-runtime) discusses atlas/batching and layout costs. Current preview has five contacts, four room records and capped local drafts; no new SDK or animation system is needed. Production feeds will need virtualized/paged lists and device profiling; screenshots are not performance evidence.

Official [Cloud Code access-control guidance](https://docs.unity.com/en-us/cloud-code/3.1.0/server-access-control) documents restricting direct player access to service operations. Project implication: private-chat relationships, membership and microphone publishing must be enforced by the eventual server/service, including after revocation. The new local predicate and UI event checks prove preview behavior only. This research does not select or activate Cloud Code, UGS billing or a paid/free hosting tier.

Research viewed 2026-11-29. No external private data or attached-reference identities were imported. See [social UI handoff](18-private-chat-and-social-ui.md) for local fixture limits and acceptance checks.

## 2026-11-29 — Editor capture follow-up

Unity documents that [WaitForEndOfFrame](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/WaitForEndOfFrame.html) can stall in the Editor when switching from Game view to Scene view. Intermittent capture pauses were observed while the editor stayed open; view focus is a plausible cause, not a proven diagnosis. The earlier ordinary-frame attempt was reverted without completed verification. During the room identity revision the harness reasserts Game View focus, marks the UI dirty after layout and waits three ordinary frames before reading the panel-owned RenderTexture. This revised path completed67 captures and41 checks; selected profile, room and modal images were reviewed visually. This is editor-only verification code; no runtime gameplay or persistent background behavior was added. Nonblank-image, geometry and visual review must still validate each capture run.

## 2026-11-29 — Room editor text rendering

Floating-room follow-up: [reference analysis and session flow](25-room-reference-analysis-and-floating-card.md) records version-matched Unity6.3 pointer capture, coordinate conversion and event synthesis documentation. The implementation captures one pointer while dragging, clamps card coordinates in the app space, releases on Up/Cancel, and restores only on a tap below the drag threshold. It adds no OS overlay, background service, live audio or media permission. Synthetic mouse events verify local handlers only; real touch and system background audio remain untested.

Room utility follow-up: [native share and file-picker research](24-room-utilities.md) records official Android SAF/Sharesheet and Apple document/activity controllers for the user-deferred integration. These APIs do not provide room audio transport; no SDK, media permission, device file access or broadcaster was activated.

Version-matched official [TextField documentation](https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/uielements/uie-element-ref/uie-uxml-element-text-field) supports text input and recommends ATG for Arabic shaping. [ATG setup](https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/uielements/uie-work-with-text/uie-advanced-text-generator/enable-and-use-atg) documents root inheritance and per-element overrides, with dynamic fonts required. Room form values passed local state checks but the initial value was invisible in the screenshot. Explicit dynamic font, ATG, color, alignment and clipping changes did not fix it. Diagnostics confirmed a nonempty internal text element, positive geometry and opaque readable color; the underlying renderer cause remains unproven. The bounded preview workaround keeps native TextField editing and length limits and draws its current value in an ATG Label over the field, updated on every value-change event. Native glyph color is transparent to prevent double rendering. This is not a production claim for caret positioning, selection, long-value horizontal scrolling, mobile keyboard or IME; those need device QA and the native text issue must be revisited before production. Source compilation PASS; final screenshot review is tracked in the room identity document.
# Room swipe research — 2026-11-30

Unity 6000.3 [pointer events](https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/uielements/uie-events/reference/uie-pointer-events): pointer capture routes movement outside the initial element; cancel/capture-loss requires clearing gesture state. Applied to a dedicated left-edge region, with direction/distance rejection and no new SDK. The prototype does not establish touch usability or coexistence with OS back gestures. See [implementation and limits](26-room-spacing-and-swipe.md).

# V4 reusable kit — 2026-11-30

Generated Home,2026-11-30: official Unity6000.3 [backgrounds](https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/uielements/uie-uss/properties/uib-styling-ui-backgrounds) and [BackgroundSizeType](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/uielements/backgroundsizetype) support image-backed native elements and cover/crop sizing. [Screen-reader setup](https://docs.unity.com/en-us/engine/6000.3/manual/accessibility/screen-readers-get-started) explicitly requires an accessibility hierarchy; hiding visible tab labels while retaining tooltips does not provide that support. Applied independent artwork with live localized labels, bounded offline texture sizes and retained navigation-name strings. No SDK/package. [Implementation and test limits](31-home-generated-art.md).

Icon style research,2026-11-30: [Google Material Icons](https://developers.google.com/fonts/docs/material_icons) describes simple recognizable concepts and legibility at small/large sizes; [Fluent iconography](https://fluent2.microsoft.design/iconography) provides family consistency guidance (search indexed page available; direct fetch timed out). Applied as general review criteria, not evidence that a style suits all ages. User rejected the resulting flat studies and re-supplied the Rush Royale board; latest generation prioritizes that actual visual reference. [Reference-led study and limits](artwork/reference-icons-v2/README.md). No runtime API or service integration.

Painted art integration,2026-11-30: rechecked the Unity6000.3 official background-images and supported-properties links below. Texture9-slicing and background-image tint allow the prepared blank buttons to resize while labels remain native. Use an additive stylesheet and white Image tint for multicolor icons; retain PNG source alpha and native NPOT dimensions. No package/service added. [Implementation and verification](29-painted-art-integration.md).

Artwork derivative processing, checked2026-11-30: official [Pillow ImageFilter](https://pillow.readthedocs.io/en/stable/reference/ImageFilter.html) documents MaxFilter neighborhood expansion. The offline cleanup script expands an explicit alpha-core mask with MaxFilter(5), preserving original retained RGBA instead of filtering sprite colors. Source hash and pixel checks guard against accidental changes. This does not certify visual edges or Unity import; no runtime dependency or SDK was added. See [cleanup method and limits](artwork/painted-icons-v1/cleaned/README.md).

Unity6000.3 official [background images](https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/uielements/uie-uss/properties/uib-styling-ui-backgrounds) and [USS properties](https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/uielements/uie-uss/properties/supported-properties): use small transparent textures and native resizable UI rather than rasterizing translated labels or screens. Implementation uses PNG resources, an additive shared stylesheet and original SVG source files; no SVG runtime package or new SDK. Installed editor warned that `:focus-visible` is unknown; replaced with supported `:focus`. Texture importer disables mipmaps and scopes changes to the kit folder. See [V4 implementation and limits](28-v4-ui-implementation.md); phone memory/performance and full contrast are not proven.


## 2026-11-30 — Room seats and fan follow-up

Reused the existing Unity6000.3 [USS properties](https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/uielements/uie-uss/properties/supported-properties), native Painter2D and scheduler findings already recorded in this dossier. No new API, package or service decision; prior research remains applicable to the installed6000.3.29f1 editor. Absolute seat/fan transforms stay within a flex-sized arena; other hands contain backs only. Scheduling still pauses on navigation and sheets, now advances three computer seats in four-player practice. Native geometry and pointer-handler checks provide editor evidence only: overlapping-card touch selection, accessibility, gesture conflicts and device performance require target-device validation. See [implementation, evidence and limits](36-ronda-seats-and-room-cleanup.md).

## 2026-11-30 — Social room inline input

Checked the version-matched official [Unity6000.3 TextField manual](https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/uielements/uie-element-ref/uie-uxml-element-text-field) and [TextField API](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/uielements/textfield). `textEdition.placeholder`, `hidePlaceholderOnFocus`, `maxLength` and value-change callbacks are supported by the installed API binding check. Use a native300-character field with localized placeholder and room-scoped session drafts. Same-route UI rebuild restores focused input; it does not prove caret/selection/IME or mobile keyboard behavior. Initial screenshot inspection found the old generic chat-button flex and TextElement cream background interfering with the new field; the room stylesheet now overrides both and native capture checks require at least80px input width,36px height and footer containment. Native room icons reuse Painter2D supported by the existing editor; no SVG runtime/SDK/service was installed. [Implementation and limits](37-room-social-reference.md).

## 2026-11-30 — Drag capture and seat replacement policy

Related follow-up: [table lobby and rule-dependent game modes](39-table-lobby-and-game-modes.md); findings below do not make every card game support every player count.

Rechecked official [Unity6000.3 pointer capture](https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/uielements/uie-events/uie-capture-the-pointer): captured controls keep receiving pointer events outside their bounds. Project implication: one captured pointer for a card, app-space ghost, release/cancel/capture-loss cleanup, plus revision/roster checks before a valid drop. Existing version-matched event synthesis and WorldToLocal research above remains applicable. Installed API binding/native handler tests pass; real touch/system gesture conflicts are still untested.

Official [Photon Realtime5 rejoin FAQ](https://doc.photonengine.com/realtime/v5/troubleshooting/faq), checked2026-11-30, distinguishes retaining an inactive identity's seat under a nonzero PlayerTTL from a permanent departure; rejoin also depends on room survival and TTL expiry. This is an architectural pattern, not a Photon selection/integration or guarantee. Project proposal:30-second grace,60-second invitation reservation, and queued replacements at the next round boundary so a new identity never inherits another player's active hand. These durations and bot fallback are our local product policy proposals, not numbers mandated by that source or regional Ronda rules. No SDK, account, service quota or billing activated. Before online integration, resolve trusted actor/clock, atomic reservation, durable deduplication, owner lifecycle and notification/rejoin authority. [Implementation and verification](38-enclosed-table-drag-and-seats.md).


## 2026-11-30 - Player counts and mode selection (planning39)

Decision: one table lobby, game-dependent player count/mode validation; physical corners and voice state do not define scoring teams. User confirmed Parchisi3 is three individuals and explicitly requested respecting each game's rules. Sources checked today:

| Source | Finding and access | Limit and project implication |
| --- | --- | --- |
| [Sota Hez2 publisher guide](https://www.sota.ma/jeux/hez-2) | Fetched:2/3/4 players, individual first empty hand | Its draw/special-card details differ from the chosen Hezz2 version; use count corroboration only, retain project rules. No teams option |
| [Pagat Ronda](https://www.pagat.com/fishing/ronda.html) | Fetched:2 players,4 partners opposite,3 possible;3-player collection scores above13 | Specialist compiled reference, not a national rule authority. Current engine is2/4 with two score buckets;3 needs an explicit version and tests. No documented4-individual variant selected |
| [ToutiGame publisher rules](https://toutigame.com/regles) | Fetched:4 players in2 teams | Applies to selected Moroccan Touti variant; do not borrow other Tute variants or offer3/FFA automatically |
| [Pilumnus Quinza15 listing](https://play.google.com/store/apps/details?hl=fr&id=com.wbm.games.kanza15) | Fetched publisher description:2 players | Partial rules and commercial powerups are not our spec. Other apps advertise broader counts, but do not establish a compatible Quinza3/4 ruleset; retain2 provisionally |
| [FMJD Annex1](https://www.fmjd.org/docs/Annex_1.pdf) | Fetched:article1.1 two players | International100-square version only; no3/4 seats |
| [FIDE Laws2023](https://handbook.fide.com/chapter/E012023) and [FIDE PDF](https://www.fide.com/FIDE/handbook/LawsOfChess.pdf#page=2) | Canonical2023 page indexed but direct fetch timed out; official older PDF indexed article1.1 two opponents | Reuses the project's selected two-player chess format, not a new edition/multiplayer chess rule decision |
| [Hasbro Parcheesi booklet](https://www.hasbro.com/common/instruct/Parchessi.PDF) | Search-indexed publisher text says2/3/4; PDF fetch has no readable text | Different edition, not evidence of Parchisi STAR behavior. Three-player FFA here is an explicit user decision. Existing Gameberry Classic research and unresolved board-map remain |

Additional access limits: Hezz2 help direct fetch is only an iframe; Koutchina Quinza/Ronda guide fetches unavailable; Lmodire guide search-indexed2/3/4-team variants but direct fetch failed. No APK/service/billing/SDK was added. We do not promote indexed marketing or a different app's scoring into our approved engine. [Plan, per-game matrix and planned acceptance](39-table-lobby-and-game-modes.md). This delivery changes planning only; existing native/rule PASS counts do not validate the new lobby or three-player Ronda.


## 2026-11-30 - Corner lobby implementation compatibility

Rechecked version-matched official [USS introduction/selectors](https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/uielements/uie-uss/uie-about-uss), [layout engine](https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/uielements/uie-uss/properties/uie-layout-engine) and [supported properties](https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/uielements/uie-uss/properties/supported-properties). USS is a supported subset of CSS, and absolute children bypass normal flow. Application: fixed physical-corner overlays inside a flex-sized table, with central content kept in reserved bands and nonshrinking game rows. Installed6000.3.29f1 importer rejected recursive pseudo-class :not(...); removed it in favor of the existing room class and dedicated stage type. Compiler success alone had not detected that stylesheet error. Native geometry/capture review is required; device touch, resource use and frame performance remain unmeasured. Existing rule-count research above is reused; no new game rule, package or service was introduced. [Implementation and evidence](40-table-lobby-and-corner-seats.md).


## 2026-12-01 — Naskh UI readability / Unity 6.3
- [ATG enablement and dynamic asset requirements](https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/uielements/uie-work-with-text/uie-advanced-text-generator/enable-and-use-atg): fetched official version-matched documentation. Root-level ATG cascades; static assets unsupported. Project setting and root USS were already enabled, so missing ATG is not established as the cause. Explicit root setting and resolved-style trace added.
- [Language direction](https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/uielements/uie-work-with-text/language-direction): ATG provides RTL shaping; direction is inherited unless explicitly set. Set text-bearing labels according to script, without changing flex ordering.
- [Noto usage guidance](https://notofonts.github.io/noto-docs/website/use/): UI variants intended for limited vertical space. User installed standard Naskh Regular; do not mislabel it as the UI cut or bundle new fonts. Existing generated font remains active.
- [Panel scaling](https://docs.unity.cn/6000.3/Documentation/Manual/UIE-Runtime-Panel-Settings.html): panel reference resolution and match affect scaling. User screenshot Game view 0.27x makes type smaller on desktop. Keep current 390x844 reference resolution and compare at 1x/native phone size. [Resolved style API](https://docs.unity3d.com/cn/6000.0/ScriptReference/UIElements.IResolvedStyle-unityTextGenerator.html) supports checking actual generator; existing capture tests already use resolved font asset.
- Findings do not prove device rendering or identify SUGO font. Candidate type sizes require native visual and layout QA; no engine upgrade, new package or paid service.

## 2026-12-01 — Patch 09.5
See [55-font-selection-native-comparison](55-font-selection-native-comparison.md) for Unity 6.3 ATG, dynamic font and Noto UI Medium sources and implementation implications. Font load is not visual proof.

## 2026-12-01 — Patch 09.8 mini-profile visual refinement / Unity UI Toolkit
- Official Unity styling overview (Unity 6000 manual): https://docs.unity3d.com/cn/6000.0/Manual/best-practice-guides/ui-toolkit-for-advanced-unity-developers/styling.html . USS remains the supported way to keep styling reusable and scoped; inline overrides should be minimal. Project implication: refine the mini profile visually by extending `RoomSocial.uss` instead of rebuilding the drawer or rasterizing text.
- Official supported USS properties reference: https://docs.unity3d.com/cn/2021.3/Manual/UIE-USS-SupportedProperties.html . Confirmed support for `flex-direction`, `flex-wrap`, `background-color`, `background-image`, `border-radius`, `border-color`, `display` and absolute/relative positioning. Project implication: chips/cards/action rows can be restyled with native USS only; no extra package or custom shader is required.
- Official `VisualElement.languageDirection` / `LanguageDirection` API pages: https://docs.unity3d.com/ja/current/ScriptReference/UIElements.VisualElement-languageDirection.html and https://docs.unity3d.com/ja/current/ScriptReference/UIElements.LanguageDirection.html . Direction propagates to children; explicit `LTR` is still appropriate for IDs and numeric values, while RTL support for shaping/wrapping depends on ATG. Project implication: keep the 09.7 direction fix and avoid reintroducing manual mirroring in the mini-profile refresh.
- These checks only confirm API/support boundaries for the installed Unity family; they do not prove the new visuals in native Game View or on device. No engine upgrade, new asset package, service, or billing change.


## 2026-12-01 — Patch 09.9
Official Unity 6.3 [USS properties](https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/uielements/uie-uss/properties/supported-properties) supports native flex layout and image-backed styling; [Phosphor](https://phosphoricons.com/) provides a consistent MIT icon family. Raw repository download failed DNS; used original authored social glyphs instead, not a bundled Phosphor library. Reference screenshot is the actual visual basis. See [59](59-mini-profile-reference-rebuild.md). Native verification pending.

## 2026-12-01 — Patch 10.0 consolidated mini-profile
- Verified [Unity 6000.3 ScrollView API](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/UIElements.ScrollView.html): native horizontal scrolling, `scrollOffset`, and scrollers. [Horizontal mode](https://docs.unity3d.com/cn/6000.0/ScriptReference/UIElements.ScrollViewMode.Horizontal.html) requires explicit child widths. Use 486px content, native touch and mouse-only pointer capture with clamped offsets, wheel, deferred RTL initial position. Native gesture behavior not verified.
- [Lucide design principles](https://lucide.dev/contribute/icons/design-principles) and [stroke widths](https://lucide.dev/guide/lucide/basics/stroke-width) guide coherent 24-unit outline icons. Direct upstream assets inaccessible from this container (DNS) and web raw SVG MIME unsupported; original SVG/PNG set delivered, not authentic Lucide files. No new library.
- [Handoff](61-mini-profile-consolidated-v10.md); [static checks](mini-profile-v10-static-review.json). No native compiler or render evidence.

## 2026-12-01 — Patch 10.0.1
Unity 6000.3 UI Toolkit PointerType.mouse is distinct from UnityEngine.PointerType (IMGUI). Explicitly qualify UI Toolkit references where both namespaces are imported; see [compile-fix note and official sources](62-mini-profile-pointer-compile-fix.md). No new APIs or dependencies. Native verification pending.


## 2026-12-02 - verify an existing configured Unity scene

Rechecked Unity6000.3 official [Asset Database refresh](https://docs.unity.com/en-us/engine/6000.3/manual/assets-and-media/asset-database/refreshing), [EditorApplication.delayCall](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityeditor/editorapplication/delaycall) and [QueuePlayerLoopUpdate](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityeditor/editorapplication/queueplayerloopupdate). Refresh imports/compiles code and can reload scripting state; delayCall is a deferred callback, not a durable queued command. Project implication: keep an existing-scene review request on disk across separate refresh/start editor ticks; focus the same Game view and queue its first player-loop update. Do not invoke the project installer to perform QA on the owner-tested Android configuration. The request is removed when consumed; no sockets, extra project, SDK/service or production background loop was added. Existing native USS/background/RTL research is reused. Header cover uses one native background layer to avoid the white output reproduced with nested rounded clipping; image evidence verifies the fix, not a claim about every Unity clipping case. [Scope and evidence](89-ui-native-review-10.5.5.md).


## 2026-12-02 - shared artwork editor (Unity6000.3)

- Official EditorWindow reference: https://docs.unity.com/en-us/engine/6000.3/script-reference/unityeditor/editorwindow . Existing editor APIs support a dockable project tool; no package/SDK installation. Use editor-only source and subscribe/unsubscribe project/Undo callbacks.
- Official ScriptableObject guide: https://docs.unity.com/en-us/engine/6000.3/manual/scripting/get-started/fundamental-unity-types/class-scriptable-object . Store stable resource keys and optional replacement references in a project asset. Defaults stay lazy by key; do not serialize330 original texture references and force all legacy artwork into memory at first UI load.
- Official SetDirty / Undo guidance: https://docs.unity.com/en-us/engine/6000.3/script-reference/unityeditor/editorutility/setdirty and https://docs.unity.com/en-us/engine/6000.3/script-reference/unityeditor/undo . Record Undo before changing persistent artwork; mark/save the catalog, regenerate derived styles and refresh previews after change/Undo. Real native Undo and rendered-state tests are required separately.
- Official shared stylesheet guidance: https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/uielements/uibuilder/uib-interface-overview . UXML/C# generated views share USS selectors. Replacing only a C# texture loader misses USS backgrounds; generated overrides must retain selector specificity, source order and disabled states. No labels or screen composites baked into artwork.
- Scope: local authoring only. No cloud, billing, font changes, engine upgrade, online services or device performance claim.


##2026-12-02 - artwork dashboard (Unity6000.3)

- https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/uielements/uie-structure-ui/uie-uxml-examples/uie-create-list-view-complex : ListView makeItem/bindItem recycle visible rows. Use fixed-height virtualized rows with responsive columns; do not instantiate every texture tile. Categories/search are editor presentation over the existing catalog.
- https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/uielements/uie-support-for-editor-ui/uie-how-to-create-editor-window : CreateGUI supports an editor window's native UI Toolkit visual tree; keep its styling editor-only and separate from game UI.
- https://docs.unity.com/en-us/engine/6000.3/script-reference/unityeditor/editorutility : OpenFilePanelWithFilters is an explicit local chooser. Cancel retains the current binding; validate image type and project asset persistence before assigning.
- https://docs.unity.com/en-us/engine/6000.3/script-reference/unityeditor/assetdatabase : GenerateUniqueAssetPath avoids overwriting originals when importing a chosen external replacement. Imported assets remain after Undo/reset; only the catalog binding changes.
- No package/engine/SDK/backend/game-rule changes. Native control/geometry verification is separate from manual file-dialog and desktop screenshot review.

##2026-12-02 - Full Profile109 aspect compatibility
Unity6000.3 supported properties and reference confirm aspect-ratio is supported; preserve frontend3:1/2:1 rules and measure actual native geometry. https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/uielements/uie-uss/properties/supported-properties . No engine/package change; native rendering remains required.

Full Profile edit compatibility:6000.3 ATG documentation supports TextFields and RTL, so do not fall back to old6000.0 limitations or disable Arabic shaping. Native diagnostics confirm typed text exists with dark color/transparent fill but pixels are blank; investigate native input ancestor paint/clipping locally. https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/uielements/uie-work-with-text/uie-advanced-text-generator/enable-and-use-atg . No SDK/font replacement or engine upgrade.

## 2026-12-03 - Full Profile tab reuse (117)
- Official Unity6000.3: https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/uielements/uie-structure-ui/uie-best-practices-for-managing-elements . Recurring visual elements can be retained rather than reconstructed; custom reuse must manage callbacks/lifetime. Decision: lazy reuse of three tab bodies only within one mounted profile snapshot, no global pool, no shared callbacks across users. Fresh route/save rebuild invalidates snapshot. Reuse bounded to small current tab trees, trading bounded retained memory for fewer transient allocations.
- https://docs.unity.com/en-us/engine/6000.3/manual/best-practice-guides/bpg-uiad-index/optimizing-performance . Source optimization and synchronous dispatch timing do not establish layout/render/GC/device FPS. Record native same-session before/after CSV, identity/state tests and screenshots; Android explicitly deferred. No engine/package update or asset replacement.
