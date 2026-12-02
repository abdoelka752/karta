# هندسة الـlogic والـbackend — بحث وخطة التنفيذ

2026-11-30. المستخدم قبل فكرة الواجهة وطلب الانتقال للبحث الجدي فالتكنولوجيا والمكتبات والخوارزميات وperformance/security/lag وتنظيم الكود وSOLID. هاد التسليم **بحث وقرار معماري مقترح وعقود قبول**. ربطAPIوالخدمات الحقيقية باقي لمرحلة لاحقة حسب كلامه؛ ما تثبتاتش حزم أوSDKولا تشغلات خدمات أو تبدلات الواجهة بهاد الجولة.

## النتيجة المقترحة

نحتافظو بـUnity6000.3.29f1، ونبداو بمحرك قواعد مستقل بـC#9/.NET Standard2.1، بلاUnityEngineولا قاعدة بيانات ولا شبكة. نفس المصدر يستعمله التدريب داخل الهاتف والسيرفر للتحقق من اللعب. المرشح الأول للسيرفر هو ASP.NET Core على .NET10LTS مع PostgreSQL18.7، كتطبيق واحد مقسم لوحدات، وبروتوكول أوامر صغير فوق اتصال موثوق. الصوت يبقى خدمة مستقلة. هادي توصية هندسية للمشروع، ماشي اختيار مثبت باختبار ميداني.

كاينين إصدارات أحدث: .NET11وPostgreSQL19ومكتباتNpgsql11. تراجعات فالمصادر الرسمية، لكن البداية المقترحة هي آخرpatchفالخط المدعوم المختار، باش توافقUnityواختباراتنا ما يتبدلوش بلا سبب. [سجل النسخ والتراخيص والمقارنة](backend/research.md) كيفرق latest المرصود عن candidate وinstalled. ما كاين حتى اعتماد جديد مركّب دابا.

## شنو تأكد من الكود الموجود

- المشروع الحالي فيه28ملفC#للواجهة والتصوير؛ ‎`JalsaApp`موزع علىpartial classes، و‎`SocialPreviewState`بيانات جلسة توضيحية. ما كاين محرك قواعد أوخدمة حسابات/محفظة أو persistence حقيقي.
- `Packages/manifest.json`فيه وحداتUnityالمدمجة؛ ما فيه حتىSDKللشبكة أوقاعدة البيانات أوالصوت الخارجي. ما خاصناش نعتابرو أزرار الواجهة handlersموثوقة للسيرفر.
- .NET SDK مستقل غير مثبت: `dotnet --list-sdks`رجع خاوي. لقاو غير runtime8.0.10. أدواتRoslynالمدمجة فـUnityكتفيد تحقق المصدر الحالي، وما كتثبتش buildديالbackendnet10. ما تثبت حتىSDKخلال البحث.
- [94حالة قبول للقواعد](rules/batch-review.md) مكتوبة، ماشي94اختبار محرك ناجح. كينزا وخريطة البارشيسي وسياسات الوقت والانسحاب مازال فيها قرارات مفتوحة.

## مقارنة الاختيارات

| الطريق | نقاط القوة للمشروع | المقابل/الحدود | القرار المقترح |
| --- | --- | --- | --- |
| ASP.NET Core + PostgreSQL | C#مشترك بين التدريب والسيرفر؛ معاملات واضحة؛ تحكم فالصلاحيات والتخزين؛ ممكن تجربة محلية بلا اشتراك | خاصنا نبنيو ونختبرو lifecycleديال الغرف والماتشات والهوية والشات ونشغلو السيرفر | المرشح الأول؛ خاص تجربة عمودية صغيرة قبل اعتماد الإنتاج |
| Nakama3.42.0 | خدمات حسابات وأصدقاء وشات ومطابقة وترتيب وauthoritative matches جاهزة؛ مشروع مفتوحApache2.0 | runtimeديال السيرفرGo/TypeScript/Lua، والـUnitySDKماشي runtimeC#للسيرفر؛ مشاركة نفسC#rulesكتحتاج خدمة إضافية أوإعادة تنفيذ متوافقة؛ الاستضافة والتوسع ماشي مجاناً تلقائياً | بديل جدي إذا تكلفة بناء الخدمات الاجتماعية غلبت فائدة مشاركة القواعد؛ ما نجمعوش المسارين افتراضياً |
| Unity Gaming Services/MPS | تكاملUnityوخدماتLobby/Relay/Matchmaker/Auth/Vivox | Relayما كيحققش قواعدنا بوحده؛ حصة وكلفة لكل خدمة؛ CloudCode3.1معروض لـUnity6.7+، والمشروع6.3؛ يلزم اختيار نسخة متوافقة وتجربة | ما نرقيوش المحرك ولا نركبو آخرSDKبلا توافق؛ خدمات محددة تبقى مرشحة من بعد |

مراجع المقارنة الأولية، النسخ والتكلفة فـ[البحث](backend/research.md). Microsoftكتوصي عموماً بـSignalRعوضWebSocketخام؛ داخلUnityخاص قبل الاختيار نفحصو IL2CPP/AOTوالـdependencies. المرشح الأصغر للتجربة NativeWebSocket2.0.8معASP.NET WebSockets، وSignalRيبقى البديل إذا دازت مصفوفة الهاتف. ما كايناش دعوى أنWebSocketأسرع منSignalRبلا قياس. تكلفة بناءreconnect/backpressure/auth/replayعلىrawWebSocketداخلة فالمقارنة.

## فصل المسؤوليات واتجاه الاعتماد

```mermaid
flowchart LR
    View[Unity UI] --> Presenter[Presenters / Application]
    Presenter --> Practice[Offline practice adapter]
    Practice --> Rules[Pure C# Rules]
    Presenter --> Transport[Online transport adapter - later]
    Transport --> Host[ASP.NET host - later]
    Host --> UseCases[Authorized use cases]
    UseCases --> Rules
    UseCases --> Store[PostgreSQL adapter]
    UseCases --> Grants[Voice grant adapter - later]
    Grants --> Voice[Voice provider - separate media path]
```

السهم اعتماد برمجي/مسار مسؤولية، ماشي اتصال موجود دابا. الـAPIما يتصممش بتفاصيلendpointsحتى المرحلة ديالو. منطق القواعد ما يعرف لا `UiRoute`لا `MonoBehaviour`لاSDKللاستضافة. السيرفر ما كيقبلشStateكاملة من اللاعب؛ كيقبل نية حركة ويتحقق منها.

### تنظيم المصدر المقترح — ما تنشأش بعد

```text
packages/com.jalsafamily.rules/
  package.json                 local Unity package, one source of truth
  Runtime/Jalsa.Rules.asmdef    noEngineReferences = true
  Runtime/Common/              IDs, ruleset version, turn state, outcomes
  Runtime/Games/               Ronda, Hez2, Quinza, Touti, Parchisi, Draughts, Chess
  Jalsa.Rules.csproj            netstandard2.1, C#9, no service dependencies
tests/Jalsa.Rules.Tests/        external .NET tests; NUnit stays outside Unity
tests/Jalsa.Server.Tests/       transaction, permissions, restart, contract tests
server/Jalsa.Application/       use cases and real I/O boundaries
server/Jalsa.Infrastructure/    PostgreSQL, outbox, identity/voice adapters
server/Jalsa.Host/              ASP.NET composition root and transport
tooling/unity-smoke-test/       same existing Unity project
  Assets/JalsaFamily/...        current views, future presenters/adapters
```

هاد شجرة مقترحة، ماشي migrationللواجهة الحالية. المحليUPMيشير لنفسالمصدر؛ ما ننسخوشrulesفجوج بلايص. مخرجاتdotnetbin/objتكون خارج شجرةUnityالمستوردة. projectreferencesوasmdefيفرضو الحدود، والاختبارات كتمنع إدخالUnityأوDBإلىrules.

### Patterns وSOLID بطريقة عملية

| المبدأ/النمط | التطبيق هنا | دليل القبول المستقبلي |
| --- | --- | --- |
| Single responsibility | Rulesتحقق اللعبة؛ use caseيفرض الهوية والمعاملة؛ presenterيعرض؛ النقل يرسل فقط | الاختبارات تشغلrulesبلاUnityولاsocket |
| Open/closed + Strategy | rulesetمستقل لكل لعبة، وتسجيل صريح حسبGameIdونسخةالقواعد | إضافة لعبة ما تبدلش قواعد أخرى؛ ما نوسعوشswitchداخلالشاشة |
| Liskov substitution | كل ruleset يرجع رفضاً أو قبولاً واضحاً؛ الرفض ما يبدلش الحالة؛ legal actions يحترمو نفس العقد | نفس contract suite على الألعاب السبعة مع fixtures خاصة |
| Interface segregation | منافذ صغيرة: clock، entropy، matchstore، identityverifier؛ ماشيواجهةmanagerكتجمعكلشي | testdoubleصغير لكلحدفعلي |
| Dependency inversion | Applicationتعرف العقود؛ Infrastructureكتنفذ؛ CompositionRootكيربط | testsبـfakeclock/store، وبـPostgresفالتكامل |
| Command + state machine | نية حركةTypedمعrevision؛ انتقالاتReady/Running/Settling/Finishedصريحة | حركة خارجالدورأوبعدالنهايةمرفوضة |
| Single writer / bounded mailbox | أوامر الماتش كتتعالج بتسلسل داخل queue محدودة؛ بلا thread مستقل لكل ماتش | نقرات متزامنة ما كتعطيش جوج أدوار |
| Transactional outbox + idempotent consumer | التغيير وإشعار النشر كيتحفظو معاً؛ النشر ممكن يتعاود بلا مكافأة ثانية | crash بعد commit وقبل النشر، وإعادة التسليم |

ما نحتاجوش Microservices أو Kubernetes أو Kafka أو Redis أو ECS/DOTS من الأول. كنزيدو dependency ملي تكون عندها حاجة واضحة واختبار قياس. ASP.NET فيه DI وlogging وchannels وrate limiting مدمجين؛ Unity يبدا بـCompositionRoot واضح. ما نضيفوش mediator أو mapping framework أو repository عام لكل نوع بلا سبب.

قواعد كتابة الكود: أسماء مرتبطة باللعبة، دوال صغيرة، validation صريح، والرفض المتوقع يرجع نتيجة typed بدل exception. الـexceptions لأعطاب غير متوقعة، مع cancellation وtimeout فـI/O. بلا async void خارج callbacks الضرورية، بلا service locator أو global mutable state، وبلا إخفاء أخطاء داخل catch خاوي. ملفات القواعد تبقى C#9 وnetstandard2.1 بلا implicit global usings أو APIs خاصة بـnet10. اختبارات behaviour والـinvariants تسبق التحسينات؛ مراجعة كل شريحة كتفحص الحدود، التكرار، الإلغاء، والسلوك بعد crash.

## منطق القواعد والخوارزميات

القواعد انتقالات deterministic: نفس الحالة والأمر والوقت المُدخل ونتيجة العشوائية كيعطيو نفس النتيجة. الحالة كتستعمل integers للنقط والعملة والرقعة. المسار `Validate → Resolve required randomness → Apply → Project per recipient` كيوقع تحت نفس حماية revision. نتحققو من قانونية الأمر قبل طلب العشوائية. الساعة وRNG مصادر خارجية محقونة، والنتائج المختارة كتتحفظ لاسترجاع نفس الماتش.

| المجال | البدايةالمقترحة | التحسينبعدالقياس |
| --- | --- | --- |
| الخلط والزهر | Fisher–Yates خطي مع `RandomNumberGenerator.GetInt32` فالسيرفر؛ رمية1..6 بـGetInt32(1,7) | فحص ثبات الرزمة والحدود وتوزيع إحصائي تشخيصي؛ ماشي شهادة تدقيق RNG |
| الروندا/هز جوج/كينزا/توتي | مولد حركات قانونية، bot بـheuristics مفهومة وميزانية حساب محدودة | ISMCTS مرشح للمعلومات المخفية بعد تثبيت القواعد وbenchmarks؛ الورقة2012 |
| البارشيسي | graph مرقم، توليد النقلات حسب الزهر، heuristic للخروج والأمان والأكل | expectiminimax أو rollouts بميزانية؛ الخريطة غير المعتمدة كتبقى gate |
| الداما10×10 | DFS لسلاسل الأكل والترقية حسب FMJD، مولد حركات وminimax/alpha-beta | iterative deepening وترتيب الحركات وtransposition table محدودة؛ bitboards إلا القياس برر |
| الشطرنج | فصل قانونية الحركة وحالات النهاية على قوة bot؛ fixtures للحالات الخاصة | Stockfish19 مرجع خارجي للمقارنة ومرشح بعد بحث GPLv3 والموبايل؛ ماشي بديل لكل إجراءات FIDE |
| الترتيب | نفصل skill rating على نقط الدوري والمحفظة؛ Glicko-2 مرشح1ضد1 | نموذج الفرق و4أفراد يحتاج قراراً مستقلاً؛ بحث TrueSkill2 عن Halo ما كيثبتش ملاءمته للكارطة |

المصادر الأولية وحدودها فـ[سجل البحث](backend/research.md). ما كايناش حجة باش نبدأو بـneural network أو NNUE فجميع الألعاب. bot كيستقبل غير Observation ديالو والحركات المسموحة؛ يد الخصم والـseed المستقبلي ما كيتعطاوش ليه. صعوبة bot ما كتبدلش عدل الزهر أو الخلط، وما كتتربطش بالشراء.

## Backend موثوق للألعاب والرومات

نبدأو بعملية سيرفر واحدة وPostgreSQL واحد، بوحدات Identity/Social/Rooms/Matches/Ledger/Notifications. المعاملات القصيرة وحماية revision فـDB كتكون الحاجز النهائي؛ mailbox فالذاكرة ما كيكفيش ضد process ثانٍ. التوسع من بعد خاصو ownership lease وfencing للماتش أو تصميم آخر مختبر.

PersistentRoom كتحمل المالك الدائم وهوية الروم؛ RoomSession كتحمل الحاضرين والـactive host المؤقت؛ Match عنده حالة ومقاعد مستقلة. خروج المالك يبدل active host بحسب سياسة واضحة ويخلي الملكية الدائمة والروم. متابعة الروم، العضوية المقبولة، مقعد اللعب، وإذن الميكروفون علاقات منفصلة.

الخاص كيتحقق فالسيرفر من قبول الصداقة أو المتابعة المتبادلة، ومن الحظر من الطرفين، عند الإرسال وعند قراءة history أو إعادة الاشتراك. قبول دعوة الروم ما كيبيحش DM. تغيير الإذن كيأثر حتى على الاتصالات المفتوحة. grants ديال الصوت تكون قصيرة ومربوطة بالروم والهوية وصلاحية publish؛ الكتم كمستمع ما يسحبش صلاحية mic. مسار الصوت WebRTC/provider مستقل على أوامر اللعب.

المحفظة سيرفرية، والـledger غير قابل للتعديل من العميل، بـinteger ومعاملة atomique وقيد operationId فريد. بداية الماتش تحجز دخول جميع اللاعبين معاً أو ترفض الجميع؛ التسوية قابلة للإعادة بلا خصم أو صرف ثانٍ. نتيجة اللعب والانسحاب والتسوية منفصلين. سياسات التعادل والفريق المنقطع مازال ما حسمناهاش؛ تبقى التسوية الحقيقية مقفولة عليها، وما نخترعوش refund أو حرق.

## التأخير والأمان واختبارات القبول

التفاصيل القابلة للتحويل لاختبارات في [خطة القبول](backend/acceptance-plan.md): أوامر مرقمة ورفض التكرار والـstale، إعادة اتصال بـsnapshot مفلترة، backpressure، حماية الرسائل، معاملات متزامنة، crash/restart، وقياسات p50/p95/p99. تحديد أهداف للزمن ماشي ادعاء أداء مقاس.

نقدرو نعرضو pressed/pending محلياً، ونتيجة الزهر أو اليد المخفية بعد إقرار السيرفر. HTTP للعمليات العادية وWSS للأحداث والأوامر مرشحان؛ TCP يمكن يتأخر بسبب loss، لذلك نقيسو قبل تغيير النقل. اتصال الصوت مفصول باش media ما يسدش قناة اللعب. فالهاتف نقيسو العمل فالـmain thread والـGC، ونفصل البحث ديال bot على الرسم والصوت.

## ترتيب التنفيذ المقترح وحدود هذه الجولة

| الشريحة | المخرج المحدد | شرط المرور |
| --- | --- | --- |
| L01 التالي | package قواعد C# مستقل، contract/clock/entropy بعينات الروندا؛ تحويل حالاتها المحددة لاختبارات | build بلاUnityEngine، رفض بلا تغيير الحالة، نفس inputs تعطي نفس outputs، مراجعة القواعد المفتوحة |
| L02 | منطق وتغطية الألعاب السبعة حسب المراجعة الموحدة، مع سجل gaps | لا افتراض لقواعد كينزا/بارشيسي؛ الباقي المفتوح موسوم وغير مفعّل |
| L03 | تجربة محلية: Unity↔host، قواعد الروندا المشتركة، Postgres، انقطاع ورجوع، بدون عملات حقيقية | IL2CPPAndroid/iPhone والنقل مثبتان، فحص الصلاحيات والتكرار والrestart؛ API التفصيلي لاحق |
| L04 | الهوية والرومات الدائمة والخاص والدعوات والتسويات التجريبية | جدول الصلاحيات واختبارات المعاملات، وسياسات المُنتج المفتوحة محسومة |
| L05 | الصوت والخلفية والمتاجر والإعلانات والتصنيف | مصدر وترخيص ونسخ وحصص وoverage واختبارات جهاز، وميزانية استضافة معلنة |

ما كاين حتى سيرفر منشور، ولا حساب سحابي، ولا فوترة، ولا حزمة مثبتة بهاد الجولة. المصادر والنسخ المرصودة موثقة؛ restore وتدقيق الاعتمادات والاختراق والـload وexport والجهاز **NOT TESTED**. صور88/فحوص66 ديال الواجهة نتيجة سابقة، ماشي قياس backend.

الخطوة التالية بالضبط هي L01 بنسخة قواعد روندا واضحة، قبل ربطAPI. هاد الترتيب توصية تنفيذ خاصة بنا؛ المجهول من القواعد يبقى مجهولاً حتى يتحسم، والتصميم البصري ما يتبدلش ضمن هاد العمل.
