package com.widget;

import android.content.Context;
import android.util.AttributeSet;
import android.widget.TextView;
import com.common.base.model.Gendar;
import com.common.base.sys.utils.a;
import defpackage.ui9;
import defpackage.zz6;
import kotlin.Metadata;
import kotlin.jvm.internal.DefaultConstructorMarker;
import libx.android.design.core.abs.AbsLinearLayout;

/* JADX INFO: loaded from: C:\Users\TAWAB\Documents\Devs\Lego\SUGO_Asset_Research\tools\T050-static\classes6.dex */
@Metadata(d1 = {"\u0000N\n\u0002\u0018\u0002\n\u0002\u0018\u0002\n\u0002\u0018\u0002\n\u0000\n\u0002\u0018\u0002\n\u0000\n\u0002\u0010\b\n\u0002\b\u0003\n\u0002\u0010\u0002\n\u0002\b\u0002\n\u0002\u0018\u0002\n\u0002\b\u0003\n\u0002\u0018\u0002\n\u0000\n\u0002\u0018\u0002\n\u0000\n\u0002\u0010\u000e\n\u0000\n\u0002\u0010\u000b\n\u0002\b\u0003\n\u0002\u0018\u0002\n\u0002\b\u0004\u0018\u00002\u00020\u0001B'\b\u0007\u0012\u0006\u0010\u0003\u001a\u00020\u0002\u0012\n\b\u0002\u0010\u0005\u001a\u0004\u0018\u00010\u0004\u0012\b\b\u0002\u0010\u0007\u001a\u00020\u0006¢\u0006\u0004\b\b\u0010\tJ\u000f\u0010\u000b\u001a\u00020\nH\u0014¢\u0006\u0004\b\u000b\u0010\fJ\u0017\u0010\u000f\u001a\u00020\n2\b\u0010\u000e\u001a\u0004\u0018\u00010\r¢\u0006\u0004\b\u000f\u0010\u0010J\u0017\u0010\u000f\u001a\u00020\n2\b\u0010\u000e\u001a\u0004\u0018\u00010\u0011¢\u0006\u0004\b\u000f\u0010\u0012J+\u0010\u000f\u001a\u00020\n2\b\u0010\u0014\u001a\u0004\u0018\u00010\u00132\b\u0010\u0016\u001a\u0004\u0018\u00010\u00152\b\b\u0002\u0010\u0018\u001a\u00020\u0017¢\u0006\u0004\b\u000f\u0010\u0019J\u001f\u0010\u000f\u001a\u00020\n2\u0006\u0010\u0014\u001a\u00020\u00062\b\u0010\u0016\u001a\u0004\u0018\u00010\u0015¢\u0006\u0004\b\u000f\u0010\u001aR\u0018\u0010\u001e\u001a\u0004\u0018\u00010\u001b8\u0002@\u0002X\u0082\u000e¢\u0006\u0006\n\u0004\b\u001c\u0010\u001d¨\u0006\u001f"}, d2 = {"Lcom/widget/GenderAgeViewOld;", "Llibx/android/design/core/abs/AbsLinearLayout;", "Landroid/content/Context;", "context", "Landroid/util/AttributeSet;", "attrs", "", "defStyleAttr", "<init>", "(Landroid/content/Context;Landroid/util/AttributeSet;I)V", "", "onFinishInflate", "()V", "Lzz6;", "user", "setupWith", "(Lzz6;)V", "Lui9;", "(Lui9;)V", "Lcom/common/base/model/Gendar;", "gender", "", "age", "", "isOfficial", "(Lcom/common/base/model/Gendar;Ljava/lang/String;Z)V", "(ILjava/lang/String;)V", "Landroid/widget/TextView;", "a", "Landroid/widget/TextView;", "ageNumTV", "voicemaker-apk:sugo_v2.52.0.2_sugo_GPVoicemakerrelease"}, k = 1, mv = {2, 4, 0}, xi = 48)
public final class GenderAgeViewOld extends AbsLinearLayout {

    /* JADX INFO: renamed from: a, reason: from kotlin metadata */
    private TextView ageNumTV;

    public /* synthetic */ GenderAgeViewOld(Context context, AttributeSet attributeSet, int i, int i2, DefaultConstructorMarker defaultConstructorMarker) {
        this(context, (i2 & 2) != 0 ? null : attributeSet, (i2 & 4) != 0 ? 0 : i);
    }

    public static /* synthetic */ void setupWith$default(GenderAgeViewOld genderAgeViewOld, Gendar gendar, String str, boolean z, int i, Object obj) {
        if ((i & 4) != 0) {
            z = false;
        }
        genderAgeViewOld.setupWith(gendar, str, z);
    }

    /* JADX WARN: Multi-variable type inference failed */
    protected void onFinishInflate() {
        super/*android.widget.LinearLayout*/.onFinishInflate();
        this.ageNumTV = (TextView) findViewById(v49.Uv);
    }

    /* JADX WARN: Multi-variable type inference failed */
    public final void setupWith(int gender, String age) {
        String strE;
        if (gender != Gendar.Male.value() && gender != Gendar.Female.value()) {
            setVisibility(8);
            return;
        }
        setVisibility(0);
        TextView textView = this.ageNumTV;
        if (textView != null) {
            if (a.a()) {
                if (age == null || age.length() == 0) {
                    age = "0";
                }
                strE = r43.e(" ", age);
            } else {
                if (age == null || age.length() == 0) {
                    age = "0";
                }
                strE = r43.e(r43.e(" ", age), " ");
            }
            textView.setText(strE);
        }
        setSelected(gender == Gendar.Female.value());
    }

    /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
    public GenderAgeViewOld(Context context, AttributeSet attributeSet) {
        this(context, attributeSet, 0, 4, null);
        context.getClass();
    }

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public GenderAgeViewOld(Context context, AttributeSet attributeSet, int i) {
        super(context, attributeSet, i);
        context.getClass();
    }

    /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
    public GenderAgeViewOld(Context context) {
        this(context, null, 0, 6, null);
        context.getClass();
    }

    /* JADX WARN: Multi-variable type inference failed */
    public final void setupWith(ui9 user) {
        if (user != null) {
            setupWith(user.getUserInfo().getGender(), user.a());
        } else {
            setVisibility(8);
        }
    }

    /* JADX WARN: Multi-variable type inference failed */
    public final void setupWith(zz6 user) {
        if (user != null) {
            setupWith(user.getUserInfo().getGender(), user.d());
        } else {
            setVisibility(8);
        }
    }

    /* JADX WARN: Multi-variable type inference failed */
    public final void setupWith(Gendar gender, String age, boolean isOfficial) {
        String strE;
        if (isOfficial) {
            setVisibility(8);
            return;
        }
        if (gender != null) {
            setVisibility(0);
            TextView textView = this.ageNumTV;
            if (textView != null) {
                if (a.a()) {
                    if (age == null || age.length() == 0) {
                        age = "0";
                    }
                    strE = r43.e(" ", age);
                } else {
                    if (age == null || age.length() == 0) {
                        age = "0";
                    }
                    strE = r43.e(r43.e(" ", age), " ");
                }
                textView.setText(strE);
            }
            setSelected(gender == Gendar.Female);
            return;
        }
        setVisibility(8);
    }
}
