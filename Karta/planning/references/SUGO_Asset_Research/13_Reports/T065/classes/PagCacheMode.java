package libx.android.image.fresco.options;

import defpackage.rz2;
import kotlin.Metadata;
import kotlin.enums.a;

/* JADX INFO: loaded from: C:\Users\TAWAB\Documents\Devs\Lego\SUGO_Asset_Research\tools\reference-dex\classes8.dex */
@Metadata(d1 = {"\u0000\u0012\n\u0002\u0018\u0002\n\u0002\u0010\u0010\n\u0000\n\u0002\u0010\b\n\u0002\b\b\b\u0086\u0081\u0002\u0018\u00002\b\u0012\u0004\u0012\u00020\u00000\u0001B\u0011\b\u0002\u0012\u0006\u0010\u0002\u001a\u00020\u0003¢\u0006\u0004\b\u0004\u0010\u0005R\u0011\u0010\u0002\u001a\u00020\u0003¢\u0006\b\n\u0000\u001a\u0004\b\u0006\u0010\u0007j\u0002\b\bj\u0002\b\tj\u0002\b\n¨\u0006\u000b"}, d2 = {"Llibx/android/image/fresco/options/PagCacheMode;", "", "value", "", "<init>", "(Ljava/lang/String;II)V", "getValue", "()I", "DOUBLE_BUFFER", "ALL_BUFFER", "GLOBAL_CACHE_LRU", "libx-base-sdk:libx_image_fresco_release"}, k = 1, mv = {2, 4, 0}, xi = 48)
public enum PagCacheMode {
    DOUBLE_BUFFER(0),
    ALL_BUFFER(1),
    GLOBAL_CACHE_LRU(2);

    private static final /* synthetic */ rz2 $ENTRIES = a.a(values());
    private final int value;

    PagCacheMode(int i) {
        this.value = i;
    }

    public static rz2<PagCacheMode> getEntries() {
        return $ENTRIES;
    }

    public final int getValue() {
        return this.value;
    }
}
