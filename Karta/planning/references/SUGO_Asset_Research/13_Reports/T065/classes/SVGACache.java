package com.opensource.svgaplayer;

import android.content.Context;
import com.sobot.chat.core.socketclient.util.CharsetUtil;
import com.sobot.network.http.model.SobotProgress;
import defpackage.lr5;
import java.io.File;
import java.net.URL;
import java.nio.charset.Charset;
import java.security.MessageDigest;
import java.security.NoSuchAlgorithmException;
import java.util.Arrays;
import kotlin.Metadata;
import kotlin.jvm.internal.Intrinsics;

/* JADX INFO: loaded from: C:\Users\TAWAB\Documents\Devs\Lego\SUGO_Asset_Research\tools\reference-dex\classes5.dex */
@Metadata(d1 = {"\u0000B\n\u0002\u0018\u0002\n\u0002\u0010\u0000\n\u0002\b\u0002\n\u0002\u0018\u0002\n\u0000\n\u0002\u0010\u0002\n\u0002\b\u0002\n\u0002\u0018\u0002\n\u0002\b\u0003\n\u0002\u0010\u000e\n\u0002\b\u0003\n\u0002\u0010\u000b\n\u0002\b\t\n\u0002\u0018\u0002\n\u0002\b\u0003\n\u0002\u0018\u0002\n\u0002\b\f\bÆ\u0002\u0018\u00002\u00020\u0001:\u0001*B\t\b\u0002¢\u0006\u0004\b\u0002\u0010\u0003J\u0017\u0010\u0007\u001a\u00020\u00062\b\u0010\u0005\u001a\u0004\u0018\u00010\u0004¢\u0006\u0004\b\u0007\u0010\bJ\u001f\u0010\u000b\u001a\u00020\u00062\b\u0010\u0005\u001a\u0004\u0018\u00010\u00042\u0006\u0010\n\u001a\u00020\t¢\u0006\u0004\b\u000b\u0010\fJ\u0017\u0010\u000f\u001a\u00020\u00062\u0006\u0010\u000e\u001a\u00020\rH\u0000¢\u0006\u0004\b\u000f\u0010\u0010J\r\u0010\u0012\u001a\u00020\u0011¢\u0006\u0004\b\u0012\u0010\u0013J\r\u0010\u0014\u001a\u00020\u0011¢\u0006\u0004\b\u0014\u0010\u0013J\u0015\u0010\u0016\u001a\u00020\u00112\u0006\u0010\u0015\u001a\u00020\r¢\u0006\u0004\b\u0016\u0010\u0017J\u0015\u0010\u0019\u001a\u00020\r2\u0006\u0010\u0018\u001a\u00020\r¢\u0006\u0004\b\u0019\u0010\u001aJ\u0015\u0010\u001d\u001a\u00020\r2\u0006\u0010\u001c\u001a\u00020\u001b¢\u0006\u0004\b\u001d\u0010\u001eJ\u0015\u0010 \u001a\u00020\u001f2\u0006\u0010\u0015\u001a\u00020\r¢\u0006\u0004\b \u0010!J\u0015\u0010\"\u001a\u00020\u001f2\u0006\u0010\u0015\u001a\u00020\r¢\u0006\u0004\b\"\u0010!J\u0015\u0010$\u001a\u00020\u001f2\u0006\u0010#\u001a\u00020\r¢\u0006\u0004\b$\u0010!R\u0016\u0010\n\u001a\u00020\t8\u0002@\u0002X\u0082\u000e¢\u0006\u0006\n\u0004\b$\u0010%R\u001c\u0010)\u001a\u00020\r8B@\u0002X\u0082\u000e¢\u0006\f\n\u0004\b \u0010&\u001a\u0004\b'\u0010(¨\u0006+"}, d2 = {"Lcom/opensource/svgaplayer/SVGACache;", "", "<init>", "()V", "Landroid/content/Context;", "context", "", "k", "(Landroid/content/Context;)V", "Lcom/opensource/svgaplayer/SVGACache$Type;", "type", "l", "(Landroid/content/Context;Lcom/opensource/svgaplayer/SVGACache$Type;)V", "", "path", "f", "(Ljava/lang/String;)V", "", "j", "()Z", "i", "cacheKey", "h", "(Ljava/lang/String;)Z", "str", "c", "(Ljava/lang/String;)Ljava/lang/String;", "Ljava/net/URL;", SobotProgress.URL, "d", "(Ljava/net/URL;)Ljava/lang/String;", "Ljava/io/File;", "b", "(Ljava/lang/String;)Ljava/io/File;", "e", "audio", "a", "Lcom/opensource/svgaplayer/SVGACache$Type;", "Ljava/lang/String;", "g", "()Ljava/lang/String;", "cacheDir", "Type", "com.opensource.svgaplayer"}, k = 1, mv = {1, 4, 0})
public final class SVGACache {
    public static final SVGACache c = new SVGACache();

    /* JADX INFO: renamed from: a, reason: from kotlin metadata */
    private static Type type = Type.DEFAULT;

    /* JADX INFO: renamed from: b, reason: from kotlin metadata */
    private static String cacheDir = "/";

    @Metadata(bv = {1, 0, 3}, d1 = {"\u0000\f\n\u0002\u0018\u0002\n\u0002\u0010\u0010\n\u0002\b\u0004\b\u0086\u0001\u0018\u00002\b\u0012\u0004\u0012\u00020\u00000\u0001B\u0007\b\u0002¢\u0006\u0002\u0010\u0002j\u0002\b\u0003j\u0002\b\u0004¨\u0006\u0005"}, d2 = {"Lcom/opensource/svgaplayer/SVGACache$Type;", "", "(Ljava/lang/String;I)V", "DEFAULT", "FILE", "com.opensource.svgaplayer"}, k = 1, mv = {1, 1, 15})
    public enum Type {
        DEFAULT,
        FILE
    }

    private SVGACache() {
    }

    private final String g() {
        if (!Intrinsics.c(cacheDir, "/")) {
            File file = new File(cacheDir);
            if (!file.exists()) {
                file.mkdirs();
            }
        }
        return cacheDir;
    }

    public final File a(String audio) {
        audio.getClass();
        return new File(g() + audio + ".mp3");
    }

    public final File b(String cacheKey) {
        cacheKey.getClass();
        return new File(g() + cacheKey + '/');
    }

    public final String c(String str) throws NoSuchAlgorithmException {
        str.getClass();
        MessageDigest messageDigest = MessageDigest.getInstance("MD5");
        Charset charsetForName = Charset.forName(CharsetUtil.UTF_8);
        charsetForName.getClass();
        byte[] bytes = str.getBytes(charsetForName);
        bytes.getClass();
        messageDigest.update(bytes);
        String strConcat = "";
        for (byte b : messageDigest.digest()) {
            j4b j4bVar = j4b.a;
            strConcat = strConcat.concat(String.format("%02x", Arrays.copyOf(new Object[]{Byte.valueOf(b)}, 1)));
        }
        return strConcat;
    }

    public final String d(URL url) {
        url.getClass();
        String string = url.toString();
        string.getClass();
        return c(string);
    }

    public final File e(String cacheKey) {
        cacheKey.getClass();
        return new File(g() + cacheKey + ".svga");
    }

    public final void f(String path) {
        File[] fileArrListFiles;
        path.getClass();
        try {
            File file = new File(path);
            if (!file.exists()) {
                file = null;
            }
            if (file == null || (fileArrListFiles = file.listFiles()) == null) {
                return;
            }
            for (File file2 : fileArrListFiles) {
                if (file2.exists()) {
                    if (file2.isDirectory()) {
                        SVGACache sVGACache = c;
                        String absolutePath = file2.getAbsolutePath();
                        absolutePath.getClass();
                        sVGACache.f(absolutePath);
                    }
                    file2.delete();
                }
            }
        } catch (Exception e) {
            lr5.a.c("SVGACache", "Clear svga cache path: " + path + " fail", e);
        }
    }

    public final boolean h(String cacheKey) {
        cacheKey.getClass();
        return (i() ? b(cacheKey) : e(cacheKey)).exists();
    }

    public final boolean i() {
        return type == Type.DEFAULT;
    }

    public final boolean j() {
        return !Intrinsics.c("/", g()) && new File(g()).exists();
    }

    public final void k(Context context) {
        l(context, Type.DEFAULT);
    }

    public final void l(Context context, Type type2) {
        type2.getClass();
        if (j() || context == null) {
            return;
        }
        StringBuilder sb = new StringBuilder();
        File cacheDir2 = context.getCacheDir();
        cacheDir2.getClass();
        sb.append(cacheDir2.getAbsolutePath());
        sb.append("/svga/");
        cacheDir = sb.toString();
        File file = new File(g());
        if (file.exists()) {
            file = null;
        }
        if (file != null) {
            file.mkdirs();
        }
        type = type2;
    }
}
