package com.biz.audio.gift.effect;

import android.view.ViewGroup;
import androidx.lifecycle.LifecycleCoroutineScope;
import androidx.media3.exoplayer.upstream.CmcdData;
import androidx.media3.extractor.AacUtil;
import androidx.media3.extractor.text.ttml.TtmlNode;
import androidx.media3.extractor.ts.TsExtractor;
import com.biz.audio.gift.effect.EffectAnimPlay;
import com.common.base.sys.utils.CoroutineUtils;
import com.voicemaker.protobuf.PbCommon;
import com.voicemaker.protobuf.PbServiceGift;
import com.voicemaker.protobuf.PbServiceUser;
import defpackage.aw2;
import defpackage.yv2;
import java.io.File;
import java.util.List;
import java.util.concurrent.CountDownLatch;
import kotlin.Metadata;
import kotlin.Unit;
import kotlin.jvm.functions.Function0;
import kotlin.jvm.functions.Function1;
import kotlin.text.StringsKt;
import kotlinx.coroutines.CoroutineStart;
import libx.android.common.CommonLog;
import libx.android.common.log.LibxBasicLog;
import proto.party.PartyTask;

/* JADX INFO: loaded from: C:\Users\TAWAB\Documents\Devs\Lego\SUGO_Asset_Research\tools\reference-dex\classes2.dex */
@Metadata(d1 = {"\u0000p\n\u0002\u0018\u0002\n\u0002\u0010\u0000\n\u0002\b\u0002\n\u0002\u0018\u0002\n\u0000\n\u0002\u0018\u0002\n\u0000\n\u0002\u0010\u000b\n\u0000\n\u0002\u0018\u0002\n\u0000\n\u0002\u0018\u0002\n\u0000\n\u0002\u0018\u0002\n\u0000\n\u0002\u0018\u0002\n\u0000\n\u0002\u0010\b\n\u0000\n\u0002\u0018\u0002\n\u0000\n\u0002\u0010 \n\u0000\n\u0002\u0010\u0007\n\u0000\n\u0002\u0018\u0002\n\u0002\b\u0002\n\u0002\u0018\u0002\n\u0000\n\u0002\u0018\u0002\n\u0002\u0010\u0002\n\u0002\b\t\n\u0002\u0018\u0002\n\u0002\b\u0004\bÆ\u0002\u0018\u00002\u00020\u0001:\u0001-B\t\b\u0002¢\u0006\u0004\b\u0002\u0010\u0003JÏ\u0001\u0010\"\u001a\u00020 2\b\u0010\u0005\u001a\u0004\u0018\u00010\u00042\b\u0010\u0007\u001a\u0004\u0018\u00010\u00062\b\b\u0002\u0010\t\u001a\u00020\b2\n\b\u0002\u0010\u000b\u001a\u0004\u0018\u00010\n2\n\b\u0002\u0010\r\u001a\u0004\u0018\u00010\f2\n\b\u0002\u0010\u000f\u001a\u0004\u0018\u00010\u000e2\n\b\u0002\u0010\u0011\u001a\u0004\u0018\u00010\u00102\n\b\u0002\u0010\u0013\u001a\u0004\u0018\u00010\u00122\n\b\u0002\u0010\u0015\u001a\u0004\u0018\u00010\u00142\u0010\b\u0002\u0010\u0017\u001a\n\u0012\u0004\u0012\u00020\u0014\u0018\u00010\u00162\n\b\u0002\u0010\u0019\u001a\u0004\u0018\u00010\u00182\n\b\u0002\u0010\u001b\u001a\u0004\u0018\u00010\u001a2\n\b\u0002\u0010\u001c\u001a\u0004\u0018\u00010\u00122\n\b\u0002\u0010\u001e\u001a\u0004\u0018\u00010\u001d2\u0016\b\u0002\u0010!\u001a\u0010\u0012\u0004\u0012\u00020\b\u0012\u0004\u0012\u00020 \u0018\u00010\u001fH\u0002¢\u0006\u0004\b\"\u0010#J\u008c\u0001\u0010$\u001a\u00020 2\b\u0010\u0013\u001a\u0004\u0018\u00010\u00122\u0006\u0010\u0005\u001a\u00020\u00042\b\u0010\r\u001a\u0004\u0018\u00010\f2\b\u0010\u000f\u001a\u0004\u0018\u00010\u000e2\n\b\u0002\u0010\u0011\u001a\u0004\u0018\u00010\u00102\u0006\u0010\u0007\u001a\u00020\u00062\n\b\u0002\u0010\u0015\u001a\u0004\u0018\u00010\u00142\u0010\b\u0002\u0010\u0017\u001a\n\u0012\u0004\u0012\u00020\u0014\u0018\u00010\u00162\n\b\u0002\u0010\u001b\u001a\u0004\u0018\u00010\u001a2\n\b\u0002\u0010\u001c\u001a\u0004\u0018\u00010\u00122\n\b\u0002\u0010\u001e\u001a\u0004\u0018\u00010\u001dH\u0082@¢\u0006\u0004\b$\u0010%JE\u0010&\u001a\u00020 2\b\u0010\u0005\u001a\u0004\u0018\u00010\u00042\b\u0010\u0007\u001a\u0004\u0018\u00010\u00062\n\b\u0002\u0010\u000b\u001a\u0004\u0018\u00010\n2\u0016\b\u0002\u0010!\u001a\u0010\u0012\u0004\u0012\u00020\b\u0012\u0004\u0012\u00020 \u0018\u00010\u001f¢\u0006\u0004\b&\u0010'JÃ\u0001\u0010(\u001a\u00020 2\b\u0010\u0005\u001a\u0004\u0018\u00010\u00042\b\u0010\u0007\u001a\u0004\u0018\u00010\u00062\n\b\u0002\u0010\r\u001a\u0004\u0018\u00010\f2\n\b\u0002\u0010\u000f\u001a\u0004\u0018\u00010\u000e2\n\b\u0002\u0010\u0011\u001a\u0004\u0018\u00010\u00102\n\b\u0002\u0010\u0013\u001a\u0004\u0018\u00010\u00122\n\b\u0002\u0010\u0015\u001a\u0004\u0018\u00010\u00142\u0010\b\u0002\u0010\u0017\u001a\n\u0012\u0004\u0012\u00020\u0014\u0018\u00010\u00162\n\b\u0002\u0010\u000b\u001a\u0004\u0018\u00010\n2\n\b\u0002\u0010\u0019\u001a\u0004\u0018\u00010\u00182\n\b\u0002\u0010\u001b\u001a\u0004\u0018\u00010\u001a2\n\b\u0002\u0010\u001c\u001a\u0004\u0018\u00010\u00122\n\b\u0002\u0010\u001e\u001a\u0004\u0018\u00010\u001d2\u0016\b\u0002\u0010!\u001a\u0010\u0012\u0004\u0012\u00020\b\u0012\u0004\u0012\u00020 \u0018\u00010\u001f¢\u0006\u0004\b(\u0010)J\u0019\u0010+\u001a\u0004\u0018\u00010*2\b\u0010\u0005\u001a\u0004\u0018\u00010\u0004¢\u0006\u0004\b+\u0010,¨\u0006."}, d2 = {"Lcom/biz/audio/gift/effect/EffectAnimPlay;", TtmlNode.ANONYMOUS_REGION_ID, "<init>", "()V", "Lyv2;", "effect", "Landroid/view/ViewGroup;", "animContainer", TtmlNode.ANONYMOUS_REGION_ID, "isLooping", "Lcom/biz/audio/gift/effect/EffectAnimPlay$a;", "effectAnimPlayListener", "Lcom/voicemaker/protobuf/PbServiceGift$CustomizedGiftInfo;", "customizedGiftInfo", "Lcom/voicemaker/protobuf/PbServiceGift$CPAvatarCustomInfo;", "cpAvatarCustomInfo", "Lcom/voicemaker/protobuf/PbServiceGift$KeepsakeExtendInfo;", "keepsakeExtendInfo", TtmlNode.ANONYMOUS_REGION_ID, "giftType", "Lcom/voicemaker/protobuf/PbServiceUser$UserAvatarInfo;", "fromUser", TtmlNode.ANONYMOUS_REGION_ID, "toUser", TtmlNode.ANONYMOUS_REGION_ID, "volume", "Lproto/party/PartyTask$PTNtyRocketFinish;", "rocketBox", "carTypeV2", "Lcom/voicemaker/protobuf/PbCommon$CpCarJoinExtraInfo;", "cpCarJoinExtraInfo", "Lkotlin/Function1;", TtmlNode.ANONYMOUS_REGION_ID, "result", "c", "(Lyv2;Landroid/view/ViewGroup;ZLcom/biz/audio/gift/effect/EffectAnimPlay$a;Lcom/voicemaker/protobuf/PbServiceGift$CustomizedGiftInfo;Lcom/voicemaker/protobuf/PbServiceGift$CPAvatarCustomInfo;Lcom/voicemaker/protobuf/PbServiceGift$KeepsakeExtendInfo;Ljava/lang/Integer;Lcom/voicemaker/protobuf/PbServiceUser$UserAvatarInfo;Ljava/util/List;Ljava/lang/Float;Lproto/party/PartyTask$PTNtyRocketFinish;Ljava/lang/Integer;Lcom/voicemaker/protobuf/PbCommon$CpCarJoinExtraInfo;Lkotlin/jvm/functions/Function1;)V", CmcdData.Factory.STREAMING_FORMAT_HLS, "(Ljava/lang/Integer;Lyv2;Lcom/voicemaker/protobuf/PbServiceGift$CustomizedGiftInfo;Lcom/voicemaker/protobuf/PbServiceGift$CPAvatarCustomInfo;Lcom/voicemaker/protobuf/PbServiceGift$KeepsakeExtendInfo;Landroid/view/ViewGroup;Lcom/voicemaker/protobuf/PbServiceUser$UserAvatarInfo;Ljava/util/List;Lproto/party/PartyTask$PTNtyRocketFinish;Ljava/lang/Integer;Lcom/voicemaker/protobuf/PbCommon$CpCarJoinExtraInfo;Lyy1;)Ljava/lang/Object;", "e", "(Lyv2;Landroid/view/ViewGroup;Lcom/biz/audio/gift/effect/EffectAnimPlay$a;Lkotlin/jvm/functions/Function1;)V", "f", "(Lyv2;Landroid/view/ViewGroup;Lcom/voicemaker/protobuf/PbServiceGift$CustomizedGiftInfo;Lcom/voicemaker/protobuf/PbServiceGift$CPAvatarCustomInfo;Lcom/voicemaker/protobuf/PbServiceGift$KeepsakeExtendInfo;Ljava/lang/Integer;Lcom/voicemaker/protobuf/PbServiceUser$UserAvatarInfo;Ljava/util/List;Lcom/biz/audio/gift/effect/EffectAnimPlay$a;Ljava/lang/Float;Lproto/party/PartyTask$PTNtyRocketFinish;Ljava/lang/Integer;Lcom/voicemaker/protobuf/PbCommon$CpCarJoinExtraInfo;Lkotlin/jvm/functions/Function1;)V", "Ljava/io/File;", "g", "(Lyv2;)Ljava/io/File;", CmcdData.Factory.OBJECT_TYPE_AUDIO_ONLY, "voicemaker-apk:sugo_v2.52.0.2_sugo_GPVoicemakerrelease"}, k = 1, mv = {2, 4, 0}, xi = 48)
public final class EffectAnimPlay {
    public static final EffectAnimPlay a = new EffectAnimPlay();

    @Metadata(d1 = {"\u0000\u001c\n\u0002\u0018\u0002\n\u0002\u0010\u0000\n\u0002\b\u0002\n\u0002\u0010\u0002\n\u0002\b\u0002\n\u0002\u0018\u0002\n\u0002\b\u0007\b&\u0018\u00002\u00020\u0001B\u0007¢\u0006\u0004\b\u0002\u0010\u0003J\u000f\u0010\u0005\u001a\u00020\u0004H&¢\u0006\u0004\b\u0005\u0010\u0003J\r\u0010\u0006\u001a\u00020\u0004¢\u0006\u0004\b\u0006\u0010\u0003R$\u0010\b\u001a\u0004\u0018\u00010\u00078\u0000@\u0000X\u0080\u000e¢\u0006\u0012\n\u0004\b\b\u0010\t\u001a\u0004\b\n\u0010\u000b\"\u0004\b\f\u0010\r¨\u0006\u000e"}, d2 = {"Lcom/biz/audio/gift/effect/EffectAnimPlay$a;", TtmlNode.ANONYMOUS_REGION_ID, "<init>", "()V", TtmlNode.ANONYMOUS_REGION_ID, "onPlayFinish", "closeEffectAnimNow", "Ljava/util/concurrent/CountDownLatch;", "countDownLatch", "Ljava/util/concurrent/CountDownLatch;", "getCountDownLatch$voicemaker_apk_sugo_v2_52_0_2_sugo_GPVoicemakerrelease", "()Ljava/util/concurrent/CountDownLatch;", "setCountDownLatch$voicemaker_apk_sugo_v2_52_0_2_sugo_GPVoicemakerrelease", "(Ljava/util/concurrent/CountDownLatch;)V", "voicemaker-apk:sugo_v2.52.0.2_sugo_GPVoicemakerrelease"}, k = 1, mv = {2, 4, 0}, xi = 48)
    public static abstract class a {
        private CountDownLatch countDownLatch;

        public final void closeEffectAnimNow() {
            aw2.a.d("playEffectAnim closeEffectAnimNow countDown");
            CountDownLatch countDownLatch = this.countDownLatch;
            if (countDownLatch != null) {
                countDownLatch.countDown();
            }
        }

        /* JADX INFO: renamed from: getCountDownLatch$voicemaker_apk_sugo_v2_52_0_2_sugo_GPVoicemakerrelease, reason: from getter */
        public final CountDownLatch getCountDownLatch() {
            return this.countDownLatch;
        }

        public abstract void onPlayFinish();

        public final void setCountDownLatch$voicemaker_apk_sugo_v2_52_0_2_sugo_GPVoicemakerrelease(CountDownLatch countDownLatch) {
            this.countDownLatch = countDownLatch;
        }
    }

    private EffectAnimPlay() {
    }

    public static Unit a(Function1 function1) {
        if (function1 == null) {
            return null;
        }
        function1.invoke(Boolean.FALSE);
        return Unit.a;
    }

    private final void c(yv2 effect, ViewGroup animContainer, boolean isLooping, a effectAnimPlayListener, PbServiceGift.CustomizedGiftInfo customizedGiftInfo, PbServiceGift.CPAvatarCustomInfo cpAvatarCustomInfo, PbServiceGift.KeepsakeExtendInfo keepsakeExtendInfo, Integer giftType, PbServiceUser.UserAvatarInfo fromUser, List toUser, Float volume, PartyTask.PTNtyRocketFinish rocketBox, Integer carTypeV2, PbCommon.CpCarJoinExtraInfo cpCarJoinExtraInfo, final Function1 result) {
        LifecycleCoroutineScope lifecycleCoroutineScopeA = CoroutineUtils.a.a(animContainer);
        aw2.a.d("playEffectAnim:" + lifecycleCoroutineScopeA);
        if (lifecycleCoroutineScopeA == null || uv0.d(lifecycleCoroutineScopeA, kp2.b(), (CoroutineStart) null, new EffectAnimPlay$playEffectAnim$1(effect, isLooping, animContainer, result, volume, effectAnimPlayListener, giftType, customizedGiftInfo, cpAvatarCustomInfo, keepsakeExtendInfo, fromUser, toUser, rocketBox, carTypeV2, cpCarJoinExtraInfo, null), 2, (Object) null) == null) {
            new Function0() { // from class: dw2
                public final Object invoke() {
                    return EffectAnimPlay.a(result);
                }
            };
        }
    }

    static /* synthetic */ void d(EffectAnimPlay effectAnimPlay, yv2 yv2Var, ViewGroup viewGroup, boolean z, a aVar, PbServiceGift.CustomizedGiftInfo customizedGiftInfo, PbServiceGift.CPAvatarCustomInfo cPAvatarCustomInfo, PbServiceGift.KeepsakeExtendInfo keepsakeExtendInfo, Integer num, PbServiceUser.UserAvatarInfo userAvatarInfo, List list, Float f, PartyTask.PTNtyRocketFinish pTNtyRocketFinish, Integer num2, PbCommon.CpCarJoinExtraInfo cpCarJoinExtraInfo, Function1 function1, int i, Object obj) {
        effectAnimPlay.c(yv2Var, viewGroup, (i & 4) != 0 ? false : z, (i & 8) != 0 ? null : aVar, (i & 16) != 0 ? null : customizedGiftInfo, (i & 32) != 0 ? null : cPAvatarCustomInfo, (i & 64) != 0 ? null : keepsakeExtendInfo, (i & TsExtractor.TS_STREAM_TYPE_DC2_H262) != 0 ? null : num, (i & 256) != 0 ? null : userAvatarInfo, (i & AacUtil.AAC_LD_AUDIO_SAMPLE_COUNT) != 0 ? null : list, (i & 1024) != 0 ? null : f, (i & 2048) != 0 ? null : pTNtyRocketFinish, (i & 4096) != 0 ? null : num2, (i & 8192) != 0 ? null : cpCarJoinExtraInfo, (i & 16384) != 0 ? null : function1);
    }

    /* JADX INFO: Access modifiers changed from: private */
    public final Object h(Integer num, yv2 yv2Var, PbServiceGift.CustomizedGiftInfo customizedGiftInfo, PbServiceGift.CPAvatarCustomInfo cPAvatarCustomInfo, PbServiceGift.KeepsakeExtendInfo keepsakeExtendInfo, ViewGroup viewGroup, PbServiceUser.UserAvatarInfo userAvatarInfo, List list, PartyTask.PTNtyRocketFinish pTNtyRocketFinish, Integer num2, PbCommon.CpCarJoinExtraInfo cpCarJoinExtraInfo, yy1 yy1Var) {
        Object objG = uv0.g(kp2.c(), new EffectAnimPlay$showSvgaView$2(num, yv2Var, customizedGiftInfo, cPAvatarCustomInfo, keepsakeExtendInfo, viewGroup, userAvatarInfo, list, pTNtyRocketFinish, num2, cpCarJoinExtraInfo, null), yy1Var);
        return objG == kotlin.coroutines.intrinsics.a.f() ? objG : Unit.a;
    }

    public final void e(yv2 effect, ViewGroup animContainer, a effectAnimPlayListener, Function1 result) {
        d(this, effect, animContainer, true, effectAnimPlayListener, null, null, null, null, null, null, null, null, null, null, result, 16368, null);
    }

    public final void f(yv2 effect, ViewGroup animContainer, PbServiceGift.CustomizedGiftInfo customizedGiftInfo, PbServiceGift.CPAvatarCustomInfo cpAvatarCustomInfo, PbServiceGift.KeepsakeExtendInfo keepsakeExtendInfo, Integer giftType, PbServiceUser.UserAvatarInfo fromUser, List toUser, a effectAnimPlayListener, Float volume, PartyTask.PTNtyRocketFinish rocketBox, Integer carTypeV2, PbCommon.CpCarJoinExtraInfo cpCarJoinExtraInfo, Function1 result) {
        c(effect, animContainer, false, effectAnimPlayListener, customizedGiftInfo, cpAvatarCustomInfo, keepsakeExtendInfo, giftType, fromUser, toUser, volume, rocketBox, carTypeV2, cpCarJoinExtraInfo, result);
    }

    public final File g(yv2 effect) {
        File file;
        File file2;
        aw2 aw2Var = aw2.a;
        aw2Var.d("playEffectSound:" + effect);
        String effectFolderPath = effect != null ? effect.getEffectFolderPath() : null;
        if (effect == null || effectFolderPath == null || effectFolderPath.length() == 0) {
            LibxBasicLog.e$default(aw2Var, "playEffectSound param is error", (Throwable) null, 2, (Object) null);
            return null;
        }
        try {
            file = new File(effectFolderPath);
        } catch (Throwable th) {
            CommonLog.INSTANCE.e("safeThrowable", th);
            file = null;
        }
        if (file == null || !file.exists()) {
            return null;
        }
        File[] fileArrListFiles = file.listFiles();
        if (fileArrListFiles != null) {
            int length = fileArrListFiles.length;
            for (int i = 0; i < length; i++) {
                file2 = fileArrListFiles[i];
                String name = file2.getName();
                name.getClass();
                if (!StringsKt.A(name, ".mp3", false, 2, (Object) null)) {
                }
            }
            file2 = null;
        } else {
            file2 = null;
        }
        LibxBasicLog.e$default(aw2.a, "playEffectSound:" + file2, (Throwable) null, 2, (Object) null);
        return file2;
    }
}
