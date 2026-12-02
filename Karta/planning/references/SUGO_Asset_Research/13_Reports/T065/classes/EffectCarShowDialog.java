package com.voicemaker.main.equipment.dialog;

import android.content.Context;
import android.os.Binder;
import android.os.Bundle;
import android.os.IBinder;
import android.util.AttributeSet;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.FrameLayout;
import android.widget.LinearLayout;
import com.biz.audio.gift.effect.EffectAnimView;
import com.common.base.widget.dialog.BaseFitSysWinDialogFragment;
import com.common.base.widget.smartrefresh.drawable.BizLoadingView;
import com.voicemaker.main.equipment.dialog.EffectCarShowDialog;
import com.voicemaker.main.equipment.utils.CarDownLoadProgressHandler;
import com.voicemaker.main.equipment.utils.DownloadCarKt;
import com.voicemaker.main.tip.MainTabDirectedEvent;
import com.voicemaker.protobuf.PbCommon;
import com.voicemaker.protobuf.PbServiceGift;
import com.voicemaker.protobuf.PbServiceUser;
import defpackage.zz2;
import java.util.List;
import kotlin.Metadata;
import kotlin.Unit;
import kotlin.jvm.functions.Function0;
import kotlin.jvm.functions.Function1;
import kotlin.jvm.internal.DefaultConstructorMarker;
import kotlin.jvm.internal.Intrinsics;
import libx.android.design.core.featuring.LibxImageView;
import org.greenrobot.eventbus.ThreadMode;
import proto.party.PartyTask$PTNtyRocketFinish;

/* JADX INFO: loaded from: C:\Users\TAWAB\Documents\Devs\Lego\SUGO_Asset_Research\tools\T050-static\classes6.dex */
@Metadata(d1 = {"\u0000ª\u0001\n\u0002\u0018\u0002\n\u0002\u0018\u0002\n\u0002\u0018\u0002\n\u0002\u0010\u0002\n\u0002\b\u0003\n\u0002\u0010\u000e\n\u0002\b\b\n\u0002\u0010\b\n\u0002\b\u0002\n\u0002\u0018\u0002\n\u0002\b\u0003\n\u0002\u0018\u0002\n\u0002\b\u0002\n\u0002\u0010\u000b\n\u0002\b\u0002\n\u0002\u0018\u0002\n\u0000\n\u0002\u0018\u0002\n\u0002\b\u0005\n\u0002\u0018\u0002\n\u0002\b\n\n\u0002\u0018\u0002\n\u0002\b\u0003\n\u0002\u0018\u0002\n\u0002\b\u0003\n\u0002\u0018\u0002\n\u0002\b\u0003\n\u0002\u0018\u0002\n\u0002\b\u0007\n\u0002\u0018\u0002\n\u0002\b\u0006\n\u0002\u0018\u0002\n\u0002\b\u0003\n\u0002\u0018\u0002\n\u0002\b\u0003\n\u0002\u0018\u0002\n\u0002\b\u0005\n\u0002\u0018\u0002\n\u0002\b\u0003\n\u0002\u0018\u0002\n\u0002\b\u0003\n\u0002\u0010 \n\u0002\b\n\u0018\u0000 h2\u00020\u0001:\u0002ijB\u0019\u0012\u0010\b\u0002\u0010\u0004\u001a\n\u0012\u0004\u0012\u00020\u0003\u0018\u00010\u0002¢\u0006\u0004\b\u0005\u0010\u0006J#\u0010\n\u001a\u00020\u00032\b\u0010\b\u001a\u0004\u0018\u00010\u00072\b\u0010\t\u001a\u0004\u0018\u00010\u0007H\u0002¢\u0006\u0004\b\n\u0010\u000bJ\u000f\u0010\f\u001a\u00020\u0003H\u0002¢\u0006\u0004\b\f\u0010\rJ\u000f\u0010\u000e\u001a\u00020\u0003H\u0002¢\u0006\u0004\b\u000e\u0010\rJ\u000f\u0010\u000f\u001a\u00020\u0003H\u0002¢\u0006\u0004\b\u000f\u0010\rJ\u000f\u0010\u0011\u001a\u00020\u0010H\u0014¢\u0006\u0004\b\u0011\u0010\u0012J\u0019\u0010\u0015\u001a\u00020\u00032\b\u0010\u0014\u001a\u0004\u0018\u00010\u0013H\u0016¢\u0006\u0004\b\u0015\u0010\u0016J\u000f\u0010\u0018\u001a\u00020\u0017H\u0014¢\u0006\u0004\b\u0018\u0010\u0019J\u000f\u0010\u001b\u001a\u00020\u001aH\u0014¢\u0006\u0004\b\u001b\u0010\u001cJ\u001f\u0010!\u001a\u00020\u00032\u0006\u0010\u001e\u001a\u00020\u001d2\u0006\u0010 \u001a\u00020\u001fH\u0014¢\u0006\u0004\b!\u0010\"J\u000f\u0010#\u001a\u00020\u0003H\u0016¢\u0006\u0004\b#\u0010\rJ\u000f\u0010$\u001a\u00020\u0003H\u0016¢\u0006\u0004\b$\u0010\rJ\u0017\u0010'\u001a\u00020\u00032\u0006\u0010&\u001a\u00020%H\u0007¢\u0006\u0004\b'\u0010(R\u001f\u0010\u0004\u001a\n\u0012\u0004\u0012\u00020\u0003\u0018\u00010\u00028\u0006¢\u0006\f\n\u0004\b)\u0010*\u001a\u0004\b+\u0010,R\u0014\u0010/\u001a\u00020\u00078\u0002X\u0082\u0004¢\u0006\u0006\n\u0004\b-\u0010.R\u0016\u00103\u001a\u0002008\u0002@\u0002X\u0082.¢\u0006\u0006\n\u0004\b1\u00102R\u0018\u00107\u001a\u0004\u0018\u0001048\u0002@\u0002X\u0082\u000e¢\u0006\u0006\n\u0004\b5\u00106R\u0016\u0010;\u001a\u0002088\u0002@\u0002X\u0082.¢\u0006\u0006\n\u0004\b9\u0010:R\u0018\u0010?\u001a\u0004\u0018\u00010<8\u0002@\u0002X\u0082\u000e¢\u0006\u0006\n\u0004\b=\u0010>R\u0016\u0010A\u001a\u00020\u00078\u0002@\u0002X\u0082.¢\u0006\u0006\n\u0004\b@\u0010.R\u0016\u0010C\u001a\u00020\u00078\u0002@\u0002X\u0082.¢\u0006\u0006\n\u0004\bB\u0010.R\u0018\u0010G\u001a\u0004\u0018\u00010D8\u0002@\u0002X\u0082\u000e¢\u0006\u0006\n\u0004\bE\u0010FR\u0018\u0010J\u001a\u0004\u0018\u00010\u00108\u0002@\u0002X\u0082\u000e¢\u0006\u0006\n\u0004\bH\u0010IR\u0018\u0010N\u001a\u0004\u0018\u00010K8\u0002@\u0002X\u0082\u000e¢\u0006\u0006\n\u0004\bL\u0010MR\u0018\u0010R\u001a\u0004\u0018\u00010O8\u0002@\u0002X\u0082\u000e¢\u0006\u0006\n\u0004\bP\u0010QR\u0018\u0010V\u001a\u0004\u0018\u00010S8\u0002@\u0002X\u0082\u000e¢\u0006\u0006\n\u0004\bT\u0010UR\u0018\u0010X\u001a\u0004\u0018\u00010\u00108\u0002@\u0002X\u0082\u000e¢\u0006\u0006\n\u0004\bW\u0010IR\u0018\u0010\\\u001a\u0004\u0018\u00010Y8\u0002@\u0002X\u0082\u000e¢\u0006\u0006\n\u0004\bZ\u0010[R\u0018\u0010`\u001a\u0004\u0018\u00010]8\u0002@\u0002X\u0082\u000e¢\u0006\u0006\n\u0004\b^\u0010_R\u001e\u0010d\u001a\n\u0012\u0004\u0012\u00020]\u0018\u00010a8\u0002@\u0002X\u0082\u000e¢\u0006\u0006\n\u0004\bb\u0010cR\u0016\u0010g\u001a\u00020\u001a8\u0002@\u0002X\u0082\u000e¢\u0006\u0006\n\u0004\be\u0010f¨\u0006k"}, d2 = {"Lcom/voicemaker/main/equipment/dialog/EffectCarShowDialog;", "Lcom/common/base/widget/dialog/BaseFitSysWinDialogFragment;", "Lkotlin/Function0;", "", "onDismiss", "<init>", "(Lkotlin/jvm/functions/Function0;)V", "", "fid", "md5", "T0", "(Ljava/lang/String;Ljava/lang/String;)V", "S0", "()V", "U0", "R0", "", "getLayoutResId", "()I", "Landroid/os/Bundle;", "savedInstanceState", "onCreate", "(Landroid/os/Bundle;)V", "Lecb;", "getSystemWindowConfig", "()Lecb;", "", "needEventBus", "()Z", "Landroid/view/View;", "view", "Landroid/view/LayoutInflater;", "inflater", "initViews", "(Landroid/view/View;Landroid/view/LayoutInflater;)V", "onDetach", "dismiss", "Lcom/voicemaker/main/equipment/utils/CarDownLoadProgressHandler$Result;", "result", "downloadResult", "(Lcom/voicemaker/main/equipment/utils/CarDownLoadProgressHandler$Result;)V", "h", "Lkotlin/jvm/functions/Function0;", "getOnDismiss", "()Lkotlin/jvm/functions/Function0;", "i", "Ljava/lang/String;", "tag", "Landroid/widget/FrameLayout;", "j", "Landroid/widget/FrameLayout;", "container", "Lcom/biz/audio/gift/effect/EffectAnimView;", "k", "Lcom/biz/audio/gift/effect/EffectAnimView;", "animationView", "Landroid/widget/LinearLayout;", "l", "Landroid/widget/LinearLayout;", "llLoading", "Lcom/common/base/widget/smartrefresh/drawable/BizLoadingView;", "m", "Lcom/common/base/widget/smartrefresh/drawable/BizLoadingView;", "loadingView", "n", "downloadFid", "o", "downloadMd5", "Lcom/voicemaker/protobuf/PbServiceGift$CustomizedGiftInfo;", "p", "Lcom/voicemaker/protobuf/PbServiceGift$CustomizedGiftInfo;", "customizedGiftInfo", "q", "Ljava/lang/Integer;", "carTypeV2", "Lcom/voicemaker/protobuf/PbCommon$CpCarJoinExtraInfo;", "r", "Lcom/voicemaker/protobuf/PbCommon$CpCarJoinExtraInfo;", "cpCarJoinExtraInfo", "Lcom/voicemaker/protobuf/PbServiceGift$CPAvatarCustomInfo;", "s", "Lcom/voicemaker/protobuf/PbServiceGift$CPAvatarCustomInfo;", "cpAvatarCustomizeInfo", "Lcom/voicemaker/protobuf/PbServiceGift$KeepsakeExtendInfo;", "t", "Lcom/voicemaker/protobuf/PbServiceGift$KeepsakeExtendInfo;", "keepsakeExtendInfo", "u", "giftType", "Llibx/android/design/core/featuring/LibxImageView;", "v", "Llibx/android/design/core/featuring/LibxImageView;", "close", "Lcom/voicemaker/protobuf/PbServiceUser$UserAvatarInfo;", "w", "Lcom/voicemaker/protobuf/PbServiceUser$UserAvatarInfo;", "fromUser", "", "x", "Ljava/util/List;", "toUid", "y", "Z", "hasInvokedDismiss", "z", "a", "b", "voicemaker-apk:sugo_v2.52.0.2_sugo_GPVoicemakerrelease"}, k = 1, mv = {2, 4, 0}, xi = 48)
public final class EffectCarShowDialog extends BaseFitSysWinDialogFragment {

    /* JADX INFO: renamed from: z, reason: from kotlin metadata */
    public static final Companion INSTANCE = new Companion(null);

    /* JADX INFO: renamed from: h, reason: from kotlin metadata */
    private final Function0 onDismiss;

    /* JADX INFO: renamed from: i, reason: from kotlin metadata */
    private final String tag;

    /* JADX INFO: renamed from: j, reason: from kotlin metadata */
    private FrameLayout container;

    /* JADX INFO: renamed from: k, reason: from kotlin metadata */
    private EffectAnimView animationView;

    /* JADX INFO: renamed from: l, reason: from kotlin metadata */
    private LinearLayout llLoading;

    /* JADX INFO: renamed from: m, reason: from kotlin metadata */
    private BizLoadingView loadingView;

    /* JADX INFO: renamed from: n, reason: from kotlin metadata */
    private String downloadFid;

    /* JADX INFO: renamed from: o, reason: from kotlin metadata */
    private String downloadMd5;

    /* JADX INFO: renamed from: p, reason: from kotlin metadata */
    private PbServiceGift.CustomizedGiftInfo customizedGiftInfo;

    /* JADX INFO: renamed from: q, reason: from kotlin metadata */
    private Integer carTypeV2;

    /* JADX INFO: renamed from: r, reason: from kotlin metadata */
    private PbCommon.CpCarJoinExtraInfo cpCarJoinExtraInfo;

    /* JADX INFO: renamed from: s, reason: from kotlin metadata */
    private PbServiceGift.CPAvatarCustomInfo cpAvatarCustomizeInfo;

    /* JADX INFO: renamed from: t, reason: from kotlin metadata */
    private PbServiceGift.KeepsakeExtendInfo keepsakeExtendInfo;

    /* JADX INFO: renamed from: u, reason: from kotlin metadata */
    private Integer giftType;

    /* JADX INFO: renamed from: v, reason: from kotlin metadata */
    private LibxImageView close;

    /* JADX INFO: renamed from: w, reason: from kotlin metadata */
    private PbServiceUser.UserAvatarInfo fromUser;

    /* JADX INFO: renamed from: x, reason: from kotlin metadata */
    private List toUid;

    /* JADX INFO: renamed from: y, reason: from kotlin metadata */
    private boolean hasInvokedDismiss;

    /* JADX INFO: renamed from: com.voicemaker.main.equipment.dialog.EffectCarShowDialog$a, reason: from kotlin metadata */
    @Metadata(d1 = {"\u0000Z\n\u0002\u0018\u0002\n\u0002\u0010\u0000\n\u0002\b\u0002\n\u0002\u0010\u000e\n\u0002\b\u0002\n\u0002\u0018\u0002\n\u0000\n\u0002\u0018\u0002\n\u0000\n\u0002\u0018\u0002\n\u0000\n\u0002\u0018\u0002\n\u0000\n\u0002\u0010 \n\u0000\n\u0002\u0010\b\n\u0002\b\u0002\n\u0002\u0018\u0002\n\u0000\n\u0002\u0010\u000b\n\u0000\n\u0002\u0018\u0002\n\u0002\u0010\u0002\n\u0002\b\u0002\n\u0002\u0018\u0002\n\u0002\b\u0003\b\u0086\u0003\u0018\u00002\u00020\u0001B\t\b\u0002¢\u0006\u0004\b\u0002\u0010\u0003J©\u0001\u0010\u001d\u001a\u00020\u001c2\u0006\u0010\u0005\u001a\u00020\u00042\u0006\u0010\u0006\u001a\u00020\u00042\n\b\u0002\u0010\b\u001a\u0004\u0018\u00010\u00072\n\b\u0002\u0010\n\u001a\u0004\u0018\u00010\t2\n\b\u0002\u0010\f\u001a\u0004\u0018\u00010\u000b2\n\b\u0002\u0010\u000e\u001a\u0004\u0018\u00010\r2\u0010\b\u0002\u0010\u0010\u001a\n\u0012\u0004\u0012\u00020\r\u0018\u00010\u000f2\n\b\u0002\u0010\u0012\u001a\u0004\u0018\u00010\u00112\n\b\u0002\u0010\u0013\u001a\u0004\u0018\u00010\u00112\n\b\u0002\u0010\u0015\u001a\u0004\u0018\u00010\u00142\b\b\u0002\u0010\u0017\u001a\u00020\u00162\u0010\b\u0002\u0010\u001a\u001a\n\u0012\u0004\u0012\u00020\u0019\u0018\u00010\u00182\b\b\u0002\u0010\u001b\u001a\u00020\u0016¢\u0006\u0004\b\u001d\u0010\u001e¨\u0006\u001f"}, d2 = {"Lcom/voicemaker/main/equipment/dialog/EffectCarShowDialog$a;", "", "<init>", "()V", "", "fid", "md5", "Lcom/voicemaker/protobuf/PbServiceGift$CustomizedGiftInfo;", "customizedGiftInfo", "Lcom/voicemaker/protobuf/PbServiceGift$CPAvatarCustomInfo;", "cpAvatarCustomInfo", "Lcom/voicemaker/protobuf/PbServiceGift$KeepsakeExtendInfo;", "keepsakeExtendInfo", "Lcom/voicemaker/protobuf/PbServiceUser$UserAvatarInfo;", "fromUser", "", "toUid", "", "giftType", "carTypeV2", "Lcom/voicemaker/protobuf/PbCommon$CpCarJoinExtraInfo;", "cpCarJoinExtraInfo", "", "blockOutsideDismiss", "Lkotlin/Function0;", "", "onDismiss", "close", "Lcom/voicemaker/main/equipment/dialog/EffectCarShowDialog;", "a", "(Ljava/lang/String;Ljava/lang/String;Lcom/voicemaker/protobuf/PbServiceGift$CustomizedGiftInfo;Lcom/voicemaker/protobuf/PbServiceGift$CPAvatarCustomInfo;Lcom/voicemaker/protobuf/PbServiceGift$KeepsakeExtendInfo;Lcom/voicemaker/protobuf/PbServiceUser$UserAvatarInfo;Ljava/util/List;Ljava/lang/Integer;Ljava/lang/Integer;Lcom/voicemaker/protobuf/PbCommon$CpCarJoinExtraInfo;ZLkotlin/jvm/functions/Function0;Z)Lcom/voicemaker/main/equipment/dialog/EffectCarShowDialog;", "voicemaker-apk:sugo_v2.52.0.2_sugo_GPVoicemakerrelease"}, k = 1, mv = {2, 4, 0}, xi = 48)
    public static final class Companion {
        public /* synthetic */ Companion(DefaultConstructorMarker defaultConstructorMarker) {
            this();
        }

        public final EffectCarShowDialog a(String fid, String md5, PbServiceGift.CustomizedGiftInfo customizedGiftInfo, PbServiceGift.CPAvatarCustomInfo cpAvatarCustomInfo, PbServiceGift.KeepsakeExtendInfo keepsakeExtendInfo, PbServiceUser.UserAvatarInfo fromUser, List toUid, Integer giftType, Integer carTypeV2, PbCommon.CpCarJoinExtraInfo cpCarJoinExtraInfo, boolean blockOutsideDismiss, Function0 onDismiss, boolean close) {
            fid.getClass();
            md5.getClass();
            Bundle bundle = new Bundle();
            bundle.putBinder("binder", new b(fid, md5, customizedGiftInfo, cpAvatarCustomInfo, keepsakeExtendInfo, fromUser, toUid, giftType, carTypeV2, cpCarJoinExtraInfo, close));
            zz2.a.a(bundle, blockOutsideDismiss);
            EffectCarShowDialog effectCarShowDialog = new EffectCarShowDialog(onDismiss);
            effectCarShowDialog.setArguments(bundle);
            return effectCarShowDialog;
        }

        private Companion() {
        }
    }

    @Metadata(d1 = {"\u0000\u0011\n\u0000\n\u0002\u0018\u0002\n\u0002\u0010\u0002\n\u0002\b\u0003*\u0001\u0000\b\n\u0018\u00002\u00020\u0001J\u000f\u0010\u0003\u001a\u00020\u0002H\u0016¢\u0006\u0004\b\u0003\u0010\u0004¨\u0006\u0005"}, d2 = {"com/voicemaker/main/equipment/dialog/EffectCarShowDialog$d", "Lcom/biz/audio/gift/effect/EffectAnimView$a;", "", "onEffectAnimPlayFinish", "()V", "voicemaker-apk:sugo_v2.52.0.2_sugo_GPVoicemakerrelease"}, k = 1, mv = {2, 4, 0}, xi = 48)
    public static final class d extends EffectAnimView.a {
        d(EffectAnimView effectAnimView) {
            super(effectAnimView);
        }

        public void onEffectAnimPlayFinish() {
            EffectCarShowDialog.this.dismiss();
        }
    }

    public EffectCarShowDialog(Function0<Unit> function0) {
        this.onDismiss = function0;
        this.tag = EffectCarShowDialog.class.getCanonicalName() + "-" + hashCode();
    }

    public static void O0(EffectCarShowDialog effectCarShowDialog, View view) {
        effectCarShowDialog.dismiss();
    }

    public static void P0(EffectCarShowDialog effectCarShowDialog, View view) {
        effectCarShowDialog.dismiss();
    }

    private final void R0() {
        LinearLayout linearLayout = this.llLoading;
        if (linearLayout == null) {
            Intrinsics.q("llLoading");
            linearLayout = null;
        }
        linearLayout.setVisibility(8);
        BizLoadingView bizLoadingView = this.loadingView;
        if (bizLoadingView != null) {
            r43.y(bizLoadingView);
        }
    }

    /* JADX INFO: Access modifiers changed from: private */
    public final void S0() {
        if (this.hasInvokedDismiss) {
            return;
        }
        Function0 function0 = this.onDismiss;
        if (function0 != null) {
            function0.invoke();
        }
        this.hasInvokedDismiss = true;
    }

    private final void T0(String fid, String md5) {
        if (fid == null || fid.length() == 0 || md5 == null || md5.length() == 0) {
            return;
        }
        yv2 yv2VarD = cw2.d(ug3.b(md5), "Car join", fid);
        so5.a.d(this.tag + ",performAnim,fid=" + fid + ",md5=" + md5 + "，effectAnim=" + yv2VarD);
        if (yv2VarD == null) {
            U0();
            DownloadCarKt.a(fid, md5, true);
            return;
        }
        R0();
        EffectAnimView effectAnimView = this.animationView;
        if (effectAnimView != null) {
            EffectAnimView.c(effectAnimView, yv2VarD, this.customizedGiftInfo, this.cpAvatarCustomizeInfo, this.keepsakeExtendInfo, this.giftType, this.fromUser, this.toUid, new d(effectAnimView), (Float) null, (PartyTask$PTNtyRocketFinish) null, this.carTypeV2, this.cpCarJoinExtraInfo, (Function1) null, 4864, (Object) null);
        }
    }

    private final void U0() {
        if (rq1.a.a()) {
            BizLoadingView bizLoadingView = this.loadingView;
            if (bizLoadingView != null) {
                bizLoadingView.c();
                return;
            }
            return;
        }
        LinearLayout linearLayout = this.llLoading;
        if (linearLayout == null) {
            Intrinsics.q("llLoading");
            linearLayout = null;
        }
        linearLayout.setVisibility(0);
    }

    public void dismiss() {
        S0();
        super/*libx.android.design.dialog.LibxDialogFragment*/.dismiss();
    }

    @e5b(threadMode = ThreadMode.MAIN)
    public final void downloadResult(CarDownLoadProgressHandler.Result result) {
        result.getClass();
        if (!result.getFlag()) {
            so5.a.d(this.tag + ",downloadResult,下载失败，downloadMd5=" + result.getDownloadMd5() + ",downloadUrl=" + result.getDownloadUrl());
            z17.a.a(result.getErrorCode(), result.getErrorMsg());
            return;
        }
        if (!result.getIsSuccess()) {
            U0();
            return;
        }
        so5.a.d(this.tag + ",downloadResult,下载成功，downloadMd5=" + result.getDownloadMd5() + ",downloadUrl=" + result.getDownloadUrl());
        T0(result.getDownloadUrl(), result.getDownloadMd5());
    }

    protected int getLayoutResId() {
        return i59.G3;
    }

    protected ecb getSystemWindowConfig() {
        ecb systemWindowConfig = super.getSystemWindowConfig();
        systemWindowConfig.k(false);
        systemWindowConfig.j(false);
        return systemWindowConfig;
    }

    protected void initViews(View view, LayoutInflater inflater) {
        String fid;
        String md5;
        view.getClass();
        inflater.getClass();
        Bundle arguments = getArguments();
        String str = null;
        IBinder binder = arguments != null ? arguments.getBinder("binder") : null;
        b bVar = binder instanceof b ? (b) binder : null;
        String str2 = "";
        if (bVar == null || (fid = bVar.getFid()) == null) {
            fid = "";
        }
        this.downloadFid = fid;
        if (bVar != null && (md5 = bVar.getMd5()) != null) {
            str2 = md5;
        }
        this.downloadMd5 = str2;
        this.customizedGiftInfo = bVar != null ? bVar.getCustomizedGiftInfo() : null;
        this.cpAvatarCustomizeInfo = bVar != null ? bVar.getCpAvatarCustomInfo() : null;
        this.keepsakeExtendInfo = bVar != null ? bVar.getKeepsakeExtendInfo() : null;
        this.carTypeV2 = bVar != null ? bVar.getCarTypeV2() : null;
        this.cpCarJoinExtraInfo = bVar != null ? bVar.getCpCarJoinExtraInfo() : null;
        this.giftType = bVar != null ? bVar.getGiftType() : null;
        this.fromUser = bVar != null ? bVar.getFromUser() : null;
        this.toUid = bVar != null ? bVar.getToUid() : null;
        View viewFindViewById = view.findViewById(v49.Za);
        viewFindViewById.getClass();
        this.container = (FrameLayout) viewFindViewById;
        View viewFindViewById2 = view.findViewById(v49.N90);
        viewFindViewById2.getClass();
        this.llLoading = (LinearLayout) viewFindViewById2;
        this.loadingView = view.findViewById(v49.ns0);
        this.close = view.findViewById(v49.IJ);
        Context contextRequireContext = requireContext();
        contextRequireContext.getClass();
        this.animationView = new EffectAnimView(contextRequireContext, (AttributeSet) null, 0, 6, (DefaultConstructorMarker) null);
        FrameLayout frameLayout = this.container;
        if (frameLayout == null) {
            Intrinsics.q("container");
            frameLayout = null;
        }
        frameLayout.addView((View) this.animationView, -1, -1);
        String str3 = this.downloadFid;
        if (str3 == null) {
            Intrinsics.q("downloadFid");
            str3 = null;
        }
        String str4 = this.downloadMd5;
        if (str4 == null) {
            Intrinsics.q("downloadMd5");
        } else {
            str = str4;
        }
        T0(str3, str);
        view.findViewById(v49.A9).setOnClickListener(new View.OnClickListener() { // from class: fw2
            @Override // android.view.View.OnClickListener
            public final void onClick(View view2) {
                EffectCarShowDialog.P0(this.a, view2);
            }
        });
        ((ViewGroup) view.findViewById(v49.Pm0)).setOnClickListener(new View.OnClickListener() { // from class: gw2
            @Override // android.view.View.OnClickListener
            public final void onClick(View view2) {
                EffectCarShowDialog.O0(this.a, view2);
            }
        });
        LibxImageView libxImageView = this.close;
        if (libxImageView != null) {
            libxImageView.setOnClickListener(new c());
        }
        LibxImageView libxImageView2 = this.close;
        if (libxImageView2 != null) {
            libxImageView2.setVisibility(bVar != null ? bVar.getClose() : false ? 0 : 8);
        }
    }

    protected boolean needEventBus() {
        return true;
    }

    public void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        zz2.a.b(this);
    }

    public void onDetach() {
        super.onDetach();
        EffectAnimView effectAnimView = this.animationView;
        if (effectAnimView != null) {
            effectAnimView.d();
        }
    }

    @Metadata(d1 = {"\u0000\u001d\n\u0000\n\u0002\u0018\u0002\n\u0002\u0018\u0002\n\u0000\n\u0002\u0010\b\n\u0000\n\u0002\u0010\u0002\n\u0002\b\u0003*\u0001\u0000\b\n\u0018\u00002\u00020\u0001J\u001f\u0010\u0007\u001a\u00020\u00062\u0006\u0010\u0003\u001a\u00020\u00022\u0006\u0010\u0005\u001a\u00020\u0004H\u0016¢\u0006\u0004\b\u0007\u0010\b¨\u0006\t"}, d2 = {"com/voicemaker/main/equipment/dialog/EffectCarShowDialog$c", "Lf8c;", "Landroid/view/View;", "v", "", "id", "", "onClick", "(Landroid/view/View;I)V", "voicemaker-apk:sugo_v2.52.0.2_sugo_GPVoicemakerrelease"}, k = 1, mv = {2, 4, 0}, xi = 48)
    public static final class c implements f8c {
        c() {
        }

        public void onClick(View v, int id) {
            v.getClass();
            EffectCarShowDialog.this.S0();
            EffectCarShowDialog.this.dismissSafely();
        }

        public /* synthetic */ boolean resolveViewClick(View view, int i) {
            return c8c.b(this, view, i);
        }

        public /* synthetic */ void onClick(View view) {
            c8c.a(this, view);
        }
    }

    /* JADX WARN: Illegal instructions before constructor call */
    public EffectCarShowDialog() {
        Function0 function0 = null;
        this(function0, 1, function0);
    }

    public /* synthetic */ EffectCarShowDialog(Function0 function0, int i, DefaultConstructorMarker defaultConstructorMarker) {
        this((i & 1) != 0 ? null : function0);
    }

    @Metadata(d1 = {"\u0000D\n\u0002\u0018\u0002\n\u0002\u0018\u0002\n\u0002\u0010\u000e\n\u0002\b\u0002\n\u0002\u0018\u0002\n\u0000\n\u0002\u0018\u0002\n\u0000\n\u0002\u0018\u0002\n\u0000\n\u0002\u0018\u0002\n\u0000\n\u0002\u0010 \n\u0000\n\u0002\u0010\b\n\u0002\b\u0002\n\u0002\u0018\u0002\n\u0000\n\u0002\u0010\u000b\n\u0002\b)\b\u0002\u0018\u00002\u00020\u0001B\u0085\u0001\u0012\u0006\u0010\u0003\u001a\u00020\u0002\u0012\u0006\u0010\u0004\u001a\u00020\u0002\u0012\n\b\u0002\u0010\u0006\u001a\u0004\u0018\u00010\u0005\u0012\n\b\u0002\u0010\b\u001a\u0004\u0018\u00010\u0007\u0012\n\b\u0002\u0010\n\u001a\u0004\u0018\u00010\t\u0012\n\b\u0002\u0010\f\u001a\u0004\u0018\u00010\u000b\u0012\u0010\b\u0002\u0010\u000e\u001a\n\u0012\u0004\u0012\u00020\u000b\u0018\u00010\r\u0012\n\b\u0002\u0010\u0010\u001a\u0004\u0018\u00010\u000f\u0012\n\b\u0002\u0010\u0011\u001a\u0004\u0018\u00010\u000f\u0012\n\b\u0002\u0010\u0013\u001a\u0004\u0018\u00010\u0012\u0012\u0006\u0010\u0015\u001a\u00020\u0014¢\u0006\u0004\b\u0016\u0010\u0017R\u0017\u0010\u0003\u001a\u00020\u00028\u0006¢\u0006\f\n\u0004\b\u0018\u0010\u0019\u001a\u0004\b\u001a\u0010\u001bR\u0017\u0010\u0004\u001a\u00020\u00028\u0006¢\u0006\f\n\u0004\b\u001c\u0010\u0019\u001a\u0004\b\u001d\u0010\u001bR\u0019\u0010\u0006\u001a\u0004\u0018\u00010\u00058\u0006¢\u0006\f\n\u0004\b\u001e\u0010\u001f\u001a\u0004\b \u0010!R\u0019\u0010\b\u001a\u0004\u0018\u00010\u00078\u0006¢\u0006\f\n\u0004\b\"\u0010#\u001a\u0004\b$\u0010%R\u0019\u0010\n\u001a\u0004\u0018\u00010\t8\u0006¢\u0006\f\n\u0004\b&\u0010'\u001a\u0004\b(\u0010)R\u0019\u0010\f\u001a\u0004\u0018\u00010\u000b8\u0006¢\u0006\f\n\u0004\b*\u0010+\u001a\u0004\b,\u0010-R\u001f\u0010\u000e\u001a\n\u0012\u0004\u0012\u00020\u000b\u0018\u00010\r8\u0006¢\u0006\f\n\u0004\b.\u0010/\u001a\u0004\b\u001e\u00100R\u0019\u0010\u0010\u001a\u0004\u0018\u00010\u000f8\u0006¢\u0006\f\n\u0004\b1\u00102\u001a\u0004\b3\u00104R\u0019\u0010\u0011\u001a\u0004\u0018\u00010\u000f8\u0006¢\u0006\f\n\u0004\b5\u00102\u001a\u0004\b\u0018\u00104R\u0019\u0010\u0013\u001a\u0004\u0018\u00010\u00128\u0006¢\u0006\f\n\u0004\b6\u00107\u001a\u0004\b8\u00109R\u0017\u0010\u0015\u001a\u00020\u00148\u0006¢\u0006\f\n\u0004\b:\u0010;\u001a\u0004\b\u001c\u0010<¨\u0006="}, d2 = {"Lcom/voicemaker/main/equipment/dialog/EffectCarShowDialog$b;", "Landroid/os/Binder;", "", "fid", "md5", "Lcom/voicemaker/protobuf/PbServiceGift$CustomizedGiftInfo;", "customizedGiftInfo", "Lcom/voicemaker/protobuf/PbServiceGift$CPAvatarCustomInfo;", "cpAvatarCustomInfo", "Lcom/voicemaker/protobuf/PbServiceGift$KeepsakeExtendInfo;", "keepsakeExtendInfo", "Lcom/voicemaker/protobuf/PbServiceUser$UserAvatarInfo;", "fromUser", "", "toUid", "", "giftType", "carTypeV2", "Lcom/voicemaker/protobuf/PbCommon$CpCarJoinExtraInfo;", "cpCarJoinExtraInfo", "", "close", "<init>", "(Ljava/lang/String;Ljava/lang/String;Lcom/voicemaker/protobuf/PbServiceGift$CustomizedGiftInfo;Lcom/voicemaker/protobuf/PbServiceGift$CPAvatarCustomInfo;Lcom/voicemaker/protobuf/PbServiceGift$KeepsakeExtendInfo;Lcom/voicemaker/protobuf/PbServiceUser$UserAvatarInfo;Ljava/util/List;Ljava/lang/Integer;Ljava/lang/Integer;Lcom/voicemaker/protobuf/PbCommon$CpCarJoinExtraInfo;Z)V", "a", "Ljava/lang/String;", "f", "()Ljava/lang/String;", "b", "j", "k", "Lcom/voicemaker/protobuf/PbServiceGift$CustomizedGiftInfo;", "e", "()Lcom/voicemaker/protobuf/PbServiceGift$CustomizedGiftInfo;", "l", "Lcom/voicemaker/protobuf/PbServiceGift$CPAvatarCustomInfo;", "c", "()Lcom/voicemaker/protobuf/PbServiceGift$CPAvatarCustomInfo;", "m", "Lcom/voicemaker/protobuf/PbServiceGift$KeepsakeExtendInfo;", "i", "()Lcom/voicemaker/protobuf/PbServiceGift$KeepsakeExtendInfo;", "n", "Lcom/voicemaker/protobuf/PbServiceUser$UserAvatarInfo;", "g", "()Lcom/voicemaker/protobuf/PbServiceUser$UserAvatarInfo;", "o", "Ljava/util/List;", "()Ljava/util/List;", "p", "Ljava/lang/Integer;", "h", "()Ljava/lang/Integer;", "q", "r", "Lcom/voicemaker/protobuf/PbCommon$CpCarJoinExtraInfo;", "d", "()Lcom/voicemaker/protobuf/PbCommon$CpCarJoinExtraInfo;", "s", "Z", "()Z", "voicemaker-apk:sugo_v2.52.0.2_sugo_GPVoicemakerrelease"}, k = 1, mv = {2, 4, 0}, xi = 48)
    private static final class b extends Binder {

        /* JADX INFO: renamed from: a, reason: from kotlin metadata */
        private final String fid;

        /* JADX INFO: renamed from: b, reason: from kotlin metadata */
        private final String md5;

        /* JADX INFO: renamed from: k, reason: from kotlin metadata */
        private final PbServiceGift.CustomizedGiftInfo customizedGiftInfo;

        /* JADX INFO: renamed from: l, reason: from kotlin metadata */
        private final PbServiceGift.CPAvatarCustomInfo cpAvatarCustomInfo;

        /* JADX INFO: renamed from: m, reason: from kotlin metadata */
        private final PbServiceGift.KeepsakeExtendInfo keepsakeExtendInfo;

        /* JADX INFO: renamed from: n, reason: from kotlin metadata */
        private final PbServiceUser.UserAvatarInfo fromUser;

        /* JADX INFO: renamed from: o, reason: from kotlin metadata */
        private final List toUid;

        /* JADX INFO: renamed from: p, reason: from kotlin metadata */
        private final Integer giftType;

        /* JADX INFO: renamed from: q, reason: from kotlin metadata */
        private final Integer carTypeV2;

        /* JADX INFO: renamed from: r, reason: from kotlin metadata */
        private final PbCommon.CpCarJoinExtraInfo cpCarJoinExtraInfo;

        /* JADX INFO: renamed from: s, reason: from kotlin metadata */
        private final boolean close;

        public /* synthetic */ b(String str, String str2, PbServiceGift.CustomizedGiftInfo customizedGiftInfo, PbServiceGift.CPAvatarCustomInfo cPAvatarCustomInfo, PbServiceGift.KeepsakeExtendInfo keepsakeExtendInfo, PbServiceUser.UserAvatarInfo userAvatarInfo, List list, Integer num, Integer num2, PbCommon.CpCarJoinExtraInfo cpCarJoinExtraInfo, boolean z, int i, DefaultConstructorMarker defaultConstructorMarker) {
            this(str, str2, (i & 4) != 0 ? null : customizedGiftInfo, (i & 8) != 0 ? null : cPAvatarCustomInfo, (i & 16) != 0 ? null : keepsakeExtendInfo, (i & 32) != 0 ? null : userAvatarInfo, (i & 64) != 0 ? null : list, (i & 128) != 0 ? null : num, (i & MainTabDirectedEvent.TAB_USERS) != 0 ? null : num2, (i & MainTabDirectedEvent.TAB_CONV) != 0 ? null : cpCarJoinExtraInfo, z);
        }

        /* JADX INFO: renamed from: a, reason: from getter */
        public final Integer getCarTypeV2() {
            return this.carTypeV2;
        }

        /* JADX INFO: renamed from: b, reason: from getter */
        public final boolean getClose() {
            return this.close;
        }

        /* JADX INFO: renamed from: c, reason: from getter */
        public final PbServiceGift.CPAvatarCustomInfo getCpAvatarCustomInfo() {
            return this.cpAvatarCustomInfo;
        }

        /* JADX INFO: renamed from: d, reason: from getter */
        public final PbCommon.CpCarJoinExtraInfo getCpCarJoinExtraInfo() {
            return this.cpCarJoinExtraInfo;
        }

        /* JADX INFO: renamed from: e, reason: from getter */
        public final PbServiceGift.CustomizedGiftInfo getCustomizedGiftInfo() {
            return this.customizedGiftInfo;
        }

        /* JADX INFO: renamed from: f, reason: from getter */
        public final String getFid() {
            return this.fid;
        }

        /* JADX INFO: renamed from: g, reason: from getter */
        public final PbServiceUser.UserAvatarInfo getFromUser() {
            return this.fromUser;
        }

        /* JADX INFO: renamed from: h, reason: from getter */
        public final Integer getGiftType() {
            return this.giftType;
        }

        /* JADX INFO: renamed from: i, reason: from getter */
        public final PbServiceGift.KeepsakeExtendInfo getKeepsakeExtendInfo() {
            return this.keepsakeExtendInfo;
        }

        /* JADX INFO: renamed from: j, reason: from getter */
        public final String getMd5() {
            return this.md5;
        }

        /* JADX INFO: renamed from: k, reason: from getter */
        public final List getToUid() {
            return this.toUid;
        }

        public b(String str, String str2, PbServiceGift.CustomizedGiftInfo customizedGiftInfo, PbServiceGift.CPAvatarCustomInfo cPAvatarCustomInfo, PbServiceGift.KeepsakeExtendInfo keepsakeExtendInfo, PbServiceUser.UserAvatarInfo userAvatarInfo, List<PbServiceUser.UserAvatarInfo> list, Integer num, Integer num2, PbCommon.CpCarJoinExtraInfo cpCarJoinExtraInfo, boolean z) {
            str.getClass();
            str2.getClass();
            this.fid = str;
            this.md5 = str2;
            this.customizedGiftInfo = customizedGiftInfo;
            this.cpAvatarCustomInfo = cPAvatarCustomInfo;
            this.keepsakeExtendInfo = keepsakeExtendInfo;
            this.fromUser = userAvatarInfo;
            this.toUid = list;
            this.giftType = num;
            this.carTypeV2 = num2;
            this.cpCarJoinExtraInfo = cpCarJoinExtraInfo;
            this.close = z;
        }
    }
}
