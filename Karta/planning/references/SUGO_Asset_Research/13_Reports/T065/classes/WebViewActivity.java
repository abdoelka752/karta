package com.web;

import android.content.Context;
import android.content.MutableContextWrapper;
import android.graphics.Bitmap;
import android.graphics.drawable.ColorDrawable;
import android.net.Uri;
import android.os.Bundle;
import android.view.MenuItem;
import android.view.View;
import android.view.ViewGroup;
import android.view.ViewParent;
import android.webkit.RenderProcessGoneDetail;
import android.webkit.WebChromeClient;
import android.webkit.WebResourceError;
import android.webkit.WebResourceRequest;
import android.webkit.WebResourceResponse;
import android.webkit.WebSettings;
import android.webkit.WebView;
import android.widget.FrameLayout;
import android.widget.LinearLayout;
import android.widget.ProgressBar;
import androidx.activity.ComponentActivity;
import androidx.activity.result.ActivityResultLauncher;
import androidx.core.graphics.Insets;
import androidx.core.view.OnApplyWindowInsetsListener;
import androidx.core.view.ViewCompat;
import androidx.core.view.WindowInsetsCompat;
import androidx.lifecycle.LifecycleOwner;
import androidx.lifecycle.LifecycleOwnerKt;
import com.biz.audio.share.SelectPersonEvent;
import com.common.base.sys.utils.LanguageUtils;
import com.common.base.utils.BackPressExt;
import com.common.base.widget.activity.BaseMixToolbarVBActivity;
import com.event.KickOutEvent;
import com.voicemaker.android.databinding.ActivityWebviewBinding;
import com.voicemaker.android.databinding.LayoutLoadNetworkErrorBinding;
import com.voicemaker.liveness.LivenessResultEvent;
import com.voicemaker.main.taskfloatview.FloatingWidgetHost;
import com.voicemaker.main.taskfloatview.WidgetScene;
import com.web.WebViewActivity;
import defpackage.go6;
import defpackage.ifc;
import defpackage.sq0;
import defpackage.uec;
import defpackage.wn6;
import defpackage.wz;
import kotlin.Metadata;
import kotlin.Unit;
import kotlin.coroutines.CoroutineContext;
import kotlin.f;
import kotlin.jvm.functions.Function0;
import kotlin.jvm.functions.Function1;
import kotlin.jvm.internal.DefaultConstructorMarker;
import kotlin.jvm.internal.Intrinsics;
import kotlin.ranges.e;
import kotlin.text.StringsKt;
import kotlinx.coroutines.CoroutineStart;
import kotlinx.coroutines.i;
import libx.android.common.CommonLog;
import libx.android.common.JsonBuilder;
import libx.android.common.ToolBoxKt;
import libx.android.design.core.featuring.LibxFrameLayout;
import libx.android.design.statusbar.SystemBarCompat;
import libx.android.design.toolbar.LibxToolbar;
import libx.android.image.fresco.controller.FrescoUriParse;
import libx.android.media.content.GetContentCallback;
import libx.android.media.content.GetContentServiceKt;
import libx.apm.netdiagnosis.core.NetDiagnosisUtils;

/* JADX INFO: loaded from: C:\Users\TAWAB\Documents\Devs\Lego\SUGO_Asset_Research\tools\reference-dex\classes7.dex */
@Metadata(d1 = {"\u0000Ê\u0001\n\u0002\u0018\u0002\n\u0002\u0018\u0002\n\u0002\u0018\u0002\n\u0002\b\u0002\n\u0002\u0010\u0002\n\u0002\b\u0006\n\u0002\u0018\u0002\n\u0002\b\u0005\n\u0002\u0018\u0002\n\u0000\n\u0002\u0010\b\n\u0002\b\u0002\n\u0002\u0010\u000b\n\u0002\b\u0005\n\u0002\u0010\u0007\n\u0002\b\u0006\n\u0002\u0010\u000e\n\u0002\b\f\n\u0002\u0018\u0002\n\u0002\b\u0007\n\u0002\u0018\u0002\n\u0002\b\u0004\n\u0002\u0018\u0002\n\u0002\b\t\n\u0002\u0018\u0002\n\u0002\b\u0004\n\u0002\u0018\u0002\n\u0002\b\u0003\n\u0002\u0018\u0002\n\u0002\b\u0003\n\u0002\u0018\u0002\n\u0002\b\u0002\n\u0002\u0018\u0002\n\u0002\b\u0002\n\u0002\u0018\u0002\n\u0002\b\u0006\n\u0002\u0018\u0002\n\u0002\b\u0002\n\u0002\u0018\u0002\n\u0002\b\b\n\u0002\u0018\u0002\n\u0002\b\b\n\u0002\u0018\u0002\n\u0002\b\n\n\u0002\u0010\t\n\u0002\b\u0003\n\u0002\u0018\u0002\n\u0002\u0018\u0002\n\u0002\b\t\n\u0002\u0018\u0002\n\u0002\b\u000e\u0018\u00002\n\u0012\u0006\u0012\u0004\u0018\u00010\u00020\u0001B\u0007¢\u0006\u0004\b\u0003\u0010\u0004J\u000f\u0010\u0006\u001a\u00020\u0005H\u0002¢\u0006\u0004\b\u0006\u0010\u0004J\u0017\u0010\b\u001a\u00020\u00052\u0006\u0010\u0007\u001a\u00020\u0002H\u0002¢\u0006\u0004\b\b\u0010\tJ\u000f\u0010\n\u001a\u00020\u0005H\u0002¢\u0006\u0004\b\n\u0010\u0004J\u000f\u0010\u000b\u001a\u00020\u0005H\u0002¢\u0006\u0004\b\u000b\u0010\u0004J\u0019\u0010\u000e\u001a\u00020\u00052\b\u0010\r\u001a\u0004\u0018\u00010\fH\u0002¢\u0006\u0004\b\u000e\u0010\u000fJ\u0017\u0010\u0011\u001a\u00020\u00052\u0006\u0010\u0010\u001a\u00020\u0002H\u0002¢\u0006\u0004\b\u0011\u0010\tJ/\u0010\u0019\u001a\u00020\u00052\u0006\u0010\u0013\u001a\u00020\u00122\u0006\u0010\u0015\u001a\u00020\u00142\u0006\u0010\u0016\u001a\u00020\u00142\u0006\u0010\u0018\u001a\u00020\u0017H\u0002¢\u0006\u0004\b\u0019\u0010\u001aJ'\u0010\u001f\u001a\u00020\u00052\u0006\u0010\u001b\u001a\u00020\u00142\u0006\u0010\u001c\u001a\u00020\u00172\u0006\u0010\u001e\u001a\u00020\u001dH\u0002¢\u0006\u0004\b\u001f\u0010 J\u0017\u0010!\u001a\u00020\u00052\u0006\u0010\u0010\u001a\u00020\u0002H\u0002¢\u0006\u0004\b!\u0010\tJ\u0010\u0010\"\u001a\u00020\u0005H\u0082@¢\u0006\u0004\b\"\u0010#J\u0019\u0010&\u001a\u00020$2\b\u0010%\u001a\u0004\u0018\u00010$H\u0002¢\u0006\u0004\b&\u0010'JI\u0010.\u001a\u00020\u00052\u0006\u0010(\u001a\u00020\u00172\b\u0010)\u001a\u0004\u0018\u00010$2\b\b\u0002\u0010*\u001a\u00020\u00142\b\b\u0002\u0010+\u001a\u00020\u00172\b\b\u0002\u0010,\u001a\u00020\u00172\b\b\u0002\u0010-\u001a\u00020\u0017H\u0002¢\u0006\u0004\b.\u0010/J\u000f\u00100\u001a\u00020\u0005H\u0002¢\u0006\u0004\b0\u0010\u0004J\u0019\u00103\u001a\u00020\u00052\b\u00102\u001a\u0004\u0018\u000101H\u0014¢\u0006\u0004\b3\u00104J\u000f\u00105\u001a\u00020\u0005H\u0014¢\u0006\u0004\b5\u0010\u0004J\u0019\u00107\u001a\u00020\u00052\b\u00106\u001a\u0004\u0018\u00010\u0012H\u0016¢\u0006\u0004\b7\u00108J\u0011\u0010:\u001a\u0004\u0018\u000109H\u0014¢\u0006\u0004\b:\u0010;J!\u0010<\u001a\u00020\u00052\u0006\u0010\u0010\u001a\u00020\u00022\b\u00102\u001a\u0004\u0018\u000101H\u0014¢\u0006\u0004\b<\u0010=J'\u0010A\u001a\u00020\u00172\u0006\u0010\r\u001a\u00020\f2\u0006\u0010?\u001a\u00020>2\u0006\u0010@\u001a\u00020\u0014H\u0001¢\u0006\u0004\bA\u0010BJ\u000f\u0010C\u001a\u00020\u0005H\u0016¢\u0006\u0004\bC\u0010\u0004J\u0017\u0010E\u001a\u00020\u00052\u0006\u0010D\u001a\u000201H\u0014¢\u0006\u0004\bE\u00104J\u000f\u0010F\u001a\u00020\u0005H\u0014¢\u0006\u0004\bF\u0010\u0004J\u000f\u0010G\u001a\u00020\u0005H\u0014¢\u0006\u0004\bG\u0010\u0004J\u0017\u0010J\u001a\u00020\u00052\u0006\u0010I\u001a\u00020HH\u0016¢\u0006\u0004\bJ\u0010KJ\u000f\u0010L\u001a\u00020\u0005H\u0014¢\u0006\u0004\bL\u0010\u0004J\u0019\u0010O\u001a\u00020\u00052\b\u0010N\u001a\u0004\u0018\u00010MH\u0007¢\u0006\u0004\bO\u0010PJ\u0017\u0010S\u001a\u00020\u00052\u0006\u0010R\u001a\u00020QH\u0007¢\u0006\u0004\bS\u0010TJ\u0017\u0010V\u001a\u00020\u00052\u0006\u0010R\u001a\u00020UH\u0007¢\u0006\u0004\bV\u0010WJ\u0017\u0010Y\u001a\u00020\u00052\u0006\u0010R\u001a\u00020XH\u0007¢\u0006\u0004\bY\u0010ZJ\u0017\u0010\\\u001a\u00020\u00052\u0006\u0010R\u001a\u00020[H\u0007¢\u0006\u0004\b\\\u0010]J\u0015\u0010_\u001a\u00020$2\u0006\u0010^\u001a\u00020$¢\u0006\u0004\b_\u0010'J\u000f\u0010`\u001a\u00020\u0017H\u0014¢\u0006\u0004\b`\u0010aJ\u0017\u0010c\u001a\u00020\u00052\u0006\u0010R\u001a\u00020bH\u0007¢\u0006\u0004\bc\u0010dJ\u0017\u0010f\u001a\u00020\u00052\u0006\u0010R\u001a\u00020eH\u0007¢\u0006\u0004\bf\u0010gR\u0016\u0010j\u001a\u00020\u00178\u0002@\u0002X\u0082\u000e¢\u0006\u0006\n\u0004\bh\u0010iR\u0018\u0010m\u001a\u0004\u0018\u00010\f8\u0002@\u0002X\u0082\u000e¢\u0006\u0006\n\u0004\bk\u0010lR\u0018\u0010q\u001a\u0004\u0018\u00010n8\u0002@\u0002X\u0082\u000e¢\u0006\u0006\n\u0004\bo\u0010pR\u0016\u0010t\u001a\u00020\u00148\u0002@\u0002X\u0082\u000e¢\u0006\u0006\n\u0004\br\u0010sR\u0016\u0010v\u001a\u00020\u00148\u0002@\u0002X\u0082\u000e¢\u0006\u0006\n\u0004\bu\u0010sR\u0018\u0010z\u001a\u0004\u0018\u00010w8\u0002@\u0002X\u0082\u000e¢\u0006\u0006\n\u0004\bx\u0010yR\u0018\u0010}\u001a\u0004\u0018\u00010$8\u0002@\u0002X\u0082\u000e¢\u0006\u0006\n\u0004\b{\u0010|R\u0016\u0010\u007f\u001a\u00020\u00178\u0002@\u0002X\u0082\u000e¢\u0006\u0006\n\u0004\b~\u0010iR\u001a\u0010\u0081\u0001\u001a\u0004\u0018\u00010$8\u0002@\u0002X\u0082\u000e¢\u0006\u0007\n\u0005\b\u0080\u0001\u0010|R\u0018\u0010\u0085\u0001\u001a\u00030\u0082\u00018\u0002X\u0082\u0004¢\u0006\b\n\u0006\b\u0083\u0001\u0010\u0084\u0001R!\u0010\u008a\u0001\u001a\n\u0012\u0005\u0012\u00030\u0087\u00010\u0086\u00018\u0002@\u0002X\u0082\u000e¢\u0006\b\n\u0006\b\u0088\u0001\u0010\u0089\u0001R \u0010\u008c\u0001\u001a\t\u0012\u0004\u0012\u00020$0\u0086\u00018\u0002@\u0002X\u0082\u000e¢\u0006\b\n\u0006\b\u008b\u0001\u0010\u0089\u0001R\u0018\u0010\u008e\u0001\u001a\u00020\u00178\u0002@\u0002X\u0082\u000e¢\u0006\u0007\n\u0005\b\u008d\u0001\u0010iR\u001a\u0010\u0090\u0001\u001a\u0004\u0018\u00010$8\u0002@\u0002X\u0082\u000e¢\u0006\u0007\n\u0005\b\u008f\u0001\u0010|R\u001c\u0010\u0094\u0001\u001a\u0005\u0018\u00010\u0091\u00018\u0002@\u0002X\u0082\u000e¢\u0006\b\n\u0006\b\u0092\u0001\u0010\u0093\u0001R\u001b\u0010\u0097\u0001\u001a\u0004\u0018\u00010\u00178\u0002@\u0002X\u0082\u000e¢\u0006\b\n\u0006\b\u0095\u0001\u0010\u0096\u0001R\"\u0010\u009c\u0001\u001a\u0004\u0018\u00010\u00148BX\u0082\u0084\u0002¢\u0006\u0010\n\u0006\b\u0098\u0001\u0010\u0099\u0001\u001a\u0006\b\u009a\u0001\u0010\u009b\u0001R\u0018\u0010\u009e\u0001\u001a\u00020\u00148\u0002@\u0002X\u0082\u000e¢\u0006\u0007\n\u0005\b\u009d\u0001\u0010s¨\u0006\u009f\u0001"}, d2 = {"Lcom/web/WebViewActivity;", "Lcom/common/base/widget/activity/BaseMixToolbarVBActivity;", "Lcom/voicemaker/android/databinding/ActivityWebviewBinding;", "<init>", "()V", "", "g1", "binding", "h1", "(Lcom/voicemaker/android/databinding/ActivityWebviewBinding;)V", "t1", "u1", "Landroid/webkit/WebView;", "source", "p1", "(Landroid/webkit/WebView;)V", "viewBinding", "r1", "Landroid/view/View;", "content", "", "keyboardHeight", "navigationBarHeight", "", "keyboardVisible", "d1", "(Landroid/view/View;IIZ)V", "overlayPx", "visible", "", "density", "j1", "(IZF)V", "i1", "o1", "(Lyy1;)Ljava/lang/Object;", "", "webviewUa", "l1", "(Ljava/lang/String;)Ljava/lang/String;", "isSuccess", "msg", "loadProgress", "useLocalCache", "usePreloadLocalCache", "fromPool", "m1", "(ZLjava/lang/String;IZZZ)V", "s1", "Landroid/os/Bundle;", "savedInstanceState", "onCreate", "(Landroid/os/Bundle;)V", "setupSystemStatusBar", "view", "setContentView", "(Landroid/view/View;)V", "Llibx/android/design/statusbar/SystemBarCompat$b;", "getStatusBarConfig", "()Llibx/android/design/statusbar/SystemBarCompat$b;", "k1", "(Lcom/voicemaker/android/databinding/ActivityWebviewBinding;Landroid/os/Bundle;)V", "Lcom/voicemaker/main/taskfloatview/WidgetScene;", "scene", "fromPage", "q1", "(Landroid/webkit/WebView;Lcom/voicemaker/main/taskfloatview/WidgetScene;I)Z", "onNavigationClick", "outState", "onSaveInstanceState", "onStop", "onDestroy", "Landroid/view/MenuItem;", "item", "onMenuItemClick", "(Landroid/view/MenuItem;)V", "onResume", "Lcom/event/KickOutEvent;", "kickOutEvent", "onKickOutEvent", "(Lcom/event/KickOutEvent;)V", "Lsq0;", "event", "onBindPhonePopupResult", "(Lsq0;)V", "Lmm8;", "onPhoneAreaCodeSelected", "(Lmm8;)V", "Lcom/voicemaker/liveness/LivenessResultEvent;", "onLivenessResultEvent", "(Lcom/voicemaker/liveness/LivenessResultEvent;)V", "Lcom/biz/audio/share/SelectPersonEvent;", "onSelectPersonResult", "(Lcom/biz/audio/share/SelectPersonEvent;)V", "url", "e1", "playLottieAnim", "()Z", "Lksb;", "onUnityFinishEvent", "(Lksb;)V", "Lftb;", "onUnityStartEvent", "(Lftb;)V", "j", "Z", "isOnUnityPage", "k", "Landroid/webkit/WebView;", "webView", "Lcom/voicemaker/main/taskfloatview/FloatingWidgetHost;", "l", "Lcom/voicemaker/main/taskfloatview/FloatingWidgetHost;", "floatingWidgetHost", "m", "I", "widgetKeyboardInset", "n", "floatingWidgetFromPage", "Luec;", "o", "Luec;", "wvcc", "p", "Ljava/lang/String;", "basicUrl", "q", "hashReport", "r", "apmFlagH5LoadMsg", "", "s", "J", "lastTime", "Landroidx/activity/result/ActivityResultLauncher;", "Landroid/net/Uri;", "t", "Landroidx/activity/result/ActivityResultLauncher;", "captureActivityResultLauncher", "u", "getContentActivityResultLauncher", "v", "isFullPage", "w", "statusBarColorValue", "Lmb5;", "x", "Lmb5;", "keyboardProvider", "y", "Ljava/lang/Boolean;", "lastNotifiedH5KeyboardVisible", "z", "Led5;", "f1", "()Ljava/lang/Integer;", "webViewBgColorOverride", "A", "retryTime", "voicemaker-apk:sugo_v2.52.0.2_sugo_GPVoicemakerrelease"}, k = 1, mv = {2, 4, 0}, xi = 48)
public final class WebViewActivity extends BaseMixToolbarVBActivity<ActivityWebviewBinding> {

    /* JADX INFO: renamed from: A, reason: from kotlin metadata */
    private int retryTime;

    /* JADX INFO: renamed from: j, reason: from kotlin metadata */
    private boolean isOnUnityPage;

    /* JADX INFO: renamed from: k, reason: from kotlin metadata */
    private WebView webView;

    /* JADX INFO: renamed from: l, reason: from kotlin metadata */
    private FloatingWidgetHost floatingWidgetHost;

    /* JADX INFO: renamed from: m, reason: from kotlin metadata */
    private int widgetKeyboardInset;

    /* JADX INFO: renamed from: n, reason: from kotlin metadata */
    private int floatingWidgetFromPage;

    /* JADX INFO: renamed from: o, reason: from kotlin metadata */
    private uec wvcc;

    /* JADX INFO: renamed from: p, reason: from kotlin metadata */
    private String basicUrl;

    /* JADX INFO: renamed from: q, reason: from kotlin metadata */
    private boolean hashReport;

    /* JADX INFO: renamed from: r, reason: from kotlin metadata */
    private String apmFlagH5LoadMsg;

    /* JADX INFO: renamed from: v, reason: from kotlin metadata */
    private boolean isFullPage;

    /* JADX INFO: renamed from: w, reason: from kotlin metadata */
    private String statusBarColorValue;

    /* JADX INFO: renamed from: x, reason: from kotlin metadata */
    private mb5 keyboardProvider;

    /* JADX INFO: renamed from: y, reason: from kotlin metadata */
    private Boolean lastNotifiedH5KeyboardVisible;

    /* JADX INFO: renamed from: s, reason: from kotlin metadata */
    private final long lastTime = System.nanoTime();

    /* JADX INFO: renamed from: t, reason: from kotlin metadata */
    private ActivityResultLauncher captureActivityResultLauncher = wr.a(this, new a());

    /* JADX INFO: renamed from: u, reason: from kotlin metadata */
    private ActivityResultLauncher getContentActivityResultLauncher = GetContentServiceKt.createActivityResultGetContent(this, new b());

    /* JADX INFO: renamed from: z, reason: from kotlin metadata */
    private final ed5 webViewBgColorOverride = kotlin.c.b(new Function0() { // from class: gcc
        public final Object invoke() {
            return WebViewActivity.F0(this.a);
        }
    });

    @Metadata(d1 = {"\u0000\u0017\n\u0000\n\u0002\u0018\u0002\n\u0002\u0010\u000e\n\u0000\n\u0002\u0010\u0002\n\u0002\b\u0005*\u0001\u0000\b\n\u0018\u00002\u00020\u0001J\u0017\u0010\u0005\u001a\u00020\u00042\u0006\u0010\u0003\u001a\u00020\u0002H\u0016¢\u0006\u0004\b\u0005\u0010\u0006J\u000f\u0010\u0007\u001a\u00020\u0004H\u0016¢\u0006\u0004\b\u0007\u0010\b¨\u0006\t"}, d2 = {"com/web/WebViewActivity$a", "Lvr;", "", "filePath", "", "b", "(Ljava/lang/String;)V", "a", "()V", "voicemaker-apk:sugo_v2.52.0.2_sugo_GPVoicemakerrelease"}, k = 1, mv = {2, 4, 0}, xi = 48)
    public static final class a extends vr {
        a() {
        }

        public void a() {
            uec uecVar = WebViewActivity.this.wvcc;
            if (uecVar != null) {
                uecVar.b((Uri) null);
            }
        }

        public void b(String filePath) {
            filePath.getClass();
            uec uecVar = WebViewActivity.this.wvcc;
            if (uecVar != null) {
                uecVar.b(FrescoUriParse.INSTANCE.filePathToUri(filePath));
            }
        }
    }

    @Metadata(d1 = {"\u0000\u0017\n\u0000\n\u0002\u0018\u0002\n\u0002\u0018\u0002\n\u0000\n\u0002\u0010\u0002\n\u0002\b\u0003*\u0001\u0000\b\n\u0018\u00002\u00020\u0001J\u0019\u0010\u0005\u001a\u00020\u00042\b\u0010\u0003\u001a\u0004\u0018\u00010\u0002H\u0016¢\u0006\u0004\b\u0005\u0010\u0006¨\u0006\u0007"}, d2 = {"com/web/WebViewActivity$b", "Llibx/android/media/content/GetContentCallback;", "Landroid/net/Uri;", "uri", "", "onGetResult", "(Landroid/net/Uri;)V", "voicemaker-apk:sugo_v2.52.0.2_sugo_GPVoicemakerrelease"}, k = 1, mv = {2, 4, 0}, xi = 48)
    public static final class b implements GetContentCallback {
        b() {
        }

        public void onGetResult(Uri uri) {
            uec uecVar = WebViewActivity.this.wvcc;
            if (uecVar != null) {
                uecVar.b(uri);
            }
        }
    }

    @Metadata(d1 = {"\u0000-\n\u0000\n\u0002\u0018\u0002\n\u0002\u0018\u0002\n\u0000\n\u0002\u0018\u0002\n\u0000\n\u0002\u0010\u0002\n\u0002\b\u0004\n\u0002\u0010\b\n\u0002\b\u0003\n\u0002\u0010\u000e\n\u0002\b\u0004*\u0001\u0000\b\n\u0018\u00002\u00020\u0001J!\u0010\u0007\u001a\u00020\u00062\b\u0010\u0003\u001a\u0004\u0018\u00010\u00022\u0006\u0010\u0005\u001a\u00020\u0004H\u0016¢\u0006\u0004\b\u0007\u0010\bJ\u000f\u0010\t\u001a\u00020\u0006H\u0016¢\u0006\u0004\b\t\u0010\nJ\u0017\u0010\r\u001a\u00020\u00062\u0006\u0010\f\u001a\u00020\u000bH\u0016¢\u0006\u0004\b\r\u0010\u000eJ\u0019\u0010\u0011\u001a\u00020\u00062\b\u0010\u0010\u001a\u0004\u0018\u00010\u000fH\u0016¢\u0006\u0004\b\u0011\u0010\u0012¨\u0006\u0013"}, d2 = {"com/web/WebViewActivity$c", "Luec;", "Landroid/view/View;", "view", "Landroid/webkit/WebChromeClient$CustomViewCallback;", "callback", "", "onShowCustomView", "(Landroid/view/View;Landroid/webkit/WebChromeClient$CustomViewCallback;)V", "onHideCustomView", "()V", "", "newProgress", "c", "(I)V", "", "title", "d", "(Ljava/lang/String;)V", "voicemaker-apk:sugo_v2.52.0.2_sugo_GPVoicemakerrelease"}, k = 1, mv = {2, 4, 0}, xi = 48)
    public static final class c extends uec {
        final /* synthetic */ ActivityWebviewBinding j;

        /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
        c(ActivityWebviewBinding activityWebviewBinding, FrameLayout frameLayout, ActivityResultLauncher<Uri> activityResultLauncher, ActivityResultLauncher<String> activityResultLauncher2) {
            super(WebViewActivity.this, frameLayout, activityResultLauncher, activityResultLauncher2);
            this.j = activityWebviewBinding;
            frameLayout.getClass();
        }

        @Override // defpackage.uec
        public void c(int newProgress) {
            if (go6.J(WebViewActivity.this.basicUrl, WebViewActivity.this.webView)) {
                ProgressBar progressBar = this.j.idLoadPb;
                if (progressBar != null) {
                    progressBar.setVisibility(8);
                    return;
                }
                return;
            }
            if (newProgress <= 0) {
                newProgress = 20;
            }
            ProgressBar progressBar2 = this.j.idLoadPb;
            if (progressBar2 != null) {
                progressBar2.setProgress(newProgress);
            }
            ProgressBar progressBar3 = this.j.idLoadPb;
            if (progressBar3 != null) {
                progressBar3.setVisibility(newProgress < 100 ? 0 : 8);
            }
        }

        @Override // defpackage.uec
        public void d(String title) {
            ykb.c(WebViewActivity.this.getToolbar(), title);
        }

        @Override // defpackage.uec
        public void onHideCustomView() {
            super.onHideCustomView();
            WebViewActivity.this.u1();
        }

        @Override // defpackage.uec
        public void onShowCustomView(View view, WebChromeClient.CustomViewCallback callback) {
            callback.getClass();
            super.onShowCustomView(view, callback);
            WebViewActivity.this.u1();
        }
    }

    /* JADX WARN: Multi-variable type inference failed */
    public static Unit E0(WebViewActivity webViewActivity, FrameLayout frameLayout, int i, int i2, boolean z, boolean z2) {
        if (webViewActivity.isFinishing() || webViewActivity.isDestroyed() || !z2) {
            return Unit.a;
        }
        webViewActivity.d1(frameLayout, i, i2, z);
        return Unit.a;
    }

    public static Integer F0(WebViewActivity webViewActivity) {
        return go6.j0(webViewActivity.basicUrl);
    }

    public static Unit G0(WebViewActivity webViewActivity) {
        webViewActivity.g1();
        return Unit.a;
    }

    public static WindowInsetsCompat H0(WebViewActivity webViewActivity, View view, WindowInsetsCompat windowInsetsCompat) {
        view.getClass();
        windowInsetsCompat.getClass();
        webViewActivity.t1();
        return windowInsetsCompat;
    }

    public static void I0(WebViewActivity webViewActivity, View view) {
        xf5.c(webViewActivity.webView);
    }

    public static int J0(WebViewActivity webViewActivity) {
        return webViewActivity.floatingWidgetFromPage;
    }

    public static void K0(WebViewActivity webViewActivity, View view, int i, int i2, int i3, int i4, int i5, int i6, int i7, int i8) {
        webViewActivity.t1();
    }

    public static Unit L0(WebViewActivity webViewActivity, String str) {
        webViewActivity.basicUrl = str;
        return Unit.a;
    }

    private final void d1(View content, int keyboardHeight, int navigationBarHeight, boolean keyboardVisible) {
        int iE = keyboardVisible ? e.e(keyboardHeight + navigationBarHeight, 0) : 0;
        if (content.getPaddingBottom() != iE) {
            content.setPadding(content.getPaddingLeft(), content.getPaddingTop(), content.getPaddingRight(), iE);
        }
        this.widgetKeyboardInset = iE;
        t1();
        j1(iE, keyboardVisible, content.getResources().getDisplayMetrics().density);
        so5.a.d("WebViewActivity: [applyWebViewKeyboardInset: visible=" + keyboardVisible + " keyboardHeight=" + keyboardHeight + " navigationBarHeight=" + navigationBarHeight + " overlayPx=" + iE + "]");
    }

    private final Integer f1() {
        return (Integer) this.webViewBgColorOverride.getValue();
    }

    private final void g1() {
        WebView webView;
        uec uecVar = this.wvcc;
        if (uecVar == null || uecVar == null || !uecVar.g()) {
            if (z1c.k(this.webView) || (webView = this.webView) == null || !webView.canGoBack()) {
                finish();
                return;
            }
            WebView webView2 = this.webView;
            if (webView2 != null) {
                webView2.goBack();
            }
        }
    }

    private final void h1(ActivityWebviewBinding binding) {
        binding.webViewContentFl.addOnLayoutChangeListener(new View.OnLayoutChangeListener() { // from class: lcc
            @Override // android.view.View.OnLayoutChangeListener
            public final void onLayoutChange(View view, int i, int i2, int i3, int i4, int i5, int i6, int i7, int i8) {
                WebViewActivity.K0(this.a, view, i, i2, i3, i4, i5, i6, i7, i8);
            }
        });
        ViewCompat.setOnApplyWindowInsetsListener(binding.floatingWidgetLayer, new OnApplyWindowInsetsListener() { // from class: mcc
            public final WindowInsetsCompat onApplyWindowInsets(View view, WindowInsetsCompat windowInsetsCompat) {
                return WebViewActivity.H0(this.a, view, windowInsetsCompat);
            }
        });
    }

    /* JADX WARN: Multi-variable type inference failed */
    private final void i1(final ActivityWebviewBinding viewBinding) {
        boolean booleanExtra = getIntent().getBooleanExtra("needCache", false);
        WebView webView = this.webView;
        if (webView == null) {
            return;
        }
        Integer numF1 = f1();
        if (numF1 != null) {
            webView.setBackgroundColor(numF1.intValue());
        }
        if (go6.J(this.basicUrl, webView)) {
            if (numF1 == null && go6.K(this.basicUrl)) {
                webView.setBackgroundColor(-1);
            }
            go6.t(go6.y(webView, this.isFullPage));
        } else if (numF1 == null && go6.I(this.basicUrl) && !go6.K(this.basicUrl)) {
            webView.setBackgroundColor(go6.P());
        }
        ViewParent parent = webView.getParent();
        ViewGroup viewGroup = parent instanceof ViewGroup ? (ViewGroup) parent : null;
        if (viewGroup != null) {
            viewGroup.removeView(webView);
        }
        viewBinding.webViewContent.addView(webView);
        l8c.o(new View.OnClickListener() { // from class: jcc
            @Override // android.view.View.OnClickListener
            public final void onClick(View view) {
                WebViewActivity.I0(this.a, view);
            }
        }, new View[]{findViewById(v49.oz)});
        final boolean zQ = ifc.q(this.basicUrl);
        wz wzVar = new wz(zQ) { // from class: com.web.WebViewActivity$initWebView$appWebviewClient$1
            @Override // defpackage.wz
            public void b(WebView webView2, boolean isSuccess) {
                LayoutLoadNetworkErrorBinding layoutLoadNetworkErrorBinding;
                LinearLayout root;
                ActivityWebviewBinding activityWebviewBinding = viewBinding;
                if (activityWebviewBinding != null && (layoutLoadNetworkErrorBinding = activityWebviewBinding.webviewFailedLv) != null && (root = layoutLoadNetworkErrorBinding.getRoot()) != null) {
                    root.setVisibility(!isSuccess ? 0 : 8);
                }
                this.g.u1();
                if (!isSuccess) {
                    so5.a.d("H5 error in finish callback");
                    this.g.s1();
                }
                if (this.g.hashReport) {
                    return;
                }
                WebViewActivity webViewActivity = this.g;
                WebViewActivity.n1(webViewActivity, isSuccess, webViewActivity.apmFlagH5LoadMsg, webView2 != null ? webView2.getProgress() : -1, getLocalCacheInterceptor().e(), getLocalCacheInterceptor().f(), false, 32, null);
                this.g.hashReport = true;
            }

            @Override // defpackage.wz
            public boolean d(WebView webView2, String link) {
                if (link != null && StringsKt.S(link, "hiapp", false, 2, (Object) null)) {
                    return true;
                }
                so5.a.d("H5 error in onShouldOverrideUrlLoading callback, link=" + link);
                return super.d(webView2, link);
            }

            @Override // defpackage.wz
            public void onPageStarted(WebView view, String url, Bitmap favicon) {
                url.getClass();
                this.g.p1(view);
                super.onPageStarted(view, url, favicon);
            }

            /* JADX WARN: Multi-variable type inference failed */
            public void onReceivedError(WebView view, WebResourceRequest request, WebResourceError error) {
                super/*android.webkit.WebViewClient*/.onReceivedError(view, request, error);
                uv0.d(i.b(), kp2.b(), (CoroutineStart) null, new WebViewActivity$initWebView$appWebviewClient$1$onReceivedError$1(this.g, null), 2, (Object) null);
                if (error != null) {
                    this.g.apmFlagH5LoadMsg = error.getDescription().toString();
                }
                so5.a.d("H5 error in onReceivedError callback errorCode=" + (error != null ? Integer.valueOf(error.getErrorCode()) : null) + " errorDesc=" + ((Object) (error != null ? error.getDescription() : null)));
            }

            public void onReceivedHttpError(WebView view, WebResourceRequest request, WebResourceResponse errorResponse) {
                String path;
                super.onReceivedHttpError(view, request, errorResponse);
                if (request != null && !request.isForMainFrame()) {
                    Uri url = request.getUrl();
                    if (url == null || (path = url.getPath()) == null) {
                        path = "";
                    }
                    if (StringsKt.A(path, "/favicon.ico", false, 2, (Object) null)) {
                        so5.a.d("H5 error in onReceivedHttpError callback, WebViewActivity H5 failed favicon.ico 请求错误");
                        return;
                    }
                }
                uv0.d(i.b(), kp2.b(), (CoroutineStart) null, new WebViewActivity$initWebView$appWebviewClient$1$onReceivedHttpError$1(this.g, null), 2, (Object) null);
                so5 so5Var = so5.a;
                Integer numValueOf = errorResponse != null ? Integer.valueOf(errorResponse.getStatusCode()) : null;
                so5Var.d("H5 error in onReceivedHttpError callback, errorCode=" + numValueOf + " failingUrl=" + this.g.basicUrl);
            }

            @Override // defpackage.wz
            public boolean onRenderProcessGone(WebView view, RenderProcessGoneDetail detail) {
                so5 so5Var = so5.a;
                Boolean boolValueOf = detail != null ? Boolean.valueOf(ndc.a(detail)) : null;
                so5Var.d("[MicroH5] 渲染进程退出 是否崩溃=" + boolValueOf + " url=" + this.g.basicUrl);
                z0b.a.c("render_gone|" + this.g.basicUrl, "");
                WebView webView2 = this.g.webView;
                this.g.webView = null;
                if (webView2 != null) {
                    mdc mdcVar = mdc.a;
                    mdcVar.I(webView2);
                    mdcVar.e0(webView2);
                }
                if (this.g.isFinishing() || this.g.isDestroyed()) {
                    return true;
                }
                this.g.finish();
                return true;
            }
        };
        c cVar = new c(viewBinding, viewBinding.fullScreenContent, this.captureActivityResultLauncher, this.getContentActivityResultLauncher);
        this.wvcc = cVar;
        WebView webView2 = this.webView;
        String str = this.basicUrl;
        if (str == null) {
            str = "";
        }
        go6.l0(this, webView2, str, wzVar, cVar, Boolean.valueOf(booleanExtra));
        if (this.hashReport) {
            return;
        }
        String str2 = this.basicUrl;
        if (go6.p0(webView, str2 != null ? str2 : "")) {
            n1(this, true, null, 0, false, false, true, 28, null);
            this.hashReport = true;
        }
    }

    private final void j1(int overlayPx, boolean visible, float density) {
        if (Intrinsics.c(this.lastNotifiedH5KeyboardVisible, Boolean.valueOf(visible))) {
            return;
        }
        this.lastNotifiedH5KeyboardVisible = Boolean.valueOf(visible);
        ifc.B(this.webView, overlayPx, visible, density);
        so5.a.d("WebViewActivity: [notifyH5KeyboardIfVisibilityChanged: visible=" + visible + " overlayPx=" + overlayPx + "]");
    }

    /* JADX INFO: Access modifiers changed from: private */
    /* JADX WARN: Multi-variable type inference failed */
    public final String l1(String webviewUa) {
        return rbc.a.c(webviewUa, this);
    }

    private final void m1(boolean isSuccess, String msg, int loadProgress, boolean useLocalCache, boolean usePreloadLocalCache, boolean fromPool) {
        WebSettings settings;
        WebView webView = this.webView;
        uv0.d(i.b(), kp2.b(), (CoroutineStart) null, new WebViewActivity$reportApm$1(this, (webView == null || (settings = webView.getSettings()) == null) ? null : settings.getUserAgentString(), isSuccess, msg, loadProgress, useLocalCache, usePreloadLocalCache, fromPool, null), 2, (Object) null);
    }

    static /* synthetic */ void n1(WebViewActivity webViewActivity, boolean z, String str, int i, boolean z2, boolean z3, boolean z4, int i2, Object obj) {
        if ((i2 & 4) != 0) {
            i = 100;
        }
        webViewActivity.m1(z, str, i, (i2 & 8) != 0 ? false : z2, (i2 & 16) != 0 ? false : z3, (i2 & 32) != 0 ? false : z4);
    }

    /* JADX INFO: Access modifiers changed from: private */
    /* JADX WARN: Code duplicated, block: B:7:0x0013  */
    /* JADX WARN: Multi-variable type inference failed */
    public final Object o1(yy1 yy1Var) {
        WebViewActivity$reportApmWhenH5Error$1 webViewActivity$reportApmWhenH5Error$1;
        if (yy1Var instanceof WebViewActivity$reportApmWhenH5Error$1) {
            webViewActivity$reportApmWhenH5Error$1 = (WebViewActivity$reportApmWhenH5Error$1) yy1Var;
            int i = webViewActivity$reportApmWhenH5Error$1.label;
            if ((i & Integer.MIN_VALUE) != 0) {
                webViewActivity$reportApmWhenH5Error$1.label = i - Integer.MIN_VALUE;
            } else {
                webViewActivity$reportApmWhenH5Error$1 = new WebViewActivity$reportApmWhenH5Error$1(this, yy1Var);
            }
        } else {
            webViewActivity$reportApmWhenH5Error$1 = new WebViewActivity$reportApmWhenH5Error$1(this, yy1Var);
        }
        Object objF = webViewActivity$reportApmWhenH5Error$1.result;
        Object objF2 = kotlin.coroutines.intrinsics.a.f();
        int i2 = webViewActivity$reportApmWhenH5Error$1.label;
        if (i2 == 0) {
            f.b(objF);
            NetDiagnosisUtils netDiagnosisUtils = NetDiagnosisUtils.a;
            webViewActivity$reportApmWhenH5Error$1.label = 1;
            objF = netDiagnosisUtils.f(this, webViewActivity$reportApmWhenH5Error$1);
            if (objF == objF2) {
                return objF2;
            }
        } else {
            if (i2 != 1) {
                v98.a("call to 'resume' before 'invoke' with coroutine");
                return null;
            }
            f.b(objF);
        }
        String str = (String) objF;
        if ((StringsKt.k0(str) ? null : str) != null) {
            so5.a.d("NetCheckInfo h5:" + str);
        }
        return Unit.a;
    }

    /* JADX INFO: Access modifiers changed from: private */
    public final void p1(WebView source) {
        if (source != this.webView) {
            return;
        }
        Object tag = source != null ? source.getTag(t49.y) : null;
        AppWebViewJsBridge appWebViewJsBridge = tag instanceof AppWebViewJsBridge ? (AppWebViewJsBridge) tag : null;
        if (appWebViewJsBridge != null) {
            appWebViewJsBridge.c0();
        }
        this.floatingWidgetFromPage = 0;
        FloatingWidgetHost floatingWidgetHost = this.floatingWidgetHost;
        if (floatingWidgetHost != null) {
            floatingWidgetHost.w0(WidgetScene.NONE);
        }
    }

    /* JADX WARN: Multi-variable type inference failed */
    private final void r1(ActivityWebviewBinding viewBinding) {
        getWindow().setSoftInputMode(50);
        final FrameLayout frameLayout = viewBinding.webViewContent;
        frameLayout.getClass();
        mb5 mb5Var = new mb5(this);
        this.keyboardProvider = mb5Var;
        mb5Var.h(new rs3() { // from class: kcc
            public final Object invoke(Object obj, Object obj2, Object obj3, Object obj4) {
                return WebViewActivity.E0(this.a, frameLayout, ((Integer) obj).intValue(), ((Integer) obj2).intValue(), ((Boolean) obj3).booleanValue(), ((Boolean) obj4).booleanValue());
            }
        });
        mb5 mb5Var2 = this.keyboardProvider;
        if (mb5Var2 != null) {
            mb5.l(mb5Var2, (View) null, 1, (Object) null);
        }
    }

    /* JADX INFO: Access modifiers changed from: private */
    public final void s1() {
        uv0.d(LifecycleOwnerKt.getLifecycleScope(this), (CoroutineContext) null, (CoroutineStart) null, new WebViewActivity$tryReload$1(this, null), 3, (Object) null);
    }

    private final void t1() {
        ActivityWebviewBinding viewBinding = getViewBinding();
        if (viewBinding == null) {
            return;
        }
        FrameLayout frameLayout = viewBinding.webViewContentFl;
        frameLayout.getClass();
        if (frameLayout.getWidth() == 0 || frameLayout.getHeight() == 0) {
            return;
        }
        View rootView = frameLayout.getRootView();
        WindowInsetsCompat rootWindowInsets = ViewCompat.getRootWindowInsets(frameLayout);
        Insets insets = rootWindowInsets != null ? rootWindowInsets.getInsets(WindowInsetsCompat.Type.systemBars() | WindowInsetsCompat.Type.displayCutout()) : null;
        int[] iArr = new int[2];
        rootView.getClass();
        rootView.getLocationInWindow(iArr);
        int[] iArr2 = new int[2];
        frameLayout.getLocationInWindow(iArr2);
        int iK = e.k((iArr[0] + (insets != null ? insets.left : 0)) - iArr2[0], 0, frameLayout.getWidth());
        int iK2 = e.k((iArr[1] + (insets != null ? insets.top : 0)) - iArr2[1], 0, frameLayout.getHeight());
        int iK3 = e.k((((iArr2[0] + frameLayout.getWidth()) - iArr[0]) - rootView.getWidth()) + (insets != null ? insets.right : 0), 0, frameLayout.getWidth() - iK);
        int iK4 = e.k((((iArr2[1] + frameLayout.getHeight()) - iArr[1]) - rootView.getHeight()) + Math.max(this.widgetKeyboardInset, insets != null ? insets.bottom : 0), 0, frameLayout.getHeight() - iK2);
        FrameLayout frameLayout2 = viewBinding.floatingWidgetLayer;
        frameLayout2.getClass();
        ViewGroup.LayoutParams layoutParams = frameLayout2.getLayoutParams();
        layoutParams.getClass();
        FrameLayout.LayoutParams layoutParams2 = (FrameLayout.LayoutParams) layoutParams;
        boolean z = (layoutParams2.leftMargin == iK && layoutParams2.rightMargin == iK3) ? false : true;
        boolean z2 = (layoutParams2.topMargin == iK2 && layoutParams2.bottomMargin == iK4) ? false : true;
        if (z || z2) {
            layoutParams2.setMargins(iK, iK2, iK3, iK4);
            frameLayout2.setLayoutParams(layoutParams2);
        }
    }

    /* JADX INFO: Access modifiers changed from: private */
    /* JADX WARN: Code duplicated, block: B:12:0x0028  */
    public final void u1() {
        FloatingWidgetHost floatingWidgetHost;
        boolean z;
        ActivityWebviewBinding viewBinding = getViewBinding();
        if (viewBinding == null || (floatingWidgetHost = this.floatingWidgetHost) == null) {
            return;
        }
        FrameLayout frameLayout = viewBinding.fullScreenContent;
        frameLayout.getClass();
        if (frameLayout.getVisibility() == 0) {
            z = true;
        } else {
            LinearLayout root = viewBinding.webviewFailedLv.getRoot();
            root.getClass();
            if (root.getVisibility() == 0) {
                z = true;
            } else {
                z = false;
            }
        }
        floatingWidgetHost.v0(z);
    }

    public final String e1(String url) {
        url.getClass();
        if (url.length() <= 0) {
            return "";
        }
        if (!StringsKt.Y(url, "http", false, 2, (Object) null) && !StringsKt.Y(url, "https", false, 2, (Object) null)) {
            return url;
        }
        String host = Uri.parse(url).getHost();
        return host != null ? host : "";
    }

    protected SystemBarCompat.b getStatusBarConfig() {
        String str = this.statusBarColorValue;
        return new SystemBarCompat.f(str == null || str.length() == 0, true, new SystemBarCompat.d(v49.Tr0, (SystemBarCompat.FitsMode) null, 2, (DefaultConstructorMarker) null), (SystemBarCompat.d) null, 0, 24, (DefaultConstructorMarker) null);
    }

    /* JADX INFO: Access modifiers changed from: protected */
    /* JADX WARN: Multi-variable type inference failed */
    /* JADX WARN: Type inference failed for: r11v0, types: [android.app.Activity, android.content.Context, com.common.base.widget.activity.BaseActivity, com.web.WebViewActivity] */
    /* JADX WARN: Type inference failed for: r3v1, types: [com.web.WebViewActivity] */
    /* JADX WARN: Type inference failed for: r3v2, types: [androidx.activity.ComponentActivity, androidx.lifecycle.LifecycleOwner, com.common.base.widget.activity.BaseMixToolbarVBActivity, com.web.WebViewActivity] */
    /* JADX WARN: Type inference failed for: r3v3, types: [android.app.Activity] */
    /* JADX WARN: Type inference failed for: r3v5 */
    /* JADX WARN: Type inference failed for: r3v6 */
    /* JADX WARN: Type inference failed for: r3v7 */
    /* JADX INFO: renamed from: k1, reason: merged with bridge method [inline-methods] */
    public void onViewBindingCreated(ActivityWebviewBinding viewBinding, Bundle savedInstanceState) {
        String str;
        final ?? r3;
        WebView webView;
        viewBinding.getClass();
        if (go6.I(this.basicUrl) && go6.q0(this.basicUrl, this.isFullPage)) {
            go6.D(this, this.basicUrl, this.isFullPage);
            viewBinding.statusBar.setBackgroundColor(go6.h0(this.basicUrl));
        }
        WebView webViewV = go6.v(this, this.basicUrl, new Function1() { // from class: hcc
            public final Object invoke(Object obj) {
                return WebViewActivity.L0(this.a, (String) obj);
            }
        });
        this.webView = webViewV;
        Context context = webViewV != null ? webViewV.getContext() : null;
        MutableContextWrapper mutableContextWrapper = context instanceof MutableContextWrapper ? (MutableContextWrapper) context : null;
        if (mutableContextWrapper != null) {
            mutableContextWrapper.setBaseContext(this);
        }
        WebView webView2 = this.webView;
        if (webView2 != null) {
            WebSettings settings = webView2.getSettings();
            settings.getClass();
            settings.setMediaPlaybackRequiresUserGesture(false);
        } else {
            webView2 = null;
        }
        this.webView = webView2;
        if (webView2 == null || (str = this.basicUrl) == null || str.length() == 0) {
            finish();
            so5.a.d("WebViewActivity#onViewBindingCreated WebView is null. url=" + this.basicUrl);
            pj3.a(zi3.a).recordException(new Error("WebViewIsNull,url=" + this.basicUrl));
            return;
        }
        if (go6.I(this.basicUrl)) {
            Object parent = viewBinding.webViewContent.getParent();
            parent.getClass();
            ?? r4 = this;
            go6.m(r4, viewBinding.getRoot(), viewBinding.statusBar, (View) parent, viewBinding.webViewContent, this.basicUrl, this.isFullPage, f1());
            r3 = r4;
        } else {
            ?? r5 = this;
            LibxFrameLayout libxFrameLayout = viewBinding.statusBar;
            Integer numS = go6.S(r5.statusBarColorValue);
            libxFrameLayout.setBackgroundColor(numS != null ? numS.intValue() : -1);
            Integer numF1 = r5.f1();
            r3 = r5;
            if (numF1 != null) {
                int iIntValue = numF1.intValue();
                viewBinding.getRoot().setBackgroundColor(iIntValue);
                Object parent2 = viewBinding.webViewContent.getParent();
                View view = parent2 instanceof View ? (View) parent2 : null;
                if (view != null) {
                    view.setBackgroundColor(iIntValue);
                }
                viewBinding.webViewContent.setBackgroundColor(iIntValue);
                r3 = r5;
            }
        }
        r3.h1(viewBinding);
        r3.i1(viewBinding);
        LibxToolbar toolbar = r3.getToolbar();
        String str2 = r3.basicUrl;
        if (str2 == null) {
            str2 = "";
        }
        ykb.a(toolbar, ifc.r(str2));
        LibxToolbar toolbar2 = r3.getToolbar();
        if (toolbar2 != null) {
            toolbar2.setVisibility(!r3.isFullPage ? 0 : 8);
        }
        View view2 = viewBinding.titleBarDivider;
        view2.getClass();
        view2.setVisibility(r3.isFullPage ? 8 : 0);
        if (savedInstanceState != null && (webView = r3.webView) != null) {
            webView.restoreState(savedInstanceState);
        }
        BackPressExt.e((ComponentActivity) r3, (LifecycleOwner) r3, new Function0() { // from class: icc
            public final Object invoke() {
                return WebViewActivity.G0(this.a);
            }
        });
        r3.r1(viewBinding);
    }

    @f5b
    public final void onBindPhonePopupResult(sq0 event) {
        event.getClass();
        ifc.A(this.webView, event.getScene(), event.getAction());
    }

    /* JADX WARN: Multi-variable type inference failed */
    protected void onCreate(Bundle savedInstanceState) {
        wn6.a.f("Activity onCreate");
        String stringExtra = getIntent().getStringExtra("url");
        this.basicUrl = stringExtra;
        String strH = wh5.a.h(stringExtra);
        this.basicUrl = strH;
        so5.a.d("打开网页 WebViewActivity#onCreate url=" + strH);
        try {
            Uri uri = Uri.parse(this.basicUrl);
            String queryParameter = uri.getQueryParameter("fullPage");
            if (queryParameter != null && queryParameter.length() != 0) {
                this.isFullPage = Boolean.parseBoolean(queryParameter);
            }
            this.statusBarColorValue = uri.getQueryParameter("statusBarColor");
        } catch (Throwable th) {
            CommonLog.INSTANCE.e("safeThrowable", th);
        }
        if (go6.I(this.basicUrl)) {
            go6.k(this, this.basicUrl, this.isFullPage, f1());
        } else {
            Integer numF1 = f1();
            if (numF1 != null) {
                int iIntValue = numF1.intValue();
                getWindow().setBackgroundDrawable(new ColorDrawable(iIntValue));
                getWindow().getDecorView().setBackgroundColor(iIntValue);
            }
        }
        super.onCreate(savedInstanceState);
        this.isOnUnityPage = usb.a.j(this);
    }

    /* JADX WARN: Type inference failed for: r2v0 */
    /* JADX WARN: Type inference failed for: r2v1, types: [android.app.Activity, com.common.base.widget.activity.BaseMixToolbarVBActivity, com.web.WebViewActivity] */
    /* JADX WARN: Type inference failed for: r2v6 */
    protected void onDestroy() {
        ?? r2;
        WebViewActivity webViewActivity;
        p1(this.webView);
        FloatingWidgetHost floatingWidgetHost = this.floatingWidgetHost;
        if (floatingWidgetHost != null) {
            floatingWidgetHost.Z();
        }
        this.floatingWidgetHost = null;
        if (this.hashReport) {
            r2 = this;
        } else {
            if (this.basicUrl != null) {
                WebView webView = this.webView;
                WebViewActivity webViewActivity2 = this;
                n1(webViewActivity2, false, "cancel", webView != null ? webView.getProgress() : -1, false, false, false, 56, null);
                webViewActivity = webViewActivity2;
            } else {
                webViewActivity = this;
            }
            webViewActivity.hashReport = true;
            r2 = webViewActivity;
        }
        String str = r2.basicUrl;
        WebView webView2 = r2.webView;
        r2.webView = null;
        if (go6.I(str) && go6.q0(r2.basicUrl, r2.isFullPage)) {
            go6.c0(r2);
        }
        mb5 mb5Var = r2.keyboardProvider;
        if (mb5Var != null) {
            mb5Var.m();
        }
        r2.keyboardProvider = null;
        go6.b0(webView2, str);
        super.onDestroy();
        LanguageUtils.c();
    }

    @f5b
    public final void onKickOutEvent(KickOutEvent kickOutEvent) {
        finish();
    }

    @f5b
    public final void onLivenessResultEvent(LivenessResultEvent event) {
        event.getClass();
        if (event.isSenderEqualTo(getPageTag())) {
            JsonBuilder jsonBuilder = new JsonBuilder();
            jsonBuilder.appendCollectionString("imageList", event.getFidList());
            String string = jsonBuilder.toString();
            go5.a.d("WebView onLivenessResultEvent,curPageTag=" + getPageTag() + ",detail=" + string);
            ifc.i(this.webView, string, "liveness_auth_h5");
        }
    }

    /* JADX WARN: Multi-variable type inference failed */
    public void onMenuItemClick(MenuItem item) {
        item.getClass();
        if (z1c.c(new Object[]{this.webView})) {
            WebView webView = this.webView;
            String url = webView != null ? webView.getUrl() : null;
            if (z1c.f(url)) {
                return;
            }
            int itemId = item.getItemId();
            if (itemId == v49.kA) {
                xf5.c(this.webView);
            } else if (itemId == v49.iA) {
                ToolBoxKt.copyTextToClipboard(url);
            } else if (itemId == v49.jA) {
                vec.a(this, url);
            }
        }
    }

    public void onNavigationClick() {
        WebView webView;
        if (z1c.k(this.webView) || (webView = this.webView) == null || !webView.canGoBack()) {
            super/*com.common.base.widget.activity.BaseActivity*/.onNavigationClick();
            return;
        }
        WebView webView2 = this.webView;
        if (webView2 != null) {
            webView2.goBack();
        }
    }

    @f5b
    public final void onPhoneAreaCodeSelected(mm8 event) {
        event.getClass();
        ifc.C(this.webView, event.a());
    }

    protected void onResume() {
        super/*com.common.base.widget.activity.BaseActivity*/.onResume();
        com.voicemaker.main.award.a.a.b(this, true);
    }

    protected void onSaveInstanceState(Bundle outState) {
        outState.getClass();
        WebView webView = this.webView;
        if (webView != null) {
            webView.saveState(outState);
        }
    }

    @f5b
    public final void onSelectPersonResult(SelectPersonEvent event) {
        event.getClass();
        JsonBuilder jsonBuilder = new JsonBuilder();
        jsonBuilder.append("uid", event.getUid());
        jsonBuilder.append("name", event.getName());
        jsonBuilder.append("fid", event.getAvatarFid());
        so5.a.d("select person = " + jsonBuilder);
        ifc.i(this.webView, jsonBuilder.toString(), "selected_person_h5");
    }

    /* JADX WARN: Multi-variable type inference failed */
    protected void onStop() {
        super/*androidx.appcompat.app.AppCompatActivity*/.onStop();
        if (isFinishing()) {
            mb5 mb5Var = this.keyboardProvider;
            if (mb5Var != null) {
                mb5Var.m();
            }
            this.keyboardProvider = null;
        }
    }

    @f5b
    public final void onUnityFinishEvent(ksb event) {
        event.getClass();
        ifc.i(this.webView, "{}", "kingsExpiditonExit");
    }

    @f5b
    public final void onUnityStartEvent(ftb event) {
        event.getClass();
        if (this.isOnUnityPage) {
            finish();
        }
    }

    protected boolean playLottieAnim() {
        return false;
    }

    /* JADX WARN: Multi-variable type inference failed */
    public final boolean q1(WebView source, WidgetScene scene, int fromPage) {
        WebViewActivity webViewActivity;
        source.getClass();
        scene.getClass();
        if (source != this.webView || isFinishing() || isDestroyed()) {
            return false;
        }
        WidgetScene widgetScene = WidgetScene.TASK;
        if (scene != widgetScene && scene != WidgetScene.NONE) {
            return false;
        }
        this.floatingWidgetFromPage = fromPage;
        if (this.floatingWidgetHost == null && scene == widgetScene) {
            ActivityWebviewBinding viewBinding = getViewBinding();
            if (viewBinding == null) {
                return false;
            }
            FrameLayout frameLayout = viewBinding.floatingWidgetLayer;
            frameLayout.getClass();
            WebViewActivity webViewActivity2 = this;
            webViewActivity2.floatingWidgetHost = new FloatingWidgetHost(webViewActivity2, frameLayout, (LifecycleOwner) null, WidgetScene.NONE, (com.voicemaker.main.taskfloatview.a) null, new Function0() { // from class: ncc
                public final Object invoke() {
                    return Integer.valueOf(WebViewActivity.J0(this.a));
                }
            }, 20, (DefaultConstructorMarker) null);
            webViewActivity2.u1();
            webViewActivity = webViewActivity2;
        } else {
            webViewActivity = this;
        }
        FloatingWidgetHost floatingWidgetHost = webViewActivity.floatingWidgetHost;
        if (floatingWidgetHost == null) {
            return true;
        }
        floatingWidgetHost.w0(scene);
        return true;
    }

    /* JADX WARN: Multi-variable type inference failed */
    public void setContentView(View view) {
        super/*androidx.appcompat.app.AppCompatActivity*/.setContentView(view);
        if (go6.I(this.basicUrl) && go6.q0(this.basicUrl, this.isFullPage)) {
            go6.D(this, this.basicUrl, this.isFullPage);
        }
    }

    /* JADX WARN: Multi-variable type inference failed */
    protected void setupSystemStatusBar() {
        super/*com.common.base.widget.activity.BaseActivity*/.setupSystemStatusBar();
        if (go6.I(this.basicUrl) && go6.q0(this.basicUrl, this.isFullPage)) {
            go6.D(this, this.basicUrl, this.isFullPage);
        }
    }
}
