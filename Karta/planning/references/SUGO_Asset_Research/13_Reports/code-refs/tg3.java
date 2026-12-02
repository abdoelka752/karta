package defpackage;

import com.biz.ludo.base.LudoModelConstants;
import com.common.base.sys.app.AppInfoUtils;
import com.facebook.common.callercontext.ContextChain;
import java.io.BufferedReader;
import java.io.File;
import java.io.FileReader;
import java.io.IOException;
import java.util.List;
import java.util.concurrent.ConcurrentHashMap;
import kotlin.Metadata;
import kotlin.collections.CollectionsKt;
import kotlin.jvm.internal.Intrinsics;
import kotlin.text.StringsKt;
import libx.android.common.FileOptUtilsKt;
import libx.android.common.FilePathUtilsKt;

/* JADX INFO: loaded from: C:\Users\TAWAB\Documents\Devs\Lego\SUGO_Asset_Research\tools\reference-dex\classes3.dex */
@Metadata(d1 = {"\u0000(\n\u0002\u0010\u000e\n\u0002\b\u0015\n\u0002\u0010 \n\u0002\b\u0007\n\u0002\u0010\u0002\n\u0002\b\u0007\n\u0002\u0018\u0002\n\u0002\b\u0003\n\u0002\u0018\u0002\n\u0002\b\u0003\u001a\u000f\u0010\u0001\u001a\u0004\u0018\u00010\u0000¢\u0006\u0004\b\u0001\u0010\u0002\u001a\u0019\u0010\u0004\u001a\u0004\u0018\u00010\u00002\u0006\u0010\u0003\u001a\u00020\u0000H\u0002¢\u0006\u0004\b\u0004\u0010\u0005\u001a\u000f\u0010\u0006\u001a\u0004\u0018\u00010\u0000¢\u0006\u0004\b\u0006\u0010\u0002\u001a\u000f\u0010\u0007\u001a\u0004\u0018\u00010\u0000¢\u0006\u0004\b\u0007\u0010\u0002\u001a\r\u0010\b\u001a\u00020\u0000¢\u0006\u0004\b\b\u0010\u0002\u001a\u0017\u0010\n\u001a\u00020\u00002\b\u0010\t\u001a\u0004\u0018\u00010\u0000¢\u0006\u0004\b\n\u0010\u0005\u001a\u000f\u0010\u000b\u001a\u0004\u0018\u00010\u0000¢\u0006\u0004\b\u000b\u0010\u0002\u001a\u000f\u0010\f\u001a\u0004\u0018\u00010\u0000¢\u0006\u0004\b\f\u0010\u0002\u001a\u000f\u0010\r\u001a\u0004\u0018\u00010\u0000¢\u0006\u0004\b\r\u0010\u0002\u001a\u000f\u0010\u000e\u001a\u0004\u0018\u00010\u0000¢\u0006\u0004\b\u000e\u0010\u0002\u001a\u000f\u0010\u000f\u001a\u0004\u0018\u00010\u0000¢\u0006\u0004\b\u000f\u0010\u0002\u001a\u000f\u0010\u0010\u001a\u0004\u0018\u00010\u0000¢\u0006\u0004\b\u0010\u0010\u0002\u001a\u000f\u0010\u0011\u001a\u0004\u0018\u00010\u0000¢\u0006\u0004\b\u0011\u0010\u0002\u001a\u0017\u0010\u0013\u001a\u0004\u0018\u00010\u00002\u0006\u0010\u0012\u001a\u00020\u0000¢\u0006\u0004\b\u0013\u0010\u0005\u001a\u0017\u0010\u0015\u001a\u0004\u0018\u00010\u00002\u0006\u0010\u0014\u001a\u00020\u0000¢\u0006\u0004\b\u0015\u0010\u0005\u001a\u0015\u0010\u0017\u001a\n\u0012\u0006\u0012\u0004\u0018\u00010\u00000\u0016¢\u0006\u0004\b\u0017\u0010\u0018\u001a\u0017\u0010\u0019\u001a\u00020\u00002\b\u0010\u0012\u001a\u0004\u0018\u00010\u0000¢\u0006\u0004\b\u0019\u0010\u0005\u001a\u0017\u0010\u001a\u001a\u00020\u00002\b\u0010\u0012\u001a\u0004\u0018\u00010\u0000¢\u0006\u0004\b\u001a\u0010\u0005\u001a\u0017\u0010\u001b\u001a\u00020\u00002\b\u0010\u0012\u001a\u0004\u0018\u00010\u0000¢\u0006\u0004\b\u001b\u0010\u0005\u001a\u0017\u0010\u001c\u001a\u00020\u00002\b\u0010\u0012\u001a\u0004\u0018\u00010\u0000¢\u0006\u0004\b\u001c\u0010\u0005\u001a\u0019\u0010\u001f\u001a\u00020\u001e2\n\b\u0002\u0010\u001d\u001a\u0004\u0018\u00010\u0000¢\u0006\u0004\b\u001f\u0010 \u001a\u000f\u0010!\u001a\u0004\u0018\u00010\u0000¢\u0006\u0004\b!\u0010\u0002\u001a!\u0010#\u001a\u00020\u00002\u0006\u0010\"\u001a\u00020\u00002\b\u0010\u0012\u001a\u0004\u0018\u00010\u0000H\u0002¢\u0006\u0004\b#\u0010$\u001a!\u0010'\u001a\u0004\u0018\u00010&2\b\u0010%\u001a\u0004\u0018\u00010\u00002\u0006\u0010\u0012\u001a\u00020\u0000¢\u0006\u0004\b'\u0010(\u001a\u0019\u0010)\u001a\u0004\u0018\u00010\u00002\b\u0010\u0012\u001a\u0004\u0018\u00010\u0000¢\u0006\u0004\b)\u0010\u0005\" \u0010,\u001a\u000e\u0012\u0004\u0012\u00020\u0000\u0012\u0004\u0012\u00020\u00000*8\u0002X\u0082\u0004¢\u0006\u0006\n\u0004\b\u0007\u0010+¨\u0006-"}, d2 = {"", "f", "()Ljava/lang/String;", "subDir", "h", "(Ljava/lang/String;)Ljava/lang/String;", "c", "a", "j", "audioFid", ContextChain.TAG_INFRA, "q", "u", "e", ContextChain.TAG_PRODUCT, "t", "w", "v", "fileName", "x", "folderName", "y", "", "b", "()Ljava/util/List;", "l", "k", LudoModelConstants.NO, "o", "keepFilePath", "", "d", "(Ljava/lang/String;)V", LudoModelConstants.RELATION_R, "subFolder", "m", "(Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;", "path", "Ljava/io/File;", "g", "(Ljava/lang/String;Ljava/lang/String;)Ljava/io/File;", "s", "Ljava/util/concurrent/ConcurrentHashMap;", "Ljava/util/concurrent/ConcurrentHashMap;", "externalDirPathCache", "voicemaker-apk:common_release"}, k = 2, mv = {2, 4, 0}, xi = 48)
public final class tg3 {
    private static final ConcurrentHashMap a = new ConcurrentHashMap(16, 1.0f);

    public static final String a() {
        return h("audioIntro");
    }

    public static final List b() {
        return CollectionsKt.p(new String[]{t(), h("tempImg"), h("tempVideo"), p()});
    }

    public static final String c() {
        ah3 ah3Var = ah3.a;
        String strA = ah3Var.a();
        if (strA.length() != 0) {
            return strA;
        }
        String strH = h("crash");
        if (strH == null) {
            return null;
        }
        ah3Var.b(strH);
        return strH;
    }

    public static final void d(String str) {
        String strM = m("ProcessVideo", null);
        if (strM.length() == 0) {
            return;
        }
        if (str == null || str.length() == 0) {
            FileOptUtilsKt.deleteFileOrDir(strM);
            return;
        }
        String absolutePath = new File(str).getAbsolutePath();
        File[] fileArrListFiles = new File(strM).listFiles();
        if (fileArrListFiles == null) {
            return;
        }
        for (File file : fileArrListFiles) {
            if (!Intrinsics.c(file.getAbsolutePath(), absolutePath)) {
                FileOptUtilsKt.deleteFileOrDir(file.getAbsolutePath());
            }
        }
    }

    public static final String e() {
        return h("logFu");
    }

    public static final String f() {
        File externalFilesDir = AppInfoUtils.getAppContext().getExternalFilesDir(null);
        String absolutePath = externalFilesDir != null ? externalFilesDir.getAbsolutePath() : null;
        if (absolutePath == null || absolutePath.length() == 0) {
            return ug3.i();
        }
        return absolutePath + File.separator;
    }

    public static final File g(String str, String str2) {
        File[] fileArrListFiles;
        str2.getClass();
        if (str != null && !StringsKt.k0(str) && (fileArrListFiles = new File(str).listFiles()) != null) {
            for (File file : fileArrListFiles) {
                if (file.isDirectory()) {
                    File fileG = g(file.getAbsolutePath(), str2);
                    if (fileG != null) {
                        return fileG;
                    }
                } else if (Intrinsics.c(file.getName(), str2)) {
                    return file;
                }
            }
        }
        return null;
    }

    private static final String h(String str) {
        ConcurrentHashMap concurrentHashMap = a;
        String str2 = (String) concurrentHashMap.get(str);
        if (str2 != null && str2.length() != 0 && new File(str2).exists()) {
            return str2;
        }
        String strFileSafeDirPath = FilePathUtilsKt.fileSafeDirPath(str);
        if (strFileSafeDirPath != null && strFileSafeDirPath.length() != 0) {
            concurrentHashMap.put(str, strFileSafeDirPath);
        }
        return strFileSafeDirPath;
    }

    public static final String i(String str) {
        return a() + str + ".amr";
    }

    public static final String j() {
        return a() + "temp.amr";
    }

    public static final String k(String str) {
        return m("chatBg", str);
    }

    public static final String l(String str) {
        return m("chatImg", str);
    }

    private static final String m(String str, String str2) {
        String strH = h("Uid-" + e4.a.meUid());
        if (strH == null) {
            so5.a.e("basePath is null. fileName:" + str2, new NullPointerException());
            return "";
        }
        String str3 = strH + str + File.separator;
        FileOptUtilsKt.createSafeFolder(str3);
        FilePathUtilsKt.checkAndCreateNoMedia(str3);
        if (str2 != null && str2.length() != 0) {
            str3 = str3 + str2;
        }
        so5.a.d("MicoFilePath:".concat(str3));
        return str3;
    }

    public static final String n(String str) {
        return m("ProcessVideo", str);
    }

    public static final String o(String str) {
        return m("videoThumb", str);
    }

    public static final String p() {
        return h("nationMusic");
    }

    public static final String q() {
        return h("netImage");
    }

    public static final String r() {
        return h("decoration");
    }

    /* JADX WARN: Code duplicated, block: B:41:0x004d A[EXC_TOP_SPLITTER, SYNTHETIC] */
    public static final String s(String str) throws Throwable {
        BufferedReader bufferedReader;
        IOException e;
        BufferedReader bufferedReader2 = null;
        if (str == null || StringsKt.k0(str)) {
            return null;
        }
        File file = new File(str);
        if (!file.exists()) {
            return null;
        }
        StringBuilder sb = new StringBuilder();
        try {
            bufferedReader = new BufferedReader(new FileReader(file));
            while (true) {
                try {
                    try {
                        String line = bufferedReader.readLine();
                        if (line == null) {
                            break;
                        }
                        sb.append(line);
                    } catch (IOException e2) {
                        e = e2;
                        e.printStackTrace();
                        if (bufferedReader != null) {
                        }
                        return sb.toString();
                    }
                } catch (Throwable th) {
                    th = th;
                    bufferedReader2 = bufferedReader;
                    if (bufferedReader2 != null) {
                        try {
                            bufferedReader2.close();
                        } catch (IOException unused) {
                        }
                    }
                    throw th;
                }
            }
            bufferedReader.close();
        } catch (IOException e3) {
            bufferedReader = null;
            e = e3;
        } catch (Throwable th2) {
            th = th2;
            if (bufferedReader2 != null) {
                bufferedReader2.close();
            }
            throw th;
        }
        try {
            bufferedReader.close();
        } catch (IOException unused2) {
        }
        return sb.toString();
    }

    public static final String t() {
        return h("shortVideoCache");
    }

    public static final String u() {
        return h("splashFile");
    }

    public static final String v() {
        String strB = ch3.b();
        strB.getClass();
        return x(strB);
    }

    public static final String w() {
        String strC = ch3.c();
        strC.getClass();
        return x(strC);
    }

    public static final String x(String str) {
        str.getClass();
        String strH = h("tempImg");
        if (strH == null) {
            return null;
        }
        return strH + str;
    }

    public static final String y(String str) {
        str.getClass();
        String strH = h(str);
        if (strH == null) {
            return null;
        }
        return strH + ch3.e();
    }
}
