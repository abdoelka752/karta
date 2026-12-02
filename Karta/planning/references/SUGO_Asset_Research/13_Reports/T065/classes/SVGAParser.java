package com.opensource.svgaplayer;

import android.content.Context;
import android.content.res.AssetManager;
import android.net.http.HttpResponseCache;
import android.os.Handler;
import android.os.Looper;
import com.opensource.svgaplayer.proto.MovieEntity;
import com.sobot.network.http.model.SobotProgress;
import defpackage.lr5;
import java.io.BufferedInputStream;
import java.io.ByteArrayInputStream;
import java.io.ByteArrayOutputStream;
import java.io.File;
import java.io.FileInputStream;
import java.io.FileOutputStream;
import java.io.IOException;
import java.io.InputStream;
import java.net.HttpURLConnection;
import java.net.URL;
import java.net.URLConnection;
import java.util.List;
import java.util.concurrent.ExecutorService;
import java.util.concurrent.Executors;
import java.util.concurrent.ThreadFactory;
import java.util.concurrent.atomic.AtomicInteger;
import java.util.zip.Inflater;
import java.util.zip.ZipEntry;
import java.util.zip.ZipInputStream;
import kotlin.Metadata;
import kotlin.Unit;
import kotlin.jvm.functions.Function0;
import kotlin.jvm.functions.Function1;
import kotlin.jvm.internal.DefaultConstructorMarker;
import kotlin.jvm.internal.Ref;
import kotlin.text.StringsKt;
import org.json.JSONObject;

/* JADX INFO: loaded from: C:\Users\TAWAB\Documents\Devs\Lego\SUGO_Asset_Research\tools\reference-dex\classes5.dex */
@Metadata(d1 = {"\u0000z\n\u0002\u0018\u0002\n\u0002\u0010\u0000\n\u0002\u0018\u0002\n\u0002\b\u0003\n\u0002\u0018\u0002\n\u0000\n\u0002\u0018\u0002\n\u0000\n\u0002\u0010\u000e\n\u0000\n\u0002\u0010\u0002\n\u0002\b\u0002\n\u0002\u0018\u0002\n\u0002\u0018\u0002\n\u0002\b\u0006\n\u0002\u0018\u0002\n\u0000\n\u0002\u0010\u0012\n\u0002\b\u0006\n\u0002\u0010\u000b\n\u0002\b\u0004\n\u0002\u0018\u0002\n\u0002\b\u0006\n\u0002\u0018\u0002\n\u0002\b\u0003\n\u0002\u0018\u0002\n\u0000\n\u0002\u0018\u0002\n\u0002\b\n\n\u0002\u0010\b\n\u0002\b\u0005\n\u0002\u0018\u0002\n\u0002\b\n\u0018\u0000 K2\u00020\u0001:\u0004>LADB\u0011\u0012\b\u0010\u0003\u001a\u0004\u0018\u00010\u0002¢\u0006\u0004\b\u0004\u0010\u0005J+\u0010\r\u001a\u00020\f2\u0006\u0010\u0007\u001a\u00020\u00062\b\u0010\t\u001a\u0004\u0018\u00010\b2\b\u0010\u000b\u001a\u0004\u0018\u00010\nH\u0002¢\u0006\u0004\b\r\u0010\u000eJ/\u0010\u0012\u001a\u00020\f2\n\u0010\u0011\u001a\u00060\u000fj\u0002`\u00102\b\u0010\t\u001a\u0004\u0018\u00010\b2\b\u0010\u000b\u001a\u0004\u0018\u00010\nH\u0002¢\u0006\u0004\b\u0012\u0010\u0013J+\u0010\u0015\u001a\u00020\f2\u0006\u0010\u0014\u001a\u00020\n2\b\u0010\t\u001a\u0004\u0018\u00010\b2\b\u0010\u000b\u001a\u0004\u0018\u00010\nH\u0002¢\u0006\u0004\b\u0015\u0010\u0016J\u0019\u0010\u001a\u001a\u0004\u0018\u00010\u00192\u0006\u0010\u0018\u001a\u00020\u0017H\u0002¢\u0006\u0004\b\u001a\u0010\u001bJ\u0019\u0010\u001d\u001a\u0004\u0018\u00010\u00192\u0006\u0010\u001c\u001a\u00020\u0019H\u0002¢\u0006\u0004\b\u001d\u0010\u001eJ\u0017\u0010!\u001a\u00020 2\u0006\u0010\u001f\u001a\u00020\u0019H\u0002¢\u0006\u0004\b!\u0010\"J\u001f\u0010#\u001a\u00020\f2\u0006\u0010\u0018\u001a\u00020\u00172\u0006\u0010\u0014\u001a\u00020\nH\u0002¢\u0006\u0004\b#\u0010$J\u001f\u0010(\u001a\u00020\f2\u0006\u0010&\u001a\u00020%2\u0006\u0010'\u001a\u00020\nH\u0002¢\u0006\u0004\b(\u0010)J\u0015\u0010*\u001a\u00020\f2\u0006\u0010\u0003\u001a\u00020\u0002¢\u0006\u0004\b*\u0010\u0005J+\u0010.\u001a\u00020\f2\u0006\u0010+\u001a\u00020\n2\b\u0010\t\u001a\u0004\u0018\u00010\b2\n\b\u0002\u0010-\u001a\u0004\u0018\u00010,¢\u0006\u0004\b.\u0010/J3\u00103\u001a\n\u0012\u0004\u0012\u00020\f\u0018\u0001022\u0006\u00101\u001a\u0002002\b\u0010\t\u001a\u0004\u0018\u00010\b2\n\b\u0002\u0010-\u001a\u0004\u0018\u00010,¢\u0006\u0004\b3\u00104J5\u00105\u001a\u00020\f2\u0006\u0010\u0014\u001a\u00020\n2\b\u0010\t\u001a\u0004\u0018\u00010\b2\b\u0010-\u001a\u0004\u0018\u00010,2\n\b\u0002\u0010\u000b\u001a\u0004\u0018\u00010\n¢\u0006\u0004\b5\u00106JI\u00108\u001a\u00020\f2\u0006\u0010\u0018\u001a\u00020\u00172\u0006\u0010\u0014\u001a\u00020\n2\b\u0010\t\u001a\u0004\u0018\u00010\b2\b\b\u0002\u00107\u001a\u00020 2\n\b\u0002\u0010-\u001a\u0004\u0018\u00010,2\n\b\u0002\u0010\u000b\u001a\u0004\u0018\u00010\n¢\u0006\u0004\b8\u00109R\u0018\u0010<\u001a\u0004\u0018\u00010\u00028\u0002@\u0002X\u0082\u000e¢\u0006\u0006\n\u0004\b:\u0010;R\u0016\u0010@\u001a\u00020=8\u0002@\u0002X\u0082\u000e¢\u0006\u0006\n\u0004\b>\u0010?R\u0016\u0010B\u001a\u00020=8\u0002@\u0002X\u0082\u000e¢\u0006\u0006\n\u0004\bA\u0010?R\"\u0010J\u001a\u00020C8\u0006@\u0006X\u0086\u000e¢\u0006\u0012\n\u0004\bD\u0010E\u001a\u0004\bF\u0010G\"\u0004\bH\u0010I¨\u0006M"}, d2 = {"Lcom/opensource/svgaplayer/SVGAParser;", "", "Landroid/content/Context;", "context", "<init>", "(Landroid/content/Context;)V", "Lcom/opensource/svgaplayer/SVGAVideoEntity;", "videoItem", "Lcom/opensource/svgaplayer/SVGAParser$c;", "callback", "", "alias", "", "y", "(Lcom/opensource/svgaplayer/SVGAVideoEntity;Lcom/opensource/svgaplayer/SVGAParser$c;Ljava/lang/String;)V", "Ljava/lang/Exception;", "Lkotlin/Exception;", "e", "z", "(Ljava/lang/Exception;Lcom/opensource/svgaplayer/SVGAParser$c;Ljava/lang/String;)V", "cacheKey", "p", "(Ljava/lang/String;Lcom/opensource/svgaplayer/SVGAParser$c;Ljava/lang/String;)V", "Ljava/io/InputStream;", "inputStream", "", "B", "(Ljava/io/InputStream;)[B", "byteArray", "w", "([B)[B", "bytes", "", "A", "([B)Z", "C", "(Ljava/io/InputStream;Ljava/lang/String;)V", "Ljava/io/File;", "outputFile", "dstDirPath", "v", "(Ljava/io/File;Ljava/lang/String;)V", "x", "name", "Lcom/opensource/svgaplayer/SVGAParser$d;", "playCallback", "n", "(Ljava/lang/String;Lcom/opensource/svgaplayer/SVGAParser$c;Lcom/opensource/svgaplayer/SVGAParser$d;)V", "Ljava/net/URL;", SobotProgress.URL, "Lkotlin/Function0;", "t", "(Ljava/net/URL;Lcom/opensource/svgaplayer/SVGAParser$c;Lcom/opensource/svgaplayer/SVGAParser$d;)Lkotlin/jvm/functions/Function0;", "s", "(Ljava/lang/String;Lcom/opensource/svgaplayer/SVGAParser$c;Lcom/opensource/svgaplayer/SVGAParser$d;Ljava/lang/String;)V", "closeInputStream", "q", "(Ljava/io/InputStream;Ljava/lang/String;Lcom/opensource/svgaplayer/SVGAParser$c;ZLcom/opensource/svgaplayer/SVGAParser$d;Ljava/lang/String;)V", "a", "Landroid/content/Context;", "mContext", "", "b", "I", "mFrameWidth", "c", "mFrameHeight", "Lcom/opensource/svgaplayer/SVGAParser$FileDownloader;", "d", "Lcom/opensource/svgaplayer/SVGAParser$FileDownloader;", "getFileDownloader", "()Lcom/opensource/svgaplayer/SVGAParser$FileDownloader;", "setFileDownloader", "(Lcom/opensource/svgaplayer/SVGAParser$FileDownloader;)V", "fileDownloader", "h", "FileDownloader", "com.opensource.svgaplayer"}, k = 1, mv = {1, 4, 0})
public final class SVGAParser {

    /* JADX INFO: renamed from: a, reason: from kotlin metadata */
    private Context mContext;

    /* JADX INFO: renamed from: b, reason: from kotlin metadata */
    private volatile int mFrameWidth;

    /* JADX INFO: renamed from: c, reason: from kotlin metadata */
    private volatile int mFrameHeight;

    /* JADX INFO: renamed from: d, reason: from kotlin metadata */
    private FileDownloader fileDownloader;

    /* JADX INFO: renamed from: h, reason: from kotlin metadata */
    public static final Companion INSTANCE = new Companion(null);
    private static final AtomicInteger e = new AtomicInteger(0);
    private static SVGAParser f = new SVGAParser(null);
    private static ExecutorService g = Executors.newCachedThreadPool(a.a);

    @Metadata(d1 = {"\u0000:\n\u0002\u0018\u0002\n\u0002\u0010\u0000\n\u0002\b\u0002\n\u0002\u0018\u0002\n\u0000\n\u0002\u0018\u0002\n\u0002\u0018\u0002\n\u0002\u0010\u0002\n\u0000\n\u0002\u0018\u0002\n\u0002\u0018\u0002\n\u0000\n\u0002\u0018\u0002\n\u0002\b\u0002\n\u0002\u0010\u000b\n\u0002\b\u0007\b\u0016\u0018\u00002\u00020\u0001B\u0007¢\u0006\u0004\b\u0002\u0010\u0003JI\u0010\u000e\u001a\b\u0012\u0004\u0012\u00020\b0\r2\u0006\u0010\u0005\u001a\u00020\u00042\u0012\u0010\t\u001a\u000e\u0012\u0004\u0012\u00020\u0007\u0012\u0004\u0012\u00020\b0\u00062\u0016\u0010\f\u001a\u0012\u0012\b\u0012\u00060\nj\u0002`\u000b\u0012\u0004\u0012\u00020\b0\u0006H\u0016¢\u0006\u0004\b\u000e\u0010\u000fR\"\u0010\u0016\u001a\u00020\u00108\u0006@\u0006X\u0086\u000e¢\u0006\u0012\n\u0004\b\u0011\u0010\u0012\u001a\u0004\b\u0011\u0010\u0013\"\u0004\b\u0014\u0010\u0015¨\u0006\u0017"}, d2 = {"Lcom/opensource/svgaplayer/SVGAParser$FileDownloader;", "", "<init>", "()V", "Ljava/net/URL;", SobotProgress.URL, "Lkotlin/Function1;", "Ljava/io/InputStream;", "", "complete", "Ljava/lang/Exception;", "Lkotlin/Exception;", "failure", "Lkotlin/Function0;", "b", "(Ljava/net/URL;Lkotlin/jvm/functions/Function1;Lkotlin/jvm/functions/Function1;)Lkotlin/jvm/functions/Function0;", "", "a", "Z", "()Z", "setNoCache", "(Z)V", "noCache", "com.opensource.svgaplayer"}, k = 1, mv = {1, 4, 0})
    public static class FileDownloader {

        /* JADX INFO: renamed from: a, reason: from kotlin metadata */
        private boolean noCache;

        @Metadata(bv = {1, 0, 3}, d1 = {"\u0000\b\n\u0000\n\u0002\u0010\u0002\n\u0000\u0010\u0000\u001a\u00020\u0001H\n¢\u0006\u0002\b\u0002"}, d2 = {"<anonymous>", "", "run"}, k = 3, mv = {1, 1, 15})
        static final class a implements Runnable {
            final /* synthetic */ URL b;
            final /* synthetic */ Ref.BooleanRef c;
            final /* synthetic */ Function1 d;
            final /* synthetic */ Function1 e;

            a(URL url, Ref.BooleanRef booleanRef, Function1 function1, Function1 function2) {
                this.b = url;
                this.c = booleanRef;
                this.d = function1;
                this.e = function2;
            }

            @Override // java.lang.Runnable
            public final void run() {
                try {
                    lr5 lr5Var = lr5.a;
                    lr5Var.e("SVGAParser", "================ svga file download start ================");
                    if (HttpResponseCache.getInstalled() == null && !FileDownloader.this.getNoCache()) {
                        lr5Var.b("SVGAParser", "SVGAParser can not handle cache before install HttpResponseCache. see https://github.com/yyued/SVGAPlayer-Android#cache");
                        lr5Var.b("SVGAParser", "在配置 HttpResponseCache 前 SVGAParser 无法缓存. 查看 https://github.com/yyued/SVGAPlayer-Android#cache ");
                    }
                    URLConnection uRLConnectionOpenConnection = this.b.openConnection();
                    if (!(uRLConnectionOpenConnection instanceof HttpURLConnection)) {
                        uRLConnectionOpenConnection = null;
                    }
                    HttpURLConnection httpURLConnection = (HttpURLConnection) uRLConnectionOpenConnection;
                    if (httpURLConnection != null) {
                        httpURLConnection.setConnectTimeout(20000);
                        httpURLConnection.setRequestMethod("GET");
                        httpURLConnection.setRequestProperty("Connection", "close");
                        httpURLConnection.connect();
                        InputStream inputStream = httpURLConnection.getInputStream();
                        try {
                            ByteArrayOutputStream byteArrayOutputStream = new ByteArrayOutputStream();
                            try {
                                byte[] bArr = new byte[4096];
                                while (true) {
                                    if (this.c.element) {
                                        lr5.a.f("SVGAParser", "================ svga file download canceled ================");
                                        break;
                                    }
                                    int i = inputStream.read(bArr, 0, 4096);
                                    if (i == -1) {
                                        break;
                                    } else {
                                        byteArrayOutputStream.write(bArr, 0, i);
                                    }
                                }
                                if (this.c.element) {
                                    lr5.a.f("SVGAParser", "================ svga file download canceled ================");
                                    hn1.a(byteArrayOutputStream, (Throwable) null);
                                    hn1.a(inputStream, (Throwable) null);
                                    return;
                                }
                                ByteArrayInputStream byteArrayInputStream = new ByteArrayInputStream(byteArrayOutputStream.toByteArray());
                                try {
                                    lr5.a.e("SVGAParser", "================ svga file download complete ================");
                                    this.d.invoke(byteArrayInputStream);
                                    Unit unit = Unit.a;
                                    hn1.a(byteArrayInputStream, (Throwable) null);
                                    hn1.a(byteArrayOutputStream, (Throwable) null);
                                    hn1.a(inputStream, (Throwable) null);
                                    return;
                                } catch (Throwable th) {
                                    try {
                                        throw th;
                                    } catch (Throwable th2) {
                                        hn1.a(byteArrayInputStream, th);
                                        throw th2;
                                    }
                                }
                            } catch (Throwable th3) {
                                try {
                                    throw th3;
                                } catch (Throwable th4) {
                                    hn1.a(byteArrayOutputStream, th3);
                                    throw th4;
                                }
                            }
                        } catch (Throwable th5) {
                            throw th5;
                        }
                        try {
                            throw th5;
                        } catch (Throwable th6) {
                            hn1.a(inputStream, th5);
                            throw th6;
                        }
                    }
                } catch (Exception e) {
                    lr5 lr5Var2 = lr5.a;
                    lr5Var2.b("SVGAParser", "================ svga file download fail ================");
                    lr5Var2.b("SVGAParser", "error: " + e.getMessage());
                    e.printStackTrace();
                    this.e.invoke(e);
                }
            }
        }

        /* JADX INFO: renamed from: a, reason: from getter */
        public final boolean getNoCache() {
            return this.noCache;
        }

        public Function0 b(URL url, Function1 complete, Function1 failure) {
            url.getClass();
            complete.getClass();
            failure.getClass();
            final Ref.BooleanRef booleanRef = new Ref.BooleanRef();
            booleanRef.element = false;
            Function0<Unit> function0 = new Function0<Unit>() { // from class: com.opensource.svgaplayer.SVGAParser$FileDownloader$resume$cancelBlock$1
                /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
                {
                    super(0);
                }

                public /* bridge */ /* synthetic */ Object invoke() {
                    m43invoke();
                    return Unit.a;
                }

                /* JADX INFO: renamed from: invoke, reason: collision with other method in class */
                public final void m43invoke() {
                    booleanRef.element = true;
                }
            };
            SVGAParser.INSTANCE.a().execute(new a(url, booleanRef, complete, failure));
            return function0;
        }
    }

    @Metadata(bv = {1, 0, 3}, d1 = {"\u0000\u0010\n\u0000\n\u0002\u0018\u0002\n\u0000\n\u0002\u0018\u0002\n\u0002\b\u0002\u0010\u0000\u001a\u00020\u00012\u000e\u0010\u0002\u001a\n \u0004*\u0004\u0018\u00010\u00030\u0003H\n¢\u0006\u0002\b\u0005"}, d2 = {"<anonymous>", "Ljava/lang/Thread;", "r", "Ljava/lang/Runnable;", "kotlin.jvm.PlatformType", "newThread"}, k = 3, mv = {1, 1, 15})
    static final class a implements ThreadFactory {
        public static final a a = new a();

        a() {
        }

        @Override // java.util.concurrent.ThreadFactory
        public final Thread newThread(Runnable runnable) {
            return new Thread(runnable, "SVGAParser-Thread-" + SVGAParser.e.getAndIncrement());
        }
    }

    @Metadata(d1 = {"\u0000\u0016\n\u0002\u0018\u0002\n\u0002\u0010\u0000\n\u0002\u0018\u0002\n\u0000\n\u0002\u0010\u0002\n\u0002\b\u0005\bf\u0018\u00002\u00020\u0001J\u0017\u0010\u0005\u001a\u00020\u00042\u0006\u0010\u0003\u001a\u00020\u0002H&¢\u0006\u0004\b\u0005\u0010\u0006J\u000f\u0010\u0007\u001a\u00020\u0004H&¢\u0006\u0004\b\u0007\u0010\b¨\u0006\t"}, d2 = {"Lcom/opensource/svgaplayer/SVGAParser$c;", "", "Lcom/opensource/svgaplayer/SVGAVideoEntity;", "videoItem", "", "a", "(Lcom/opensource/svgaplayer/SVGAVideoEntity;)V", "onError", "()V", "com.opensource.svgaplayer"}, k = 1, mv = {1, 4, 0})
    public interface c {
        void a(SVGAVideoEntity videoItem);

        void onError();
    }

    @Metadata(d1 = {"\u0000\u001a\n\u0002\u0018\u0002\n\u0002\u0010\u0000\n\u0002\u0010 \n\u0002\u0018\u0002\n\u0000\n\u0002\u0010\u0002\n\u0002\b\u0003\bf\u0018\u00002\u00020\u0001J\u001d\u0010\u0006\u001a\u00020\u00052\f\u0010\u0004\u001a\b\u0012\u0004\u0012\u00020\u00030\u0002H&¢\u0006\u0004\b\u0006\u0010\u0007¨\u0006\b"}, d2 = {"Lcom/opensource/svgaplayer/SVGAParser$d;", "", "", "Ljava/io/File;", "file", "", "a", "(Ljava/util/List;)V", "com.opensource.svgaplayer"}, k = 1, mv = {1, 4, 0})
    public interface d {
        void a(List file);
    }

    @Metadata(bv = {1, 0, 3}, d1 = {"\u0000\b\n\u0000\n\u0002\u0010\u0002\n\u0000\u0010\u0000\u001a\u00020\u0001H\n¢\u0006\u0002\b\u0002"}, d2 = {"<anonymous>", "", "run"}, k = 3, mv = {1, 1, 15})
    static final class e implements Runnable {
        final /* synthetic */ String b;
        final /* synthetic */ c c;
        final /* synthetic */ d d;

        e(String str, c cVar, d dVar) {
            this.b = str;
            this.c = cVar;
            this.d = dVar;
        }

        @Override // java.lang.Runnable
        public final void run() {
            AssetManager assets;
            InputStream inputStreamOpen;
            try {
                Context context = SVGAParser.this.mContext;
                if (context == null || (assets = context.getAssets()) == null || (inputStreamOpen = assets.open(this.b)) == null) {
                    return;
                }
                SVGAParser.this.q(inputStreamOpen, SVGACache.c.c("file:///assets/" + this.b), this.c, true, this.d, this.b);
            } catch (Exception e) {
                SVGAParser.this.z(e, this.c, this.b);
            }
        }
    }

    @Metadata(bv = {1, 0, 3}, d1 = {"\u0000\b\n\u0000\n\u0002\u0010\u0002\n\u0000\u0010\u0000\u001a\u00020\u0001H\n¢\u0006\u0002\b\u0002"}, d2 = {"<anonymous>", "", "run"}, k = 3, mv = {1, 1, 15})
    static final class f implements Runnable {
        final /* synthetic */ String b;
        final /* synthetic */ c c;
        final /* synthetic */ String d;
        final /* synthetic */ d e;

        f(String str, c cVar, String str2, d dVar) {
            this.b = str;
            this.c = cVar;
            this.d = str2;
            this.e = dVar;
        }

        @Override // java.lang.Runnable
        public final void run() {
            boolean zI = SVGACache.c.i();
            SVGAParser sVGAParser = SVGAParser.this;
            if (zI) {
                sVGAParser.p(this.b, this.c, this.d);
            } else {
                sVGAParser.s(this.b, this.c, this.e, this.d);
            }
        }
    }

    @Metadata(bv = {1, 0, 3}, d1 = {"\u0000\b\n\u0000\n\u0002\u0010\u0002\n\u0000\u0010\u0000\u001a\u00020\u0001H\n¢\u0006\u0002\b\u0002"}, d2 = {"<anonymous>", "", "run"}, k = 3, mv = {1, 1, 15})
    static final class g implements Runnable {
        final /* synthetic */ String a;
        final /* synthetic */ c b;
        final /* synthetic */ SVGAVideoEntity c;

        g(String str, c cVar, SVGAVideoEntity sVGAVideoEntity) {
            this.a = str;
            this.b = cVar;
            this.c = sVGAVideoEntity;
        }

        @Override // java.lang.Runnable
        public final void run() {
            lr5.a.e("SVGAParser", "================ " + this.a + " parser complete ================");
            c cVar = this.b;
            if (cVar != null) {
                cVar.a(this.c);
            }
        }
    }

    @Metadata(bv = {1, 0, 3}, d1 = {"\u0000\b\n\u0000\n\u0002\u0010\u0002\n\u0000\u0010\u0000\u001a\u00020\u0001H\n¢\u0006\u0002\b\u0002"}, d2 = {"<anonymous>", "", "run"}, k = 3, mv = {1, 1, 15})
    static final class h implements Runnable {
        final /* synthetic */ c a;

        h(c cVar) {
            this.a = cVar;
        }

        @Override // java.lang.Runnable
        public final void run() {
            c cVar = this.a;
            if (cVar != null) {
                cVar.onError();
            }
        }
    }

    public SVGAParser(Context context) {
        this.mContext = context != null ? context.getApplicationContext() : null;
        SVGACache.c.k(context);
        this.fileDownloader = new FileDownloader();
    }

    /* JADX INFO: Access modifiers changed from: private */
    public final boolean A(byte[] bytes) {
        return bytes.length > 4 && bytes[0] == 80 && bytes[1] == 75 && bytes[2] == 3 && bytes[3] == 4;
    }

    /* JADX INFO: Access modifiers changed from: private */
    public final byte[] B(InputStream inputStream) {
        ByteArrayOutputStream byteArrayOutputStream = new ByteArrayOutputStream();
        try {
            byte[] bArr = new byte[2048];
            while (true) {
                int i = inputStream.read(bArr, 0, 2048);
                if (i <= 0) {
                    byte[] byteArray = byteArrayOutputStream.toByteArray();
                    hn1.a(byteArrayOutputStream, (Throwable) null);
                    return byteArray;
                }
                byteArrayOutputStream.write(bArr, 0, i);
            }
        } catch (Throwable th) {
            try {
                throw th;
            } catch (Throwable th2) {
                hn1.a(byteArrayOutputStream, th);
                throw th2;
            }
        }
    }

    /* JADX INFO: Access modifiers changed from: private */
    public final void C(InputStream inputStream, String cacheKey) throws Exception {
        lr5.a.e("SVGAParser", "================ unzip prepare ================");
        File fileB = SVGACache.c.b(cacheKey);
        fileB.mkdirs();
        try {
            BufferedInputStream bufferedInputStream = new BufferedInputStream(inputStream);
            try {
                ZipInputStream zipInputStream = new ZipInputStream(bufferedInputStream);
                while (true) {
                    try {
                        ZipEntry nextEntry = zipInputStream.getNextEntry();
                        if (nextEntry == null) {
                            Unit unit = Unit.a;
                            hn1.a(zipInputStream, (Throwable) null);
                            hn1.a(bufferedInputStream, (Throwable) null);
                            return;
                        }
                        String name = nextEntry.getName();
                        name.getClass();
                        if (!StringsKt.Y(name, "../", false, 2, (Object) null)) {
                            String name2 = nextEntry.getName();
                            name2.getClass();
                            if (!StringsKt.Y(name2, "/", false, 2, (Object) null)) {
                                File file = new File(fileB, nextEntry.getName());
                                String absolutePath = fileB.getAbsolutePath();
                                absolutePath.getClass();
                                v(file, absolutePath);
                                FileOutputStream fileOutputStream = new FileOutputStream(file);
                                try {
                                    byte[] bArr = new byte[2048];
                                    while (true) {
                                        int i = zipInputStream.read(bArr);
                                        if (i <= 0) {
                                            break;
                                        } else {
                                            fileOutputStream.write(bArr, 0, i);
                                        }
                                    }
                                    Unit unit2 = Unit.a;
                                    hn1.a(fileOutputStream, (Throwable) null);
                                    lr5.a.b("SVGAParser", "================ unzip complete ================");
                                    zipInputStream.closeEntry();
                                } catch (Throwable th) {
                                    try {
                                        throw th;
                                    } catch (Throwable th2) {
                                        hn1.a(fileOutputStream, th);
                                        throw th2;
                                    }
                                }
                            }
                        }
                    } catch (Throwable th3) {
                        try {
                            throw th3;
                        } catch (Throwable th4) {
                            hn1.a(zipInputStream, th3);
                            throw th4;
                        }
                    }
                    try {
                        throw th;
                    } catch (Throwable th5) {
                        hn1.a(bufferedInputStream, th);
                        throw th5;
                    }
                }
            } catch (Throwable th6) {
                throw th6;
            }
        } catch (Exception e2) {
            lr5 lr5Var = lr5.a;
            lr5Var.b("SVGAParser", "================ unzip error ================");
            lr5Var.c("SVGAParser", "error", e2);
            SVGACache sVGACache = SVGACache.c;
            String absolutePath2 = fileB.getAbsolutePath();
            absolutePath2.getClass();
            sVGACache.f(absolutePath2);
            fileB.delete();
            throw e2;
        }
    }

    public static /* synthetic */ void o(SVGAParser sVGAParser, String str, c cVar, d dVar, int i, Object obj) {
        if ((i & 4) != 0) {
            dVar = null;
        }
        sVGAParser.n(str, cVar, dVar);
    }

    /* JADX INFO: Access modifiers changed from: private */
    public final void p(String cacheKey, c callback, String alias) {
        lr5 lr5Var = lr5.a;
        lr5Var.e("SVGAParser", "================ decode " + alias + " from cache ================");
        StringBuilder sb = new StringBuilder("decodeFromCacheKey called with cacheKey : ");
        sb.append(cacheKey);
        lr5Var.a("SVGAParser", sb.toString());
        if (this.mContext == null) {
            lr5Var.b("SVGAParser", "在配置 SVGAParser context 前, 无法解析 SVGA 文件。");
            return;
        }
        try {
            File fileB = SVGACache.c.b(cacheKey);
            File file = new File(fileB, "movie.binary");
            if (!file.isFile()) {
                file = null;
            }
            if (file != null) {
                try {
                    lr5Var.e("SVGAParser", "binary change to entity");
                    FileInputStream fileInputStream = new FileInputStream(file);
                    try {
                        lr5Var.e("SVGAParser", "binary change to entity success");
                        MovieEntity movieEntityDecode = MovieEntity.ADAPTER.decode(fileInputStream);
                        movieEntityDecode.getClass();
                        y(new SVGAVideoEntity(movieEntityDecode, fileB, this.mFrameWidth, this.mFrameHeight), callback, alias);
                        Unit unit = Unit.a;
                        hn1.a(fileInputStream, (Throwable) null);
                    } catch (Throwable th) {
                        try {
                            throw th;
                        } catch (Throwable th2) {
                            hn1.a(fileInputStream, th);
                            throw th2;
                        }
                    }
                } catch (Exception e2) {
                    lr5.a.c("SVGAParser", "binary change to entity fail", e2);
                    fileB.delete();
                    file.delete();
                    throw e2;
                }
            }
            File file2 = new File(fileB, "movie.spec");
            if (!file2.isFile()) {
                file2 = null;
            }
            if (file2 != null) {
                try {
                    lr5Var.e("SVGAParser", "spec change to entity");
                    FileInputStream fileInputStream2 = new FileInputStream(file2);
                    try {
                        ByteArrayOutputStream byteArrayOutputStream = new ByteArrayOutputStream();
                        try {
                            byte[] bArr = new byte[2048];
                            while (true) {
                                int i = fileInputStream2.read(bArr, 0, 2048);
                                if (i == -1) {
                                    JSONObject jSONObject = new JSONObject(byteArrayOutputStream.toString());
                                    lr5.a.e("SVGAParser", "spec change to entity success");
                                    y(new SVGAVideoEntity(jSONObject, fileB, this.mFrameWidth, this.mFrameHeight), callback, alias);
                                    Unit unit2 = Unit.a;
                                    hn1.a(byteArrayOutputStream, (Throwable) null);
                                    hn1.a(fileInputStream2, (Throwable) null);
                                    return;
                                }
                                byteArrayOutputStream.write(bArr, 0, i);
                                try {
                                    throw th;
                                } catch (Throwable th3) {
                                    hn1.a(fileInputStream2, th);
                                    throw th3;
                                }
                            }
                        } catch (Throwable th4) {
                            try {
                                throw th4;
                            } catch (Throwable th5) {
                                hn1.a(byteArrayOutputStream, th4);
                                throw th5;
                            }
                        }
                    } catch (Throwable th6) {
                        throw th6;
                    }
                } catch (Exception e3) {
                    lr5.a.c("SVGAParser", alias + " movie.spec change to entity fail", e3);
                    fileB.delete();
                    file2.delete();
                    throw e3;
                }
            }
        } catch (Exception e4) {
            z(e4, callback, alias);
        }
    }

    public static /* synthetic */ void r(SVGAParser sVGAParser, InputStream inputStream, String str, c cVar, boolean z, d dVar, String str2, int i, Object obj) {
        if ((i & 8) != 0) {
            z = false;
        }
        sVGAParser.q(inputStream, str, cVar, z, (i & 16) != 0 ? null : dVar, (i & 32) != 0 ? null : str2);
    }

    public static /* synthetic */ Function0 u(SVGAParser sVGAParser, URL url, c cVar, d dVar, int i, Object obj) {
        if ((i & 4) != 0) {
            dVar = null;
        }
        return sVGAParser.t(url, cVar, dVar);
    }

    private final void v(File outputFile, String dstDirPath) throws IOException {
        String canonicalPath = new File(dstDirPath).getCanonicalPath();
        String canonicalPath2 = outputFile.getCanonicalPath();
        canonicalPath2.getClass();
        canonicalPath.getClass();
        if (StringsKt.S(canonicalPath2, canonicalPath, false, 2, (Object) null)) {
            return;
        }
        wjc.a("Found Zip Path Traversal Vulnerability with ", canonicalPath);
    }

    /* JADX INFO: Access modifiers changed from: private */
    public final byte[] w(byte[] byteArray) {
        Inflater inflater = new Inflater();
        inflater.setInput(byteArray, 0, byteArray.length);
        byte[] bArr = new byte[2048];
        ByteArrayOutputStream byteArrayOutputStream = new ByteArrayOutputStream();
        while (true) {
            try {
                int iInflate = inflater.inflate(bArr, 0, 2048);
                if (iInflate <= 0) {
                    inflater.end();
                    byte[] byteArray2 = byteArrayOutputStream.toByteArray();
                    hn1.a(byteArrayOutputStream, (Throwable) null);
                    return byteArray2;
                }
                byteArrayOutputStream.write(bArr, 0, iInflate);
            } catch (Throwable th) {
                try {
                    throw th;
                } catch (Throwable th2) {
                    hn1.a(byteArrayOutputStream, th);
                    throw th2;
                }
            }
        }
    }

    /* JADX INFO: Access modifiers changed from: private */
    public final void y(SVGAVideoEntity videoItem, c callback, String alias) {
        new Handler(Looper.getMainLooper()).post(new g(alias, callback, videoItem));
    }

    /* JADX INFO: Access modifiers changed from: private */
    public final void z(Exception e2, c callback, String alias) {
        e2.printStackTrace();
        lr5 lr5Var = lr5.a;
        lr5Var.b("SVGAParser", "================ " + alias + " parser error ================");
        lr5Var.c("SVGAParser", alias + " parse error", e2);
        new Handler(Looper.getMainLooper()).post(new h(callback));
    }

    public final void n(String name, c callback, d playCallback) {
        name.getClass();
        if (this.mContext == null) {
            lr5.a.b("SVGAParser", "在配置 SVGAParser context 前, 无法解析 SVGA 文件。");
            return;
        }
        lr5.a.e("SVGAParser", "================ decode " + name + " from assets ================");
        g.execute(new e(name, callback, playCallback));
    }

    public final void q(InputStream inputStream, String cacheKey, c callback, boolean closeInputStream, d playCallback, String alias) {
        inputStream.getClass();
        cacheKey.getClass();
        if (this.mContext == null) {
            lr5.a.b("SVGAParser", "在配置 SVGAParser context 前, 无法解析 SVGA 文件。");
            return;
        }
        lr5.a.e("SVGAParser", "================ decode " + alias + " from input stream ================");
        g.execute(new SVGAParser$decodeFromInputStream$1(this, inputStream, cacheKey, callback, alias, playCallback, closeInputStream));
    }

    public final void s(String cacheKey, c callback, d playCallback, String alias) {
        cacheKey.getClass();
        g.execute(new SVGAParser$decodeFromSVGAFileCacheKey$1(this, alias, cacheKey, callback, playCallback));
    }

    public final Function0 t(final URL url, final c callback, final d playCallback) {
        url.getClass();
        if (this.mContext == null) {
            lr5.a.b("SVGAParser", "在配置 SVGAParser context 前, 无法解析 SVGA 文件。");
            return null;
        }
        final String string = url.toString();
        string.getClass();
        lr5 lr5Var = lr5.a;
        lr5Var.e("SVGAParser", "================ decode from url: " + string + " ================");
        SVGACache sVGACache = SVGACache.c;
        final String strD = sVGACache.d(url);
        if (!sVGACache.h(strD)) {
            lr5Var.e("SVGAParser", "no cached, prepare to download");
            return this.fileDownloader.b(url, new Function1<InputStream, Unit>() { // from class: com.opensource.svgaplayer.SVGAParser$decodeFromURL$2
                /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
                {
                    super(1);
                }

                public final void invoke(InputStream inputStream) {
                    inputStream.getClass();
                    this.this$0.q(inputStream, strD, callback, false, playCallback, string);
                }

                public /* bridge */ /* synthetic */ Object invoke(Object obj) {
                    invoke((InputStream) obj);
                    return Unit.a;
                }
            }, new Function1<Exception, Unit>() { // from class: com.opensource.svgaplayer.SVGAParser$decodeFromURL$3
                /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
                {
                    super(1);
                }

                public final void invoke(Exception exc) {
                    exc.getClass();
                    lr5.a.b("SVGAParser", "================ svga file: " + url + " download fail ================");
                    this.this$0.z(exc, callback, string);
                }

                public /* bridge */ /* synthetic */ Object invoke(Object obj) {
                    invoke((Exception) obj);
                    return Unit.a;
                }
            });
        }
        lr5Var.e("SVGAParser", "this url cached");
        g.execute(new f(strD, callback, string, playCallback));
        return null;
    }

    public final void x(Context context) {
        context.getClass();
        Context applicationContext = context.getApplicationContext();
        this.mContext = applicationContext;
        SVGACache.c.k(applicationContext);
    }

    /* JADX INFO: renamed from: com.opensource.svgaplayer.SVGAParser$b, reason: from kotlin metadata */
    @Metadata(d1 = {"\u0000,\n\u0002\u0018\u0002\n\u0002\u0010\u0000\n\u0002\b\u0002\n\u0002\u0018\u0002\n\u0002\b\u0002\n\u0002\u0018\u0002\n\u0002\b\u0007\n\u0002\u0010\u000e\n\u0002\b\u0004\n\u0002\u0018\u0002\n\u0002\b\u0003\b\u0086\u0003\u0018\u00002\u00020\u0001B\t\b\u0002¢\u0006\u0004\b\u0002\u0010\u0003J\r\u0010\u0005\u001a\u00020\u0004¢\u0006\u0004\b\u0005\u0010\u0006R*\u0010\t\u001a\n \b*\u0004\u0018\u00010\u00070\u00078\u0000@\u0000X\u0080\u000e¢\u0006\u0012\n\u0004\b\t\u0010\n\u001a\u0004\b\u000b\u0010\f\"\u0004\b\r\u0010\u000eR\u0014\u0010\u0010\u001a\u00020\u000f8\u0002X\u0082T¢\u0006\u0006\n\u0004\b\u0010\u0010\u0011R\u0016\u0010\u0012\u001a\u00020\u00048\u0002@\u0002X\u0082\u000e¢\u0006\u0006\n\u0004\b\u0012\u0010\u0013R\u0014\u0010\u0015\u001a\u00020\u00148\u0002X\u0082\u0004¢\u0006\u0006\n\u0004\b\u0015\u0010\u0016¨\u0006\u0017"}, d2 = {"Lcom/opensource/svgaplayer/SVGAParser$b;", "", "<init>", "()V", "Lcom/opensource/svgaplayer/SVGAParser;", "b", "()Lcom/opensource/svgaplayer/SVGAParser;", "Ljava/util/concurrent/ExecutorService;", "kotlin.jvm.PlatformType", "threadPoolExecutor", "Ljava/util/concurrent/ExecutorService;", "a", "()Ljava/util/concurrent/ExecutorService;", "setThreadPoolExecutor$com_opensource_svgaplayer", "(Ljava/util/concurrent/ExecutorService;)V", "", "TAG", "Ljava/lang/String;", "mShareParser", "Lcom/opensource/svgaplayer/SVGAParser;", "Ljava/util/concurrent/atomic/AtomicInteger;", "threadNum", "Ljava/util/concurrent/atomic/AtomicInteger;", "com.opensource.svgaplayer"}, k = 1, mv = {1, 4, 0})
    public static final class Companion {
        private Companion() {
        }

        public final ExecutorService a() {
            return SVGAParser.g;
        }

        public final SVGAParser b() {
            return SVGAParser.f;
        }

        public /* synthetic */ Companion(DefaultConstructorMarker defaultConstructorMarker) {
            this();
        }
    }
}
