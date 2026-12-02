package libx.android.image.fresco.controller;

import android.content.Context;
import android.net.Uri;
import com.facebook.share.internal.ShareConstants;
import kotlin.Metadata;
import kotlin.text.StringsKt;
import libx.android.common.CommonLog;

/* JADX INFO: loaded from: C:\Users\TAWAB\Documents\Devs\Lego\SUGO_Asset_Research\tools\reference-dex\classes3.dex */
@Metadata(d1 = {"\u0000(\n\u0002\u0018\u0002\n\u0002\u0010\u0000\n\u0002\b\u0003\n\u0002\u0010\u000e\n\u0002\b\u0002\n\u0002\u0018\u0002\n\u0000\n\u0002\u0010\b\n\u0000\n\u0002\u0018\u0002\n\u0002\b\u0007\bÆ\u0002\u0018\u00002\u00020\u0001B\t\b\u0002¢\u0006\u0004\b\u0002\u0010\u0003J\u001a\u0010\u0007\u001a\u0004\u0018\u00010\b2\u0006\u0010\t\u001a\u00020\n2\b\u0010\u000b\u001a\u0004\u0018\u00010\fJ\u0012\u0010\r\u001a\u0004\u0018\u00010\b2\b\u0010\u000e\u001a\u0004\u0018\u00010\u0005J\u0012\u0010\u000f\u001a\u0004\u0018\u00010\b2\b\u0010\u0010\u001a\u0004\u0018\u00010\u0005J\u0012\u0010\u0011\u001a\u0004\u0018\u00010\b2\u0006\u0010\u0012\u001a\u00020\u0005H\u0002R\u000e\u0010\u0004\u001a\u00020\u0005X\u0082T¢\u0006\u0002\n\u0000R\u000e\u0010\u0006\u001a\u00020\u0005X\u0082T¢\u0006\u0002\n\u0000¨\u0006\u0013"}, d2 = {"Llibx/android/image/fresco/controller/FrescoUriParse;", "", "<init>", "()V", "IMAGE_FILE_PREFIX", "", "IMAGE_RES_PREFIX", "resToUri", "Landroid/net/Uri;", "drawableId", "", "context", "Landroid/content/Context;", "filePathToUri", "filePath", "urlToUri", "url", "uriParse", ShareConstants.MEDIA_URI, "libx-base-sdk:libx_image_fresco_release"}, k = 1, mv = {2, 4, 0}, xi = 48)
public final class FrescoUriParse {
    private static final String IMAGE_FILE_PREFIX = "file://";
    private static final String IMAGE_RES_PREFIX = "res://";
    public static final FrescoUriParse INSTANCE = new FrescoUriParse();

    private FrescoUriParse() {
    }

    private final Uri uriParse(String uri) {
        try {
            return Uri.parse(uri);
        } catch (Throwable th) {
            CommonLog.INSTANCE.e("safeThrowable", th);
            return null;
        }
    }

    public final Uri filePathToUri(String filePath) {
        if (filePath == null || filePath.length() == 0) {
            return null;
        }
        if (StringsKt.S(filePath, IMAGE_FILE_PREFIX, false, 2, (Object) null)) {
            return uriParse(filePath);
        }
        return uriParse(IMAGE_FILE_PREFIX + filePath);
    }

    public final Uri resToUri(int drawableId, Context context) {
        return uriParse(IMAGE_RES_PREFIX + (context != null ? context.getPackageName() : null) + "/" + drawableId);
    }

    public final Uri urlToUri(String url) {
        if (url == null || url.length() == 0) {
            return null;
        }
        return uriParse(url);
    }
}
