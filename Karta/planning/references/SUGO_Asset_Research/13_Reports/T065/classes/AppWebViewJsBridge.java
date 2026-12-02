package com.web;

import android.app.Activity;
import android.graphics.Bitmap;
import android.graphics.BitmapFactory;
import android.net.Uri;
import android.os.Handler;
import android.os.Looper;
import android.util.Base64;
import android.webkit.JavascriptInterface;
import android.webkit.ValueCallback;
import android.webkit.WebView;
import androidx.activity.result.ActivityResultLauncher;
import androidx.fragment.app.Fragment;
import androidx.fragment.app.FragmentActivity;
import androidx.fragment.app.FragmentManager;
import androidx.lifecycle.LifecycleOwner;
import androidx.lifecycle.LifecycleOwnerKt;
import com.biz.audio.core.PTRoomService;
import com.biz.audio.giftpanel.event.DisplayGiftPanelEven;
import com.biz.audio.share.ShareRouter;
import com.biz.audio.share.ShareType;
import com.biz.audio.toppanel.ui.roomMember.ShowPTDialogRoomMembersDescrEvent;
import com.biz.feed.ActivityFeedStart;
import com.biz.feed.model.FeedTopicInfo;
import com.biz.setting.config.SettingMeMkv;
import com.biz.user.data.service.MeExtendMkv;
import com.biz.user.data.service.MeUserService;
import com.common.base.event.BaseEvent;
import com.common.base.sys.app.AppInfoUtils;
import com.common.base.widget.activity.BaseActivity;
import com.common.base.widget.toast.ToastUtil;
import com.recharge.RechargeObserver;
import com.recharge.SpinsFirstRechargeV2Dialog;
import com.select.model.MediaVideoInterceptBean;
import com.share.ShareConfirmDialog;
import com.share.model.ActivityInfo;
import com.share.model.FamilyInfo;
import com.share.model.GiftCollectShareMsgInfo;
import com.share.model.PtActivityInfo;
import com.share.model.ShareFeedMsgInfo;
import com.share.model.ShareInviteInfo;
import com.share.model.ShareMediaType;
import com.share.model.ShareModel;
import com.share.model.SharePlatform;
import com.share.model.ShareProfileMsgInfo;
import com.share.social.ShareSource;
import com.share.social.ShareWebViewService;
import com.share.ui.ShareToGroupActivity;
import com.sobot.network.http.model.SobotProgress;
import com.softsugar.stmobile.STAvatarParams;
import com.voicemaker.MimiApplication;
import com.voicemaker.chat.biz.utils.ChatUtils;
import com.voicemaker.chat.group.action.SendMsgAction;
import com.voicemaker.chat.model.MediaVideoInfo;
import com.voicemaker.main.conv.widget.DisMissWebDialogEvent;
import com.voicemaker.main.equipment.dialog.EffectCarShowDialog;
import com.voicemaker.main.equipment.dialog.PreviewAvatarDialog;
import com.voicemaker.main.taskfloatview.WidgetScene;
import com.voicemaker.protobuf.PbCommon;
import com.voicemaker.protobuf.PbServiceClient;
import com.voicemaker.protobuf.PbServiceGift;
import com.voicemaker.protobuf.PbServiceUser;
import com.web.AppWebViewJsBridge;
import defpackage.da4;
import defpackage.dia;
import defpackage.dl4;
import defpackage.el4;
import defpackage.fc4;
import defpackage.gn5;
import defpackage.in5;
import defpackage.k5;
import defpackage.l45;
import defpackage.nc5;
import defpackage.o5;
import defpackage.p1b;
import defpackage.sha;
import defpackage.wha;
import defpackage.x2b;
import defpackage.yha;
import java.util.ArrayList;
import java.util.Collection;
import java.util.Iterator;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;
import kotlin.Metadata;
import kotlin.Unit;
import kotlin.collections.CollectionsKt;
import kotlin.coroutines.CoroutineContext;
import kotlin.coroutines.intrinsics.a;
import kotlin.coroutines.jvm.internal.SuspendLambda;
import kotlin.f;
import kotlin.jvm.functions.Function0;
import kotlin.jvm.functions.Function1;
import kotlin.jvm.functions.Function2;
import kotlin.jvm.internal.DefaultConstructorMarker;
import kotlin.jvm.internal.Intrinsics;
import kotlin.jvm.internal.Ref;
import kotlin.text.StringsKt;
import kotlinx.coroutines.CoroutineStart;
import kotlinx.coroutines.i;
import libx.android.common.CommonLog;
import libx.android.common.DeviceInfoKt;
import libx.android.common.JsonBuilder;
import libx.android.common.JsonWrapper;
import libx.android.common.NetStatKt;
import libx.android.common.ToolBoxKt;
import libx.android.common.log.LibxBasicLog;
import libx.android.common.time.TimeUtilsKt;
import org.json.JSONObject;
import proto.event.Event;
import proto.group.GroupBase$GroupBaseInfo;
import proto.party.PartySeat;

/* JADX INFO: loaded from: C:\Users\TAWAB\Documents\Devs\Lego\SUGO_Asset_Research\tools\reference-dex\classes5.dex */
@Metadata(d1 = {"\u0000f\n\u0002\u0018\u0002\n\u0002\u0018\u0002\n\u0002\u0018\u0002\n\u0000\n\u0002\u0018\u0002\n\u0002\b\u0003\n\u0002\u0010\u000e\n\u0000\n\u0002\u0010\u000b\n\u0002\b\u0003\n\u0002\u0010\u0002\n\u0002\b\u0002\n\u0002\u0018\u0002\n\u0002\b\u0003\n\u0002\u0010\t\n\u0000\n\u0002\u0018\u0002\n\u0002\b\b\n\u0002\u0010 \n\u0002\u0018\u0002\n\u0002\b\f\n\u0002\u0018\u0002\n\u0002\b\u0006\n\u0002\u0010$\n\u0002\b\u0002\n\u0002\u0018\u0002\n\u0002\b3\u0018\u0000 g2\u00020\u0001:\u0003hijB\u001b\u0012\u0006\u0010\u0003\u001a\u00020\u0002\u0012\n\b\u0002\u0010\u0005\u001a\u0004\u0018\u00010\u0004¢\u0006\u0004\b\u0006\u0010\u0007J\u0017\u0010\u000b\u001a\u00020\n2\u0006\u0010\t\u001a\u00020\bH\u0002¢\u0006\u0004\b\u000b\u0010\fJ\u0019\u0010\u000f\u001a\u00020\u000e2\b\u0010\r\u001a\u0004\u0018\u00010\bH\u0002¢\u0006\u0004\b\u000f\u0010\u0010J\u0017\u0010\u0013\u001a\u00020\u000e2\u0006\u0010\u0012\u001a\u00020\u0011H\u0002¢\u0006\u0004\b\u0013\u0010\u0014J\u001f\u0010\u0019\u001a\u00020\u000e2\u0006\u0010\u0016\u001a\u00020\u00152\u0006\u0010\u0018\u001a\u00020\u0017H\u0002¢\u0006\u0004\b\u0019\u0010\u001aJ!\u0010\u001c\u001a\u00020\u000e2\u0006\u0010\u0018\u001a\u00020\u00172\b\b\u0002\u0010\u001b\u001a\u00020\nH\u0002¢\u0006\u0004\b\u001c\u0010\u001dJ!\u0010\u001e\u001a\u00020\u000e2\u0006\u0010\u0018\u001a\u00020\u00172\b\b\u0002\u0010\u001b\u001a\u00020\nH\u0002¢\u0006\u0004\b\u001e\u0010\u001dJ\u0017\u0010\u001f\u001a\u00020\u000e2\u0006\u0010\u0012\u001a\u00020\u0011H\u0002¢\u0006\u0004\b\u001f\u0010\u0014J)\u0010#\u001a\u00020\u000e2\u0006\u0010\u0012\u001a\u00020\u00112\u0010\b\u0002\u0010\"\u001a\n\u0012\u0004\u0012\u00020!\u0018\u00010 H\u0002¢\u0006\u0004\b#\u0010$J\u0017\u0010%\u001a\u00020\u000e2\u0006\u0010\u0012\u001a\u00020\u0011H\u0002¢\u0006\u0004\b%\u0010\u0014J\u0017\u0010&\u001a\u00020\u000e2\u0006\u0010\u0012\u001a\u00020\u0011H\u0002¢\u0006\u0004\b&\u0010\u0014J\u0019\u0010(\u001a\u00020\u000e2\b\u0010'\u001a\u0004\u0018\u00010\bH\u0002¢\u0006\u0004\b(\u0010\u0010J\u000f\u0010)\u001a\u00020\u000eH\u0000¢\u0006\u0004\b)\u0010*J\u0017\u0010,\u001a\u00020\u000e2\b\u0010+\u001a\u0004\u0018\u00010\u0004¢\u0006\u0004\b,\u0010-J!\u00100\u001a\u00020\u000e2\b\u0010/\u001a\u0004\u0018\u00010.2\u0006\u0010\t\u001a\u00020\bH\u0016¢\u0006\u0004\b0\u00101J\u0017\u00103\u001a\u00020\u000e2\u0006\u00102\u001a\u00020\u0001H\u0016¢\u0006\u0004\b3\u00104J\u001b\u00106\u001a\u000e\u0012\u0004\u0012\u00020\b\u0012\u0004\u0012\u00020\b05H\u0016¢\u0006\u0004\b6\u00107J\u0017\u0010:\u001a\u00020\u000e2\u0006\u00109\u001a\u000208H\u0016¢\u0006\u0004\b:\u0010;J\u000f\u0010<\u001a\u00020\u000eH\u0016¢\u0006\u0004\b<\u0010*J!\u0010>\u001a\u00020\u000e2\b\u0010/\u001a\u0004\u0018\u00010.2\u0006\u0010=\u001a\u00020\nH\u0016¢\u0006\u0004\b>\u0010?J\u0015\u0010@\u001a\b\u0012\u0004\u0012\u00020\b0 H\u0016¢\u0006\u0004\b@\u0010AJ\u000f\u0010B\u001a\u00020\u000eH\u0007¢\u0006\u0004\bB\u0010*J\u0019\u0010C\u001a\u00020\u000e2\b\u0010'\u001a\u0004\u0018\u00010\bH\u0007¢\u0006\u0004\bC\u0010\u0010J\u0019\u0010E\u001a\u00020\u000e2\b\u0010D\u001a\u0004\u0018\u00010\bH\u0007¢\u0006\u0004\bE\u0010\u0010J\u0019\u0010F\u001a\u00020\u000e2\b\u0010'\u001a\u0004\u0018\u00010\bH\u0007¢\u0006\u0004\bF\u0010\u0010J\u000f\u0010G\u001a\u00020\u000eH\u0007¢\u0006\u0004\bG\u0010*J\u0019\u0010H\u001a\u00020\u000e2\b\u0010'\u001a\u0004\u0018\u00010\bH\u0007¢\u0006\u0004\bH\u0010\u0010J\u000f\u0010I\u001a\u00020\u000eH\u0007¢\u0006\u0004\bI\u0010*J\u000f\u0010J\u001a\u00020\u000eH\u0007¢\u0006\u0004\bJ\u0010*J\u000f\u0010K\u001a\u00020\u000eH\u0007¢\u0006\u0004\bK\u0010*J\u0019\u0010L\u001a\u00020\u000e2\b\u0010'\u001a\u0004\u0018\u00010\bH\u0007¢\u0006\u0004\bL\u0010\u0010J\u0019\u0010M\u001a\u00020\u000e2\b\u0010'\u001a\u0004\u0018\u00010\bH\u0007¢\u0006\u0004\bM\u0010\u0010J\u0019\u0010N\u001a\u00020\u000e2\b\u0010'\u001a\u0004\u0018\u00010\bH\u0007¢\u0006\u0004\bN\u0010\u0010J\u0019\u0010O\u001a\u00020\u000e2\b\u0010'\u001a\u0004\u0018\u00010\bH\u0007¢\u0006\u0004\bO\u0010\u0010J\u0019\u0010P\u001a\u00020\u000e2\b\u0010'\u001a\u0004\u0018\u00010\bH\u0007¢\u0006\u0004\bP\u0010\u0010J\u000f\u0010Q\u001a\u00020\u000eH\u0007¢\u0006\u0004\bQ\u0010*J\u0019\u0010R\u001a\u00020\u000e2\b\u0010'\u001a\u0004\u0018\u00010\bH\u0007¢\u0006\u0004\bR\u0010\u0010J\u000f\u0010S\u001a\u00020\u000eH\u0007¢\u0006\u0004\bS\u0010*J\u000f\u0010T\u001a\u00020\u000eH\u0007¢\u0006\u0004\bT\u0010*J\u0019\u0010V\u001a\u00020\u000e2\b\u0010U\u001a\u0004\u0018\u00010\bH\u0007¢\u0006\u0004\bV\u0010\u0010J\u0017\u0010W\u001a\u00020\u000e2\u0006\u0010'\u001a\u00020\bH\u0007¢\u0006\u0004\bW\u0010\u0010J\u0017\u0010X\u001a\u00020\u000e2\u0006\u0010'\u001a\u00020\bH\u0007¢\u0006\u0004\bX\u0010\u0010J\u0017\u0010Y\u001a\u00020\u000e2\u0006\u0010'\u001a\u00020\bH\u0007¢\u0006\u0004\bY\u0010\u0010J\u000f\u0010Z\u001a\u00020\u000eH\u0007¢\u0006\u0004\bZ\u0010*J\u0019\u0010[\u001a\u00020\u000e2\b\u0010'\u001a\u0004\u0018\u00010\bH\u0007¢\u0006\u0004\b[\u0010\u0010J\u0019\u0010\\\u001a\u00020\u000e2\b\u0010'\u001a\u0004\u0018\u00010\bH\u0007¢\u0006\u0004\b\\\u0010\u0010J\u0019\u0010]\u001a\u00020\u000e2\b\u0010'\u001a\u0004\u0018\u00010\bH\u0007¢\u0006\u0004\b]\u0010\u0010R\u0017\u0010\u0003\u001a\u00020\u00028\u0006¢\u0006\f\n\u0004\b^\u0010_\u001a\u0004\b`\u0010aR\u0018\u0010\u0005\u001a\u0004\u0018\u00010\u00048\u0002@\u0002X\u0082\u000e¢\u0006\u0006\n\u0004\bb\u0010cR\u0016\u0010f\u001a\u00020\u00158\u0002@\u0002X\u0082\u000e¢\u0006\u0006\n\u0004\bd\u0010e¨\u0006k"}, d2 = {"Lcom/web/AppWebViewJsBridge;", "Lbr;", "Landroid/webkit/WebView;", "webview", "Lyz;", "appWebviewJsBridgeCallback", "<init>", "(Landroid/webkit/WebView;Lyz;)V", "", "link", "", "d0", "(Ljava/lang/String;)Z", "msg", "", "u0", "(Ljava/lang/String;)V", "Llibx/android/common/JsonWrapper;", "jsonWrapper", "y0", "(Llibx/android/common/JsonWrapper;)V", "", "groupId", "Lcom/share/model/ActivityInfo;", "activityInfo", "w0", "(JLcom/share/model/ActivityInfo;)V", "isCardType", "n0", "(Lcom/share/model/ActivityInfo;Z)V", "l0", "g0", "", "Lyha;", "shareOptionList", "e0", "(Llibx/android/common/JsonWrapper;Ljava/util/List;)V", "j0", "h0", "json", "x0", "c0", "()V", "callback", "A0", "(Lyz;)V", "Landroid/app/Activity;", "activity", "h", "(Landroid/app/Activity;Ljava/lang/String;)V", "appJsBridge", "j", "(Lbr;)V", "", "k", "()Ljava/util/Map;", "Llibx/android/common/JsonBuilder;", "resultJson", "l", "(Llibx/android/common/JsonBuilder;)V", "n", "disableSleep", "o", "(Landroid/app/Activity;Z)V", "p", "()Ljava/util/List;", "h5_obtainPhonePrefix", "h5_setFloatingWidget", "params", "receiveDataFromUnity", "h5_internalShare", "h5_showFreeSpinsRecharge", "h5_previewEffect", "h5_giftPanel", "h5_refreshPage", "h5_joinMemberPanel", "h5_eventReport", "h5_firebase_tracking", "h5_share", "h5_share_sugo", "h5_share_sugo_outside", "h5_auto_seatdown", "h5_share_sugo_agency", "h5_review", "h5_dialog_exit", "content", "h5_native_toast", "h5_memory_handle", "h5_share_activityImage", "h5_send_activityImage_im", "h5_share_channel", "h5_getPermission", "h5_requestPermission", "h5_micro_ready", "b", "Landroid/webkit/WebView;", "getWebview", "()Landroid/webkit/WebView;", "c", "Lyz;", "d", "J", "floatingWidgetPageVersion", "e", "a", "CloseWebViewDialog", "H5RefreshPageEvent", "voicemaker-apk:sugo_v2.52.0.2_sugo_GPVoicemakerrelease"}, k = 1, mv = {2, 4, 0}, xi = STAvatarParams.ST_AVATAR_CTRL_JAW_POINT_LENGTH)
public final class AppWebViewJsBridge extends br {

    /* JADX INFO: renamed from: b, reason: from kotlin metadata */
    private final WebView webview;

    /* JADX INFO: renamed from: c, reason: from kotlin metadata */
    private volatile yz appWebviewJsBridgeCallback;

    /* JADX INFO: renamed from: d, reason: from kotlin metadata */
    private volatile long floatingWidgetPageVersion;

    @Metadata(k = 3, mv = {2, 4, 0}, xi = STAvatarParams.ST_AVATAR_CTRL_JAW_POINT_LENGTH)
    public static final /* synthetic */ class b {
        public static final /* synthetic */ int[] a;

        static {
            int[] iArr = new int[SharePlatform.values().length];
            try {
                iArr[SharePlatform.SUGO_CONTACT.ordinal()] = 1;
            } catch (NoSuchFieldError unused) {
            }
            try {
                iArr[SharePlatform.FEED_SHARE.ordinal()] = 2;
            } catch (NoSuchFieldError unused2) {
            }
            try {
                iArr[SharePlatform.FAMILY_GROUP.ordinal()] = 3;
            } catch (NoSuchFieldError unused3) {
            }
            try {
                iArr[SharePlatform.COMMON_GROUP.ordinal()] = 4;
            } catch (NoSuchFieldError unused4) {
            }
            try {
                iArr[SharePlatform.GAME_GROUP.ordinal()] = 5;
            } catch (NoSuchFieldError unused5) {
            }
            try {
                iArr[SharePlatform.FACEBOOK.ordinal()] = 6;
            } catch (NoSuchFieldError unused6) {
            }
            try {
                iArr[SharePlatform.INSTAGRAM.ordinal()] = 7;
            } catch (NoSuchFieldError unused7) {
            }
            try {
                iArr[SharePlatform.TWITTER.ordinal()] = 8;
            } catch (NoSuchFieldError unused8) {
            }
            try {
                iArr[SharePlatform.LINE.ordinal()] = 9;
            } catch (NoSuchFieldError unused9) {
            }
            try {
                iArr[SharePlatform.MESSENGER.ordinal()] = 10;
            } catch (NoSuchFieldError unused10) {
            }
            try {
                iArr[SharePlatform.WHATSAPP.ordinal()] = 11;
            } catch (NoSuchFieldError unused11) {
            }
            try {
                iArr[SharePlatform.COPY_URL.ordinal()] = 12;
            } catch (NoSuchFieldError unused12) {
            }
            try {
                iArr[SharePlatform.MORE.ordinal()] = 13;
            } catch (NoSuchFieldError unused13) {
            }
            try {
                iArr[SharePlatform.PIC_DOWNLOAD.ordinal()] = 14;
            } catch (NoSuchFieldError unused14) {
            }
            try {
                iArr[SharePlatform.NONE.ordinal()] = 15;
            } catch (NoSuchFieldError unused15) {
            }
            a = iArr;
        }
    }

    @Metadata(d1 = {"\u0000\u0017\n\u0000\n\u0002\u0018\u0002\n\u0002\u0010$\n\u0002\u0010\u000e\n\u0002\u0010\u0000\n\u0000*\u0001\u0000\b\n\u0018\u00002\u0014\u0012\u0010\u0012\u000e\u0012\u0004\u0012\u00020\u0003\u0012\u0004\u0012\u00020\u00040\u00020\u0001¨\u0006\u0005"}, d2 = {"com/web/AppWebViewJsBridge$c", "Llpb;", "", "", "", "voicemaker-apk:sugo_v2.52.0.2_sugo_GPVoicemakerrelease"}, k = 1, mv = {2, 4, 0}, xi = STAvatarParams.ST_AVATAR_CTRL_JAW_POINT_LENGTH)
    public static final class c extends lpb<Map<String, ? extends Object>> {
        c() {
        }
    }

    /* JADX INFO: renamed from: com.web.AppWebViewJsBridge$h5_send_activityImage_im$1, reason: invalid class name */
    @je2(c = "com.web.AppWebViewJsBridge$h5_send_activityImage_im$1", f = "AppWebviewService.kt", l = {}, m = "invokeSuspend", v = 2)
    @Metadata(d1 = {"\u0000\f\n\u0002\u0018\u0002\n\u0002\u0010\u0002\n\u0002\b\u0002\u0010\u0002\u001a\u00020\u0001*\u00020\u0000H\n¢\u0006\u0004\b\u0002\u0010\u0003"}, d2 = {"Lm12;", "", "<anonymous>", "(Lm12;)V"}, k = 3, mv = {2, 4, 0})
    static final class AnonymousClass1 extends SuspendLambda implements Function2<m12, yy1<? super Unit>, Object> {
        final /* synthetic */ long $activityId;
        final /* synthetic */ String $icon;
        final /* synthetic */ String $imageEncode;
        final /* synthetic */ String $link;
        final /* synthetic */ String $previewText;
        final /* synthetic */ String $pushText;
        final /* synthetic */ String $quoteText;
        final /* synthetic */ String $title;
        final /* synthetic */ long $uid;
        int label;

        /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
        AnonymousClass1(String str, long j, long j2, String str2, String str3, String str4, String str5, String str6, String str7, yy1<? super AnonymousClass1> yy1Var) {
            super(2, yy1Var);
            this.$imageEncode = str;
            this.$uid = j;
            this.$activityId = j2;
            this.$title = str2;
            this.$link = str3;
            this.$icon = str4;
            this.$pushText = str5;
            this.$quoteText = str6;
            this.$previewText = str7;
        }

        public final yy1<Unit> create(Object obj, yy1<?> yy1Var) {
            return new AnonymousClass1(this.$imageEncode, this.$uid, this.$activityId, this.$title, this.$link, this.$icon, this.$pushText, this.$quoteText, this.$previewText, yy1Var);
        }

        public final Object invoke(m12 m12Var, yy1<? super Unit> yy1Var) {
            return create(m12Var, yy1Var).invokeSuspend(Unit.a);
        }

        public final Object invokeSuspend(Object obj) {
            a.f();
            if (this.label != 0) {
                v98.a("call to 'resume' before 'invoke' with coroutine");
                return null;
            }
            f.b(obj);
            try {
                byte[] bArrDecode = Base64.decode(this.$imageEncode, 0);
                Bitmap bitmapDecodeByteArray = BitmapFactory.decodeByteArray(bArrDecode, 0, bArrDecode.length);
                String strB = qo.b(bitmapDecodeByteArray);
                if (strB != null) {
                    fv6.k(fv6.a, this.$uid, strB, this.$activityId, this.$title, "", this.$link, this.$icon, this.$pushText, this.$quoteText, this.$previewText, (PbCommon.ImageType) null, (Long) null, 0, 0, 15360, (Object) null);
                    ChatUtils.L(ChatUtils.a, MimiApplication.INSTANCE.a().k(), this.$uid, 0, null, false, null, false, false, false, null, false, 2040, null);
                }
                so5.a.d("h5_send_activityImage_im(send), send finish, buffer: " + bArrDecode + ", bufferSize:" + bArrDecode.length + " bitmap:" + bitmapDecodeByteArray + ", imagePath:" + strB);
            } catch (Throwable th) {
                ToastUtil.b(a69.dj);
                th.printStackTrace();
                so5.a.d("h5_send_activityImage_im(send), error: " + th);
            }
            return Unit.a;
        }
    }

    /* JADX INFO: renamed from: com.web.AppWebViewJsBridge$h5_share_activityImage$1, reason: invalid class name and case insensitive filesystem */
    @je2(c = "com.web.AppWebViewJsBridge$h5_share_activityImage$1", f = "AppWebviewService.kt", l = {1653}, m = "invokeSuspend", v = 2)
    @Metadata(d1 = {"\u0000\f\n\u0002\u0018\u0002\n\u0002\u0010\u0002\n\u0002\b\u0002\u0010\u0002\u001a\u00020\u0001*\u00020\u0000H\n¢\u0006\u0004\b\u0002\u0010\u0003"}, d2 = {"Lm12;", "", "<anonymous>", "(Lm12;)V"}, k = 3, mv = {2, 4, 0})
    static final class C00901 extends SuspendLambda implements Function2<m12, yy1<? super Unit>, Object> {
        final /* synthetic */ long $activityId;
        final /* synthetic */ String $feedContent;
        final /* synthetic */ String $icon;
        final /* synthetic */ String $imageEncode;
        final /* synthetic */ String $link;
        final /* synthetic */ String $linkText;
        final /* synthetic */ String $previewText;
        final /* synthetic */ String $pushText;
        final /* synthetic */ String $quoteText;
        final /* synthetic */ String $title;
        Object L$0;
        Object L$1;
        Object L$2;
        Object L$3;
        int label;

        /* JADX INFO: renamed from: com.web.AppWebViewJsBridge$h5_share_activityImage$1$1, reason: invalid class name and collision with other inner class name */
        @je2(c = "com.web.AppWebViewJsBridge$h5_share_activityImage$1$1", f = "AppWebviewService.kt", l = {}, m = "invokeSuspend", v = 2)
        @Metadata(d1 = {"\u0000\f\n\u0002\u0018\u0002\n\u0002\u0010\u0002\n\u0002\b\u0002\u0010\u0002\u001a\u0004\u0018\u00010\u0001*\u00020\u0000H\n¢\u0006\u0004\b\u0002\u0010\u0003"}, d2 = {"Lm12;", "", "<anonymous>", "(Lm12;)V"}, k = 3, mv = {2, 4, 0})
        static final class C00751 extends SuspendLambda implements Function2<m12, yy1<? super Unit>, Object> {
            final /* synthetic */ JSONObject $jsonObject;
            int label;

            /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
            C00751(JSONObject jSONObject, yy1<? super C00751> yy1Var) {
                super(2, yy1Var);
                this.$jsonObject = jSONObject;
            }

            public final yy1<Unit> create(Object obj, yy1<?> yy1Var) {
                return new C00751(this.$jsonObject, yy1Var);
            }

            public final Object invoke(m12 m12Var, yy1<? super Unit> yy1Var) {
                return create(m12Var, yy1Var).invokeSuspend(Unit.a);
            }

            public final Object invokeSuspend(Object obj) {
                a.f();
                if (this.label != 0) {
                    v98.a("call to 'resume' before 'invoke' with coroutine");
                    return null;
                }
                f.b(obj);
                FragmentActivity fragmentActivityK = MimiApplication.INSTANCE.a().k();
                FragmentActivity fragmentActivity = fragmentActivityK instanceof FragmentActivity ? fragmentActivityK : null;
                if (fragmentActivity == null) {
                    return null;
                }
                JSONObject jSONObject = this.$jsonObject;
                sha shaVar = sha.a;
                String string = jSONObject.toString();
                string.getClass();
                shaVar.g(fragmentActivity, string, false);
                return Unit.a;
            }
        }

        /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
        C00901(String str, long j, String str2, String str3, String str4, String str5, String str6, String str7, String str8, String str9, yy1<? super C00901> yy1Var) {
            super(2, yy1Var);
            this.$imageEncode = str;
            this.$activityId = j;
            this.$title = str2;
            this.$feedContent = str3;
            this.$icon = str4;
            this.$link = str5;
            this.$quoteText = str6;
            this.$pushText = str7;
            this.$previewText = str8;
            this.$linkText = str9;
        }

        public final yy1<Unit> create(Object obj, yy1<?> yy1Var) {
            return new C00901(this.$imageEncode, this.$activityId, this.$title, this.$feedContent, this.$icon, this.$link, this.$quoteText, this.$pushText, this.$previewText, this.$linkText, yy1Var);
        }

        public final Object invoke(m12 m12Var, yy1<? super Unit> yy1Var) {
            return create(m12Var, yy1Var).invokeSuspend(Unit.a);
        }

        public final Object invokeSuspend(Object obj) {
            byte[] bArrDecode;
            Bitmap bitmapDecodeByteArray;
            String strB;
            byte[] bArr;
            String str;
            Object objF = a.f();
            int i = this.label;
            try {
                if (i == 0) {
                    f.b(obj);
                    bArrDecode = Base64.decode(this.$imageEncode, 0);
                    bitmapDecodeByteArray = BitmapFactory.decodeByteArray(bArrDecode, 0, bArrDecode.length);
                    strB = qo.b(bitmapDecodeByteArray);
                    if (strB != null) {
                        JSONObject jSONObject = new JSONObject();
                        jSONObject.put("activity_id", this.$activityId);
                        jSONObject.put("share_title", this.$title);
                        jSONObject.put("share_content", this.$feedContent);
                        jSONObject.put("share_icon", this.$icon);
                        jSONObject.put("link", this.$link);
                        jSONObject.put("path", strB);
                        jSONObject.put("quoteText", this.$quoteText);
                        jSONObject.put("pushText", this.$pushText);
                        jSONObject.put("previewText", this.$previewText);
                        jSONObject.put("link_content", this.$linkText);
                        e56 e56VarC = kp2.c();
                        C00751 c00751 = new C00751(jSONObject, null);
                        this.L$0 = bArrDecode;
                        this.L$1 = bitmapDecodeByteArray;
                        this.L$2 = strB;
                        this.L$3 = exa.a(jSONObject);
                        this.label = 1;
                        if (uv0.g(e56VarC, c00751, this) == objF) {
                            return objF;
                        }
                        bArr = bArrDecode;
                        str = strB;
                    }
                    so5.a.d("h5_share_activityImage(send), send finish, buffer: " + bArrDecode + ", bufferSize:" + bArrDecode.length + " bitmap:" + bitmapDecodeByteArray + ", imagePath:" + strB);
                    return Unit.a;
                }
                if (i != 1) {
                    v98.a("call to 'resume' before 'invoke' with coroutine");
                    return null;
                }
                str = (String) this.L$2;
                bitmapDecodeByteArray = (Bitmap) this.L$1;
                bArr = (byte[]) this.L$0;
                f.b(obj);
                bArrDecode = bArr;
                strB = str;
                so5.a.d("h5_share_activityImage(send), send finish, buffer: " + bArrDecode + ", bufferSize:" + bArrDecode.length + " bitmap:" + bitmapDecodeByteArray + ", imagePath:" + strB);
            } catch (Throwable th) {
                ToastUtil.b(a69.dj);
                th.printStackTrace();
                so5.a.d("h5_share_activityImage(send), error: " + th);
            }
            return Unit.a;
        }
    }

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public AppWebViewJsBridge(WebView webView, yz yzVar) {
        super(webView);
        webView.getClass();
        this.webview = webView;
        this.appWebviewJsBridgeCallback = yzVar;
    }

    public static void A(AppWebViewJsBridge appWebViewJsBridge, String str, String str2, String str3, Ref.ObjectRef objectRef, int i, int i2, int i3, String str4, String str5) {
        sha shaVar = sha.a;
        Activity activityA = appWebViewJsBridge.a();
        shaVar.b(activityA instanceof FragmentActivity ? (FragmentActivity) activityA : null, new l45(ShareSource.MAIN_ME_INVITATION, str, str2, str3, (List) objectRef.element, i, i2, i3, str4, str5));
    }

    public static void G(AppWebViewJsBridge appWebViewJsBridge, String str) {
        appWebViewJsBridge.webview.evaluateJavascript("gameInstance.SendMessage('UnityBridge', 'ReceiveDataFromAndroid', '" + str + "');", new ValueCallback() { // from class: ez
            @Override // android.webkit.ValueCallback
            public final void onReceiveValue(Object obj) {
                AppWebViewJsBridge.v0((String) obj);
            }
        });
    }

    public static void I(final ActivityInfo activityInfo, final AppWebViewJsBridge appWebViewJsBridge, final List list, final boolean z) {
        ShareConfirmDialog shareConfirmDialog = new ShareConfirmDialog();
        String strS = dm9.s(a69.Lj);
        strS.getClass();
        ShareConfirmDialog shareConfirmDialogV0 = shareConfirmDialog.V0(strS);
        String strS2 = dm9.s(a69.Bj);
        strS2.getClass();
        shareConfirmDialogV0.U0(strS2).O0(activityInfo.getContent()).P0(activityInfo.getIconUrl()).R0(new Runnable() { // from class: hz
            @Override // java.lang.Runnable
            public final void run() {
                AppWebViewJsBridge.o0(list, z, activityInfo, appWebViewJsBridge);
            }
        }).S0(new Runnable() { // from class: iz
            @Override // java.lang.Runnable
            public final void run() {
                AppWebViewJsBridge.p0();
            }
        });
        FragmentActivity fragmentActivityA = appWebViewJsBridge.a();
        FragmentActivity fragmentActivity = fragmentActivityA instanceof FragmentActivity ? fragmentActivityA : null;
        if (fragmentActivity != null) {
            shareConfirmDialog.show(fragmentActivity.getSupportFragmentManager(), "ShareConfirmDialog");
        }
    }

    public static void J(AppWebViewJsBridge appWebViewJsBridge, PtActivityInfo ptActivityInfo) {
        sha shaVar = sha.a;
        Activity activityA = appWebViewJsBridge.a();
        shaVar.e(activityA instanceof FragmentActivity ? (FragmentActivity) activityA : null, ptActivityInfo, ShareSource.SHARE_SUGO);
    }

    public static String K(String str) {
        return "AppWebViewJsBridge h5_firebase_tracking json:" + str;
    }

    public static void L(AppWebViewJsBridge appWebViewJsBridge, long j, String str, String str2, String str3, String str4, String str5, String str6, String str7, int i, long j2, List list) {
        ShareWebViewService shareWebViewService = ShareWebViewService.a;
        BaseActivity baseActivityA = appWebViewJsBridge.a();
        baseActivityA.getClass();
        BaseActivity baseActivity = baseActivityA;
        ShareSource shareSource = ShareSource.SHARE_SUGO;
        String strH = wh5.a.h(str4);
        shareWebViewService.B(baseActivity, shareSource, new ActivityInfo(j, str, str2, str3, strH == null ? str4 : strH, false, null, null, 0, 0, null, null, null, null, null, false, str5, str6, str7, Integer.valueOf(i), j2, 65504, null), list);
    }

    public static void M(final AppWebViewJsBridge appWebViewJsBridge, long j, String str, String str2, String str3, String str4, long j2, String str5) {
        sha shaVar = sha.a;
        Activity activityA = appWebViewJsBridge.a();
        FragmentActivity fragmentActivity = activityA instanceof FragmentActivity ? (FragmentActivity) activityA : null;
        ShareSource shareSource = ShareSource.SHARE_SUGO_OUTSIDE;
        String strH = wh5.a.h(str4);
        shaVar.l(fragmentActivity, new el4(shareSource, new ActivityInfo(j, str, str2, str3, strH == null ? str4 : strH, false, null, null, 0, 0, null, null, null, null, null, false, null, null, null, null, j2, 1048544, null), str5, str2, str, str3), new Function1() { // from class: fz
            public final Object invoke(Object obj) {
                return AppWebViewJsBridge.k0(this.a, ((Integer) obj).intValue());
            }
        });
    }

    public static void T(yz yzVar, AppWebViewJsBridge appWebViewJsBridge, long j, String str) {
        JSONObject jSONObject;
        if (yzVar == appWebViewJsBridge.appWebviewJsBridgeCallback && j == appWebViewJsBridge.floatingWidgetPageVersion && appWebViewJsBridge.webview.getTag(t49.y) == appWebViewJsBridge) {
            WidgetScene widgetScene = null;
            try {
                if (str == null) {
                    str = "";
                }
                jSONObject = new JSONObject(str);
            } catch (Throwable th) {
                CommonLog.INSTANCE.e("safeThrowable", th);
                jSONObject = null;
            }
            String strOptString = jSONObject != null ? jSONObject.optString("scene") : null;
            if (Intrinsics.c(strOptString, "task")) {
                widgetScene = WidgetScene.TASK;
            } else if (Intrinsics.c(strOptString, "none")) {
                widgetScene = WidgetScene.NONE;
            }
            boolean z = false;
            int iOptInt = jSONObject != null ? jSONObject.optInt("from_page", 0) : 0;
            if (widgetScene != null && yzVar.b(appWebViewJsBridge.webview, widgetScene, iOptInt)) {
                z = true;
            }
            JsonBuilder jsonBuilder = new JsonBuilder();
            jsonBuilder.append("result", z);
            Unit unit = Unit.a;
            appWebViewJsBridge.g("h5_setFloatingWidget", true, jsonBuilder);
        }
    }

    /* JADX INFO: Access modifiers changed from: private */
    public static final void V(final Activity activity, final AppWebViewJsBridge appWebViewJsBridge) {
        v18.L1(v18.a, (FragmentActivity) activity, (PartySeat.InviteSeatDownMicType) null, new k5() { // from class: wy
            @Override // defpackage.k5
            public final void call(Object obj) {
                AppWebViewJsBridge.W(activity, appWebViewJsBridge, ((Boolean) obj).booleanValue());
            }
        }, 2, (Object) null);
    }

    /* JADX INFO: Access modifiers changed from: private */
    public static final void W(Activity activity, AppWebViewJsBridge appWebViewJsBridge, boolean z) {
        if (z) {
            uv0.d(LifecycleOwnerKt.getLifecycleScope((LifecycleOwner) activity), (CoroutineContext) null, (CoroutineStart) null, new AppWebViewJsBridge$h5_auto_seatdown$1$1$1$1(appWebViewJsBridge, null), 3, (Object) null);
        }
    }

    /* JADX INFO: Access modifiers changed from: private */
    public static final void X(AppWebViewJsBridge appWebViewJsBridge, String str, String str2) {
        FragmentManager supportFragmentManager;
        BaseActivity baseActivityA = appWebViewJsBridge.a();
        BaseActivity baseActivity = baseActivityA instanceof BaseActivity ? baseActivityA : null;
        if (baseActivity == null || (supportFragmentManager = baseActivity.getSupportFragmentManager()) == null) {
            return;
        }
        EffectCarShowDialog.a.b(EffectCarShowDialog.z, str, str2, (PbServiceGift.CustomizedGiftInfo) null, (PbServiceGift.CPAvatarCustomInfo) null, (PbServiceGift.KeepsakeExtendInfo) null, (PbServiceUser.UserAvatarInfo) null, (List) null, (Integer) null, (Integer) null, (PbCommon.CpCarJoinExtraInfo) null, false, (Function0) null, true, 4092, (Object) null).show(supportFragmentManager, "car_show");
    }

    /* JADX INFO: Access modifiers changed from: private */
    public static final void Y(AppWebViewJsBridge appWebViewJsBridge, boolean z, List list, JsonWrapper jsonWrapper) {
        FragmentManager supportFragmentManager;
        BaseActivity baseActivityA = appWebViewJsBridge.a();
        BaseActivity baseActivity = baseActivityA instanceof BaseActivity ? baseActivityA : null;
        if (baseActivity == null || (supportFragmentManager = baseActivity.getSupportFragmentManager()) == null) {
            return;
        }
        if (!z || list.size() < 2) {
            PreviewAvatarDialog.o.a(JsonWrapper.getString$default(jsonWrapper, "fid", (String) null, 2, (Object) null), JsonWrapper.getString$default(jsonWrapper, "dynamicFid", (String) null, 2, (Object) null), 2).show(supportFragmentManager, "preview");
            return;
        }
        JsonWrapper jsonWrapper2 = (JsonWrapper) list.get(0);
        JsonWrapper jsonWrapper3 = (JsonWrapper) list.get(1);
        PreviewAvatarDialog.o.b(JsonWrapper.getString$default(jsonWrapper2, "fid", (String) null, 2, (Object) null), JsonWrapper.getString$default(jsonWrapper2, "dynamicFid", (String) null, 2, (Object) null), JsonWrapper.getString$default(jsonWrapper3, "fid", (String) null, 2, (Object) null), JsonWrapper.getString$default(jsonWrapper3, "dynamicFid", (String) null, 2, (Object) null)).show(supportFragmentManager, "preview");
    }

    /* JADX INFO: Access modifiers changed from: private */
    public static final void Z(AppWebViewJsBridge appWebViewJsBridge, String str, String str2) {
        FragmentManager supportFragmentManager;
        BaseActivity baseActivityA = appWebViewJsBridge.a();
        BaseActivity baseActivity = baseActivityA instanceof BaseActivity ? baseActivityA : null;
        if (baseActivity == null || (supportFragmentManager = baseActivity.getSupportFragmentManager()) == null) {
            return;
        }
        PreviewAvatarDialog.o.a(str, str2, 3).show(supportFragmentManager, "preview");
    }

    /* JADX INFO: Access modifiers changed from: private */
    public static final void a0(AppWebViewJsBridge appWebViewJsBridge, String str, String str2) {
        FragmentManager supportFragmentManager;
        BaseActivity baseActivityA = appWebViewJsBridge.a();
        BaseActivity baseActivity = baseActivityA instanceof BaseActivity ? baseActivityA : null;
        if (baseActivity == null || (supportFragmentManager = baseActivity.getSupportFragmentManager()) == null) {
            return;
        }
        EffectCarShowDialog.a.b(EffectCarShowDialog.z, str, str2, (PbServiceGift.CustomizedGiftInfo) null, (PbServiceGift.CPAvatarCustomInfo) null, (PbServiceGift.KeepsakeExtendInfo) null, (PbServiceUser.UserAvatarInfo) null, (List) null, (Integer) null, (Integer) null, (PbCommon.CpCarJoinExtraInfo) null, false, (Function0) null, true, 4092, (Object) null).show(supportFragmentManager, "rocket_box");
    }

    /* JADX INFO: Access modifiers changed from: private */
    public static final Unit b0(BaseActivity baseActivity, AppWebViewJsBridge appWebViewJsBridge, JsonBuilder jsonBuilder, boolean z) {
        if (baseActivity.isFinishing() || baseActivity.isDestroyed()) {
            return Unit.a;
        }
        jsonBuilder.append("result", z);
        Unit unit = Unit.a;
        appWebViewJsBridge.g("h5_requestPermission", true, jsonBuilder);
        return Unit.a;
    }

    private final boolean d0(String link) {
        Boolean boolValueOf;
        try {
            boolValueOf = Boolean.valueOf(Intrinsics.c(Uri.parse(link).getQueryParameter("isExitPage"), "1"));
        } catch (Throwable th) {
            CommonLog.INSTANCE.e("safeThrowable", th);
            boolValueOf = null;
        }
        if (boolValueOf != null) {
            return boolValueOf.booleanValue();
        }
        return false;
    }

    private final void e0(JsonWrapper jsonWrapper, final List shareOptionList) {
        final long long$default = JsonWrapper.getLong$default(jsonWrapper, "activity_id", 0L, 2, (Object) null);
        final String string$default = JsonWrapper.getString$default(jsonWrapper, "share_title", (String) null, 2, (Object) null);
        final String string$default2 = JsonWrapper.getString$default(jsonWrapper, "share_desc", (String) null, 2, (Object) null);
        final String string = jsonWrapper.getString("share_icon", "");
        final String string$default3 = JsonWrapper.getString$default(jsonWrapper, SobotProgress.URL, (String) null, 2, (Object) null);
        final String string$default4 = JsonWrapper.getString$default(jsonWrapper, "out_url", (String) null, 2, (Object) null);
        final String string$default5 = JsonWrapper.getString$default(jsonWrapper, "fid", (String) null, 2, (Object) null);
        final String string$default6 = JsonWrapper.getString$default(jsonWrapper, "scene", (String) null, 2, (Object) null);
        final int int$default = JsonWrapper.getInt$default(jsonWrapper, "share_type", 0, 2, (Object) null);
        final long long$default2 = JsonWrapper.getLong$default(jsonWrapper, "topic_id", 0L, 2, (Object) null);
        Activity activityA = a();
        if (activityA != null) {
            activityA.runOnUiThread(new Runnable() { // from class: yy
                @Override // java.lang.Runnable
                public final void run() {
                    AppWebViewJsBridge.L(this.a, long$default, string$default, string$default2, string, string$default3, string$default4, string$default5, string$default6, int$default, long$default2, shareOptionList);
                }
            });
        }
    }

    static /* synthetic */ void f0(AppWebViewJsBridge appWebViewJsBridge, JsonWrapper jsonWrapper, List list, int i, Object obj) {
        if ((i & 2) != 0) {
            list = null;
        }
        appWebViewJsBridge.e0(jsonWrapper, list);
    }

    private final void g0(JsonWrapper jsonWrapper) {
        String str = null;
        final String string$default = JsonWrapper.getString$default(jsonWrapper, "title", (String) null, 2, (Object) null);
        final String string$default2 = JsonWrapper.getString$default(jsonWrapper, "content", (String) null, 2, (Object) null);
        final String string$default3 = JsonWrapper.getString$default(jsonWrapper, SobotProgress.URL, (String) null, 2, (Object) null);
        final String string$default4 = JsonWrapper.getString$default(jsonWrapper, "number", (String) null, 2, (Object) null);
        final String string$default5 = JsonWrapper.getString$default(jsonWrapper, "reward", (String) null, 2, (Object) null);
        Integer intOrNull = StringsKt.toIntOrNull(JsonWrapper.getString$default(jsonWrapper, "pageScene", (String) null, 2, (Object) null));
        final int iIntValue = intOrNull != null ? intOrNull.intValue() : 0;
        Integer intOrNull2 = StringsKt.toIntOrNull(JsonWrapper.getString$default(jsonWrapper, "hasUnion", (String) null, 2, (Object) null));
        final int iIntValue2 = intOrNull2 != null ? intOrNull2.intValue() : 0;
        Integer intOrNull3 = StringsKt.toIntOrNull(JsonWrapper.getString$default(jsonWrapper, "tab_index", (String) null, 2, (Object) null));
        final int iIntValue3 = intOrNull3 != null ? intOrNull3.intValue() : 0;
        final Ref.ObjectRef objectRef = new Ref.ObjectRef();
        objectRef.element = new ArrayList();
        for (JsonWrapper jsonWrapper2 : jsonWrapper.getJsonNodeList("invite_infos")) {
            String string$default6 = JsonWrapper.getString$default(jsonWrapper2, "show_fid", str, 2, str);
            String string$default7 = JsonWrapper.getString$default(jsonWrapper2, "save_fid", str, 2, str);
            String string$default8 = JsonWrapper.getString$default(jsonWrapper2, "save_fid_check", str, 2, str);
            String string$default9 = JsonWrapper.getString$default(jsonWrapper2, SobotProgress.URL, str, 2, str);
            String string$default10 = JsonWrapper.getString$default(jsonWrapper2, "title", str, 2, str);
            Collection collection = (Collection) objectRef.element;
            String strH = wh5.a.h(string$default9);
            if (strH == null) {
                strH = "";
            }
            objectRef.element = CollectionsKt.B0(collection, new ShareInviteInfo(string$default10, string$default6, string$default7, string$default8, strH));
            str = null;
        }
        Activity activityA = a();
        if (activityA != null) {
            activityA.runOnUiThread(new Runnable() { // from class: zy
                @Override // java.lang.Runnable
                public final void run() {
                    AppWebViewJsBridge.A(this.a, string$default3, string$default2, string$default, objectRef, iIntValue, iIntValue2, iIntValue3, string$default4, string$default5);
                }
            });
        }
    }

    private final void h0(JsonWrapper jsonWrapper) {
        Activity activityA;
        try {
            final String string$default = JsonWrapper.getString$default(jsonWrapper, "share_title", (String) null, 2, (Object) null);
            final String string$default2 = JsonWrapper.getString$default(jsonWrapper, "share_desc", (String) null, 2, (Object) null);
            final String string = jsonWrapper.getString("share_icon", "");
            final String string$default3 = JsonWrapper.getString$default(jsonWrapper, SobotProgress.URL, (String) null, 2, (Object) null);
            final int i = jsonWrapper.getInt("type", 1);
            final long j = jsonWrapper.getLong("union_id", 0L);
            if (!z1c.j(string$default2) || (activityA = a()) == null) {
                return;
            }
            activityA.runOnUiThread(new Runnable() { // from class: uy
                @Override // java.lang.Runnable
                public final void run() {
                    AppWebViewJsBridge.i0(this.a, i, j, string$default3, string$default2, string, string$default);
                }
            });
        } catch (Throwable th) {
            CommonLog.INSTANCE.e("safeThrowable", th);
        }
    }

    /* JADX INFO: Access modifiers changed from: private */
    public static final void i0(AppWebViewJsBridge appWebViewJsBridge, int i, long j, String str, String str2, String str3, String str4) {
        sha shaVar = sha.a;
        Activity activityA = appWebViewJsBridge.a();
        shaVar.d(activityA instanceof FragmentActivity ? (FragmentActivity) activityA : null, new dl4(ShareSource.SHARE_SUGO_AGENCY, i, j, str, str2, str3, str4));
    }

    private final void j0(JsonWrapper jsonWrapper) {
        Activity activityA;
        final long long$default = JsonWrapper.getLong$default(jsonWrapper, "activity_id", 0L, 2, (Object) null);
        final String string$default = JsonWrapper.getString$default(jsonWrapper, "share_title", (String) null, 2, (Object) null);
        final String string$default2 = JsonWrapper.getString$default(jsonWrapper, "share_desc", (String) null, 2, (Object) null);
        final String string = jsonWrapper.getString("share_icon", "");
        final String string$default3 = JsonWrapper.getString$default(jsonWrapper, SobotProgress.URL, (String) null, 2, (Object) null);
        final String string$default4 = JsonWrapper.getString$default(jsonWrapper, "out_url", (String) null, 2, (Object) null);
        final long long$default2 = JsonWrapper.getLong$default(jsonWrapper, "topic_id", 0L, 2, (Object) null);
        if (!z1c.j(string$default2) || (activityA = a()) == null) {
            return;
        }
        activityA.runOnUiThread(new Runnable() { // from class: vy
            @Override // java.lang.Runnable
            public final void run() {
                AppWebViewJsBridge.M(this.a, long$default, string$default, string$default2, string, string$default3, long$default2, string$default4);
            }
        });
    }

    /* JADX INFO: Access modifiers changed from: private */
    public static final Unit k0(AppWebViewJsBridge appWebViewJsBridge, int i) {
        JsonBuilder jsonBuilder = new JsonBuilder();
        jsonBuilder.append("shareType", i);
        appWebViewJsBridge.g("h5_share_sugo_outside", true, jsonBuilder);
        return Unit.a;
    }

    private final void l0(final ActivityInfo activityInfo, final boolean isCardType) {
        List<GroupBase$GroupBaseInfo> listH = fc4.a.h();
        if (listH.size() == 1) {
            GroupBase$GroupBaseInfo groupBase$GroupBaseInfo = (GroupBase$GroupBaseInfo) listH.get(0);
            if (isCardType && z1c.j(activityInfo.getImageFid())) {
                w0(groupBase$GroupBaseInfo.getGroupId(), activityInfo);
            } else {
                SendMsgAction.a.e(Long.valueOf(groupBase$GroupBaseInfo.getGroupId()), activityInfo, 24);
            }
            Activity activityA = a();
            FragmentActivity fragmentActivity = activityA instanceof FragmentActivity ? (FragmentActivity) activityA : null;
            if (fragmentActivity != null) {
                da4.c(da4.a, fragmentActivity, Long.valueOf(groupBase$GroupBaseInfo.getGroupId()), null, false, 1, Boolean.TRUE, null, null, 204, null);
                return;
            }
            return;
        }
        FragmentActivity fragmentActivityA = a();
        final FragmentActivity fragmentActivity2 = fragmentActivityA instanceof FragmentActivity ? fragmentActivityA : null;
        if (fragmentActivity2 != null) {
            ArrayList arrayList = new ArrayList();
            for (GroupBase$GroupBaseInfo groupBase$GroupBaseInfo2 : listH) {
                long groupId = groupBase$GroupBaseInfo2.getGroupId();
                String name = groupBase$GroupBaseInfo2.getName();
                name.getClass();
                String avatarFid = groupBase$GroupBaseInfo2.getAvatarFid();
                avatarFid.getClass();
                arrayList.add(new ShareToGroupActivity.ShareToGroupBean(groupId, name, avatarFid, groupBase$GroupBaseInfo2.getGroupType(), groupBase$GroupBaseInfo2.getMemberNum()));
            }
            ShareToGroupActivity.INSTANCE.a(fragmentActivity2, arrayList, new o5() { // from class: gz
                public /* synthetic */ y41 call() {
                    return n5.a(this);
                }

                @Override // defpackage.o5
                public final boolean invoke(Object obj, Object obj2) {
                    return AppWebViewJsBridge.m0(isCardType, activityInfo, this, fragmentActivity2, (ShareToGroupActivity.ShareToGroupBean) obj, (ShareToGroupActivity) obj2);
                }
            });
        }
    }

    /* JADX INFO: Access modifiers changed from: private */
    public static final boolean m0(boolean z, ActivityInfo activityInfo, AppWebViewJsBridge appWebViewJsBridge, FragmentActivity fragmentActivity, ShareToGroupActivity.ShareToGroupBean shareToGroupBean, ShareToGroupActivity shareToGroupActivity) {
        shareToGroupBean.getClass();
        shareToGroupActivity.getClass();
        if (!NetStatKt.isConnected()) {
            ToastUtil.b(a69.J0);
            return false;
        }
        if (z && z1c.j(activityInfo.getImageFid())) {
            appWebViewJsBridge.w0(shareToGroupBean.getGroupId(), activityInfo);
        } else {
            SendMsgAction.a.e(Long.valueOf(shareToGroupBean.getGroupId()), activityInfo, 24);
        }
        da4.c(da4.a, fragmentActivity, Long.valueOf(shareToGroupBean.getGroupId()), null, false, 1, Boolean.TRUE, null, null, 204, null);
        return true;
    }

    private final void n0(final ActivityInfo activityInfo, final boolean isCardType) {
        FragmentActivity fragmentActivity;
        final List<GroupBase$GroupBaseInfo> listG = fc4.a.g();
        if (listG.size() == 1) {
            FragmentActivity fragmentActivityA = a();
            fragmentActivity = fragmentActivityA instanceof FragmentActivity ? fragmentActivityA : null;
            if (fragmentActivity != null) {
                fragmentActivity.runOnUiThread(new Runnable() { // from class: cz
                    @Override // java.lang.Runnable
                    public final void run() {
                        AppWebViewJsBridge.I(activityInfo, this, listG, isCardType);
                    }
                });
                return;
            }
            return;
        }
        FragmentActivity fragmentActivityA2 = a();
        fragmentActivity = fragmentActivityA2 instanceof FragmentActivity ? fragmentActivityA2 : null;
        if (fragmentActivity != null) {
            ArrayList arrayList = new ArrayList();
            for (GroupBase$GroupBaseInfo groupBase$GroupBaseInfo : listG) {
                long groupId = groupBase$GroupBaseInfo.getGroupId();
                String name = groupBase$GroupBaseInfo.getName();
                name.getClass();
                String avatarFid = groupBase$GroupBaseInfo.getAvatarFid();
                avatarFid.getClass();
                arrayList.add(new ShareToGroupActivity.ShareToGroupBean(groupId, name, avatarFid, groupBase$GroupBaseInfo.getGroupType(), groupBase$GroupBaseInfo.getMemberNum()));
            }
            ShareToGroupActivity.INSTANCE.a(fragmentActivity, arrayList, new o5() { // from class: dz
                public /* synthetic */ y41 call() {
                    return n5.a(this);
                }

                @Override // defpackage.o5
                public final boolean invoke(Object obj, Object obj2) {
                    return AppWebViewJsBridge.q0(activityInfo, isCardType, this, (ShareToGroupActivity.ShareToGroupBean) obj, (ShareToGroupActivity) obj2);
                }
            });
        }
    }

    /* JADX INFO: Access modifiers changed from: private */
    public static final void o0(List list, boolean z, ActivityInfo activityInfo, AppWebViewJsBridge appWebViewJsBridge) {
        GroupBase$GroupBaseInfo groupBase$GroupBaseInfo = (GroupBase$GroupBaseInfo) list.get(0);
        if (z && z1c.j(activityInfo.getImageFid())) {
            appWebViewJsBridge.w0(groupBase$GroupBaseInfo.getGroupId(), activityInfo);
        } else {
            SendMsgAction.a.e(Long.valueOf(groupBase$GroupBaseInfo.getGroupId()), activityInfo, 24);
        }
        ToastUtil.c(dm9.t(a69.Kj, new Object[]{dm9.s(a69.Bj)}));
    }

    /* JADX INFO: Access modifiers changed from: private */
    public static final void p0() {
    }

    /* JADX INFO: Access modifiers changed from: private */
    /* JADX WARN: Multi-variable type inference failed */
    public static final boolean q0(final ActivityInfo activityInfo, final boolean z, final AppWebViewJsBridge appWebViewJsBridge, final ShareToGroupActivity.ShareToGroupBean shareToGroupBean, final ShareToGroupActivity shareToGroupActivity) {
        shareToGroupBean.getClass();
        shareToGroupActivity.getClass();
        if (NetStatKt.isConnected()) {
            shareToGroupActivity.runOnUiThread(new Runnable() { // from class: jz
                @Override // java.lang.Runnable
                public final void run() {
                    AppWebViewJsBridge.r0(activityInfo, shareToGroupActivity, z, appWebViewJsBridge, shareToGroupBean);
                }
            });
            return false;
        }
        ToastUtil.b(a69.J0);
        return false;
    }

    /* JADX INFO: Access modifiers changed from: private */
    public static final void r0(final ActivityInfo activityInfo, final ShareToGroupActivity shareToGroupActivity, final boolean z, final AppWebViewJsBridge appWebViewJsBridge, final ShareToGroupActivity.ShareToGroupBean shareToGroupBean) {
        ShareConfirmDialog shareConfirmDialog = new ShareConfirmDialog();
        String strS = dm9.s(a69.Lj);
        strS.getClass();
        ShareConfirmDialog shareConfirmDialogV0 = shareConfirmDialog.V0(strS);
        String strS2 = dm9.s(a69.Bj);
        strS2.getClass();
        shareConfirmDialogV0.U0(strS2).O0(activityInfo.getContent()).P0(activityInfo.getIconUrl()).R0(new Runnable() { // from class: kz
            @Override // java.lang.Runnable
            public final void run() {
                AppWebViewJsBridge.s0(z, activityInfo, appWebViewJsBridge, shareToGroupBean);
            }
        }).S0(new Runnable() { // from class: lz
            @Override // java.lang.Runnable
            public final void run() {
                AppWebViewJsBridge.t0(shareToGroupActivity);
            }
        });
        shareConfirmDialog.show(shareToGroupActivity, "ShareConfirmDialog");
    }

    /* JADX INFO: Access modifiers changed from: private */
    public static final void s0(boolean z, ActivityInfo activityInfo, AppWebViewJsBridge appWebViewJsBridge, ShareToGroupActivity.ShareToGroupBean shareToGroupBean) {
        if (z && z1c.j(activityInfo.getImageFid())) {
            appWebViewJsBridge.w0(shareToGroupBean.getGroupId(), activityInfo);
        } else {
            SendMsgAction.a.e(Long.valueOf(shareToGroupBean.getGroupId()), activityInfo, 24);
        }
        ToastUtil.c(dm9.t(a69.Kj, new Object[]{dm9.s(a69.Bj)}));
    }

    /* JADX INFO: Access modifiers changed from: private */
    public static final void t0(ShareToGroupActivity shareToGroupActivity) {
        shareToGroupActivity.finish();
    }

    /* JADX INFO: Access modifiers changed from: private */
    public final void u0(final String msg) {
        ssb.a.d("(H5)sendDataToUnity: " + msg);
        if (msg == null || msg.length() == 0) {
            return;
        }
        this.webview.post(new Runnable() { // from class: ty
            @Override // java.lang.Runnable
            public final void run() {
                AppWebViewJsBridge.G(this.a, msg);
            }
        });
    }

    public static void v(final BaseActivity baseActivity, final AppWebViewJsBridge appWebViewJsBridge, final JsonBuilder jsonBuilder) {
        if (!baseActivity.isFinishing() && !baseActivity.isDestroyed()) {
            ybb.a.b(baseActivity, new Function1() { // from class: xy
                public final Object invoke(Object obj) {
                    return AppWebViewJsBridge.b0(baseActivity, appWebViewJsBridge, jsonBuilder, ((Boolean) obj).booleanValue());
                }
            });
            return;
        }
        jsonBuilder.append("result", false);
        Unit unit = Unit.a;
        appWebViewJsBridge.g("h5_requestPermission", true, jsonBuilder);
    }

    /* JADX INFO: Access modifiers changed from: private */
    public static final void v0(String str) {
        ssb.a.d("(H5)UnityBridge onReceiveValue: " + str);
    }

    public static void w(AppWebViewJsBridge appWebViewJsBridge, String str, Activity activity) {
        if (appWebViewJsBridge.d0(str)) {
            appWebViewJsBridge.n();
        }
        wh5.e(wh5.a, activity, str, 6, 0, 0, 24, (Object) null);
    }

    private final void w0(long groupId, ActivityInfo activityInfo) {
        SendMsgAction.a.m(groupId, (16384 & 2) != 0 ? null : activityInfo.getImageFid(), "", activityInfo.getActivityId(), activityInfo.getTitle(), activityInfo.getTitleKey(), activityInfo.getLinkUrl(), activityInfo.getIconUrl(), activityInfo.getPushText(), activityInfo.getQuoteText(), activityInfo.getPreviewText(), Event.EventSource.EVENT_SOURCE_SHARE, (16384 & 4096) != 0 ? 0 : activityInfo.getImageWidth(), (16384 & 8192) != 0 ? 0 : activityInfo.getImageHeight(), (16384 & 16384) != 0 ? PbCommon.ImageType.kImageTypeStaticPicture : null);
    }

    public static void x() {
        new ShowPTDialogRoomMembersDescrEvent().post();
    }

    private final void x0(String json) {
        try {
            JsonWrapper jsonWrapper = new JsonWrapper(json);
            final PtActivityInfo ptActivityInfo = new PtActivityInfo(jsonWrapper.getLong("activityId", 0L), jsonWrapper.getLong("operatorId", 0L), jsonWrapper.getLong("roomId", 0L), jsonWrapper.getLong("roomOwnerId", 0L), jsonWrapper.getLong("familyId", 0L), jsonWrapper.getString("roomCover", ""), jsonWrapper.getString("roomTitle", ""), jsonWrapper.getString("title", ""), jsonWrapper.getString("introduce", ""), jsonWrapper.getLong("type", 0L), jsonWrapper.getString("typeText", ""), jsonWrapper.getString("createTime", ""), jsonWrapper.getLong("startTime", 0L), jsonWrapper.getLong("endTime", 0L), jsonWrapper.getString("propagandaPicture", ""), jsonWrapper.getString("linkUrl", ""));
            Activity activityA = a();
            if (activityA != null) {
                activityA.runOnUiThread(new Runnable() { // from class: az
                    @Override // java.lang.Runnable
                    public final void run() {
                        AppWebViewJsBridge.J(this.a, ptActivityInfo);
                    }
                });
            }
        } catch (Throwable th) {
            LibxBasicLog.e$default(so5.a, "shareParty error: " + th, (Throwable) null, 2, (Object) null);
        }
    }

    public static void y(AppWebViewJsBridge appWebViewJsBridge) {
        FragmentManager supportFragmentManager;
        BaseActivity baseActivityA = appWebViewJsBridge.a();
        BaseActivity baseActivity = baseActivityA instanceof BaseActivity ? baseActivityA : null;
        if (baseActivity == null || (supportFragmentManager = baseActivity.getSupportFragmentManager()) == null) {
            return;
        }
        Fragment fragmentFindFragmentByTag = supportFragmentManager.findFragmentByTag("SpinsFirstRechargeV2Dialog");
        SpinsFirstRechargeV2Dialog spinsFirstRechargeV2Dialog = fragmentFindFragmentByTag instanceof SpinsFirstRechargeV2Dialog ? (SpinsFirstRechargeV2Dialog) fragmentFindFragmentByTag : null;
        if (spinsFirstRechargeV2Dialog != null) {
            spinsFirstRechargeV2Dialog.dismissSafely();
        }
        SpinsFirstRechargeV2Dialog.Companion.b(SpinsFirstRechargeV2Dialog.INSTANCE, 1073, 0, 0L, false, true, 8, null).show(supportFragmentManager, "SpinsFirstRechargeV2Dialog");
    }

    private final void y0(JsonWrapper jsonWrapper) {
        String str;
        String str2;
        wha whaVar;
        long j;
        String str3;
        ActivityInfo activityInfo;
        GroupBase$GroupBaseInfo groupBase$GroupBaseInfoJ;
        String string$default = JsonWrapper.getString$default(jsonWrapper, "share_title", (String) null, 2, (Object) null);
        String string$default2 = JsonWrapper.getString$default(jsonWrapper, SobotProgress.URL, (String) null, 2, (Object) null);
        String string$default3 = JsonWrapper.getString$default(jsonWrapper, "share_desc", (String) null, 2, (Object) null);
        String string$default4 = JsonWrapper.getString$default(jsonWrapper, "share_icon", (String) null, 2, (Object) null);
        JsonWrapper.getString$default(jsonWrapper, "out_url", (String) null, 2, (Object) null);
        JsonWrapper.getString$default(jsonWrapper, "event_name", (String) null, 2, (Object) null);
        String string$default5 = JsonWrapper.getString$default(jsonWrapper, "fid", (String) null, 2, (Object) null);
        jsonWrapper.getIntList("channel_array");
        int int$default = JsonWrapper.getInt$default(jsonWrapper, "channel_code", 0, 2, (Object) null);
        long long$default = JsonWrapper.getLong$default(jsonWrapper, "activity_id", 0L, 2, (Object) null);
        String string$default6 = JsonWrapper.getString$default(jsonWrapper, "scene", (String) null, 2, (Object) null);
        int int$default2 = JsonWrapper.getInt$default(jsonWrapper, "share_type", 0, 2, (Object) null);
        long long$default2 = JsonWrapper.getLong$default(jsonWrapper, "topic_id", 0L, 2, (Object) null);
        int int$default3 = JsonWrapper.getInt$default(jsonWrapper, "card_type", 0, 2, (Object) null);
        int int$default4 = JsonWrapper.getInt$default(jsonWrapper, "img_width", 0, 2, (Object) null);
        int int$default5 = JsonWrapper.getInt$default(jsonWrapper, "img_height", 0, 2, (Object) null);
        String string$default7 = JsonWrapper.getString$default(jsonWrapper, "push_text", (String) null, 2, (Object) null);
        if (string$default7.length() == 0) {
            string$default7 = JsonWrapper.getString$default(jsonWrapper, "pushText", (String) null, 2, (Object) null);
        }
        com.share.model.a aVar = com.share.model.a.a;
        SharePlatform sharePlatformB = aVar.b(int$default);
        x2b.a.a(long$default, string$default2, string$default, string$default3, string$default6, int$default2, int$default);
        if (!z1c.j(string$default2) || !aVar.a(int$default)) {
            LibxBasicLog.e$default(wha.a, "h5_share shareUrl is empty or channel not support", (Throwable) null, 2, (Object) null);
            return;
        }
        boolean z = int$default3 == 2;
        wha whaVar2 = wha.a;
        whaVar2.d("h5_share 分享渠道:" + sharePlatformB.getShareName() + " 分享链接:" + string$default2 + " 分享方式:" + z + " pushText:" + string$default7);
        if (MeUserService.isBan()) {
            LibxBasicLog.e$default(whaVar2, "h5_share 分享用户被拉黑!!!", (Throwable) null, 2, (Object) null);
            if (AppInfoUtils.INSTANCE.isProjectDebug()) {
                ToastUtil.c(dm9.t(a69.n5, new Object[]{sharePlatformB.name()}));
            }
            return;
        }
        String strH = wh5.a.h(string$default2);
        String str4 = strH == null ? string$default2 : strH;
        if (long$default != 0) {
            str2 = string$default2;
            j = long$default;
            str3 = string$default;
            String str5 = string$default7;
            whaVar = whaVar2;
            activityInfo = new ActivityInfo(j, str3, string$default3, string$default4, str4, false, null, null, 0, 0, null, null, str5, string$default3, null, false, null, null, null, null, long$default2, 1003488, null);
            if (z && z1c.j(string$default5)) {
                string$default4 = string$default4;
                string$default3 = string$default3;
                str = string$default5;
                activityInfo.K(str);
                activityInfo.M(int$default4);
                activityInfo.L(int$default5);
            } else {
                string$default4 = string$default4;
                string$default3 = string$default3;
                string$default4 = string$default4;
                string$default3 = string$default3;
                str = string$default5;
            }
        } else {
            str = string$default5;
            str2 = string$default2;
            whaVar = whaVar2;
            j = long$default;
            str3 = string$default;
            activityInfo = null;
        }
        switch (b.a[sharePlatformB.ordinal()]) {
            case 1:
                ActivityInfo activityInfo2 = activityInfo;
                if (activityInfo2 != null) {
                    ShareRouter.b(ShareRouter.a, a(), z ? ShareType.SHARE_PICTURE_LINK : ShareType.Activity, (Long) null, (Long) null, (Integer) null, (Long) null, (FamilyInfo) null, (Long) null, (String) null, (String) null, activityInfo2, (PtActivityInfo) null, (GiftCollectShareMsgInfo) null, (ShareProfileMsgInfo) null, (ActivityResultLauncher) null, (ShareFeedMsgInfo) null, 64508, (Object) null);
                    break;
                }
                break;
            case 2:
                if (activityInfo != null) {
                    if (z && z1c.j(str)) {
                        ActivityFeedStart.n(ActivityFeedStart.a, a(), CollectionsKt.h(new Uri[]{Uri.parse(km.h(str))}), (FeedTopicInfo) null, false, (String) null, (MediaVideoInfo) null, (MediaVideoInterceptBean) null, string$default3, str4, str3, string$default4, String.valueOf(j), true, str, false, 16508, (Object) null);
                    } else {
                        ActivityFeedStart.q(ActivityFeedStart.a, a(), activityInfo, (String) null, 4, (Object) null);
                    }
                    break;
                }
                break;
            case 3:
                if (activityInfo != null && (groupBase$GroupBaseInfoJ = fc4.a.j()) != null) {
                    if (z && z1c.j(str)) {
                        w0(groupBase$GroupBaseInfoJ.getGroupId(), activityInfo);
                    } else {
                        SendMsgAction.a.e(Long.valueOf(groupBase$GroupBaseInfoJ.getGroupId()), activityInfo, 24);
                    }
                    Activity activityA = a();
                    FragmentActivity fragmentActivity = activityA instanceof FragmentActivity ? (FragmentActivity) activityA : null;
                    if (fragmentActivity != null) {
                        da4.c(da4.a, fragmentActivity, Long.valueOf(groupBase$GroupBaseInfoJ.getGroupId()), null, false, 0, null, null, null, 252, null);
                    }
                }
                break;
            case 4:
                if (activityInfo != null) {
                    if (!NetStatKt.isConnected()) {
                        ToastUtil.b(a69.J0);
                    } else {
                        l0(activityInfo, z);
                    }
                    break;
                }
                break;
            case 5:
                if (activityInfo != null) {
                    if (!NetStatKt.isConnected()) {
                        ToastUtil.b(a69.J0);
                    } else {
                        n0(activityInfo, z);
                    }
                    break;
                }
                break;
            case 6:
            case 7:
            case 8:
            case 9:
            case 10:
            case 11:
            case 12:
            case 13:
                SharePlatform.Companion companion = SharePlatform.INSTANCE;
                if (companion.d(sharePlatformB) && !ToolBoxKt.isAppInstalled(companion.b(sharePlatformB))) {
                    ToastUtil.c(dm9.t(a69.n5, new Object[]{sharePlatformB.name()}));
                } else {
                    FragmentActivity fragmentActivityA = a();
                    FragmentActivity fragmentActivity2 = fragmentActivityA instanceof FragmentActivity ? fragmentActivityA : null;
                    if (fragmentActivity2 != null) {
                        gn5.h(fragmentActivity2, new ShareModel.a(ShareSource.WEBVIEW, ShareMediaType.LINK, sharePlatformB).B(str3).z(string$default3).C(str2).u(), null);
                    }
                }
                break;
            case 14:
                Activity activityA2 = a();
                FragmentActivity fragmentActivity3 = activityA2 instanceof FragmentActivity ? (FragmentActivity) activityA2 : null;
                if (fragmentActivity3 != null) {
                    zq2.a.a(fragmentActivity3, str, new Function1() { // from class: sy
                        public final Object invoke(Object obj) {
                            return AppWebViewJsBridge.z0(((Boolean) obj).booleanValue());
                        }
                    });
                }
                break;
            case 15:
                break;
            default:
                LibxBasicLog.e$default(whaVar, "h5_share channel not support", (Throwable) null, 2, (Object) null);
                break;
        }
    }

    /* JADX INFO: Access modifiers changed from: private */
    public static final Unit z0(boolean z) {
        ToastUtil.b(z ? a69.eq : a69.A7);
        return Unit.a;
    }

    public final void A0(yz callback) {
        c0();
        this.appWebviewJsBridgeCallback = callback;
    }

    public final void c0() {
        this.floatingWidgetPageVersion++;
    }

    public void h(final Activity activity, final String link) {
        link.getClass();
        so5.a.d("AppWebViewJsBridge h5OpenDeeplink activity:" + (activity != null ? activity.getClass().getSimpleName() : null) + ", link:" + link);
        if (activity != null) {
            activity.runOnUiThread(new Runnable() { // from class: ry
                @Override // java.lang.Runnable
                public final void run() {
                    AppWebViewJsBridge.w(this.a, link, activity);
                }
            });
        }
    }

    @JavascriptInterface
    public final void h5_auto_seatdown() {
        if (ba3.a()) {
            return;
        }
        so5.a.d("AppWebViewJsBridge h5_auto_seatdown");
        jfc.d(this, "h5_auto_seatdown", (String) null, 2, (Object) null);
        final Activity activityA = a();
        if (activityA != null && PTRoomService.a.r0() && (activityA instanceof FragmentActivity)) {
            activityA.runOnUiThread(new Runnable() { // from class: qy
                @Override // java.lang.Runnable
                public final void run() {
                    AppWebViewJsBridge.V(activityA, this);
                }
            });
        }
    }

    @JavascriptInterface
    public final void h5_dialog_exit() {
        so5.a.d("AppWebViewJsBridge h5_dialog_exit");
        DefaultConstructorMarker defaultConstructorMarker = null;
        new CloseWebViewDialog(defaultConstructorMarker, 1, defaultConstructorMarker).post();
    }

    @JavascriptInterface
    public final void h5_eventReport(String json) {
        so5.a.d("AppWebViewJsBridge h5_eventReport json:" + json);
        c("h5_eventReport", json);
        try {
            JsonWrapper jsonWrapper = new JsonWrapper(json);
            if (jsonWrapper.isValid()) {
                new mk4().k(JsonWrapper.getString$default(jsonWrapper, "extra", (String) null, 2, (Object) null), Map.class);
                String string$default = JsonWrapper.getString$default(jsonWrapper, "event_name", (String) null, 2, (Object) null);
                if (z1c.f(json)) {
                    return;
                }
                String string$default2 = JsonWrapper.getString$default(jsonWrapper, "extra", (String) null, 2, (Object) null);
                lu9.c(string$default, StringsKt.k0(string$default2) ? null : (Map) new mk4().l(string$default2, new c().d()));
            }
        } catch (Throwable th) {
            CommonLog.INSTANCE.e("safeThrowable", th);
        }
    }

    @JavascriptInterface
    public final void h5_firebase_tracking(final String json) {
        so5 so5Var = so5.a;
        so5Var.debug(new Function0() { // from class: qz
            public final Object invoke() {
                return AppWebViewJsBridge.K(json);
            }
        });
        c("h5_firebase_tracking", json);
        if (json == null || StringsKt.k0(json)) {
            so5Var.w("AppWebViewJsBridge h5_firebase_tracking ignored: json is blank");
            return;
        }
        try {
            JSONObject jSONObject = new JSONObject(json);
            String strOptString = jSONObject.optString("name");
            strOptString.getClass();
            if (StringsKt.k0(strOptString)) {
                so5Var.w("AppWebViewJsBridge h5_firebase_tracking ignored: event name is blank");
                return;
            }
            so5Var.d("AppWebViewJsBridge h5_firebase_tracking name=" + strOptString);
            p1b.a.a(strOptString, jSONObject.optJSONObject("event"));
        } catch (Throwable th) {
            CommonLog.INSTANCE.e("safeThrowable", th);
        }
    }

    @JavascriptInterface
    public final void h5_getPermission(String json) {
        so5.a.d("AppWebViewJsBridge h5_getPermission json:" + json);
        c("h5_getPermission", json);
        boolean z = Intrinsics.c(JsonWrapper.getString$default(new JsonWrapper(json), "type", (String) null, 2, (Object) null), "notification") && ybb.a.a();
        JsonBuilder jsonBuilder = new JsonBuilder();
        jsonBuilder.append("result", z);
        g("h5_getPermission", true, jsonBuilder);
    }

    @JavascriptInterface
    public final void h5_giftPanel() {
        so5.a.d("AppWebViewJsBridge h5_giftPanel");
        if (ba3.a()) {
            return;
        }
        jfc.d(this, "h5_giftPanel", (String) null, 2, (Object) null);
        new DisplayGiftPanelEven().post();
    }

    @JavascriptInterface
    public final void h5_internalShare(String json) {
        so5.a.d("AppWebViewJsBridge h5_internalShare json:" + json);
        if (ba3.a()) {
            return;
        }
        c("h5_internalShare", json);
        sha shaVar = sha.a;
        Activity activityA = a();
        shaVar.f(activityA instanceof FragmentActivity ? (FragmentActivity) activityA : null, json);
    }

    @JavascriptInterface
    public final void h5_joinMemberPanel() {
        Activity activityA;
        so5.a.d("AppWebViewJsBridge h5_joinMemberPanel");
        if (ba3.a()) {
            return;
        }
        jfc.d(this, "h5_joinMemberPanel", (String) null, 2, (Object) null);
        PTRoomService pTRoomService = PTRoomService.a;
        if (pTRoomService.q0() && pTRoomService.r0() && (activityA = a()) != null) {
            activityA.runOnUiThread(new Runnable() { // from class: sz
                @Override // java.lang.Runnable
                public final void run() {
                    AppWebViewJsBridge.x();
                }
            });
        }
    }

    @JavascriptInterface
    public final void h5_memory_handle(String json) {
        json.getClass();
        so5 so5Var = so5.a;
        so5Var.d("h5_memory_handle json:" + json);
        JsonWrapper jsonWrapper = new JsonWrapper(json);
        String string = jsonWrapper.getString("type", "");
        String string2 = jsonWrapper.getString("key", "");
        String string3 = jsonWrapper.getString("data", "");
        if (Intrinsics.c(string, "get")) {
            String str = (String) zz.a().get(string2);
            String str2 = str != null ? str : "";
            c("h5_memory_handle", str2);
            JsonBuilder jsonBuilder = new JsonBuilder();
            jsonBuilder.append(string2, str2);
            g("h5_memory_handle", true, jsonBuilder);
            so5Var.d("h5_memory_handle get key:" + string2 + " value:" + str2);
            so5Var.d("h5_memory_handle get key==null");
            return;
        }
        if (!Intrinsics.c(string, "set")) {
            so5Var.w("h5_memory_handle Unknown type: " + string);
        } else {
            if (string2.length() <= 0 || string3.length() <= 0) {
                so5Var.d("h5_memory_handle set key==null or json==null");
                return;
            }
            zz.a().put(string2, string3);
            c("h5_memory_handle", string3);
            so5Var.d("h5_memory_handle set key:" + string2 + " value:" + string3);
        }
    }

    @JavascriptInterface
    public final void h5_micro_ready(String json) {
        c("h5_micro_ready", json);
        boolean boolean$default = JsonWrapper.getBoolean$default(new JsonWrapper(json), "isReady", false, 2, (Object) null);
        odc.a.d("[MicroH5] 微应用壳就绪回调 webViewId=" + this.webview.getId() + " 就绪=" + boolean$default);
        if (boolean$default) {
            mdc.a.o0(this.webview);
        }
    }

    @JavascriptInterface
    public final void h5_native_toast(String content) {
        c("h5_native_toast", content);
        ToastUtil.c(content);
    }

    @JavascriptInterface
    public final void h5_obtainPhonePrefix() {
        jfc.d(this, "h5_obtainPhonePrefix", (String) null, 2, (Object) null);
        JsonBuilder jsonBuilder = new JsonBuilder();
        jsonBuilder.append("prefix", qn8.a.a());
        g("h5_obtainPhonePrefix", true, jsonBuilder);
    }

    @JavascriptInterface
    public final void h5_previewEffect(String json) {
        so5.a.d("AppWebViewJsBridge h5_previewEffect json:" + json);
        c("h5_previewEffect", json);
        try {
            final JsonWrapper jsonWrapper = new JsonWrapper(json);
            if (jsonWrapper.isValid()) {
                Integer intOrNull = StringsKt.toIntOrNull(JsonWrapper.getString$default(jsonWrapper, "type", (String) null, 2, (Object) null));
                if (intOrNull != null && intOrNull.intValue() == 1) {
                    final String string$default = JsonWrapper.getString$default(jsonWrapper, SobotProgress.FILE_PATH, (String) null, 2, (Object) null);
                    final String string$default2 = JsonWrapper.getString$default(jsonWrapper, "fileMD5", (String) null, 2, (Object) null);
                    Activity activityA = a();
                    if (activityA != null) {
                        activityA.runOnUiThread(new Runnable() { // from class: bz
                            @Override // java.lang.Runnable
                            public final void run() {
                                AppWebViewJsBridge.X(this.a, string$default, string$default2);
                            }
                        });
                        return;
                    }
                    return;
                }
                if (intOrNull != null && intOrNull.intValue() == 2) {
                    final boolean z = jsonWrapper.getBoolean("isMultiple", false);
                    final List jsonNodeList = jsonWrapper.getJsonNodeList("previewList");
                    Activity activityA2 = a();
                    if (activityA2 != null) {
                        activityA2.runOnUiThread(new Runnable() { // from class: mz
                            @Override // java.lang.Runnable
                            public final void run() {
                                AppWebViewJsBridge.Y(this.a, z, jsonNodeList, jsonWrapper);
                            }
                        });
                        return;
                    }
                    return;
                }
                if (intOrNull != null && intOrNull.intValue() == 3) {
                    final String string$default3 = JsonWrapper.getString$default(jsonWrapper, "fid", (String) null, 2, (Object) null);
                    final String string$default4 = JsonWrapper.getString$default(jsonWrapper, "dynamicFid", (String) null, 2, (Object) null);
                    Activity activityA3 = a();
                    if (activityA3 != null) {
                        activityA3.runOnUiThread(new Runnable() { // from class: nz
                            @Override // java.lang.Runnable
                            public final void run() {
                                AppWebViewJsBridge.Z(this.a, string$default3, string$default4);
                            }
                        });
                        return;
                    }
                    return;
                }
                if (intOrNull != null && intOrNull.intValue() == 4) {
                    final String string$default5 = JsonWrapper.getString$default(jsonWrapper, SobotProgress.FILE_PATH, (String) null, 2, (Object) null);
                    final String string$default6 = JsonWrapper.getString$default(jsonWrapper, "fileMD5", (String) null, 2, (Object) null);
                    Activity activityA4 = a();
                    if (activityA4 != null) {
                        activityA4.runOnUiThread(new Runnable() { // from class: oz
                            @Override // java.lang.Runnable
                            public final void run() {
                                AppWebViewJsBridge.a0(this.a, string$default5, string$default6);
                            }
                        });
                    }
                }
            }
        } catch (Throwable th) {
            CommonLog.INSTANCE.e("safeThrowable", th);
        }
    }

    @JavascriptInterface
    public final void h5_refreshPage() {
        so5.a.d("AppWebViewJsBridge h5_refreshPage");
        if (ba3.a()) {
            return;
        }
        DefaultConstructorMarker defaultConstructorMarker = null;
        jfc.d(this, "h5_refreshPage", (String) null, 2, (Object) null);
        new H5RefreshPageEvent(defaultConstructorMarker, 1, defaultConstructorMarker).post();
    }

    @JavascriptInterface
    public final void h5_requestPermission(String json) {
        so5.a.d("AppWebViewJsBridge h5_requestPermission json:" + json);
        if (ba3.a()) {
            return;
        }
        c("h5_requestPermission", json);
        String string$default = JsonWrapper.getString$default(new JsonWrapper(json), "type", (String) null, 2, (Object) null);
        final JsonBuilder jsonBuilder = new JsonBuilder();
        if (!Intrinsics.c(string$default, "notification")) {
            jsonBuilder.append("result", false);
            Unit unit = Unit.a;
            g("h5_requestPermission", true, jsonBuilder);
            return;
        }
        BaseActivity baseActivityA = a();
        final BaseActivity baseActivity = baseActivityA instanceof BaseActivity ? baseActivityA : null;
        if (baseActivity != null && !baseActivity.isFinishing() && !baseActivity.isDestroyed()) {
            baseActivity.runOnUiThread(new Runnable() { // from class: tz
                @Override // java.lang.Runnable
                public final void run() {
                    AppWebViewJsBridge.v(baseActivity, this, jsonBuilder);
                }
            });
            return;
        }
        jsonBuilder.append("result", false);
        Unit unit2 = Unit.a;
        g("h5_requestPermission", true, jsonBuilder);
    }

    @JavascriptInterface
    public final void h5_review() {
        so5.a.d("AppWebViewJsBridge h5_review");
        if (ba3.a()) {
            return;
        }
        jfc.d(this, "h5_review", (String) null, 2, (Object) null);
        a64 a64Var = a64.a;
        BaseActivity baseActivityA = a();
        baseActivityA.getClass();
        a64.c(a64Var, baseActivityA, (String) null, 2, (Object) null);
    }

    @JavascriptInterface
    public final void h5_send_activityImage_im(String json) {
        json.getClass();
        so5 so5Var = so5.a;
        so5Var.d("h5_send_activityImage_im, json:" + json);
        JsonWrapper jsonWrapper = new JsonWrapper(json);
        long long$default = JsonWrapper.getLong$default(jsonWrapper, "uid", 0L, 2, (Object) null);
        long long$default2 = JsonWrapper.getLong$default(jsonWrapper, "activityId", 0L, 2, (Object) null);
        String string$default = JsonWrapper.getString$default(jsonWrapper, "title", (String) null, 2, (Object) null);
        String string$default2 = JsonWrapper.getString$default(jsonWrapper, "quoteText", (String) null, 2, (Object) null);
        String string$default3 = JsonWrapper.getString$default(jsonWrapper, "pushText", (String) null, 2, (Object) null);
        String string$default4 = JsonWrapper.getString$default(jsonWrapper, "previewText", (String) null, 2, (Object) null);
        String string$default5 = JsonWrapper.getString$default(jsonWrapper, "icon", (String) null, 2, (Object) null);
        String string$default6 = JsonWrapper.getString$default(jsonWrapper, "link", (String) null, 2, (Object) null);
        String string$default7 = JsonWrapper.getString$default(jsonWrapper, "imageEncode", (String) null, 2, (Object) null);
        so5Var.d("h5_send_activityImage_im(parse), uid:" + long$default + ", activityId:" + long$default2 + ", title:" + string$default + ", icon:" + string$default5 + ", link:" + string$default6 + ", imageEncode:" + string$default7);
        uv0.d(i.b(), kp2.b(), (CoroutineStart) null, new AnonymousClass1(string$default7, long$default, long$default2, string$default, string$default6, string$default5, string$default3, string$default2, string$default4, null), 2, (Object) null);
    }

    @JavascriptInterface
    public final void h5_setFloatingWidget(final String json) {
        final yz yzVar = this.appWebviewJsBridgeCallback;
        if (yzVar == null) {
            return;
        }
        final long j = this.floatingWidgetPageVersion;
        new Handler(Looper.getMainLooper()).post(new Runnable() { // from class: pz
            @Override // java.lang.Runnable
            public final void run() {
                AppWebViewJsBridge.T(yzVar, this, j, json);
            }
        });
    }

    @JavascriptInterface
    public final void h5_share(String json) {
        wha.a.d("AppWebViewJsBridge h5_share json:" + json);
        c("h5_share", json);
        if (z1c.f(json)) {
            return;
        }
        try {
            JsonWrapper jsonWrapper = new JsonWrapper(json);
            if (jsonWrapper.isValid()) {
                int int$default = JsonWrapper.getInt$default(jsonWrapper, "share_type", 0, 2, (Object) null);
                if (int$default != 1) {
                    if (int$default != 2) {
                        return;
                    }
                    y0(jsonWrapper);
                    return;
                }
                List intList = jsonWrapper.getIntList("channel_array");
                ArrayList arrayList = new ArrayList();
                Iterator it = intList.iterator();
                while (it.hasNext()) {
                    yha yhaVarK = in5.k(com.share.model.a.a.b(((Number) it.next()).intValue()));
                    yhaVarK.getClass();
                    arrayList.add(yhaVarK);
                }
                e0(jsonWrapper, arrayList);
            }
        } catch (Throwable th) {
            wha.a.e(th);
        }
    }

    @JavascriptInterface
    public final void h5_share_activityImage(String json) {
        json.getClass();
        so5 so5Var = so5.a;
        so5Var.d("h5_share_activityImage, json:" + json);
        JsonWrapper jsonWrapper = new JsonWrapper(json);
        long long$default = JsonWrapper.getLong$default(jsonWrapper, "activityId", 0L, 2, (Object) null);
        String string$default = JsonWrapper.getString$default(jsonWrapper, "title", (String) null, 2, (Object) null);
        String string$default2 = JsonWrapper.getString$default(jsonWrapper, "quoteText", (String) null, 2, (Object) null);
        String string$default3 = JsonWrapper.getString$default(jsonWrapper, "pushText", (String) null, 2, (Object) null);
        String string$default4 = JsonWrapper.getString$default(jsonWrapper, "previewText", (String) null, 2, (Object) null);
        String string$default5 = JsonWrapper.getString$default(jsonWrapper, "feedContent", (String) null, 2, (Object) null);
        String string$default6 = JsonWrapper.getString$default(jsonWrapper, "icon", (String) null, 2, (Object) null);
        String string$default7 = JsonWrapper.getString$default(jsonWrapper, "link", (String) null, 2, (Object) null);
        String string$default8 = JsonWrapper.getString$default(jsonWrapper, "linkText", (String) null, 2, (Object) null);
        String string$default9 = JsonWrapper.getString$default(jsonWrapper, "imageEncode", (String) null, 2, (Object) null);
        so5Var.d("h5_share_activityImage(parse), activityId:" + long$default + ", title:" + string$default + ", icon:" + string$default6 + ", link:" + string$default7);
        uv0.d(i.b(), kp2.b(), (CoroutineStart) null, new C00901(string$default9, long$default, string$default, string$default5, string$default6, string$default7, string$default2, string$default3, string$default4, string$default8, null), 2, (Object) null);
    }

    @JavascriptInterface
    public final void h5_share_channel() {
        so5.a.d("AppWebViewJsBridge h5_share_channel");
        JsonBuilder jsonBuilder = new JsonBuilder();
        List listA = dia.a();
        ArrayList arrayList = new ArrayList();
        for (Object obj : listA) {
            if (((SharePlatform) obj) != SharePlatform.WEBVIEW_SHARE) {
                arrayList.add(obj);
            }
        }
        ArrayList arrayList2 = new ArrayList(CollectionsKt.x(arrayList, 10));
        Iterator it = arrayList.iterator();
        while (it.hasNext()) {
            arrayList2.add(Integer.valueOf(com.share.model.a.a.c((SharePlatform) it.next())));
        }
        jsonBuilder.appendCollectionInt("channels", arrayList2);
        jfc.d(this, "h5_share_channel", (String) null, 2, (Object) null);
        g("h5_share_channel", true, jsonBuilder);
    }

    @JavascriptInterface
    public final void h5_share_sugo(String json) {
        if (ba3.a()) {
            return;
        }
        so5.a.d("AppWebViewJsBridge h5_share_sugo json:" + json);
        c("h5_share_sugo", json);
        if (z1c.f(json)) {
            return;
        }
        try {
            JsonWrapper jsonWrapper = new JsonWrapper(json);
            if (jsonWrapper.isValid()) {
                int int$default = JsonWrapper.getInt$default(jsonWrapper, "activity_page", 0, 2, (Object) null);
                if (int$default == 1) {
                    f0(this, jsonWrapper, null, 2, null);
                } else if (int$default != 2) {
                    g0(jsonWrapper);
                } else {
                    x0(json);
                }
            }
        } catch (Throwable th) {
            so5.a.e(th);
        }
    }

    @JavascriptInterface
    public final void h5_share_sugo_agency(String json) {
        if (ba3.a()) {
            return;
        }
        so5.a.d("AppWebViewJsBridge h5_share_sugo_agency json:" + json);
        c("h5_share_sugo_agency", json);
        if (z1c.f(json)) {
            return;
        }
        try {
            JsonWrapper jsonWrapper = new JsonWrapper(json);
            if (jsonWrapper.isValid()) {
                h0(jsonWrapper);
            }
        } catch (Throwable th) {
            so5.a.e(th);
        }
    }

    @JavascriptInterface
    public final void h5_share_sugo_outside(String json) {
        if (ba3.a()) {
            return;
        }
        so5.a.d("AppWebViewJsBridge h5_share_sugo_outside json:" + json);
        c("h5_share_sugo_outside", json);
        if (z1c.f(json)) {
            return;
        }
        try {
            JsonWrapper jsonWrapper = new JsonWrapper(json);
            if (jsonWrapper.isValid()) {
                j0(jsonWrapper);
            }
        } catch (Throwable th) {
            so5.a.e(th);
        }
    }

    @JavascriptInterface
    public final void h5_showFreeSpinsRecharge() {
        so5.a.d("AppWebViewJsBridge h5_showFreeSpinsRecharge");
        if (ba3.a()) {
            return;
        }
        jfc.d(this, "h5_showFreeSpinsRecharge", (String) null, 2, (Object) null);
        if (RechargeObserver.a.m()) {
            Activity activityA = a();
            if (activityA != null) {
                activityA.runOnUiThread(new Runnable() { // from class: rz
                    @Override // java.lang.Runnable
                    public final void run() {
                        AppWebViewJsBridge.y(this.a);
                    }
                });
            }
        } else {
            ToastUtil.c(dm9.s(a69.hh));
        }
        new DisMissWebDialogEvent().post();
    }

    public void j(br appJsBridge) {
        appJsBridge.getClass();
        so5 so5Var = so5.a;
        e4 e4Var = e4.a;
        so5Var.d("AppWebViewJsBridge obtainAccessToken token:" + e4Var.e());
        m(e4Var.e());
    }

    public Map k() {
        LinkedHashMap linkedHashMap = new LinkedHashMap();
        AppInfoUtils appInfoUtils = AppInfoUtils.INSTANCE;
        linkedHashMap.put("pkg", appInfoUtils.getApplicationId());
        linkedHashMap.put("versionName", appInfoUtils.getVersionName());
        linkedHashMap.put("versionCode", String.valueOf(appInfoUtils.getVersionCode()));
        linkedHashMap.put("version", ok.d());
        return linkedHashMap;
    }

    public void l(JsonBuilder resultJson) {
        resultJson.getClass();
        JsonBuilder jsonBuilder = new JsonBuilder();
        if (e4.g()) {
            e4 e4Var = e4.a;
            jsonBuilder.append("uid", String.valueOf(e4Var.meUid()));
            jsonBuilder.append("userId", String.valueOf(e4Var.h()));
            jsonBuilder.append("country", MeExtendMkv.INSTANCE.meCountry());
            jsonBuilder.append("region", SettingMeMkv.a.S0());
            PbServiceClient.MUser thisUser = MeUserService.getThisUser();
            if (thisUser != null) {
                jsonBuilder.append("name", thisUser.getNickname());
                jsonBuilder.append("gendar", thisUser.getGender());
                jsonBuilder.append("avatar", thisUser.getAvatar());
                jsonBuilder.append("birthday", String.valueOf(thisUser.getBirthday()));
            }
        }
        resultJson.append("user", jsonBuilder);
        JsonBuilder jsonBuilder2 = new JsonBuilder();
        jsonBuilder2.append("did", DeviceInfoKt.deviceAndroidId());
        jsonBuilder2.append("os", DeviceInfoKt.deviceAndroidOS());
        AppInfoUtils appInfoUtils = AppInfoUtils.INSTANCE;
        jsonBuilder2.append("pkg", appInfoUtils.getApplicationId());
        jsonBuilder2.append("versionName", appInfoUtils.getVersionName());
        jsonBuilder2.append("versionCode", appInfoUtils.getVersionCode());
        jsonBuilder2.append("version", ok.d());
        jsonBuilder2.append("channel", py.a.c());
        jsonBuilder2.append("mcc", DeviceInfoKt.deviceMcc());
        jsonBuilder2.append("lang", nc5.c());
        jsonBuilder2.append("locale", nc5.b());
        jsonBuilder2.append("timezone", TimeUtilsKt.deviceTimeZoneCode());
        resultJson.append("device", jsonBuilder2);
    }

    public void n() {
        yz yzVar = this.appWebviewJsBridgeCallback;
        if (yzVar != null) {
            yzVar.c(a());
        }
    }

    public void o(Activity activity, boolean disableSleep) {
    }

    public List p() {
        return CollectionsKt.p(new String[]{"h5_share", "h5_internalShare", "h5_share_sugo", "h5_review", "h5_previewEffect", "h5_giftPanel", "h5_eventReport", "h5_firebase_tracking", "h5_share_sugo_outside", "h5_share_sugo_agency", "h5_showFreeSpinsRecharge", "h5_auto_seatdown", "h5_native_toast", "h5_memory_handle", "h5_share_channel", "h5_obtainPhonePrefix", "h5_getPermission", "h5_requestPermission", "h5_joinMemberPanel", "h5_refreshPage", "h5_setFloatingWidget"});
    }

    @JavascriptInterface
    public final void receiveDataFromUnity(String params) {
        ssb.a.d("(H5)receiveDataFromUnity: " + params);
        if (params == null || params.length() == 0) {
            return;
        }
        uv0.d(i.b(), (CoroutineContext) null, (CoroutineStart) null, new receiveDataFromUnity.1(params, this, (yy1) null), 3, (Object) null);
    }

    @Metadata(d1 = {"\u0000\u0012\n\u0002\u0018\u0002\n\u0002\u0018\u0002\n\u0000\n\u0002\u0010\u0000\n\u0002\b\u0005\u0018\u00002\u00020\u0001B\u0013\u0012\n\b\u0002\u0010\u0002\u001a\u0004\u0018\u00010\u0003¢\u0006\u0004\b\u0004\u0010\u0005R\u0013\u0010\u0002\u001a\u0004\u0018\u00010\u0003¢\u0006\b\n\u0000\u001a\u0004\b\u0006\u0010\u0007¨\u0006\b"}, d2 = {"Lcom/web/AppWebViewJsBridge$CloseWebViewDialog;", "Lcom/common/base/event/BaseEvent;", "sender", "", "<init>", "(Ljava/lang/Object;)V", "getSender", "()Ljava/lang/Object;", "voicemaker-apk:sugo_v2.52.0.2_sugo_GPVoicemakerrelease"}, k = 1, mv = {2, 4, 0}, xi = STAvatarParams.ST_AVATAR_CTRL_JAW_POINT_LENGTH)
    public static final class CloseWebViewDialog extends BaseEvent {
        private final Object sender;

        public /* synthetic */ CloseWebViewDialog(Object obj, int i, DefaultConstructorMarker defaultConstructorMarker) {
            this((i & 1) != 0 ? null : obj);
        }

        public final Object getSender() {
            return this.sender;
        }

        public CloseWebViewDialog(Object obj) {
            super(obj);
            this.sender = obj;
        }

        /* JADX WARN: Illegal instructions before constructor call */
        public CloseWebViewDialog() {
            DefaultConstructorMarker defaultConstructorMarker = null;
            this(defaultConstructorMarker, 1, defaultConstructorMarker);
        }
    }

    @Metadata(d1 = {"\u0000\u0012\n\u0002\u0018\u0002\n\u0002\u0018\u0002\n\u0000\n\u0002\u0010\u0000\n\u0002\b\u0005\u0018\u00002\u00020\u0001B\u0013\u0012\n\b\u0002\u0010\u0002\u001a\u0004\u0018\u00010\u0003¢\u0006\u0004\b\u0004\u0010\u0005R\u0013\u0010\u0002\u001a\u0004\u0018\u00010\u0003¢\u0006\b\n\u0000\u001a\u0004\b\u0006\u0010\u0007¨\u0006\b"}, d2 = {"Lcom/web/AppWebViewJsBridge$H5RefreshPageEvent;", "Lcom/common/base/event/BaseEvent;", "sender", "", "<init>", "(Ljava/lang/Object;)V", "getSender", "()Ljava/lang/Object;", "voicemaker-apk:sugo_v2.52.0.2_sugo_GPVoicemakerrelease"}, k = 1, mv = {2, 4, 0}, xi = STAvatarParams.ST_AVATAR_CTRL_JAW_POINT_LENGTH)
    public static final class H5RefreshPageEvent extends BaseEvent {
        private final Object sender;

        public /* synthetic */ H5RefreshPageEvent(Object obj, int i, DefaultConstructorMarker defaultConstructorMarker) {
            this((i & 1) != 0 ? null : obj);
        }

        public final Object getSender() {
            return this.sender;
        }

        public H5RefreshPageEvent(Object obj) {
            super(obj);
            this.sender = obj;
        }

        /* JADX WARN: Illegal instructions before constructor call */
        public H5RefreshPageEvent() {
            DefaultConstructorMarker defaultConstructorMarker = null;
            this(defaultConstructorMarker, 1, defaultConstructorMarker);
        }
    }

    public /* synthetic */ AppWebViewJsBridge(WebView webView, yz yzVar, int i, DefaultConstructorMarker defaultConstructorMarker) {
        this(webView, (i & 2) != 0 ? null : yzVar);
    }
}
