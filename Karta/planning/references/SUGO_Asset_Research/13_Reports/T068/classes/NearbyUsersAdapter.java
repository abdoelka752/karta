package com.voicemaker.main.users.adapter;

import android.app.Activity;
import android.content.Context;
import android.content.Intent;
import android.graphics.BlurMaskFilter;
import android.text.SpannableString;
import android.text.TextUtils;
import android.text.style.MaskFilterSpan;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.ImageView;
import android.widget.TextView;
import androidx.constraintlayout.widget.ConstraintLayout;
import androidx.fragment.app.FragmentActivity;
import androidx.recyclerview.widget.RecyclerView;
import com.airbnb.lottie.LottieAnimationView;
import com.biz.explosure.ExposureTracer;
import com.biz.image.browser.ActivityImageBase;
import com.biz.setting.config.SettingMeMkv;
import com.biz.user.data.service.MeUserService;
import com.biz.user.profile.widget.CertificationView;
import com.biz.user.profile.widget.ColorfulTextview;
import com.biz.user.profile.widget.VerificationDialog;
import com.biz.user.utils.NobleRecourseUtils;
import com.biz.user.utils.UserInfoUtils;
import com.common.base.image.loader.ExtPicLoader;
import com.common.base.image.loader.options.ImageSourceType;
import com.common.base.model.Gendar;
import com.voicemaker.android.databinding.ItemHomeHeaderBinding;
import com.voicemaker.android.databinding.ItemLayoutNearbyUserBinding;
import com.voicemaker.android.databinding.ItemLayoutNearbyUserNewBinding;
import com.voicemaker.android.databinding.ItemLayoutNearbyUserPhotoBinding;
import com.voicemaker.android.databinding.LayoutHomeItemCheatGuardBinding;
import com.voicemaker.android.databinding.LayoutNearbyUsersBannerBinding;
import com.voicemaker.android.databinding.LayoutOpenLocationTipsBinding;
import com.voicemaker.chat.video.dialog.CpLimitDialogFragment;
import com.voicemaker.main.tip.MainTabDirectedEvent;
import com.voicemaker.main.users.BaseUsersFragment;
import com.voicemaker.main.users.adapter.NearbyUsersAdapter;
import com.voicemaker.main.users.model.UserListType;
import com.voicemaker.main.users.widget.RecommendPhotoView;
import com.voicemaker.protobuf.PbCommon;
import com.voicemaker.protobuf.PbServiceClient;
import com.voicemaker.protobuf.PbServiceOpen;
import com.voicemaker.protobuf.PbServiceRecsys;
import com.voicemaker.protobuf.PbServiceUser;
import com.voicemaker.protobuf.PbServiceUserNew;
import com.widget.SVipTagView;
import defpackage.cc9;
import defpackage.d0c;
import defpackage.dc9;
import defpackage.ehb;
import defpackage.gc9;
import defpackage.m7c;
import defpackage.pyb;
import defpackage.un8;
import defpackage.v8c;
import defpackage.zz6;
import java.util.ArrayList;
import java.util.List;
import kotlin.Metadata;
import kotlin.Unit;
import kotlin.collections.CollectionsKt;
import kotlin.jvm.functions.Function0;
import kotlin.jvm.functions.Function1;
import kotlin.jvm.internal.DefaultConstructorMarker;
import kotlin.jvm.internal.Intrinsics;
import kotlin.text.StringsKt;
import libx.android.common.log.LibxBasicLog;
import libx.android.design.core.abs.AbsFrameLayout;
import libx.android.design.core.featuring.LibxConstraintLayout;
import libx.android.design.core.featuring.LibxFrameLayout;
import libx.android.design.core.featuring.LibxImageView;
import libx.android.design.core.featuring.LibxTextView;
import libx.android.design.core.multiple.MultipleTextView;
import libx.android.design.recyclerview.adapter.BaseRecyclerAdapter;
import libx.android.image.fresco.widget.LibxFrescoImageView;

/* JADX INFO: loaded from: C:\Users\TAWAB\Documents\Devs\Lego\SUGO_Asset_Research\tools\T050-static\classes6.dex */
@Metadata(d1 = {"\u0000\u008c\u0001\n\u0002\u0018\u0002\n\u0002\u0018\u0002\n\u0002\u0018\u0002\n\u0002\u0018\u0002\n\u0002\u0018\u0002\n\u0000\n\u0002\u0018\u0002\n\u0000\n\u0002\u0018\u0002\n\u0000\n\u0002\u0018\u0002\n\u0000\n\u0002\u0018\u0002\n\u0002\b\u0002\n\u0002\u0018\u0002\n\u0000\n\u0002\u0018\u0002\n\u0000\n\u0002\u0018\u0002\n\u0002\b\u0004\n\u0002\u0018\u0002\n\u0000\n\u0002\u0010\b\n\u0000\n\u0002\u0010\u0002\n\u0002\b\u0003\n\u0002\u0010\u000b\n\u0002\b\u0002\n\u0002\u0010\t\n\u0002\b\u000b\n\u0002\u0018\u0002\n\u0002\b\u0004\n\u0002\u0018\u0002\n\u0002\b\u0005\n\u0002\u0010!\n\u0002\u0010\u0000\n\u0002\b\u0003\n\u0002\u0018\u0002\n\u0002\b\u001c\u0018\u00002\u000e\u0012\u0004\u0012\u00020\u0002\u0012\u0004\u0012\u00020\u00030\u0001:\u0005VWXYZB{\u0012\b\u0010\u0005\u001a\u0004\u0018\u00010\u0004\u0012\b\u0010\u0007\u001a\u0004\u0018\u00010\u0006\u0012\n\b\u0002\u0010\t\u001a\u0004\u0018\u00010\b\u0012\n\b\u0002\u0010\u000b\u001a\u0004\u0018\u00010\n\u0012\n\b\u0002\u0010\r\u001a\u0004\u0018\u00010\f\u0012\n\b\u0002\u0010\u000e\u001a\u0004\u0018\u00010\u0006\u0012\n\b\u0002\u0010\u0010\u001a\u0004\u0018\u00010\u000f\u0012\n\b\u0002\u0010\u0012\u001a\u0004\u0018\u00010\u0011\u0012\n\b\u0002\u0010\u0014\u001a\u0004\u0018\u00010\u0013\u0012\n\b\u0002\u0010\u0015\u001a\u0004\u0018\u00010\u0006¢\u0006\u0004\b\u0016\u0010\u0017J\u001f\u0010\u001d\u001a\u00020\u001c2\u0006\u0010\u0019\u001a\u00020\u00182\u0006\u0010\u001b\u001a\u00020\u001aH\u0002¢\u0006\u0004\b\u001d\u0010\u001eJ\u0017\u0010!\u001a\u00020 2\u0006\u0010\u001f\u001a\u00020\u0003H\u0016¢\u0006\u0004\b!\u0010\"J\u0017\u0010$\u001a\u00020#2\u0006\u0010\u001f\u001a\u00020\u0003H\u0016¢\u0006\u0004\b$\u0010%J\u0017\u0010&\u001a\u00020 2\u0006\u0010\u001f\u001a\u00020\u0003H\u0014¢\u0006\u0004\b&\u0010\"J\u000f\u0010'\u001a\u00020\u0003H\u0014¢\u0006\u0004\b'\u0010(J\u000f\u0010)\u001a\u00020\u0003H\u0014¢\u0006\u0004\b)\u0010(J\u0011\u0010*\u001a\u0004\u0018\u00010\nH\u0014¢\u0006\u0004\b*\u0010+J\u0017\u0010-\u001a\u00020\u001a2\u0006\u0010,\u001a\u00020\u001aH\u0016¢\u0006\u0004\b-\u0010.J\u001f\u00102\u001a\u00020\u00022\u0006\u00100\u001a\u00020/2\u0006\u00101\u001a\u00020\u001aH\u0016¢\u0006\u0004\b2\u00103J'\u00106\u001a\u00020\u001c2\u0006\u00105\u001a\u0002042\u0006\u0010,\u001a\u00020\u001a2\u0006\u0010\u001f\u001a\u00020\u0003H\u0014¢\u0006\u0004\b6\u00107J'\u00108\u001a\u00020\u001c2\u0006\u00105\u001a\u00020\u00022\u0006\u0010,\u001a\u00020\u001a2\u0006\u0010\u001f\u001a\u00020\u0003H\u0014¢\u0006\u0004\b8\u00109J-\u0010=\u001a\u00020\u001c2\u0006\u00105\u001a\u00020\u00022\u0006\u0010,\u001a\u00020\u001a2\f\u0010<\u001a\b\u0012\u0004\u0012\u00020;0:H\u0016¢\u0006\u0004\b=\u0010>J\u0015\u0010A\u001a\u00020\u001c2\u0006\u0010@\u001a\u00020?¢\u0006\u0004\bA\u0010BR\u0016\u0010\u0007\u001a\u0004\u0018\u00010\u00068\u0002X\u0082\u0004¢\u0006\u0006\n\u0004\bC\u0010DR\u0016\u0010\u000b\u001a\u0004\u0018\u00010\n8\u0002X\u0082\u0004¢\u0006\u0006\n\u0004\bE\u0010FR\u0016\u0010\r\u001a\u0004\u0018\u00010\f8\u0002X\u0082\u0004¢\u0006\u0006\n\u0004\bG\u0010HR\u0016\u0010\u000e\u001a\u0004\u0018\u00010\u00068\u0002X\u0082\u0004¢\u0006\u0006\n\u0004\bI\u0010DR\u0016\u0010\u0010\u001a\u0004\u0018\u00010\u000f8\u0002X\u0082\u0004¢\u0006\u0006\n\u0004\bJ\u0010KR\u0016\u0010\u0012\u001a\u0004\u0018\u00010\u00118\u0002X\u0082\u0004¢\u0006\u0006\n\u0004\bL\u0010MR\u0016\u0010\u0014\u001a\u0004\u0018\u00010\u00138\u0002X\u0082\u0004¢\u0006\u0006\n\u0004\bN\u0010OR\u0016\u0010\u0015\u001a\u0004\u0018\u00010\u00068\u0002X\u0082\u0004¢\u0006\u0006\n\u0004\bP\u0010DR\u0018\u0010,\u001a\u0004\u0018\u00010\u001a8\u0002@\u0002X\u0082\u000e¢\u0006\u0006\n\u0004\bQ\u0010RR\u0016\u0010U\u001a\u00020\u001a8\u0002@\u0002X\u0082\u000e¢\u0006\u0006\n\u0004\bS\u0010T¨\u0006["}, d2 = {"Lcom/voicemaker/main/users/adapter/NearbyUsersAdapter;", "Lcom/voicemaker/main/users/adapter/BaseLikeableUsersAdapter;", "Lcom/voicemaker/main/users/adapter/BaseUsersAdapter$b;", "Lzz6;", "Landroid/content/Context;", "context", "Landroid/view/View$OnClickListener;", "listener", "Ld0c;", "usersFactory", "Lcom/voicemaker/main/users/model/UserListType;", "userListType", "Lcom/biz/explosure/ExposureTracer;", "exposureTracer", "bannerClickListener", "Lun8;", "photoClickListener", "Lpyb;", "userProfileFetcher", "Landroid/view/View$OnTouchListener;", "webViewOnTouchListener", "recClickCallback", "<init>", "(Landroid/content/Context;Landroid/view/View$OnClickListener;Ld0c;Lcom/voicemaker/main/users/model/UserListType;Lcom/biz/explosure/ExposureTracer;Landroid/view/View$OnClickListener;Lun8;Lpyb;Landroid/view/View$OnTouchListener;Landroid/view/View$OnClickListener;)V", "Landroid/view/View;", "viewRoot", "", "itemPosition", "", "w0", "(Landroid/view/View;I)V", "item", "", "p0", "(Lzz6;)Z", "", "o0", "(Lzz6;)J", "n0", "s0", "()Lzz6;", "t0", "O", "()Lcom/voicemaker/main/users/model/UserListType;", "position", "getItemViewType", "(I)I", "Landroid/view/ViewGroup;", "parent", "viewType", "u0", "(Landroid/view/ViewGroup;I)Lcom/voicemaker/main/users/adapter/BaseUsersAdapter$b;", "Lcom/voicemaker/main/users/adapter/BaseUsersAdapter$a;", "holder", "q0", "(Lcom/voicemaker/main/users/adapter/BaseUsersAdapter$a;ILzz6;)V", "r0", "(Lcom/voicemaker/main/users/adapter/BaseUsersAdapter$b;ILzz6;)V", "", "", "payloads", "P", "(Lcom/voicemaker/main/users/adapter/BaseUsersAdapter$b;ILjava/util/List;)V", "Lcom/voicemaker/protobuf/PbServiceUserNew$UserProfileRsp;", "userInfo", "v0", "(Lcom/voicemaker/protobuf/PbServiceUserNew$UserProfileRsp;)V", "r", "Landroid/view/View$OnClickListener;", "s", "Lcom/voicemaker/main/users/model/UserListType;", "t", "Lcom/biz/explosure/ExposureTracer;", "u", "v", "Lun8;", "w", "Lpyb;", "x", "Landroid/view/View$OnTouchListener;", "y", "z", "Ljava/lang/Integer;", "A", "I", "userProfileFetchingPosition", "e", "c", "b", "a", "d", "voicemaker-apk:sugo_v2.52.0.2_sugo_GPVoicemakerrelease"}, k = 1, mv = {2, 4, 0}, xi = 48)
public final class NearbyUsersAdapter extends BaseLikeableUsersAdapter<BaseUsersAdapter.b, zz6> {

    /* JADX INFO: renamed from: A, reason: from kotlin metadata */
    private int userProfileFetchingPosition;

    /* JADX INFO: renamed from: r, reason: from kotlin metadata */
    private final View.OnClickListener listener;

    /* JADX INFO: renamed from: s, reason: from kotlin metadata */
    private final UserListType userListType;

    /* JADX INFO: renamed from: t, reason: from kotlin metadata */
    private final ExposureTracer exposureTracer;

    /* JADX INFO: renamed from: u, reason: from kotlin metadata */
    private final View.OnClickListener bannerClickListener;

    /* JADX INFO: renamed from: v, reason: from kotlin metadata */
    private final un8 photoClickListener;

    /* JADX INFO: renamed from: w, reason: from kotlin metadata */
    private final pyb userProfileFetcher;

    /* JADX INFO: renamed from: x, reason: from kotlin metadata */
    private final View.OnTouchListener webViewOnTouchListener;

    /* JADX INFO: renamed from: y, reason: from kotlin metadata */
    private final View.OnClickListener recClickCallback;

    /* JADX INFO: renamed from: z, reason: from kotlin metadata */
    private Integer position;

    /* JADX INFO: Access modifiers changed from: private */
    @Metadata(d1 = {"\u0000\u001e\n\u0002\u0018\u0002\n\u0002\u0018\u0002\n\u0002\u0018\u0002\n\u0002\b\u0003\n\u0002\u0018\u0002\n\u0000\n\u0002\u0010\u0002\n\u0002\b\u0007\b\u0082\u0004\u0018\u00002\u00020\u0001B\u000f\u0012\u0006\u0010\u0003\u001a\u00020\u0002¢\u0006\u0004\b\u0004\u0010\u0005J\u0017\u0010\t\u001a\u00020\b2\b\u0010\u0007\u001a\u0004\u0018\u00010\u0006¢\u0006\u0004\b\t\u0010\nR\u0017\u0010\u0003\u001a\u00020\u00028\u0006¢\u0006\f\n\u0004\b\u000b\u0010\f\u001a\u0004\b\r\u0010\u000e¨\u0006\u000f"}, d2 = {"Lcom/voicemaker/main/users/adapter/NearbyUsersAdapter$a;", "Lcom/voicemaker/main/users/adapter/BaseUsersAdapter$a;", "Lcom/voicemaker/android/databinding/LayoutHomeItemCheatGuardBinding;", "viewBinding", "<init>", "(Lcom/voicemaker/main/users/adapter/NearbyUsersAdapter;Lcom/voicemaker/android/databinding/LayoutHomeItemCheatGuardBinding;)V", "Lcom/voicemaker/protobuf/PbServiceOpen$DisplayBoothInfo;", "data", "", "r", "(Lcom/voicemaker/protobuf/PbServiceOpen$DisplayBoothInfo;)V", "d", "Lcom/voicemaker/android/databinding/LayoutHomeItemCheatGuardBinding;", "getViewBinding", "()Lcom/voicemaker/android/databinding/LayoutHomeItemCheatGuardBinding;", "voicemaker-apk:sugo_v2.52.0.2_sugo_GPVoicemakerrelease"}, k = 1, mv = {2, 4, 0}, xi = 48)
    final class a extends BaseUsersAdapter.a {

        /* JADX INFO: renamed from: d, reason: from kotlin metadata */
        private final LayoutHomeItemCheatGuardBinding viewBinding;
        final /* synthetic */ NearbyUsersAdapter e;

        /* JADX WARN: Illegal instructions before constructor call */
        public a(NearbyUsersAdapter nearbyUsersAdapter, LayoutHomeItemCheatGuardBinding layoutHomeItemCheatGuardBinding) {
            layoutHomeItemCheatGuardBinding.getClass();
            this.e = nearbyUsersAdapter;
            ConstraintLayout root = layoutHomeItemCheatGuardBinding.getRoot();
            root.getClass();
            View.OnClickListener onClickListener = null;
            super(root, onClickListener, 2, onClickListener);
            this.viewBinding = layoutHomeItemCheatGuardBinding;
        }

        public static Unit q(PbServiceOpen.DisplayBoothInfo displayBoothInfo, NearbyUsersAdapter nearbyUsersAdapter, a aVar, View view) {
            view.getClass();
            so5.a.d("HomeItemHolderViewHolder, click link: " + displayBoothInfo.getLink());
            int i = nearbyUsersAdapter.userListType == UserListType.USER_LIST_NEW ? 1003 : 1004;
            wh5 wh5Var = wh5.a;
            Context context = ((RecyclerView.ViewHolder) aVar).itemView.getContext();
            wh5.e(wh5Var, context instanceof Activity ? (Activity) context : null, displayBoothInfo.getLink(), 0, i, 0, 16, (Object) null);
            return Unit.a;
        }

        public final void r(final PbServiceOpen.DisplayBoothInfo data) {
            if (data == null) {
                return;
            }
            ua0.v(data.getAvatarFid(), ImageSourceType.ORIGIN_IMAGE, this.viewBinding.ivHead);
            this.viewBinding.tvTitle.setText(data.getTitle());
            this.viewBinding.tvContent.setText(data.getSubTitle());
            this.viewBinding.tvAction.setText(data.getButton());
            ConstraintLayout root = this.viewBinding.getRoot();
            root.getClass();
            final NearbyUsersAdapter nearbyUsersAdapter = this.e;
            r43.g0(root, new Function1() { // from class: com.voicemaker.main.users.adapter.a
                public final Object invoke(Object obj) {
                    return NearbyUsersAdapter.a.q(data, nearbyUsersAdapter, this, (View) obj);
                }
            });
        }
    }

    /* JADX INFO: Access modifiers changed from: private */
    @Metadata(d1 = {"\u0000\u0010\n\u0002\u0018\u0002\n\u0002\u0018\u0002\n\u0002\u0018\u0002\n\u0002\b\u0004\b\u0082\u0004\u0018\u00002\u00020\u0001B\u000f\u0012\u0006\u0010\u0003\u001a\u00020\u0002¢\u0006\u0004\b\u0004\u0010\u0005¨\u0006\u0006"}, d2 = {"Lcom/voicemaker/main/users/adapter/NearbyUsersAdapter$d;", "Lcom/voicemaker/main/users/adapter/BaseUsersAdapter$a;", "Lcom/voicemaker/android/databinding/LayoutOpenLocationTipsBinding;", "viewBinding", "<init>", "(Lcom/voicemaker/main/users/adapter/NearbyUsersAdapter;Lcom/voicemaker/android/databinding/LayoutOpenLocationTipsBinding;)V", "voicemaker-apk:sugo_v2.52.0.2_sugo_GPVoicemakerrelease"}, k = 1, mv = {2, 4, 0}, xi = 48)
    final class d extends BaseUsersAdapter.a {
        final /* synthetic */ NearbyUsersAdapter d;

        @Metadata(d1 = {"\u0000)\n\u0000\n\u0002\u0018\u0002\n\u0002\u0018\u0002\n\u0000\n\u0002\u0010\u000b\n\u0000\n\u0002\u0010 \n\u0002\u0010\u000e\n\u0002\b\u0002\n\u0002\u0010\u0002\n\u0002\b\u0003*\u0001\u0000\b\n\u0018\u00002\u00020\u0001J=\u0010\u000b\u001a\u00020\n2\b\u0010\u0003\u001a\u0004\u0018\u00010\u00022\u0006\u0010\u0005\u001a\u00020\u00042\f\u0010\b\u001a\b\u0012\u0004\u0012\u00020\u00070\u00062\f\u0010\t\u001a\b\u0012\u0004\u0012\u00020\u00070\u0006H\u0016¢\u0006\u0004\b\u000b\u0010\f¨\u0006\r"}, d2 = {"com/voicemaker/main/users/adapter/NearbyUsersAdapter$d$a", "Lgjc$a;", "Landroidx/fragment/app/FragmentActivity;", "weakActivity", "", "isGrantedSuccess", "", "", "grantedList", "deniedList", "", "onResult", "(Landroidx/fragment/app/FragmentActivity;ZLjava/util/List;Ljava/util/List;)V", "voicemaker-apk:sugo_v2.52.0.2_sugo_GPVoicemakerrelease"}, k = 1, mv = {2, 4, 0}, xi = 48)
        public static final class a extends a {
            a() {
            }

            public void onResult(FragmentActivity weakActivity, boolean isGrantedSuccess, List grantedList, List deniedList) {
                grantedList.getClass();
                deniedList.getClass();
            }
        }

        /* JADX WARN: Illegal instructions before constructor call */
        public d(final NearbyUsersAdapter nearbyUsersAdapter, LayoutOpenLocationTipsBinding layoutOpenLocationTipsBinding) {
            layoutOpenLocationTipsBinding.getClass();
            this.d = nearbyUsersAdapter;
            LibxConstraintLayout root = layoutOpenLocationTipsBinding.getRoot();
            root.getClass();
            View.OnClickListener onClickListener = null;
            super(root, onClickListener, 2, onClickListener);
            layoutOpenLocationTipsBinding.tvLocationTips.setSelected(true);
            LibxTextView libxTextView = layoutOpenLocationTipsBinding.btnOpenLocation;
            libxTextView.getClass();
            r43.g0(libxTextView, new Function1() { // from class: com.voicemaker.main.users.adapter.d
                public final Object invoke(Object obj) {
                    return NearbyUsersAdapter.d.q(nearbyUsersAdapter, this, (View) obj);
                }
            });
        }

        public static Unit q(NearbyUsersAdapter nearbyUsersAdapter, d dVar, View view) {
            view.getClass();
            u1b.a.c("top", "recommend");
            Object obj = nearbyUsersAdapter.listener;
            BaseUsersFragment baseUsersFragment = obj instanceof BaseUsersFragment ? (BaseUsersFragment) obj : null;
            if (baseUsersFragment != null) {
                baseUsersFragment.P1();
                return Unit.a;
            }
            gjc gjcVar = gjc.a;
            if (gjcVar.n(gjcVar.e())) {
                try {
                    ((RecyclerView.ViewHolder) dVar).itemView.getContext().startActivity(new Intent("android.settings.LOCATION_SOURCE_SETTINGS"));
                } catch (Exception unused) {
                }
                return Unit.a;
            }
            Context context = ((RecyclerView.ViewHolder) dVar).itemView.getContext();
            gjcVar.q(context instanceof FragmentActivity ? (FragmentActivity) context : null, gjcVar.e(), new a());
            return Unit.a;
        }
    }

    public /* synthetic */ NearbyUsersAdapter(Context context, View.OnClickListener onClickListener, d0c d0cVar, UserListType userListType, ExposureTracer exposureTracer, View.OnClickListener onClickListener2, un8 un8Var, pyb pybVar, View.OnTouchListener onTouchListener, View.OnClickListener onClickListener3, int i, DefaultConstructorMarker defaultConstructorMarker) {
        this(context, onClickListener, (i & 4) != 0 ? null : d0cVar, (i & 8) != 0 ? null : userListType, (i & 16) != 0 ? null : exposureTracer, (i & 32) != 0 ? null : onClickListener2, (i & 64) != 0 ? null : un8Var, (i & 128) != 0 ? null : pybVar, (i & MainTabDirectedEvent.TAB_USERS) != 0 ? null : onTouchListener, (i & MainTabDirectedEvent.TAB_CONV) != 0 ? null : onClickListener3);
    }

    public static boolean j0(NearbyUsersAdapter nearbyUsersAdapter) {
        return nearbyUsersAdapter.getBannerReportPageVisible();
    }

    private final void w0(View viewRoot, int itemPosition) {
        if (itemPosition == 0) {
            m7c.c(viewRoot, dm9.d(16.0f), true);
        } else {
            m7c.c(viewRoot, dm9.d(4.0f), true);
        }
    }

    @Override // com.voicemaker.main.users.adapter.BaseLikeableUsersAdapter
    /* JADX INFO: renamed from: O, reason: from getter */
    protected UserListType getUserListType() {
        return this.userListType;
    }

    @Override // com.voicemaker.main.users.adapter.BaseLikeableUsersAdapter
    /* JADX INFO: renamed from: P */
    public void onBindViewHolder(BaseUsersAdapter.b holder, int position, List payloads) {
        holder.getClass();
        payloads.getClass();
        if (!Intrinsics.c(jo1.c(payloads, 0), 1003)) {
            super.onBindViewHolder(holder, position, payloads);
            return;
        }
        List dataList = getDataList();
        dataList.getClass();
        zz6 zz6Var = (zz6) CollectionsKt.l0(dataList, position);
        if (zz6Var != null) {
            if (holder instanceof e) {
                ((e) holder).O(zz6Var);
            }
        } else {
            LibxBasicLog.e$default(so5.a, "onBindViewHolder PAYLOAD_CP_SCORE_UPDATE no item at position: " + position, (Throwable) null, 2, (Object) null);
        }
    }

    @Override // com.voicemaker.main.users.adapter.BaseLikeableUsersAdapter
    public int getItemViewType(int position) {
        this.position = Integer.valueOf(position);
        zz6 zz6Var = (zz6) getItem(position);
        Integer itemType = zz6Var.getItemType();
        if (itemType != null && itemType.intValue() == 2) {
            return 2;
        }
        if (itemType != null && itemType.intValue() == 5) {
            return 5;
        }
        List recommendImageList = zz6Var.getRecommendImageList();
        if (recommendImageList == null || recommendImageList.isEmpty()) {
            return super.getItemViewType(position);
        }
        return 6;
    }

    /* JADX INFO: Access modifiers changed from: protected */
    @Override // com.voicemaker.main.users.adapter.BaseLikeableUsersAdapter
    /* JADX INFO: renamed from: n0, reason: merged with bridge method [inline-methods] */
    public boolean K(zz6 item) {
        item.getClass();
        return item.getIsLiked();
    }

    @Override // com.voicemaker.main.users.adapter.BaseUsersAdapter
    /* JADX INFO: renamed from: o0, reason: merged with bridge method [inline-methods] */
    public long f(zz6 item) {
        item.getClass();
        return item.getUserInfo().getUid();
    }

    @Override // com.voicemaker.main.users.adapter.BaseUsersAdapter
    /* JADX INFO: renamed from: p0, reason: merged with bridge method [inline-methods] */
    public boolean i(zz6 item) {
        item.getClass();
        return false;
    }

    /* JADX INFO: Access modifiers changed from: protected */
    @Override // com.voicemaker.main.users.adapter.BaseLikeableUsersAdapter, com.voicemaker.main.users.adapter.BaseUsersAdapter
    /* JADX INFO: renamed from: q0, reason: merged with bridge method [inline-methods] */
    public void k(BaseUsersAdapter.a holder, int position, zz6 item) {
        holder.getClass();
        item.getClass();
        Integer itemType = item.getItemType();
        if (itemType != null && itemType.intValue() == 5) {
            return;
        }
        super.k(holder, position, item);
        boolean z = holder instanceof b;
        b bVar = z ? (b) holder : null;
        if (bVar != null) {
            bVar.F(item, position);
        }
        if (z) {
            if (Intrinsics.c(getItemSafely(position + 1), new zz6(null, false, null, null, false, null, null, null, null, null, null, null, null, null, null, null, null, null, null, false, null, null, null, null, null, null, 67108863, null))) {
                ((b) holder).G(false);
            }
        }
        if (holder instanceof a) {
            ((a) holder).r(item.getHolderItemData());
        }
        if (z) {
            View view = ((RecyclerView.ViewHolder) holder).itemView;
            view.getClass();
            w0(view, position);
        }
    }

    /* JADX INFO: Access modifiers changed from: protected */
    @Override // com.voicemaker.main.users.adapter.BaseLikeableUsersAdapter, com.voicemaker.main.users.adapter.BaseUsersAdapter
    /* JADX INFO: renamed from: r0, reason: merged with bridge method [inline-methods] */
    public void m(BaseUsersAdapter.b holder, int position, zz6 item) {
        holder.getClass();
        item.getClass();
        super.m(holder, position, item);
        BaseLikeableUsersAdapter.a aVar = holder instanceof BaseLikeableUsersAdapter.a ? (BaseLikeableUsersAdapter.a) holder : null;
        if (aVar != null) {
            aVar.u();
        }
    }

    /* JADX INFO: Access modifiers changed from: protected */
    @Override // com.voicemaker.main.users.adapter.BaseLikeableUsersAdapter
    /* JADX INFO: renamed from: s0, reason: merged with bridge method [inline-methods] */
    public zz6 Q() {
        return new zz6(null, false, null, null, false, null, null, null, null, null, null, 1, null, null, null, null, null, null, null, false, null, null, null, null, null, null, 67106815, null);
    }

    /* JADX INFO: Access modifiers changed from: protected */
    @Override // com.voicemaker.main.users.adapter.BaseLikeableUsersAdapter
    /* JADX INFO: renamed from: t0, reason: merged with bridge method [inline-methods] */
    public zz6 R() {
        return new zz6(null, false, null, null, false, null, null, null, null, null, null, 4, null, null, null, null, null, null, null, false, null, null, null, null, null, null, 67106815, null);
    }

    /* JADX INFO: renamed from: u0, reason: merged with bridge method [inline-methods] */
    public BaseUsersAdapter.b onCreateViewHolder(ViewGroup parent, int viewType) {
        parent.getClass();
        if (viewType == 1) {
            LayoutNearbyUsersBannerBinding layoutNearbyUsersBannerBindingInflate = LayoutNearbyUsersBannerBinding.inflate(((BaseRecyclerAdapter) this).mInflater, parent, false);
            layoutNearbyUsersBannerBindingInflate.getClass();
            layoutNearbyUsersBannerBindingInflate.getRoot().setPadding(dm9.d(16.0f), dm9.d(8.0f), dm9.d(16.0f), dm9.d(8.0f));
            BaseLikeableUsersAdapter.a aVar = new BaseLikeableUsersAdapter.a(layoutNearbyUsersBannerBindingInflate, N(), H(), this.bannerClickListener, this.webViewOnTouchListener, getAppBannerShowDedupKeys(), new Function0() { // from class: a07
                public final Object invoke() {
                    return Boolean.valueOf(NearbyUsersAdapter.j0(this.a));
                }
            }, I(), i0());
            b0(aVar);
            return aVar;
        }
        if (viewType == 2) {
            LayoutHomeItemCheatGuardBinding layoutHomeItemCheatGuardBindingInflate = LayoutHomeItemCheatGuardBinding.inflate(((BaseRecyclerAdapter) this).mInflater, parent, false);
            layoutHomeItemCheatGuardBindingInflate.getClass();
            return new a(this, layoutHomeItemCheatGuardBindingInflate);
        }
        if (viewType == 4) {
            ItemHomeHeaderBinding itemHomeHeaderBindingInflate = ItemHomeHeaderBinding.inflate(((BaseRecyclerAdapter) this).mInflater, parent, false);
            itemHomeHeaderBindingInflate.getClass();
            return new BaseLikeableUsersAdapter.c(this, itemHomeHeaderBindingInflate, this.bannerClickListener, this.recClickCallback, this.listener);
        }
        if (viewType == 5) {
            LayoutOpenLocationTipsBinding layoutOpenLocationTipsBindingInflate = LayoutOpenLocationTipsBinding.inflate(((BaseRecyclerAdapter) this).mInflater, parent, false);
            layoutOpenLocationTipsBindingInflate.getClass();
            return new d(this, layoutOpenLocationTipsBindingInflate);
        }
        LayoutInflater layoutInflater = ((BaseRecyclerAdapter) this).mInflater;
        if (viewType != 6) {
            ItemLayoutNearbyUserNewBinding itemLayoutNearbyUserNewBindingInflate = ItemLayoutNearbyUserNewBinding.inflate(layoutInflater, parent, false);
            itemLayoutNearbyUserNewBindingInflate.getClass();
            return new c(itemLayoutNearbyUserNewBindingInflate, ((BaseRecyclerAdapter) this).onClickListener, this.exposureTracer, N());
        }
        ItemLayoutNearbyUserPhotoBinding itemLayoutNearbyUserPhotoBindingInflate = ItemLayoutNearbyUserPhotoBinding.inflate(layoutInflater, parent, false);
        itemLayoutNearbyUserPhotoBindingInflate.getClass();
        return new e(itemLayoutNearbyUserPhotoBindingInflate, ((BaseRecyclerAdapter) this).onClickListener, this.photoClickListener, this.exposureTracer, this.userProfileFetcher, this, N());
    }

    public final void v0(PbServiceUserNew.UserProfileRsp userInfo) {
        userInfo.getClass();
        int i = this.userProfileFetchingPosition;
        this.userProfileFetchingPosition = -1;
        PbServiceUser.UserBasicInfo basicInfo = userInfo.getBasicInfo();
        ArrayList arrayList = null;
        if (basicInfo == null) {
            LibxBasicLog.e$default(so5.a, "onProfileInfoEvent uid is null", (Throwable) null, 2, (Object) null);
            return;
        }
        long uid = basicInfo.getUid();
        if (i < 0 || i >= getDataList().size()) {
            LibxBasicLog.e$default(so5.a, "onProfileInfoEvent fetchUserInfoPos invalid: " + i, (Throwable) null, 2, (Object) null);
            return;
        }
        zz6 zz6Var = (zz6) getDataList().get(i);
        long uid2 = zz6Var.getUserInfo().getUid();
        double cpScore = userInfo.getCpScore();
        so5.a.d("onProfileInfoEvent uid:" + uid + ", targetUid:" + uid2 + ", cpScore:" + cpScore);
        if (uid2 != uid) {
            return;
        }
        List recommendImageList = zz6Var.getRecommendImageList();
        if (recommendImageList != null) {
            List<cc9> list = recommendImageList;
            arrayList = new ArrayList(CollectionsKt.x(list, 10));
            for (cc9 cc9Var : list) {
                arrayList.add(new cc9(cc9Var.getFid(), cc9Var.getDynamicFid(), cc9Var.getWhetherPrivateAlbums(), cpScore));
            }
        }
        getDataList().set(i, zz6.b(zz6Var, null, false, null, null, false, null, null, null, null, arrayList, Double.valueOf(cpScore), null, null, null, null, null, null, null, null, false, null, null, null, null, null, null, 67107327, null));
        notifyItemChanged(i, 1003);
    }

    @Metadata(d1 = {"\u0000\"\n\u0002\u0018\u0002\n\u0002\u0018\u0002\n\u0002\u0018\u0002\n\u0000\n\u0002\u0018\u0002\n\u0000\n\u0002\u0018\u0002\n\u0000\n\u0002\u0010\u000e\n\u0002\b\u0004\b\u0002\u0018\u00002\u00020\u0001B-\u0012\u0006\u0010\u0003\u001a\u00020\u0002\u0012\b\u0010\u0005\u001a\u0004\u0018\u00010\u0004\u0012\n\b\u0002\u0010\u0007\u001a\u0004\u0018\u00010\u0006\u0012\u0006\u0010\t\u001a\u00020\b¢\u0006\u0004\b\n\u0010\u000b¨\u0006\f"}, d2 = {"Lcom/voicemaker/main/users/adapter/NearbyUsersAdapter$c;", "Lcom/voicemaker/main/users/adapter/NearbyUsersAdapter$b;", "Lcom/voicemaker/android/databinding/ItemLayoutNearbyUserNewBinding;", "binding", "Landroid/view/View$OnClickListener;", "listener", "Lcom/biz/explosure/ExposureTracer;", "tracer", "", "fromPage", "<init>", "(Lcom/voicemaker/android/databinding/ItemLayoutNearbyUserNewBinding;Landroid/view/View$OnClickListener;Lcom/biz/explosure/ExposureTracer;Ljava/lang/String;)V", "voicemaker-apk:sugo_v2.52.0.2_sugo_GPVoicemakerrelease"}, k = 1, mv = {2, 4, 0}, xi = 48)
    private static final class c extends b {
        /* JADX WARN: Illegal instructions before constructor call */
        public c(ItemLayoutNearbyUserNewBinding itemLayoutNearbyUserNewBinding, View.OnClickListener onClickListener, ExposureTracer exposureTracer, String str) {
            itemLayoutNearbyUserNewBinding.getClass();
            str.getClass();
            ConstraintLayout root = itemLayoutNearbyUserNewBinding.getRoot();
            root.getClass();
            ItemLayoutNearbyUserBinding itemLayoutNearbyUserBinding = itemLayoutNearbyUserNewBinding.layoutNearbyUser;
            itemLayoutNearbyUserBinding.getClass();
            super(root, itemLayoutNearbyUserBinding, onClickListener, exposureTracer, str);
        }

        public /* synthetic */ c(ItemLayoutNearbyUserNewBinding itemLayoutNearbyUserNewBinding, View.OnClickListener onClickListener, ExposureTracer exposureTracer, String str, int i, DefaultConstructorMarker defaultConstructorMarker) {
            this(itemLayoutNearbyUserNewBinding, onClickListener, (i & 4) != 0 ? null : exposureTracer, str);
        }
    }

    /* JADX INFO: Access modifiers changed from: private */
    @Metadata(d1 = {"\u0000r\n\u0002\u0018\u0002\n\u0002\u0018\u0002\n\u0002\u0018\u0002\n\u0000\n\u0002\u0018\u0002\n\u0000\n\u0002\u0018\u0002\n\u0000\n\u0002\u0018\u0002\n\u0000\n\u0002\u0010\u000e\n\u0002\b\u0003\n\u0002\u0010\u0002\n\u0002\b\u0002\n\u0002\u0018\u0002\n\u0000\n\u0002\u0010\u000b\n\u0002\b\u0004\n\u0002\u0018\u0002\n\u0002\b\u0005\n\u0002\u0018\u0002\n\u0002\b\u0004\n\u0002\u0018\u0002\n\u0002\b\u0004\n\u0002\u0010\b\n\u0002\b\u0003\n\u0002\u0018\u0002\n\u0000\n\u0002\u0018\u0002\n\u0000\n\u0002\u0018\u0002\n\u0002\b\u0012\b\u0012\u0018\u00002\u00020\u0001B7\u0012\u0006\u0010\u0003\u001a\u00020\u0002\u0012\u0006\u0010\u0005\u001a\u00020\u0004\u0012\b\u0010\u0007\u001a\u0004\u0018\u00010\u0006\u0012\n\b\u0002\u0010\t\u001a\u0004\u0018\u00010\b\u0012\b\b\u0002\u0010\u000b\u001a\u00020\n¢\u0006\u0004\b\f\u0010\rJ\u000f\u0010\u000f\u001a\u00020\u000eH\u0002¢\u0006\u0004\b\u000f\u0010\u0010JA\u0010\u001a\u001a\u00020\u000e2\u0006\u0010\u0012\u001a\u00020\u00112\u0006\u0010\u0014\u001a\u00020\u00132\u0006\u0010\u0015\u001a\u00020\u00132\u0006\u0010\u0016\u001a\u00020\u00132\u0006\u0010\u0017\u001a\u00020\u00132\b\u0010\u0019\u001a\u0004\u0018\u00010\u0018H\u0002¢\u0006\u0004\b\u001a\u0010\u001bJ\u0017\u0010\u001c\u001a\u00020\u000e2\u0006\u0010\u0012\u001a\u00020\u0011H\u0002¢\u0006\u0004\b\u001c\u0010\u001dJ)\u0010!\u001a\u00020\u00132\u0006\u0010\u0005\u001a\u00020\u00042\b\u0010\u001f\u001a\u0004\u0018\u00010\u001e2\u0006\u0010 \u001a\u00020\u0013H\u0002¢\u0006\u0004\b!\u0010\"J\u001f\u0010&\u001a\u00020\u000e2\u0006\u0010$\u001a\u00020#2\u0006\u0010%\u001a\u00020\u0013H\u0002¢\u0006\u0004\b&\u0010'J\u001f\u0010*\u001a\u00020\u000e2\u0006\u0010$\u001a\u00020#2\u0006\u0010)\u001a\u00020(H\u0016¢\u0006\u0004\b*\u0010+JQ\u00103\u001a\u00020\u000e2\u0006\u0010\u0012\u001a\u00020\u00112\u0006\u0010$\u001a\u00020#2\b\u0010-\u001a\u0004\u0018\u00010,2\b\u0010\u0019\u001a\u0004\u0018\u00010\u00182\b\u0010/\u001a\u0004\u0018\u00010.2\b\u00101\u001a\u0004\u0018\u0001002\n\b\u0002\u00102\u001a\u0004\u0018\u00010\u0013¢\u0006\u0004\b3\u00104J\u0015\u00106\u001a\u00020\u000e2\u0006\u00105\u001a\u00020\u0013¢\u0006\u0004\b6\u00107R\u0014\u0010\u0003\u001a\u00020\u00028\u0002X\u0082\u0004¢\u0006\u0006\n\u0004\b8\u00109R\u0014\u0010\u0005\u001a\u00020\u00048\u0002X\u0082\u0004¢\u0006\u0006\n\u0004\b:\u0010;R\u0019\u0010\t\u001a\u0004\u0018\u00010\b8\u0006¢\u0006\f\n\u0004\b<\u0010=\u001a\u0004\b>\u0010?R\u0014\u0010\u000b\u001a\u00020\n8\u0002X\u0082\u0004¢\u0006\u0006\n\u0004\b@\u0010A¨\u0006B"}, d2 = {"Lcom/voicemaker/main/users/adapter/NearbyUsersAdapter$b;", "Lcom/voicemaker/main/users/adapter/BaseLikeableUsersAdapter$g;", "Landroid/view/View;", "viewRoot", "Lcom/voicemaker/android/databinding/ItemLayoutNearbyUserBinding;", "viewBinding", "Landroid/view/View$OnClickListener;", "listener", "Lcom/biz/explosure/ExposureTracer;", "exposureTracer", "", "fromPage", "<init>", "(Landroid/view/View;Lcom/voicemaker/android/databinding/ItemLayoutNearbyUserBinding;Landroid/view/View$OnClickListener;Lcom/biz/explosure/ExposureTracer;Ljava/lang/String;)V", "", "A", "()V", "Landroid/content/Context;", "context", "", "isOfficial", "avatarVerify", "genderVerify", "isFemale", "Lcom/biz/user/profile/widget/CertificationView;", "userCertificationView", "I", "(Landroid/content/Context;ZZZZLcom/biz/user/profile/widget/CertificationView;)V", "H", "(Landroid/content/Context;)V", "Lcom/voicemaker/protobuf/PbServiceRecsys$RecommendRoomInfo;", "recommendRoomInfo", "isMe", "B", "(Lcom/voicemaker/android/databinding/ItemLayoutNearbyUserBinding;Lcom/voicemaker/protobuf/PbServiceRecsys$RecommendRoomInfo;Z)Z", "Lzz6;", "item", "showRecommendRoom", "E", "(Lzz6;Z)V", "", "position", "F", "(Lzz6;I)V", "Landroid/widget/TextView;", "userNameTv", "Llibx/android/image/fresco/widget/LibxFrescoImageView;", "userAvatarIv", "Llibx/android/design/core/featuring/LibxImageView;", "userChatStar", "isVisitor", "C", "(Landroid/content/Context;Lzz6;Landroid/widget/TextView;Lcom/biz/user/profile/widget/CertificationView;Llibx/android/image/fresco/widget/LibxFrescoImageView;Llibx/android/design/core/featuring/LibxImageView;Ljava/lang/Boolean;)V", "show", "G", "(Z)V", "g", "Landroid/view/View;", "h", "Lcom/voicemaker/android/databinding/ItemLayoutNearbyUserBinding;", "i", "Lcom/biz/explosure/ExposureTracer;", "getExposureTracer", "()Lcom/biz/explosure/ExposureTracer;", "j", "Ljava/lang/String;", "voicemaker-apk:sugo_v2.52.0.2_sugo_GPVoicemakerrelease"}, k = 1, mv = {2, 4, 0}, xi = 48)
    static class b extends BaseLikeableUsersAdapter.g {

        /* JADX INFO: renamed from: g, reason: from kotlin metadata */
        private final View viewRoot;

        /* JADX INFO: renamed from: h, reason: from kotlin metadata */
        private final ItemLayoutNearbyUserBinding viewBinding;

        /* JADX INFO: renamed from: i, reason: from kotlin metadata */
        private final ExposureTracer exposureTracer;

        /* JADX INFO: renamed from: j, reason: from kotlin metadata */
        private final String fromPage;

        /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
        public b(View view, ItemLayoutNearbyUserBinding itemLayoutNearbyUserBinding, View.OnClickListener onClickListener, ExposureTracer exposureTracer, String str) {
            super(view, onClickListener);
            view.getClass();
            itemLayoutNearbyUserBinding.getClass();
            str.getClass();
            this.viewRoot = view;
            this.viewBinding = itemLayoutNearbyUserBinding;
            this.exposureTracer = exposureTracer;
            this.fromPage = str;
            ColorfulTextview colorfulTextview = itemLayoutNearbyUserBinding.idUserNameTv;
            colorfulTextview.getClass();
            r43.Z(colorfulTextview, false, 1, (Object) null);
        }

        private final void A() {
            int visibility = this.viewBinding.idUserCertificationView.getVisibility();
            int visibility2 = this.viewBinding.ivOnlineVip.getVisibility();
            int visibility3 = this.viewBinding.ivSvip.getVisibility();
            int visibility4 = this.viewBinding.idUserNoble.getVisibility();
            int visibility5 = this.viewBinding.idUserChatStar.getVisibility();
            if (visibility == 0 && visibility2 == 0 && visibility3 == 0 && visibility4 == 0 && visibility5 == 0) {
                this.viewBinding.idUserNoble.setVisibility(8);
            }
        }

        private final boolean B(ItemLayoutNearbyUserBinding viewBinding, PbServiceRecsys.RecommendRoomInfo recommendRoomInfo, boolean isMe) {
            boolean z = recommendRoomInfo != null && recommendRoomInfo.getRoomId() > 0;
            if (z) {
                MultipleTextView multipleTextView = viewBinding.idRoomTag;
                Integer numValueOf = recommendRoomInfo != null ? Integer.valueOf(recommendRoomInfo.getRoomSeatModel()) : null;
                int i = ((numValueOf != null && numValueOf.intValue() == 0) || numValueOf == null || numValueOf.intValue() != 1) ? a69.X6 : a69.ic;
                multipleTextView.setText(i);
                LottieAnimationView lottieAnimationView = viewBinding.includeRecommendRoomInfoIcon;
                Integer numValueOf2 = recommendRoomInfo != null ? Integer.valueOf(recommendRoomInfo.getRoomSeatModel()) : null;
                String str = "nearby_video_v2.json";
                if ((numValueOf2 == null || numValueOf2.intValue() != 0) && numValueOf2 != null && numValueOf2.intValue() == 1) {
                    str = "home_chatroom_video_recommend.json";
                }
                lottieAnimationView.setAnimation(str);
                ehb.h(viewBinding.idUserDescTv, recommendRoomInfo != null ? recommendRoomInfo.getCorpus() : null);
            }
            LottieAnimationView lottieAnimationView2 = viewBinding.includeRecommendRoomInfoIcon;
            lottieAnimationView2.getClass();
            lottieAnimationView2.setVisibility(z ? 0 : 8);
            View view = viewBinding.viewLiveCircle;
            view.getClass();
            view.setVisibility(z ? 0 : 8);
            LibxFrameLayout libxFrameLayout = viewBinding.idLflRecommendRoomMsg;
            libxFrameLayout.getClass();
            libxFrameLayout.setVisibility(z ? 0 : 8);
            LibxFrameLayout libxFrameLayout2 = viewBinding.libxFrameLayout;
            libxFrameLayout2.getClass();
            libxFrameLayout2.setVisibility((z || isMe) ? false : true ? 0 : 4);
            AbsFrameLayout root = viewBinding.includeVoiceIntro.getRoot();
            root.getClass();
            root.setVisibility(8);
            return z;
        }

        public static /* synthetic */ void D(b bVar, Context context, zz6 zz6Var, TextView textView, CertificationView certificationView, LibxFrescoImageView libxFrescoImageView, LibxImageView libxImageView, Boolean bool, int i, Object obj) {
            if (obj == null) {
                bVar.C(context, zz6Var, textView, certificationView, libxFrescoImageView, libxImageView, (i & 64) != 0 ? Boolean.FALSE : bool);
            } else {
                cx0.a("Super calls with default arguments not supported in this target, function: setupBasicViewsForNearby");
            }
        }

        private final void E(zz6 item, boolean showRecommendRoom) {
            LibxTextView libxTextView = this.viewBinding.idUserDescTv;
            libxTextView.getClass();
            if (showRecommendRoom || !item.G()) {
                libxTextView.setTag(null);
                libxTextView.setSelected(false);
                libxTextView.setEllipsize(TextUtils.TruncateAt.END);
                libxTextView.setTextColor(dm9.e(c49.q0));
                return;
            }
            libxTextView.setTextColor(dm9.e(c49.c0));
            String str = item.getUserInfo().getUid() + "_" + item.o();
            if (Intrinsics.c(libxTextView.getTag(), str)) {
                return;
            }
            libxTextView.setTag(str);
            r43.c0(libxTextView);
        }

        private final void H(Context context) {
            so5 so5Var = so5.a;
            so5Var.d("BasicViewsForNearby: [showVerificationDialog: fromPage=" + this.fromPage + "]");
            FragmentActivity fragmentActivity = context instanceof FragmentActivity ? (FragmentActivity) context : null;
            if (fragmentActivity == null) {
                LibxBasicLog.e$default(so5Var, "BasicViewsForNearby: [showVerificationDialog: context is not FragmentActivity]", (Throwable) null, 2, (Object) null);
                return;
            }
            VerificationDialog.Companion companion = VerificationDialog.Companion;
            String strS = dm9.s(a69.ux);
            strS.getClass();
            String strS2 = dm9.s(a69.vx);
            strS2.getClass();
            companion.showVerificationDialog(fragmentActivity, 2, strS, strS2, this.fromPage);
        }

        private final void I(final Context context, boolean isOfficial, boolean avatarVerify, boolean genderVerify, boolean isFemale, CertificationView userCertificationView) {
            CertificationView certificationView;
            if (isOfficial) {
                if (userCertificationView != null) {
                    userCertificationView.setVisibility(8);
                    return;
                }
                return;
            }
            final boolean zN1 = SettingMeMkv.a.N1();
            if (userCertificationView != null) {
                userCertificationView.setCertificationTvVisible(zN1);
            }
            if (avatarVerify && isFemale) {
                if (userCertificationView != null) {
                    userCertificationView.setVisibility(0);
                }
                if (userCertificationView != null) {
                    certificationView = userCertificationView;
                    CertificationView.setCertification$default(certificationView, true, false, false, 6, (Object) null);
                } else {
                    certificationView = userCertificationView;
                }
                if (certificationView != null) {
                    r43.g0(certificationView, new Function1() { // from class: com.voicemaker.main.users.adapter.b
                        public final Object invoke(Object obj) {
                            return NearbyUsersAdapter.b.z(zN1, this, context, (View) obj);
                        }
                    });
                    return;
                }
                return;
            }
            if (!genderVerify) {
                if (userCertificationView != null) {
                    userCertificationView.setVisibility(8);
                    return;
                }
                return;
            }
            if (userCertificationView != null) {
                userCertificationView.setVisibility(0);
            }
            if (userCertificationView != null) {
                userCertificationView.setCertification(false, true, isFemale);
            }
            if (userCertificationView != null) {
                r43.g0(userCertificationView, new Function1() { // from class: com.voicemaker.main.users.adapter.c
                    public final Object invoke(Object obj) {
                        return NearbyUsersAdapter.b.y((View) obj);
                    }
                });
            }
        }

        public static Unit y(View view) {
            view.getClass();
            return Unit.a;
        }

        public static Unit z(boolean z, b bVar, Context context, View view) {
            view.getClass();
            if (z) {
                bVar.H(context);
            }
            return Unit.a;
        }

        /* JADX WARN: Code duplicated, block: B:10:0x0028  */
        public final void C(Context context, zz6 item, TextView userNameTv, CertificationView userCertificationView, LibxFrescoImageView userAvatarIv, LibxImageView userChatStar, Boolean isVisitor) {
            boolean z;
            String avatar;
            context.getClass();
            item.getClass();
            PbServiceClient.MUser userInfo = item.getUserInfo();
            Boolean bool = Boolean.TRUE;
            if (Intrinsics.c(isVisitor, bool)) {
                PbServiceClient.MUser thisUser = MeUserService.getThisUser();
                if ((thisUser != null ? thisUser.getVipLevel() : 0) <= 0) {
                    z = true;
                } else {
                    z = false;
                }
            } else {
                z = false;
            }
            I(context, userInfo.getIsOfficial(), userInfo.getVerify(), Intrinsics.c(item.getGenderVerify(), bool), userInfo.getGender() == Gendar.Female.value(), userCertificationView);
            Boolean chatStarTag = item.getChatStarTag();
            v8c.a(userChatStar, chatStarTag != null ? chatStarTag.booleanValue() : false);
            ehb.d(userNameTv, userInfo.getNickname());
            if (userAvatarIv != null) {
                if (!z || (avatar = userInfo.getAvatar()) == null || avatar.length() == 0) {
                    ua0.v(userInfo.getAvatar(), ImageSourceType.SMALL, userAvatarIv);
                } else {
                    ExtPicLoader.z(ExtPicLoader.c, userInfo.getAvatar(), ImageSourceType.SMALL, userAvatarIv, 50, 0, 16, (Object) null);
                }
            }
            if (z) {
                SpannableString spannableString = new SpannableString(" " + userInfo.getNickname() + " ");
                spannableString.setSpan(new MaskFilterSpan(new BlurMaskFilter(12.0f, BlurMaskFilter.Blur.NORMAL)), 0, spannableString.toString().length(), 17);
                ehb.d(userNameTv, spannableString);
            }
        }

        public void F(zz6 item, int position) {
            String distance;
            item.getClass();
            ExposureTracer exposureTracer = this.exposureTracer;
            if (exposureTracer != null) {
                exposureTracer.g(this.viewRoot, item.getUserInfo().getUid());
            }
            SettingMeMkv settingMeMkv = SettingMeMkv.a;
            boolean z = true;
            if (settingMeMkv.L() <= 0 || item.getUserInfo().getSvipLevel() < settingMeMkv.L()) {
                this.viewBinding.idUserNameTv.setIsShowColorfulEffect(false);
                UserInfoUtils.setNobleTextColor$default(UserInfoUtils.INSTANCE, this.viewBinding.idUserNameTv, Integer.valueOf(item.getUserInfo().getNobleType()), false, 0, 12, (Object) null);
            } else {
                this.viewBinding.idUserNameTv.setIsShowColorfulEffect(true);
            }
            Context context = this.viewRoot.getContext();
            context.getClass();
            ItemLayoutNearbyUserBinding itemLayoutNearbyUserBinding = this.viewBinding;
            D(this, context, item, itemLayoutNearbyUserBinding.idUserNameTv, itemLayoutNearbyUserBinding.idUserCertificationView, itemLayoutNearbyUserBinding.idUserAvatarIv, itemLayoutNearbyUserBinding.idUserChatStar, null, 64, null);
            v8c.c(this.viewBinding.idOnlineIndicator, item.getIsOnline());
            this.viewBinding.includeGenderAge.idGenderAgeRoot.setupWith(item);
            UserInfoUtils userInfoUtils = UserInfoUtils.INSTANCE;
            ImageView imageView = this.viewBinding.ivOnlineVip;
            imageView.getClass();
            UserInfoUtils.setVipLevel$default(userInfoUtils, imageView, item.getUserInfo().getVipLevel(), false, false, 12, (Object) null);
            SVipTagView sVipTagView = this.viewBinding.ivSvip;
            sVipTagView.getClass();
            UserInfoUtils.setSVipLevelV3$default(userInfoUtils, sVipTagView, item.getUserInfo().getSvipLevel(), false, 4, (Object) null);
            this.viewBinding.tvPoint.setVisibility((StringsKt.k0(item.o()) || (distance = item.getDistance()) == null || !(StringsKt.k0(distance) ^ true)) ? 8 : 0);
            LibxTextView libxTextView = this.viewBinding.idDistanceTv;
            libxTextView.getClass();
            r43.Z(libxTextView, false, 1, (Object) null);
            LibxTextView libxTextView2 = this.viewBinding.idUserDescTv;
            libxTextView2.getClass();
            r43.Z(libxTextView2, false, 1, (Object) null);
            p(this.viewBinding.idDistanceTv, item.getDistance(), this.viewBinding.idUserDescTv, item.o());
            LibxImageView libxImageView = this.viewBinding.newUserTag;
            libxImageView.getClass();
            libxImageView.setVisibility(item.getIsNewUser() ? 0 : 8);
            v8c.a(this.viewBinding.ivOnlineVip, item.getUserInfo().getVipLevel() > 0 && item.getUserInfo().getSvipLevel() <= 0);
            BaseUsersAdapter.a.m(this, position, item.getAudioInfo(), null, 4, null);
            this.viewBinding.includeVoiceIntro.getRoot().setVisibility(8);
            E(item, B(this.viewBinding, item.getRecommendRoomInfo(), e4.a.isMe(item.getUserInfo().getUid())));
            NobleRecourseUtils.setNobleIcon$default(NobleRecourseUtils.INSTANCE, this.viewBinding.idUserNoble, Integer.valueOf(item.getUserInfo().getNobleType()), false, 4, (Object) null);
            if (item.getNationality() != null) {
                PbCommon.CountryInfo nationality = item.getNationality();
                String flagImage = nationality.getFlagImage();
                if (flagImage != null && flagImage.length() != 0) {
                    fo8.b0(nationality.getFlagImage(), this.viewBinding.ivNationalFlag);
                }
                LibxFrescoImageView libxFrescoImageView = this.viewBinding.ivNationalFlag;
                libxFrescoImageView.getClass();
                String flagImage2 = nationality.getFlagImage();
                if (flagImage2 != null && flagImage2.length() != 0) {
                    z = false;
                }
                libxFrescoImageView.setVisibility(z ? 8 : 0);
            } else {
                LibxFrescoImageView libxFrescoImageView2 = this.viewBinding.ivNationalFlag;
                libxFrescoImageView2.getClass();
                libxFrescoImageView2.setVisibility(8);
            }
            A();
        }

        public final void G(boolean show) {
        }

        public /* synthetic */ b(View view, ItemLayoutNearbyUserBinding itemLayoutNearbyUserBinding, View.OnClickListener onClickListener, ExposureTracer exposureTracer, String str, int i, DefaultConstructorMarker defaultConstructorMarker) {
            this(view, itemLayoutNearbyUserBinding, onClickListener, (i & 8) != 0 ? null : exposureTracer, (i & 16) != 0 ? "" : str);
        }
    }

    /* JADX INFO: Access modifiers changed from: private */
    @Metadata(d1 = {"\u0000z\n\u0002\u0018\u0002\n\u0002\u0018\u0002\n\u0002\u0018\u0002\n\u0000\n\u0002\u0018\u0002\n\u0000\n\u0002\u0018\u0002\n\u0000\n\u0002\u0018\u0002\n\u0000\n\u0002\u0018\u0002\n\u0000\n\u0002\u0018\u0002\n\u0000\n\u0002\u0010\u000e\n\u0002\b\u0003\n\u0002\u0010\u0002\n\u0002\b\u0002\n\u0002\u0018\u0002\n\u0000\n\u0002\u0018\u0002\n\u0002\b\u0005\n\u0002\u0018\u0002\n\u0002\b\u0004\n\u0002\u0010\b\n\u0002\b\u0005\n\u0002\u0010\t\n\u0002\b\u0005\n\u0002\u0018\u0002\n\u0002\b\u0005\n\u0002\u0010 \n\u0002\b\u0003\n\u0002\u0018\u0002\n\u0002\b\u0004\b\u0002\u0018\u00002\u00020\u0001BI\u0012\u0006\u0010\u0003\u001a\u00020\u0002\u0012\b\u0010\u0005\u001a\u0004\u0018\u00010\u0004\u0012\b\u0010\u0007\u001a\u0004\u0018\u00010\u0006\u0012\n\b\u0002\u0010\t\u001a\u0004\u0018\u00010\b\u0012\b\u0010\u000b\u001a\u0004\u0018\u00010\n\u0012\u0006\u0010\r\u001a\u00020\f\u0012\u0006\u0010\u000f\u001a\u00020\u000e¢\u0006\u0004\b\u0010\u0010\u0011J\u000f\u0010\u0013\u001a\u00020\u0012H\u0002¢\u0006\u0004\b\u0013\u0010\u0014J!\u0010\u0019\u001a\u00020\u00122\u0006\u0010\u0016\u001a\u00020\u00152\b\u0010\u0018\u001a\u0004\u0018\u00010\u0017H\u0002¢\u0006\u0004\b\u0019\u0010\u001aJ\r\u0010\u001b\u001a\u00020\u0012¢\u0006\u0004\b\u001b\u0010\u0014J\r\u0010\u001c\u001a\u00020\u0012¢\u0006\u0004\b\u001c\u0010\u0014J\u0015\u0010\u001f\u001a\u00020\u00122\u0006\u0010\u001e\u001a\u00020\u001d¢\u0006\u0004\b\u001f\u0010 J\u001f\u0010$\u001a\u00020\u00122\u0006\u0010!\u001a\u00020\u001d2\u0006\u0010#\u001a\u00020\"H\u0016¢\u0006\u0004\b$\u0010%R\u0014\u0010\u0003\u001a\u00020\u00028\u0002X\u0082\u0004¢\u0006\u0006\n\u0004\b&\u0010'R\u0016\u0010+\u001a\u00020(8\u0002@\u0002X\u0082\u000e¢\u0006\u0006\n\u0004\b)\u0010*R\u0018\u0010!\u001a\u0004\u0018\u00010\u00178\u0002@\u0002X\u0082\u000e¢\u0006\u0006\n\u0004\b,\u0010-R\u0018\u00101\u001a\u0004\u0018\u00010.8\u0002@\u0002X\u0082\u000e¢\u0006\u0006\n\u0004\b/\u00100R\u0018\u0010\u001e\u001a\u0004\u0018\u00010\u001d8\u0002@\u0002X\u0082\u000e¢\u0006\u0006\n\u0004\b2\u00103R\u001c\u00107\u001a\b\u0012\u0004\u0012\u00020\u0017048\u0002@\u0002X\u0082\u000e¢\u0006\u0006\n\u0004\b5\u00106R\u0016\u0010;\u001a\u0002088\u0002@\u0002X\u0082\u000e¢\u0006\u0006\n\u0004\b9\u0010:¨\u0006<"}, d2 = {"Lcom/voicemaker/main/users/adapter/NearbyUsersAdapter$e;", "Lcom/voicemaker/main/users/adapter/NearbyUsersAdapter$b;", "Lcom/voicemaker/android/databinding/ItemLayoutNearbyUserPhotoBinding;", "binding", "Landroid/view/View$OnClickListener;", "listener", "Lun8;", "photoClickListener", "Lcom/biz/explosure/ExposureTracer;", "tracer", "Lpyb;", "userProfileFetcher", "Lcom/voicemaker/main/users/adapter/NearbyUsersAdapter;", "adapter", "", "fromPage", "<init>", "(Lcom/voicemaker/android/databinding/ItemLayoutNearbyUserPhotoBinding;Landroid/view/View$OnClickListener;Lun8;Lcom/biz/explosure/ExposureTracer;Lpyb;Lcom/voicemaker/main/users/adapter/NearbyUsersAdapter;Ljava/lang/String;)V", "", "K", "()V", "Lcom/voicemaker/main/users/widget/RecommendPhotoView;", "photoView", "Lcc9;", "image", "L", "(Lcom/voicemaker/main/users/widget/RecommendPhotoView;Lcc9;)V", "N", "M", "Lzz6;", "nearbyUser", "O", "(Lzz6;)V", "item", "", "position", "F", "(Lzz6;I)V", "k", "Lcom/voicemaker/android/databinding/ItemLayoutNearbyUserPhotoBinding;", "", "l", "J", "uid", "m", "Lcc9;", "Landroidx/fragment/app/FragmentActivity;", "n", "Landroidx/fragment/app/FragmentActivity;", "activity", "o", "Lzz6;", "", "p", "Ljava/util/List;", "imageList", "Lgc9;", "q", "Lgc9;", "photoViewClickListener", "voicemaker-apk:sugo_v2.52.0.2_sugo_GPVoicemakerrelease"}, k = 1, mv = {2, 4, 0}, xi = 48)
    static final class e extends b {

        /* JADX INFO: renamed from: k, reason: from kotlin metadata */
        private final ItemLayoutNearbyUserPhotoBinding binding;

        /* JADX INFO: renamed from: l, reason: from kotlin metadata */
        private long uid;

        /* JADX INFO: renamed from: m, reason: from kotlin metadata */
        private cc9 item;

        /* JADX INFO: renamed from: n, reason: from kotlin metadata */
        private FragmentActivity activity;

        /* JADX INFO: renamed from: o, reason: from kotlin metadata */
        private zz6 nearbyUser;

        /* JADX INFO: renamed from: p, reason: from kotlin metadata */
        private List imageList;

        /* JADX INFO: renamed from: q, reason: from kotlin metadata */
        private gc9 photoViewClickListener;

        /* JADX WARN: Illegal instructions before constructor call */
        public e(ItemLayoutNearbyUserPhotoBinding itemLayoutNearbyUserPhotoBinding, View.OnClickListener onClickListener, final un8 un8Var, ExposureTracer exposureTracer, final pyb pybVar, final NearbyUsersAdapter nearbyUsersAdapter, String str) {
            itemLayoutNearbyUserPhotoBinding.getClass();
            nearbyUsersAdapter.getClass();
            str.getClass();
            ConstraintLayout root = itemLayoutNearbyUserPhotoBinding.getRoot();
            root.getClass();
            ItemLayoutNearbyUserBinding itemLayoutNearbyUserBinding = itemLayoutNearbyUserPhotoBinding.layoutNearbyUser;
            itemLayoutNearbyUserBinding.getClass();
            super(root, itemLayoutNearbyUserBinding, onClickListener, exposureTracer, str);
            this.binding = itemLayoutNearbyUserPhotoBinding;
            this.imageList = CollectionsKt.m();
            this.photoViewClickListener = new gc9() { // from class: com.voicemaker.main.users.adapter.e
                @Override // defpackage.gc9
                public final void a(cc9 cc9Var) {
                    NearbyUsersAdapter.e.J(this.a, un8Var, nearbyUsersAdapter, pybVar, cc9Var);
                }
            };
        }

        public static void J(e eVar, un8 un8Var, NearbyUsersAdapter nearbyUsersAdapter, pyb pybVar, cc9 cc9Var) {
            so5 so5Var = so5.a;
            so5Var.d("RecommendPhotoViewHolder, click fid:" + (cc9Var != null ? cc9Var.getFid() : null) + " intimacyScore:" + (cc9Var != null ? Double.valueOf(cc9Var.getIntimacyScore()) : null) + " private:" + (cc9Var != null ? Boolean.valueOf(cc9Var.getWhetherPrivateAlbums()) : null));
            if (cc9Var == null) {
                return;
            }
            eVar.item = cc9Var;
            Context context = eVar.binding.getRoot().getContext();
            FragmentActivity fragmentActivity = context instanceof FragmentActivity ? (FragmentActivity) context : null;
            if (fragmentActivity == null) {
                so5Var.w("RecommendPhotoViewHolder, Context is not FragmentActivity");
                return;
            }
            eVar.activity = fragmentActivity;
            if (un8Var != null) {
                un8Var.a(eVar.nearbyUser, cc9Var);
            }
            if (!dc9.a.c(cc9Var)) {
                eVar.N();
                return;
            }
            so5Var.d("RecommendPhotoViewHolder, apiUserProfile " + eVar.uid);
            nearbyUsersAdapter.userProfileFetchingPosition = eVar.getAbsoluteAdapterPosition();
            if (pybVar != null) {
                pybVar.a(eVar.uid);
            }
        }

        private final void K() {
            RecommendPhotoView recommendPhotoView = this.binding.idPhoto0;
            recommendPhotoView.getClass();
            L(recommendPhotoView, (cc9) CollectionsKt.l0(this.imageList, 0));
            RecommendPhotoView recommendPhotoView2 = this.binding.idPhoto1;
            recommendPhotoView2.getClass();
            L(recommendPhotoView2, (cc9) CollectionsKt.l0(this.imageList, 1));
            RecommendPhotoView recommendPhotoView3 = this.binding.idPhoto2;
            recommendPhotoView3.getClass();
            L(recommendPhotoView3, (cc9) CollectionsKt.l0(this.imageList, 2));
        }

        /* JADX WARN: Multi-variable type inference failed */
        private final void L(RecommendPhotoView photoView, cc9 image) {
            if (image == null) {
                photoView.setVisibility(4);
            } else {
                photoView.setVisibility(0);
                photoView.l(image);
            }
        }

        @Override // com.voicemaker.main.users.adapter.NearbyUsersAdapter.b
        public void F(zz6 item, int position) {
            item.getClass();
            super.F(item, position);
            this.nearbyUser = item;
            this.uid = item.getUserInfo().getUid();
            List recommendImageList = item.getRecommendImageList();
            if (recommendImageList == null) {
                recommendImageList = CollectionsKt.m();
            }
            this.imageList = recommendImageList;
            boolean zIsEmpty = recommendImageList.isEmpty();
            ItemLayoutNearbyUserPhotoBinding itemLayoutNearbyUserPhotoBinding = this.binding;
            if (zIsEmpty) {
                itemLayoutNearbyUserPhotoBinding.idLayoutPhotos.setVisibility(8);
                return;
            }
            itemLayoutNearbyUserPhotoBinding.idLayoutPhotos.setVisibility(0);
            this.binding.idPhoto0.setPhotoClickListener(this.photoViewClickListener);
            this.binding.idPhoto1.setPhotoClickListener(this.photoViewClickListener);
            this.binding.idPhoto2.setPhotoClickListener(this.photoViewClickListener);
            K();
        }

        public final void M() {
            FragmentActivity fragmentActivity = this.activity;
            if (fragmentActivity == null) {
                return;
            }
            so5.a.d("RecommendPhotoViewHolder, show CpLimitDialog");
            CpLimitDialogFragment.INSTANCE.a(3, Long.valueOf(this.uid), 1, null).show(fragmentActivity, "RecommendPhotoView");
        }

        public final void N() {
            cc9 cc9Var;
            FragmentActivity fragmentActivity = this.activity;
            if (fragmentActivity == null || (cc9Var = this.item) == null) {
                return;
            }
            so5.a.d("RecommendPhotoViewHolder, show photoBrowser");
            String dynamicFid = cc9Var.getDynamicFid();
            if (dynamicFid.length() <= 0) {
                dynamicFid = null;
            }
            if (dynamicFid == null) {
                dynamicFid = cc9Var.getFid();
            }
            ActivityImageBase.a.z(fragmentActivity, dc9.a.a(this.imageList), dynamicFid, "home", false, 0L);
        }

        public final void O(zz6 nearbyUser) {
            nearbyUser.getClass();
            this.nearbyUser = nearbyUser;
            List recommendImageList = nearbyUser.getRecommendImageList();
            if (recommendImageList == null) {
                recommendImageList = CollectionsKt.m();
            }
            this.imageList = recommendImageList;
            Double intimacyScore = nearbyUser.getIntimacyScore();
            if (dc9.a.b(intimacyScore != null ? intimacyScore.doubleValue() : -1.0d)) {
                N();
            } else {
                M();
            }
            K();
        }

        public /* synthetic */ e(ItemLayoutNearbyUserPhotoBinding itemLayoutNearbyUserPhotoBinding, View.OnClickListener onClickListener, un8 un8Var, ExposureTracer exposureTracer, pyb pybVar, NearbyUsersAdapter nearbyUsersAdapter, String str, int i, DefaultConstructorMarker defaultConstructorMarker) {
            this(itemLayoutNearbyUserPhotoBinding, onClickListener, un8Var, (i & 8) != 0 ? null : exposureTracer, pybVar, nearbyUsersAdapter, str);
        }
    }

    public NearbyUsersAdapter(Context context, View.OnClickListener onClickListener, d0c d0cVar, UserListType userListType, ExposureTracer exposureTracer, View.OnClickListener onClickListener2, un8 un8Var, pyb pybVar, View.OnTouchListener onTouchListener, View.OnClickListener onClickListener3) {
        super(context, onClickListener, d0cVar);
        this.listener = onClickListener;
        this.userListType = userListType;
        this.exposureTracer = exposureTracer;
        this.bannerClickListener = onClickListener2;
        this.photoClickListener = un8Var;
        this.userProfileFetcher = pybVar;
        this.webViewOnTouchListener = onTouchListener;
        this.recClickCallback = onClickListener3;
        this.userProfileFetchingPosition = -1;
    }
}
