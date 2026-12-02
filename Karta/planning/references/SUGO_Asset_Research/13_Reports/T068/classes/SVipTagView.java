package com.widget;

import android.R;
import android.content.Context;
import android.content.res.TypedArray;
import android.util.AttributeSet;
import kotlin.Metadata;
import kotlin.jvm.internal.DefaultConstructorMarker;
import libx.android.image.fresco.widget.LibxFrescoImageView;

/* JADX INFO: loaded from: C:\Users\TAWAB\Documents\Devs\Lego\SUGO_Asset_Research\tools\T050-static\classes6.dex */
@Metadata(d1 = {"\u0000$\n\u0002\u0018\u0002\n\u0002\u0018\u0002\n\u0002\u0018\u0002\n\u0000\n\u0002\u0018\u0002\n\u0000\n\u0002\u0010\b\n\u0002\b\u0005\n\u0002\u0010\u0002\n\u0002\b\b\u0018\u00002\u00020\u0001B'\b\u0007\u0012\u0006\u0010\u0003\u001a\u00020\u0002\u0012\n\b\u0002\u0010\u0005\u001a\u0004\u0018\u00010\u0004\u0012\b\b\u0002\u0010\u0007\u001a\u00020\u0006¢\u0006\u0004\b\b\u0010\tJ\u001f\u0010\r\u001a\u00020\f2\u0006\u0010\n\u001a\u00020\u00062\u0006\u0010\u000b\u001a\u00020\u0006H\u0014¢\u0006\u0004\b\r\u0010\u000eR\u0016\u0010\u0011\u001a\u00020\u00068\u0002@\u0002X\u0082\u000e¢\u0006\u0006\n\u0004\b\u000f\u0010\u0010R\u0016\u0010\u0013\u001a\u00020\u00068\u0002@\u0002X\u0082\u000e¢\u0006\u0006\n\u0004\b\u0012\u0010\u0010¨\u0006\u0014"}, d2 = {"Lcom/widget/SVipTagView;", "Llibx/android/image/fresco/widget/LibxFrescoImageView;", "Landroid/content/Context;", "context", "Landroid/util/AttributeSet;", "attrs", "", "defStyleAttr", "<init>", "(Landroid/content/Context;Landroid/util/AttributeSet;I)V", "widthMeasureSpec", "heightMeasureSpec", "", "onMeasure", "(II)V", "a", "I", "xmlWidth", "b", "xmlHeight", "voicemaker-apk:sugo_v2.52.0.2_sugo_GPVoicemakerrelease"}, k = 1, mv = {2, 4, 0}, xi = 48)
public final class SVipTagView extends LibxFrescoImageView {

    /* JADX INFO: renamed from: a, reason: from kotlin metadata */
    private int xmlWidth;

    /* JADX INFO: renamed from: b, reason: from kotlin metadata */
    private int xmlHeight;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public SVipTagView(Context context, AttributeSet attributeSet, int i) {
        super(context, attributeSet);
        context.getClass();
        if (attributeSet != null) {
            TypedArray typedArrayObtainStyledAttributes = context.obtainStyledAttributes(attributeSet, new int[]{R.attr.layout_width, R.attr.layout_height});
            typedArrayObtainStyledAttributes.getClass();
            this.xmlWidth = typedArrayObtainStyledAttributes.getLayoutDimension(0, -2);
            this.xmlHeight = typedArrayObtainStyledAttributes.getLayoutDimension(1, -2);
            typedArrayObtainStyledAttributes.recycle();
            so5 so5Var = (so5) ie2.b(so5.a);
            if (so5Var != null) {
                so5Var.debug("SVipTagView XML中设置的宽度: " + this.xmlWidth + ", 高度: " + this.xmlHeight);
            }
        }
    }

    /* JADX WARN: Multi-variable type inference failed */
    protected void onMeasure(int widthMeasureSpec, int heightMeasureSpec) {
        int iH;
        int iU;
        super/*com.facebook.drawee.view.DraweeView*/.onMeasure(widthMeasureSpec, heightMeasureSpec);
        so5 so5Var = so5.a;
        so5 so5Var2 = (so5) ie2.b(so5Var);
        if (so5Var2 != null) {
            so5Var2.debug("SVipTagView onMeasure sVipIsOpen: always true");
        }
        if (this.xmlWidth == r43.u(65)) {
            iH = r43.u(65);
        } else {
            iH = this.xmlWidth == fo2.h(58.5f) ? fo2.h(54.17f) : this.xmlWidth;
        }
        if (this.xmlHeight == r43.u(20)) {
            iU = r43.u(24);
        } else {
            iU = this.xmlHeight == r43.u(18) ? r43.u(20) : this.xmlHeight;
        }
        setMeasuredDimension(iH, iU);
        so5 so5Var3 = (so5) ie2.b(so5Var);
        if (so5Var3 != null) {
            so5Var3.debug("SVipTagView onMeasure width: " + iH + ", height: " + iU);
        }
    }

    /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
    public SVipTagView(Context context, AttributeSet attributeSet) {
        this(context, attributeSet, 0, 4, null);
        context.getClass();
    }

    /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
    public SVipTagView(Context context) {
        this(context, null, 0, 6, null);
        context.getClass();
    }

    public /* synthetic */ SVipTagView(Context context, AttributeSet attributeSet, int i, int i2, DefaultConstructorMarker defaultConstructorMarker) {
        this(context, (i2 & 2) != 0 ? null : attributeSet, (i2 & 4) != 0 ? 0 : i);
    }
}
