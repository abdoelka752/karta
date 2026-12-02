package com.biz.audio.joineffect.widget.enterView;

import android.R;
import android.content.Context;
import android.graphics.Color;
import android.util.AttributeSet;
import android.view.LayoutInflater;
import androidx.constraintlayout.widget.ConstraintLayout;
import androidx.lifecycle.LifecycleCoroutineScope;
import androidx.media3.exoplayer.upstream.CmcdData;
import androidx.media3.extractor.text.ttml.TtmlNode;
import com.common.base.image.loader.options.ImageSourceType;
import com.common.base.sys.utils.CoroutineUtils;
import com.voicemaker.android.databinding.EnterViewSvipBinding;
import com.voicemaker.protobuf.PbServiceUser;
import defpackage.gr8;
import defpackage.jd2;
import defpackage.m49;
import defpackage.pp5;
import kotlin.Metadata;
import kotlin.Pair;
import kotlin.Triple;
import kotlin.jvm.internal.DefaultConstructorMarker;
import kotlinx.coroutines.CoroutineStart;

/* JADX INFO: loaded from: C:\Users\TAWAB\Documents\Devs\Lego\SUGO_Asset_Research\tools\reference-dex\classes2.dex */
@Metadata(d1 = {"\u0000R\n\u0002\u0018\u0002\n\u0002\u0018\u0002\n\u0002\u0018\u0002\n\u0002\u0018\u0002\n\u0000\n\u0002\u0018\u0002\n\u0000\n\u0002\u0010\b\n\u0002\b\u0004\n\u0002\u0018\u0002\n\u0002\b\u0002\n\u0002\u0010\u000e\n\u0002\b\u0003\n\u0002\u0018\u0002\n\u0002\u0010\u0015\n\u0002\b\u0002\n\u0002\u0018\u0002\n\u0000\n\u0002\u0010\u0002\n\u0002\b\u0004\n\u0002\u0018\u0002\n\u0002\b\b\u0018\u00002\u00020\u00012\u00020\u0002B'\b\u0007\u0012\u0006\u0010\u0004\u001a\u00020\u0003\u0012\n\b\u0002\u0010\u0006\u001a\u0004\u0018\u00010\u0005\u0012\b\b\u0002\u0010\b\u001a\u00020\u0007¢\u0006\u0004\b\t\u0010\nJ)\u0010\r\u001a\u0014\u0012\u0004\u0012\u00020\u0007\u0012\u0004\u0012\u00020\u0007\u0012\u0004\u0012\u00020\u00070\f2\u0006\u0010\u000b\u001a\u00020\u0007H\u0002¢\u0006\u0004\b\r\u0010\u000eJ\u0017\u0010\u0010\u001a\u00020\u000f2\u0006\u0010\u000b\u001a\u00020\u0007H\u0002¢\u0006\u0004\b\u0010\u0010\u0011J#\u0010\u0015\u001a\u000e\u0012\u0004\u0012\u00020\u0014\u0012\u0004\u0012\u00020\u00070\u00132\u0006\u0010\u0012\u001a\u00020\u0007H\u0002¢\u0006\u0004\b\u0015\u0010\u0016J\u0019\u0010\u001a\u001a\u00020\u00192\b\u0010\u0018\u001a\u0004\u0018\u00010\u0017H\u0016¢\u0006\u0004\b\u001a\u0010\u001bJ\u000f\u0010\u001c\u001a\u00020\u0019H\u0016¢\u0006\u0004\b\u001c\u0010\u001dR\"\u0010%\u001a\u00020\u001e8\u0006@\u0006X\u0086\u000e¢\u0006\u0012\n\u0004\b\u001f\u0010 \u001a\u0004\b!\u0010\"\"\u0004\b#\u0010$¨\u0006&"}, d2 = {"Lcom/biz/audio/joineffect/widget/enterView/SVIPEnterView;", "Landroidx/constraintlayout/widget/ConstraintLayout;", "Ljd2;", "Landroid/content/Context;", "context", "Landroid/util/AttributeSet;", "attributeSet", TtmlNode.ANONYMOUS_REGION_ID, TtmlNode.TAG_STYLE, "<init>", "(Landroid/content/Context;Landroid/util/AttributeSet;I)V", "level", "Lkotlin/Triple;", "n", "(I)Lkotlin/Triple;", TtmlNode.ANONYMOUS_REGION_ID, TtmlNode.TAG_P, "(I)Ljava/lang/String;", "svipLevel", "Lkotlin/Pair;", TtmlNode.ANONYMOUS_REGION_ID, "o", "(I)Lkotlin/Pair;", "Lgr8;", "userInfo", TtmlNode.ANONYMOUS_REGION_ID, "m", "(Lgr8;)V", "e", "()V", "Lcom/voicemaker/android/databinding/EnterViewSvipBinding;", CmcdData.Factory.OBJECT_TYPE_AUDIO_ONLY, "Lcom/voicemaker/android/databinding/EnterViewSvipBinding;", "getViewBinding", "()Lcom/voicemaker/android/databinding/EnterViewSvipBinding;", "setViewBinding", "(Lcom/voicemaker/android/databinding/EnterViewSvipBinding;)V", "viewBinding", "voicemaker-apk:sugo_v2.52.0.2_sugo_GPVoicemakerrelease"}, k = 1, mv = {2, 4, 0}, xi = 48)
public final class SVIPEnterView extends ConstraintLayout implements jd2 {

    /* JADX INFO: renamed from: a, reason: from kotlin metadata */
    private EnterViewSvipBinding viewBinding;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    /* JADX WARN: Multi-variable type inference failed */
    public SVIPEnterView(Context context, AttributeSet attributeSet, int i) {
        super(context, attributeSet, i);
        context.getClass();
        EnterViewSvipBinding enterViewSvipBindingInflate = EnterViewSvipBinding.inflate(LayoutInflater.from(context));
        enterViewSvipBindingInflate.getClass();
        this.viewBinding = enterViewSvipBindingInflate;
        addView(enterViewSvipBindingInflate.getRoot());
    }

    /* JADX INFO: Access modifiers changed from: private */
    public final Triple n(int level) {
        switch (level) {
            case 1:
                return new Triple(Integer.valueOf(m49.z8), Integer.valueOf(m49.y8), Integer.valueOf(m49.A8));
            case 2:
                return new Triple(Integer.valueOf(m49.C8), Integer.valueOf(m49.B8), Integer.valueOf(m49.D8));
            case 3:
                return new Triple(Integer.valueOf(m49.F8), Integer.valueOf(m49.E8), Integer.valueOf(m49.G8));
            case 4:
                return new Triple(Integer.valueOf(m49.I8), Integer.valueOf(m49.H8), Integer.valueOf(m49.J8));
            case 5:
                return new Triple(Integer.valueOf(m49.L8), Integer.valueOf(m49.K8), Integer.valueOf(m49.M8));
            case 6:
                return new Triple(Integer.valueOf(m49.O8), Integer.valueOf(m49.N8), Integer.valueOf(m49.P8));
            case 7:
                return new Triple(Integer.valueOf(m49.R8), Integer.valueOf(m49.Q8), Integer.valueOf(m49.S8));
            default:
                return new Triple(Integer.valueOf(m49.R8), Integer.valueOf(m49.Q8), Integer.valueOf(m49.S8));
        }
    }

    /* JADX INFO: Access modifiers changed from: private */
    public final Pair o(int svipLevel) {
        switch (svipLevel) {
            case 1:
                return new Pair(new int[]{Color.parseColor("#FFFFFF"), Color.parseColor("#BCF2C1"), Color.parseColor("#F5FFF6")}, Integer.valueOf(Color.parseColor("#174204CC")));
            case 2:
                return new Pair(new int[]{Color.parseColor("#FFFFFF"), Color.parseColor("#B6F0F0"), Color.parseColor("#F0FFFF")}, Integer.valueOf(Color.parseColor("#01242ECC")));
            case 3:
                return new Pair(new int[]{Color.parseColor("#FFFFFF"), Color.parseColor("#A8DEFF"), Color.parseColor("#F0F9FF")}, Integer.valueOf(Color.parseColor("#011D2ECC")));
            case 4:
                return new Pair(new int[]{Color.parseColor("#FFFFFF"), Color.parseColor("#D2C8FA"), Color.parseColor("#FBFAFF")}, Integer.valueOf(Color.parseColor("#0F012ECC")));
            case 5:
                return new Pair(new int[]{Color.parseColor("#FFFFFF"), Color.parseColor("#F1B8F2"), Color.parseColor("#FFFAFF")}, Integer.valueOf(Color.parseColor("#0F012ECC")));
            case 6:
                return new Pair(new int[]{Color.parseColor("#FFFFFF"), Color.parseColor("#FFC647"), Color.parseColor("#FFF8EB")}, Integer.valueOf(Color.parseColor("#4A0000CC")));
            case 7:
                return new Pair(new int[]{Color.parseColor("#FFFFFF"), Color.parseColor("#FFC647"), Color.parseColor("#FFF8EB")}, Integer.valueOf(Color.parseColor("#4A0000CC")));
            default:
                return new Pair(new int[]{Color.parseColor("#FFFFFF"), Color.parseColor("#FFC647"), Color.parseColor("#FFF8EB")}, Integer.valueOf(Color.parseColor("#4A0000CC")));
        }
    }

    /* JADX INFO: Access modifiers changed from: private */
    public final String p(int level) {
        switch (level) {
            case 1:
                return "media/2025/09/02/25b66b99-42c0-4232-8dd4-6e0a1d089afd.webp";
            case 2:
                return "media/2025/09/02/a80f797f-c436-43e4-9b1e-bd1949439b3f.webp";
            case 3:
                return "media/2025/09/02/45e3641b-c63f-43ad-9b8d-905df1ecf791.webp";
            case 4:
                return "media/2025/09/02/5c4d1ce7-dbce-4199-b293-96a623e99f26.webp";
            case 5:
                return "media/2025/09/01/80f5742a-cd57-40ea-8d7d-a85922806e36.webp";
            case 6:
                return "media/2025/09/01/0027206d-f90b-41c4-b63b-78221ad06c20.webp";
            case 7:
            default:
                return "media/2025/09/01/2e6da4d3-cacd-4909-9229-79140b10c403.webp";
        }
    }

    /* JADX WARN: Multi-variable type inference failed */
    @Override // defpackage.jd2
    public void e() {
        fo8.L(TtmlNode.ANONYMOUS_REGION_ID, ImageSourceType.ORIGIN_IMAGE, this.viewBinding.imageHeadSvip, R.color.transparent);
        this.viewBinding.linearNameSvip.setBackgroundResource(R.color.transparent);
        pp5.f(this.viewBinding.imageTailSvip, R.color.transparent);
        this.viewBinding.textViewLevelSvip.setText(TtmlNode.ANONYMOUS_REGION_ID);
        this.viewBinding.textNameSvip.setText(TtmlNode.ANONYMOUS_REGION_ID);
        l8c.r(this, 0);
        setVisibility(8);
    }

    public final EnterViewSvipBinding getViewBinding() {
        return this.viewBinding;
    }

    /* JADX WARN: Multi-variable type inference failed */
    public void m(gr8 userInfo) {
        PbServiceUser.UserBasicInfo user;
        LifecycleCoroutineScope lifecycleCoroutineScopeA;
        if (userInfo == null || (user = userInfo.getUser()) == null || (lifecycleCoroutineScopeA = CoroutineUtils.a.a(this)) == null) {
            return;
        }
        uv0.d(lifecycleCoroutineScopeA, kp2.c(), (CoroutineStart) null, new SVIPEnterView$bindData$1$1(this, user, userInfo, null), 2, (Object) null);
    }

    public final void setViewBinding(EnterViewSvipBinding enterViewSvipBinding) {
        enterViewSvipBinding.getClass();
        this.viewBinding = enterViewSvipBinding;
    }

    /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
    public SVIPEnterView(Context context, AttributeSet attributeSet) {
        this(context, attributeSet, 0, 4, null);
        context.getClass();
    }

    /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
    public SVIPEnterView(Context context) {
        this(context, null, 0, 6, null);
        context.getClass();
    }

    public /* synthetic */ SVIPEnterView(Context context, AttributeSet attributeSet, int i, int i2, DefaultConstructorMarker defaultConstructorMarker) {
        this(context, (i2 & 2) != 0 ? null : attributeSet, (i2 & 4) != 0 ? 0 : i);
    }
}
