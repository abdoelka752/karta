# تثبيت Unity ونتيجة فحص التشغيل

تثبّتت Unity 6.3 LTS بالنسخة 6000.3.29f1 بنجاح على هاد الحاسوب بطلب المستخدم. المثبت الرسمي رجع رمز خروج 0، وتحققنا من نسخة ملف المحرر: `6000.3.29f1_96d2fe17529c`.

مسار المحرر: `C:\Program Files\Unity\Hub\Editor\6000.3.29f1\Editor\Unity.exe`.

تثبّت Unity Hub 4.0.2 لحساب Windows الحالي بالحزمة `UnityTechnologies.UnityHub_4.0.2.65535_x64__2vrhnee42bhxm`، وحالة الحزمة سليمة. الملف من CDN الرسمي، وبصمته SHA-256 مطابقة لبيان Microsoft winget. تأكدنا كذلك أن نافذة Hub مفتوحة وكتستجيب. Hub كيتيح إدارة المحرر وتفعيل Unity Personal المجانية.

## التحقق

| الفحص | النتيجة |
| --- | --- |
| تحميل المحرر ومقارنة الحجم وبصمة Unity | PASS |
| تثبيت المحرر ووجود Unity.exe بالنسخة المطلوبة | PASS |
| تثبيت Hub والتحقق من الحزمة والنافذة | PASS |
| تشغيل في Batch Mode بلا عرض رسومي | توقف برمز 198 أولاً، ونفس الرمز رجع بعد تصريح المستخدم بالتفعيل؛ هاد الفحص ما نجحش |
| فتح المحرر العادي بعد التفعيل | PASS؛ نافذة مشروع الفحص كتستجيب، والسجل أكد حل بيانات الرخصة |
| إنشاء مشروع الفحص المنعزل | PASS؛ ملف ProjectVersion كيأكد 6000.3.29f1 والمراجعة 96d2fe17529c |
| تهيئة الرسوم | PASS؛ Direct3D 11.0 بمستوى 11.1 على Intel HD Graphics 620 |
| استجابة المحرر فمشروع فارغ | PASS محدود؛ أربع عينات على قرابة30ثانية كلها كتستجيب |
| ذاكرة عملية المحرر أثناء العينة | من671.6حتى672.5MB؛ ما كتضمش Hub ولا العمليات الفرعية |
| مراجعة بصرية أو تفاعل داخل المحرر | NOT TESTED |
| تصدير Android والصوت والعربية على جهاز | NOT TESTED |
| برمجة جلسة فاميلي | NOT STARTED |

الفحص المنعزل داخل `tooling/unity-smoke-test`؛ ما فيه حتى تنفيذ لألعاب المشروع. السجلات كتحافظ على الفحص الأول والفحص الآلي الثاني والفتح العادي بشكل منفصل، والنتيجة المنظمة في [setup-result.json](setup-evidence/setup-result.json). عينات المشروع الجاهز في [editor-ready-samples.json](setup-evidence/editor-ready-samples.json). عينات `editor-idle-samples.json` الأقدم تلتقط مرحلة التحميل، وما نستعملوهاش كقياس الخمول بعد الجاهزية.

الفتح العادي نجح بعد التفعيل، حتى مع فشل مسار Batch Mode، لذلك ما نصنفوش التفعيل كعائق مستمر ولا نعتابرو الفحص الآلي ناجحاً. المحرر باقي مفتوح على المشروع الفارغ. هاد الدليل ما كيأكدش FPS ولا Play Mode ولا أداء لعبة2D أوتصدير Android؛ ما نعتبرش ذاكرة العملية الواحدة استهلاكاً إجمالياً للتطوير.

## حالة التفعيل

المستخدم أكد الدخول وتفعيل Personal، وتأكدنا عملياً من قبول الرخصة في المحرر العادي. ما بقاش مطلوب يعاود التفعيل دابا. [وثائق Unity](https://docs.unity.com/en-us/hub/manage-license) كتشرح التفعيل عبر Hub. كلمات السر وتأكيدات الحساب كيدخلها المستخدم وما كتتسجلش فسجلات المشروع.

ما كاين حتى تفعيل لاشتراك مدفوع أو خدمة سحابية أو شراء. Android Build Support والـSDK وVisual Studio ما تثبتوش فهاد الخطوة. ما تنفذ حتى قياس للـFPS أو Play Mode؛ تجربة2D الفعلية والتصدير تحتاج خطوة مستقلة بعد تثبيت التخطيط.

## مصادر التثبيت

[UnityWindowsCLIinstaller](https://docs.unity.com/en-us/engine/6000.3/manual/get-started/install-and-upgrade/getting-started-installing-unity/installing-unity)،[UnityHubWindows](https://docs.unity.com/en-us/hub/install-hub-win-mac)،[Microsoftmanifest](https://github.com/microsoft/winget-pkgs/blob/master/manifests/u/Unity/UnityHub/4.0.2.65535/Unity.UnityHub.installer.yaml).
