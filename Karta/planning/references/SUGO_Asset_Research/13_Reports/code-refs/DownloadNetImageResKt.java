package com.download.service;

import android.net.Uri;
import com.biz.ludo.base.LudoModelConstants;
import defpackage.gr2;
import defpackage.ie2;
import defpackage.km;
import defpackage.mg3;
import defpackage.pr2;
import defpackage.rg3;
import defpackage.so5;
import defpackage.tg3;
import kotlin.Metadata;
import kotlinx.coroutines.CoroutineStart;
import kotlinx.coroutines.i;

/* JADX INFO: loaded from: C:\Users\TAWAB\Documents\Devs\Lego\SUGO_Asset_Research\tools\reference-dex\classes3.dex */
@Metadata(d1 = {"\u0000$\n\u0002\u0010\u000e\n\u0000\n\u0002\u0010\u000b\n\u0000\n\u0002\u0018\u0002\n\u0002\b\u0002\n\u0002\u0018\u0002\n\u0002\b\u0006\n\u0002\u0010\u0002\n\u0002\b\u0003\u001a#\u0010\u0005\u001a\u0004\u0018\u00010\u00042\b\u0010\u0001\u001a\u0004\u0018\u00010\u00002\b\b\u0002\u0010\u0003\u001a\u00020\u0002¢\u0006\u0004\b\u0005\u0010\u0006\u001a/\u0010\t\u001a\u0004\u0018\u00010\u00042\b\u0010\u0001\u001a\u0004\u0018\u00010\u00002\b\b\u0002\u0010\u0003\u001a\u00020\u00022\n\b\u0002\u0010\b\u001a\u0004\u0018\u00010\u0007¢\u0006\u0004\b\t\u0010\n\u001a1\u0010\u000f\u001a\u00020\u000e2\u0006\u0010\u000b\u001a\u00020\u00002\u0006\u0010\f\u001a\u00020\u00002\u0006\u0010\r\u001a\u00020\u00022\n\b\u0002\u0010\b\u001a\u0004\u0018\u00010\u0007¢\u0006\u0004\b\u000f\u0010\u0010¨\u0006\u0011"}, d2 = {"", LudoModelConstants.FID, "", "justLocal", "Landroid/net/Uri;", "c", "(Ljava/lang/String;Z)Landroid/net/Uri;", "Lpr2;", "downloadNetImageResListener", "d", "(Ljava/lang/String;ZLpr2;)Landroid/net/Uri;", "downloadUrl", "downloadFilePath", "isBatch", "", "a", "(Ljava/lang/String;Ljava/lang/String;ZLpr2;)V", "voicemaker-apk:sugo_v2.52.0.2_sugo_GPVoicemakerrelease"}, k = 2, mv = {2, 4, 0}, xi = 48)
public final class DownloadNetImageResKt {
    public static final void a(String str, String str2, boolean z, pr2 pr2Var) {
        str.getClass();
        str2.getClass();
        gr2.a.d("downloadNetImageRes:" + str + ",\ndownloadFilePath:" + str2 + ",isBatch:" + z);
        uv0.d(i.b(), kp2.b(), (CoroutineStart) null, new DownloadNetImageResKt$downloadNetImageRes$1(str2, pr2Var, str, z, null), 2, (Object) null);
    }

    public static /* synthetic */ void b(String str, String str2, boolean z, pr2 pr2Var, int i, Object obj) {
        if ((i & 8) != 0) {
            pr2Var = null;
        }
        a(str, str2, z, pr2Var);
    }

    public static final Uri c(String str, boolean z) {
        return d(str, z, null);
    }

    /* JADX WARN: Code duplicated, block: B:17:0x0043  */
    public static final Uri d(String str, boolean z, pr2 pr2Var) {
        Uri uri;
        String strH;
        if (str == null || str.length() == 0 || (strH = km.h(str)) == null || strH.length() == 0) {
            uri = null;
        } else {
            String str2 = tg3.q() + str;
            if (rg3.b(str2)) {
                uri = Uri.parse(mg3.d(str2));
            } else {
                a(strH, str2, false, pr2Var);
                if (z) {
                    uri = null;
                } else {
                    uri = Uri.parse(strH);
                }
            }
        }
        so5 so5Var = (so5) ie2.b(so5.a);
        if (so5Var != null) {
            so5Var.debug("getNetImageResUri:" + uri);
        }
        return uri;
    }

    public static /* synthetic */ Uri e(String str, boolean z, int i, Object obj) {
        if ((i & 2) != 0) {
            z = false;
        }
        return c(str, z);
    }
}
