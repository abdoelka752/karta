package com.biz.user.utils;

import androidx.media3.extractor.text.ttml.TtmlNode;
import com.common.base.image.loader.options.ImageSourceType;
import com.voicemaker.main.noble.api.NobleInfoService;
import com.voicemaker.protobuf.PbServiceNoble;
import java.util.concurrent.CopyOnWriteArrayList;
import kotlin.Metadata;
import kotlin.collections.CollectionsKt;
import libx.android.image.fresco.widget.LibxFrescoImageView;

/* JADX INFO: loaded from: C:\Users\TAWAB\Documents\Devs\Lego\SUGO_Asset_Research\tools\T052-me-analysis\classes2.dex */
@Metadata(d1 = {"\u0000>\n\u0002\u0018\u0002\n\u0002\u0010\u0000\n\u0002\b\u0003\n\u0002\u0018\u0002\n\u0002\u0018\u0002\n\u0002\b\u0003\n\u0002\u0010\u000e\n\u0000\n\u0002\u0010\b\n\u0002\b\u0003\n\u0002\u0010\u0002\n\u0000\n\u0002\u0018\u0002\n\u0000\n\u0002\u0010\u000b\n\u0000\n\u0002\u0018\u0002\n\u0000\bÆ\u0002\u0018\u00002\u00020\u0001B\t\b\u0002¢\u0006\u0004\b\u0002\u0010\u0003J\u000e\u0010\t\u001a\u00020\n2\u0006\u0010\u000b\u001a\u00020\fJ\u0006\u0010\r\u001a\u00020\nJ\u0010\u0010\u000e\u001a\u0004\u0018\u00010\u00062\u0006\u0010\u000b\u001a\u00020\fJ/\u0010\u000f\u001a\u00020\u00102\b\u0010\u0011\u001a\u0004\u0018\u00010\u00122\b\u0010\u000b\u001a\u0004\u0018\u00010\f2\b\b\u0002\u0010\u0013\u001a\u00020\u0014H\u0007b\u0002\b\u0016¢\u0006\u0002\u0010\u0015R\u0017\u0010\u0004\u001a\b\u0012\u0004\u0012\u00020\u00060\u0005¢\u0006\b\n\u0000\u001a\u0004\b\u0007\u0010\b¨\u0006\u0017"}, d2 = {"Lcom/biz/user/utils/NobleRecourseUtils;", TtmlNode.ANONYMOUS_REGION_ID, "<init>", "()V", "nobleRecourseList", "Ljava/util/concurrent/CopyOnWriteArrayList;", "Lcom/voicemaker/protobuf/PbServiceNoble$NobleResource;", "getNobleRecourseList", "()Ljava/util/concurrent/CopyOnWriteArrayList;", "getNobleIcon", TtmlNode.ANONYMOUS_REGION_ID, "nobleType", TtmlNode.ANONYMOUS_REGION_ID, "getMaxLevelIcon", "getNobleLevelInfo", "setNobleIcon", TtmlNode.ANONYMOUS_REGION_ID, "img", "Llibx/android/image/fresco/widget/LibxFrescoImageView;", "isOfficial", TtmlNode.ANONYMOUS_REGION_ID, "(Llibx/android/image/fresco/widget/LibxFrescoImageView;Ljava/lang/Integer;Z)V", "Lkotlin/jvm/JvmOverloads;", "voicemaker-apk:sugo_v2.52.0.2_sugo_GPVoicemakerrelease"}, k = 1, mv = {2, 4, 0}, xi = 48)
public final class NobleRecourseUtils {
    public static final NobleRecourseUtils INSTANCE = new NobleRecourseUtils();
    private static final CopyOnWriteArrayList<PbServiceNoble.NobleResource> nobleRecourseList = new CopyOnWriteArrayList<>();

    private NobleRecourseUtils() {
    }

    public static /* synthetic */ void setNobleIcon$default(NobleRecourseUtils nobleRecourseUtils, LibxFrescoImageView libxFrescoImageView, Integer num, boolean z, int i, Object obj) {
        if ((i & 4) != 0) {
            z = false;
        }
        nobleRecourseUtils.setNobleIcon(libxFrescoImageView, num, z);
    }

    public final String getMaxLevelIcon() {
        CopyOnWriteArrayList<PbServiceNoble.NobleResource> copyOnWriteArrayList = nobleRecourseList;
        if (copyOnWriteArrayList.isEmpty()) {
            NobleInfoService.a.c("NobleRecourseUtils");
            return TtmlNode.ANONYMOUS_REGION_ID;
        }
        String nobleIcon = ((PbServiceNoble.NobleResource) CollectionsKt.u0(copyOnWriteArrayList)).getNobleIcon();
        nobleIcon.getClass();
        return nobleIcon;
    }

    public final String getNobleIcon(int nobleType) {
        CopyOnWriteArrayList<PbServiceNoble.NobleResource> copyOnWriteArrayList = nobleRecourseList;
        if (copyOnWriteArrayList.isEmpty()) {
            NobleInfoService.a.c("NobleRecourseUtils");
            return TtmlNode.ANONYMOUS_REGION_ID;
        }
        for (PbServiceNoble.NobleResource nobleResource : copyOnWriteArrayList) {
            if (nobleResource.getNobleType() == nobleType) {
                String nobleIcon = nobleResource.getNobleIcon();
                nobleIcon.getClass();
                return nobleIcon;
            }
        }
        return TtmlNode.ANONYMOUS_REGION_ID;
    }

    public final PbServiceNoble.NobleResource getNobleLevelInfo(int nobleType) {
        CopyOnWriteArrayList<PbServiceNoble.NobleResource> copyOnWriteArrayList = nobleRecourseList;
        if (copyOnWriteArrayList.isEmpty()) {
            NobleInfoService.a.c("NobleRecourseUtils");
            return null;
        }
        for (PbServiceNoble.NobleResource nobleResource : copyOnWriteArrayList) {
            if (nobleResource.getNobleType() == nobleType) {
                return nobleResource;
            }
        }
        return null;
    }

    public final CopyOnWriteArrayList<PbServiceNoble.NobleResource> getNobleRecourseList() {
        return nobleRecourseList;
    }

    public final void setNobleIcon(LibxFrescoImageView img, Integer nobleType, boolean isOfficial) {
        if (img == null) {
            return;
        }
        if (nobleType == null || nobleType.intValue() == 0 || isOfficial) {
            v8c.a(img, false);
        } else {
            v8c.a(img, true);
            fo8.K(getNobleIcon(nobleType.intValue()), ImageSourceType.SMALL, img);
        }
    }

    public final void setNobleIcon(LibxFrescoImageView libxFrescoImageView, Integer num) {
        setNobleIcon$default(this, libxFrescoImageView, num, false, 4, null);
    }
}
