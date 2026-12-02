package com.voicemaker.main.equipment.dialog;

import android.os.Bundle;
import android.view.LayoutInflater;
import android.view.View;
import com.biz.user.data.service.MeExtendMkv;
import com.biz.user.data.service.MeUserService;
import com.common.base.image.loader.options.ImageSourceType;
import com.common.base.model.Gendar;
import com.common.base.widget.dialog.BaseLibxDialogFragment;
import com.voicemaker.main.equipment.dialog.PreviewAvatarDialog;
import com.voicemaker.protobuf.PbMessage;
import com.voicemaker.protobuf.PbServiceClient;
import defpackage.v8c;
import kotlin.Metadata;
import kotlin.jvm.functions.Function0;
import kotlin.jvm.internal.DefaultConstructorMarker;
import libx.android.design.core.featuring.LibxImageView;
import libx.android.image.fresco.widget.LibxFrescoImageView;

/* JADX INFO: loaded from: C:\Users\TAWAB\Documents\Devs\Lego\SUGO_Asset_Research\tools\T050-static\classes6.dex */
@Metadata(d1 = {"\u0000B\n\u0002\u0018\u0002\n\u0002\u0018\u0002\n\u0002\b\u0002\n\u0002\u0018\u0002\n\u0000\n\u0002\u0010\u0002\n\u0002\b\u0002\n\u0002\u0010\b\n\u0002\b\u0002\n\u0002\u0018\u0002\n\u0002\b\u0003\n\u0002\u0018\u0002\n\u0002\b\u0007\n\u0002\u0018\u0002\n\u0002\b\u0003\n\u0002\u0010\u000e\n\u0002\b\u000b\u0018\u0000 %2\u00020\u0001:\u0001&B\u0007¢\u0006\u0004\b\u0002\u0010\u0003J\u0017\u0010\u0007\u001a\u00020\u00062\u0006\u0010\u0005\u001a\u00020\u0004H\u0002¢\u0006\u0004\b\u0007\u0010\bJ\u000f\u0010\n\u001a\u00020\tH\u0014¢\u0006\u0004\b\n\u0010\u000bJ\u001f\u0010\u000e\u001a\u00020\u00062\u0006\u0010\u0005\u001a\u00020\u00042\u0006\u0010\r\u001a\u00020\fH\u0014¢\u0006\u0004\b\u000e\u0010\u000fR\u0018\u0010\u0013\u001a\u0004\u0018\u00010\u00108\u0002@\u0002X\u0082\u000e¢\u0006\u0006\n\u0004\b\u0011\u0010\u0012R\u0018\u0010\u0015\u001a\u0004\u0018\u00010\u00108\u0002@\u0002X\u0082\u000e¢\u0006\u0006\n\u0004\b\u0014\u0010\u0012R\u0018\u0010\u0017\u001a\u0004\u0018\u00010\u00108\u0002@\u0002X\u0082\u000e¢\u0006\u0006\n\u0004\b\u0016\u0010\u0012R\u0018\u0010\u001b\u001a\u0004\u0018\u00010\u00188\u0002@\u0002X\u0082\u000e¢\u0006\u0006\n\u0004\b\u0019\u0010\u001aR\u0016\u0010\u001f\u001a\u00020\u001c8\u0002@\u0002X\u0082\u000e¢\u0006\u0006\n\u0004\b\u001d\u0010\u001eR\u0018\u0010!\u001a\u0004\u0018\u00010\u001c8\u0002@\u0002X\u0082\u000e¢\u0006\u0006\n\u0004\b \u0010\u001eR\u0016\u0010$\u001a\u00020\t8\u0002@\u0002X\u0082\u000e¢\u0006\u0006\n\u0004\b\"\u0010#¨\u0006'"}, d2 = {"Lcom/voicemaker/main/equipment/dialog/PreviewAvatarDialog;", "Lcom/common/base/widget/dialog/BaseLibxDialogFragment;", "<init>", "()V", "Landroid/view/View;", "view", "", "N0", "(Landroid/view/View;)V", "", "getLayoutResId", "()I", "Landroid/view/LayoutInflater;", "inflater", "initViews", "(Landroid/view/View;Landroid/view/LayoutInflater;)V", "Llibx/android/image/fresco/widget/LibxFrescoImageView;", "h", "Llibx/android/image/fresco/widget/LibxFrescoImageView;", "avatar", "i", "avatarFrame", "j", "bgPreview", "Llibx/android/design/core/featuring/LibxImageView;", "k", "Llibx/android/design/core/featuring/LibxImageView;", "close", "", "l", "Ljava/lang/String;", "fid", "m", "dynamicFid", "n", "I", "type", "o", "a", "voicemaker-apk:sugo_v2.52.0.2_sugo_GPVoicemakerrelease"}, k = 1, mv = {2, 4, 0}, xi = 48)
public final class PreviewAvatarDialog extends BaseLibxDialogFragment {

    /* JADX INFO: renamed from: o, reason: from kotlin metadata */
    public static final Companion INSTANCE = new Companion(null);

    /* JADX INFO: renamed from: h, reason: from kotlin metadata */
    private LibxFrescoImageView avatar;

    /* JADX INFO: renamed from: i, reason: from kotlin metadata */
    private LibxFrescoImageView avatarFrame;

    /* JADX INFO: renamed from: j, reason: from kotlin metadata */
    private LibxFrescoImageView bgPreview;

    /* JADX INFO: renamed from: k, reason: from kotlin metadata */
    private LibxImageView close;

    /* JADX INFO: renamed from: l, reason: from kotlin metadata */
    private String fid = "";

    /* JADX INFO: renamed from: m, reason: from kotlin metadata */
    private String dynamicFid;

    /* JADX INFO: renamed from: n, reason: from kotlin metadata */
    private int type;

    /* JADX INFO: renamed from: com.voicemaker.main.equipment.dialog.PreviewAvatarDialog$a, reason: from kotlin metadata */
    @Metadata(d1 = {"\u0000\"\n\u0002\u0018\u0002\n\u0002\u0010\u0000\n\u0002\b\u0002\n\u0002\u0010\u000e\n\u0002\b\u0002\n\u0002\u0010\b\n\u0000\n\u0002\u0018\u0002\n\u0002\b\u000f\b\u0086\u0003\u0018\u00002\u00020\u0001B\t\b\u0002¢\u0006\u0004\b\u0002\u0010\u0003J%\u0010\n\u001a\u00020\t2\u0006\u0010\u0005\u001a\u00020\u00042\u0006\u0010\u0006\u001a\u00020\u00042\u0006\u0010\b\u001a\u00020\u0007¢\u0006\u0004\b\n\u0010\u000bJ-\u0010\u0010\u001a\u00020\t2\u0006\u0010\f\u001a\u00020\u00042\u0006\u0010\r\u001a\u00020\u00042\u0006\u0010\u000e\u001a\u00020\u00042\u0006\u0010\u000f\u001a\u00020\u0004¢\u0006\u0004\b\u0010\u0010\u0011R\u0014\u0010\u0012\u001a\u00020\u00048\u0002X\u0082T¢\u0006\u0006\n\u0004\b\u0012\u0010\u0013R\u0014\u0010\u0014\u001a\u00020\u00048\u0002X\u0082T¢\u0006\u0006\n\u0004\b\u0014\u0010\u0013R\u0014\u0010\u0015\u001a\u00020\u00048\u0002X\u0082T¢\u0006\u0006\n\u0004\b\u0015\u0010\u0013R\u0014\u0010\u0016\u001a\u00020\u00048\u0002X\u0082T¢\u0006\u0006\n\u0004\b\u0016\u0010\u0013R\u0014\u0010\u0017\u001a\u00020\u00048\u0002X\u0082T¢\u0006\u0006\n\u0004\b\u0017\u0010\u0013¨\u0006\u0018"}, d2 = {"Lcom/voicemaker/main/equipment/dialog/PreviewAvatarDialog$a;", "", "<init>", "()V", "", "fid", "dynamicFid", "", "type", "Lcom/voicemaker/main/equipment/dialog/PreviewAvatarDialog;", "a", "(Ljava/lang/String;Ljava/lang/String;I)Lcom/voicemaker/main/equipment/dialog/PreviewAvatarDialog;", "fid1", "dynamicFid1", "fid2", "dynamicFid2", "b", "(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)Lcom/voicemaker/main/equipment/dialog/PreviewAvatarDialog;", "KEY_MULTIPLE", "Ljava/lang/String;", "KEY_FID_1", "KEY_DYNAMIC_FID_1", "KEY_FID_2", "KEY_DYNAMIC_FID_2", "voicemaker-apk:sugo_v2.52.0.2_sugo_GPVoicemakerrelease"}, k = 1, mv = {2, 4, 0}, xi = 48)
    public static final class Companion {
        public /* synthetic */ Companion(DefaultConstructorMarker defaultConstructorMarker) {
            this();
        }

        public final PreviewAvatarDialog a(String fid, String dynamicFid, int type) {
            fid.getClass();
            dynamicFid.getClass();
            PreviewAvatarDialog previewAvatarDialog = new PreviewAvatarDialog();
            Bundle bundle = new Bundle();
            bundle.putString("fid", fid);
            bundle.putInt("type", type);
            bundle.putString("dynamicFid", dynamicFid);
            previewAvatarDialog.setArguments(bundle);
            return previewAvatarDialog;
        }

        public final PreviewAvatarDialog b(String fid1, String dynamicFid1, String fid2, String dynamicFid2) {
            fid1.getClass();
            dynamicFid1.getClass();
            fid2.getClass();
            dynamicFid2.getClass();
            PreviewAvatarDialog previewAvatarDialog = new PreviewAvatarDialog();
            Bundle bundle = new Bundle();
            bundle.putBoolean("isMultiple", true);
            bundle.putInt("type", 2);
            bundle.putString("fid1", fid1);
            bundle.putString("dynamicFid1", dynamicFid1);
            bundle.putString("fid2", fid2);
            bundle.putString("dynamicFid2", dynamicFid2);
            previewAvatarDialog.setArguments(bundle);
            return previewAvatarDialog;
        }

        private Companion() {
        }
    }

    public static void M0(PreviewAvatarDialog previewAvatarDialog, View view) {
        previewAvatarDialog.dismissSafely();
    }

    private final void N0(View view) {
        v8c.b(false, this.avatar, this.avatarFrame, this.bgPreview);
        v8c.b(true, view.findViewById(v49.O80));
        LibxFrescoImageView libxFrescoImageViewFindViewById = view.findViewById(v49.tU);
        LibxFrescoImageView libxFrescoImageViewFindViewById2 = view.findViewById(v49.uU);
        PbServiceClient.MUser thisUser = MeUserService.getThisUser();
        String avatar = thisUser != null ? thisUser.getAvatar() : null;
        MeExtendMkv meExtendMkv = MeExtendMkv.INSTANCE;
        ua0.x(avatar, meExtendMkv.getDynamicAvatar(), meExtendMkv.getSVIP(), libxFrescoImageViewFindViewById);
        PbServiceClient.MUser thisUser2 = MeUserService.getThisUser();
        ua0.C((thisUser2 == null || thisUser2.getGender() != Gendar.Female.value()) ? j49.t : j49.u, libxFrescoImageViewFindViewById2);
        wn8 wn8Var = wn8.a;
        LibxFrescoImageView libxFrescoImageViewFindViewById3 = view.findViewById(v49.vU);
        Bundle arguments = getArguments();
        String string = arguments != null ? arguments.getString("dynamicFid1") : null;
        Bundle arguments2 = getArguments();
        wn8.c(wn8Var, libxFrescoImageViewFindViewById3, string, arguments2 != null ? arguments2.getString("fid1") : null, false, (ImageSourceType) null, (Function0) null, (Function0) null, PbMessage.MsgComefrom.kMsgComefromFemaleSendLimit_VALUE, (Object) null);
        LibxFrescoImageView libxFrescoImageViewFindViewById4 = view.findViewById(v49.wU);
        Bundle arguments3 = getArguments();
        String string2 = arguments3 != null ? arguments3.getString("dynamicFid2") : null;
        Bundle arguments4 = getArguments();
        wn8.c(wn8Var, libxFrescoImageViewFindViewById4, string2, arguments4 != null ? arguments4.getString("fid2") : null, false, (ImageSourceType) null, (Function0) null, (Function0) null, PbMessage.MsgComefrom.kMsgComefromFemaleSendLimit_VALUE, (Object) null);
    }

    protected int getLayoutResId() {
        return i59.Sp;
    }

    protected void initViews(View view, LayoutInflater inflater) {
        String string;
        view.getClass();
        inflater.getClass();
        Bundle arguments = getArguments();
        if (arguments == null || (string = arguments.getString("fid")) == null) {
            string = "";
        }
        this.fid = string;
        Bundle arguments2 = getArguments();
        this.dynamicFid = arguments2 != null ? arguments2.getString("dynamicFid") : null;
        Bundle arguments3 = getArguments();
        this.type = arguments3 != null ? arguments3.getInt("type") : 0;
        this.avatar = view.findViewById(v49.O0);
        this.avatarFrame = view.findViewById(v49.Ai0);
        this.bgPreview = view.findViewById(v49.zi0);
        LibxImageView libxImageViewFindViewById = view.findViewById(v49.A9);
        this.close = libxImageViewFindViewById;
        if (libxImageViewFindViewById != null) {
            libxImageViewFindViewById.setOnClickListener(new View.OnClickListener() { // from class: eu8
                @Override // android.view.View.OnClickListener
                public final void onClick(View view2) {
                    PreviewAvatarDialog.M0(this.a, view2);
                }
            });
        }
        Bundle arguments4 = getArguments();
        if (arguments4 != null && arguments4.getBoolean("isMultiple")) {
            N0(view);
            return;
        }
        PbServiceClient.MUser thisUser = MeUserService.getThisUser();
        String avatar = thisUser != null ? thisUser.getAvatar() : null;
        MeExtendMkv meExtendMkv = MeExtendMkv.INSTANCE;
        ua0.x(avatar, meExtendMkv.getDynamicAvatar(), meExtendMkv.getSVIP(), this.avatar);
        int i = this.type;
        if (i == 3) {
            wn8.c(wn8.a, this.bgPreview, this.dynamicFid, this.fid, false, (ImageSourceType) null, (Function0) null, (Function0) null, PbMessage.MsgComefrom.kMsgComefromFemaleSendLimit_VALUE, (Object) null);
        } else if (i == 2) {
            wn8.c(wn8.a, this.avatarFrame, this.dynamicFid, this.fid, false, (ImageSourceType) null, (Function0) null, (Function0) null, PbMessage.MsgComefrom.kMsgComefromFemaleSendLimit_VALUE, (Object) null);
        }
        v8c.b(this.type == 2, this.avatar, this.avatarFrame);
        v8c.b(this.type == 3, this.bgPreview);
    }
}
