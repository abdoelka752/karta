package com.biz.audio.gift.effect;

import android.content.Context;
import android.util.AttributeSet;
import android.widget.FrameLayout;
import androidx.media3.exoplayer.upstream.CmcdData;
import androidx.media3.extractor.text.ttml.TtmlNode;
import com.biz.audio.gift.effect.EffectAnimView;
import com.voicemaker.protobuf.PbCommon;
import com.voicemaker.protobuf.PbServiceGift;
import com.voicemaker.protobuf.PbServiceUser;
import defpackage.aw2;
import defpackage.yv2;
import java.util.List;
import kotlin.Metadata;
import kotlin.Unit;
import kotlin.jvm.functions.Function1;
import kotlin.jvm.internal.DefaultConstructorMarker;
import proto.party.PartyTask;

/* JADX INFO: loaded from: C:\Users\TAWAB\Documents\Devs\Lego\SUGO_Asset_Research\tools\reference-dex\classes2.dex */
@Metadata(d1 = {"\u0000t\n\u0002\u0018\u0002\n\u0002\u0018\u0002\n\u0002\u0018\u0002\n\u0000\n\u0002\u0018\u0002\n\u0000\n\u0002\u0010\b\n\u0002\b\u0003\n\u0002\u0018\u0002\n\u0000\n\u0002\u0018\u0002\n\u0000\n\u0002\u0018\u0002\n\u0000\n\u0002\u0018\u0002\n\u0002\b\u0002\n\u0002\u0018\u0002\n\u0000\n\u0002\u0010 \n\u0000\n\u0002\u0018\u0002\n\u0000\n\u0002\u0010\u0007\n\u0000\n\u0002\u0018\u0002\n\u0002\b\u0002\n\u0002\u0018\u0002\n\u0000\n\u0002\u0018\u0002\n\u0002\u0010\u000b\n\u0002\u0010\u0002\n\u0002\b\u0005\n\u0002\u0018\u0002\n\u0002\b\u0004\u0018\u00002\u00020\u0001:\u0001)B'\b\u0007\u0012\u0006\u0010\u0003\u001a\u00020\u0002\u0012\n\b\u0002\u0010\u0005\u001a\u0004\u0018\u00010\u0004\u0012\b\b\u0002\u0010\u0007\u001a\u00020\u0006¢\u0006\u0004\b\b\u0010\tJ·\u0001\u0010$\u001a\u00020\"2\b\u0010\u000b\u001a\u0004\u0018\u00010\n2\n\b\u0002\u0010\r\u001a\u0004\u0018\u00010\f2\n\b\u0002\u0010\u000f\u001a\u0004\u0018\u00010\u000e2\n\b\u0002\u0010\u0011\u001a\u0004\u0018\u00010\u00102\n\b\u0002\u0010\u0012\u001a\u0004\u0018\u00010\u00062\n\b\u0002\u0010\u0014\u001a\u0004\u0018\u00010\u00132\u0010\b\u0002\u0010\u0016\u001a\n\u0012\u0004\u0012\u00020\u0013\u0018\u00010\u00152\b\u0010\u0018\u001a\u0004\u0018\u00010\u00172\n\b\u0002\u0010\u001a\u001a\u0004\u0018\u00010\u00192\n\b\u0002\u0010\u001c\u001a\u0004\u0018\u00010\u001b2\n\b\u0002\u0010\u001d\u001a\u0004\u0018\u00010\u00062\n\b\u0002\u0010\u001f\u001a\u0004\u0018\u00010\u001e2\u0016\b\u0002\u0010#\u001a\u0010\u0012\u0004\u0012\u00020!\u0012\u0004\u0012\u00020\"\u0018\u00010 ¢\u0006\u0004\b$\u0010%J\r\u0010&\u001a\u00020\"¢\u0006\u0004\b&\u0010'R\u0018\u0010+\u001a\u0004\u0018\u00010(8\u0002@\u0002X\u0082\u000e¢\u0006\u0006\n\u0004\b)\u0010*¨\u0006,"}, d2 = {"Lcom/biz/audio/gift/effect/EffectAnimView;", "Landroid/widget/FrameLayout;", "Landroid/content/Context;", "context", "Landroid/util/AttributeSet;", "attrs", TtmlNode.ANONYMOUS_REGION_ID, "defStyleAttr", "<init>", "(Landroid/content/Context;Landroid/util/AttributeSet;I)V", "Lyv2;", "effect", "Lcom/voicemaker/protobuf/PbServiceGift$CustomizedGiftInfo;", "customizedGiftInfo", "Lcom/voicemaker/protobuf/PbServiceGift$CPAvatarCustomInfo;", "cpAvatarCustomizeInfo", "Lcom/voicemaker/protobuf/PbServiceGift$KeepsakeExtendInfo;", "keepsakeExtendInfo", "giftType", "Lcom/voicemaker/protobuf/PbServiceUser$UserAvatarInfo;", "fromUser", TtmlNode.ANONYMOUS_REGION_ID, "toUser", "Lcom/biz/audio/gift/effect/EffectAnimView$a;", "effectAnimViewListener", TtmlNode.ANONYMOUS_REGION_ID, "volume", "Lproto/party/PartyTask$PTNtyRocketFinish;", "rocketBox", "carTypeV2", "Lcom/voicemaker/protobuf/PbCommon$CpCarJoinExtraInfo;", "cpCarJoinExtraInfo", "Lkotlin/Function1;", TtmlNode.ANONYMOUS_REGION_ID, TtmlNode.ANONYMOUS_REGION_ID, "action", "b", "(Lyv2;Lcom/voicemaker/protobuf/PbServiceGift$CustomizedGiftInfo;Lcom/voicemaker/protobuf/PbServiceGift$CPAvatarCustomInfo;Lcom/voicemaker/protobuf/PbServiceGift$KeepsakeExtendInfo;Ljava/lang/Integer;Lcom/voicemaker/protobuf/PbServiceUser$UserAvatarInfo;Ljava/util/List;Lcom/biz/audio/gift/effect/EffectAnimView$a;Ljava/lang/Float;Lproto/party/PartyTask$PTNtyRocketFinish;Ljava/lang/Integer;Lcom/voicemaker/protobuf/PbCommon$CpCarJoinExtraInfo;Lkotlin/jvm/functions/Function1;)V", "d", "()V", "Lcom/biz/audio/gift/effect/EffectAnimPlay$a;", CmcdData.Factory.OBJECT_TYPE_AUDIO_ONLY, "Lcom/biz/audio/gift/effect/EffectAnimPlay$a;", "effectAnimPlayListenerCache", "voicemaker-apk:sugo_v2.52.0.2_sugo_GPVoicemakerrelease"}, k = 1, mv = {2, 4, 0}, xi = 48)
public final class EffectAnimView extends FrameLayout {

    /* JADX INFO: renamed from: a, reason: from kotlin metadata */
    private EffectAnimPlay.a effectAnimPlayListenerCache;

    @Metadata(d1 = {"\u0000\u0018\n\u0002\u0018\u0002\n\u0002\u0018\u0002\n\u0002\u0018\u0002\n\u0002\b\u0003\n\u0002\u0010\u0002\n\u0002\b\u0007\b&\u0018\u00002\u00020\u0001B\u0011\u0012\b\u0010\u0003\u001a\u0004\u0018\u00010\u0002¢\u0006\u0004\b\u0004\u0010\u0005J\u000f\u0010\u0007\u001a\u00020\u0006H\u0016¢\u0006\u0004\b\u0007\u0010\bJ\u000f\u0010\t\u001a\u00020\u0006H&¢\u0006\u0004\b\t\u0010\bR\u0019\u0010\u0003\u001a\u0004\u0018\u00010\u00028\u0006¢\u0006\f\n\u0004\b\u0003\u0010\n\u001a\u0004\b\u000b\u0010\f¨\u0006\r"}, d2 = {"Lcom/biz/audio/gift/effect/EffectAnimView$a;", "Lcom/biz/audio/gift/effect/EffectAnimPlay$a;", "Lcom/biz/audio/gift/effect/EffectAnimView;", "effectAnimView", "<init>", "(Lcom/biz/audio/gift/effect/EffectAnimView;)V", TtmlNode.ANONYMOUS_REGION_ID, "onPlayFinish", "()V", "onEffectAnimPlayFinish", "Lcom/biz/audio/gift/effect/EffectAnimView;", "getEffectAnimView", "()Lcom/biz/audio/gift/effect/EffectAnimView;", "voicemaker-apk:sugo_v2.52.0.2_sugo_GPVoicemakerrelease"}, k = 1, mv = {2, 4, 0}, xi = 48)
    public static abstract class a extends EffectAnimPlay.a {
        private final EffectAnimView effectAnimView;

        public a(EffectAnimView effectAnimView) {
            this.effectAnimView = effectAnimView;
        }

        public final EffectAnimView getEffectAnimView() {
            return this.effectAnimView;
        }

        public abstract void onEffectAnimPlayFinish();

        @Override // com.biz.audio.gift.effect.EffectAnimPlay.a
        public void onPlayFinish() {
            EffectAnimView effectAnimView = this.effectAnimView;
            if (effectAnimView != null) {
                effectAnimView.d();
            }
            onEffectAnimPlayFinish();
        }
    }

    @Metadata(d1 = {"\u0000\u0011\n\u0000\n\u0002\u0018\u0002\n\u0002\u0010\u0002\n\u0002\b\u0003*\u0001\u0000\b\n\u0018\u00002\u00020\u0001J\u000f\u0010\u0003\u001a\u00020\u0002H\u0016¢\u0006\u0004\b\u0003\u0010\u0004¨\u0006\u0005"}, d2 = {"com/biz/audio/gift/effect/EffectAnimView$b", "Lcom/biz/audio/gift/effect/EffectAnimView$a;", TtmlNode.ANONYMOUS_REGION_ID, "onEffectAnimPlayFinish", "()V", "voicemaker-apk:sugo_v2.52.0.2_sugo_GPVoicemakerrelease"}, k = 1, mv = {2, 4, 0}, xi = 48)
    public static final class b extends a {
        b(EffectAnimView effectAnimView) {
            super(effectAnimView);
        }

        @Override // com.biz.audio.gift.effect.EffectAnimView.a
        public void onEffectAnimPlayFinish() {
        }
    }

    public /* synthetic */ EffectAnimView(Context context, AttributeSet attributeSet, int i, int i2, DefaultConstructorMarker defaultConstructorMarker) {
        this(context, (i2 & 2) != 0 ? null : attributeSet, (i2 & 4) != 0 ? 0 : i);
    }

    public static Unit a(EffectAnimView effectAnimView, Function1 function1, boolean z) {
        if (!z) {
            effectAnimView.d();
        }
        if (function1 != null) {
            function1.invoke(Boolean.valueOf(z));
        }
        return Unit.a;
    }

    public final void b(yv2 effect, PbServiceGift.CustomizedGiftInfo customizedGiftInfo, PbServiceGift.CPAvatarCustomInfo cpAvatarCustomizeInfo, PbServiceGift.KeepsakeExtendInfo keepsakeExtendInfo, Integer giftType, PbServiceUser.UserAvatarInfo fromUser, List toUser, a effectAnimViewListener, Float volume, PartyTask.PTNtyRocketFinish rocketBox, Integer carTypeV2, PbCommon.CpCarJoinExtraInfo cpCarJoinExtraInfo, final Function1 action) {
        a bVar = effectAnimViewListener;
        d();
        aw2.a.d("playEffectAnimOnce:" + effect + ",effectAnimViewListener:" + bVar);
        if (bVar == null) {
            bVar = new b(this);
        }
        this.effectAnimPlayListenerCache = bVar;
        setVisibility(0);
        EffectAnimPlay.a.f(effect, this, customizedGiftInfo, cpAvatarCustomizeInfo, keepsakeExtendInfo, giftType, fromUser, toUser, this.effectAnimPlayListenerCache, volume, rocketBox, carTypeV2, cpCarJoinExtraInfo, new Function1() { // from class: ew2
            public final Object invoke(Object obj) {
                return EffectAnimView.a(this.a, action, ((Boolean) obj).booleanValue());
            }
        });
    }

    public final void d() {
        aw2.a.d("stopEffectAnim");
        EffectAnimPlay.a aVar = this.effectAnimPlayListenerCache;
        if (aVar != null) {
            aVar.closeEffectAnimNow();
        }
        this.effectAnimPlayListenerCache = null;
        removeAllViews();
        setVisibility(8);
    }

    /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
    public EffectAnimView(Context context, AttributeSet attributeSet) {
        this(context, attributeSet, 0, 4, null);
        context.getClass();
    }

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public EffectAnimView(Context context, AttributeSet attributeSet, int i) {
        super(context, attributeSet, i);
        context.getClass();
    }

    /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
    public EffectAnimView(Context context) {
        this(context, null, 0, 6, null);
        context.getClass();
    }
}
