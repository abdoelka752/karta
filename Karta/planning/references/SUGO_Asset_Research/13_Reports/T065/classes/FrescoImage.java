package com.common.base.image.loader.fresco;

import com.common.base.image.loader.fresco.FrescoImage;
import com.common.base.image.loader.options.ImageSourceType;
import com.common.base.sys.app.AppInfoUtils;
import defpackage.ie2;
import defpackage.j49;
import defpackage.km;
import defpackage.mg3;
import defpackage.wq;
import java.io.Serializable;
import kotlin.Unit;
import kotlin.jvm.functions.Function0;
import libx.android.image.fresco.listener.FrescoImageLoaderListener;
import libx.android.image.fresco.options.DisplayImageOptions;
import libx.android.image.fresco.widget.ImageFetcher;

/* JADX INFO: loaded from: C:\Users\TAWAB\Documents\Devs\Lego\SUGO_Asset_Research\tools\reference-dex\classes3.dex */
public class FrescoImage implements Serializable {
    private final String defaultUri;
    private final DisplayImageOptions.Builder displayOptionsBuilder;
    private final FrescoImageLoaderListener frescoImageLoaderListener;
    private final ImageFetcher imageFetcher;
    private final String uri;

    private FrescoImage(a aVar) {
        this.uri = aVar.a;
        this.defaultUri = aVar.b;
        this.displayOptionsBuilder = aVar.d;
        this.imageFetcher = aVar.e;
        this.frescoImageLoaderListener = aVar.f;
    }

    public static boolean isValid(FrescoImage frescoImage) {
        return z1c.c(new Object[]{frescoImage}) && z1c.c(new Object[]{frescoImage.imageFetcher}) && z1c.j(frescoImage.getUri());
    }

    public DisplayImageOptions.Builder getDisplayOptionsBuilder() {
        return this.displayOptionsBuilder;
    }

    public FrescoImageLoaderListener getFrescoImageLoaderListener() {
        return this.frescoImageLoaderListener;
    }

    public ImageFetcher getImageFetcher() {
        return this.imageFetcher;
    }

    public String getUri() {
        return z1c.j(this.uri) ? this.uri : this.defaultUri;
    }

    public String toString() {
        return "FrescoImage{uri='" + this.uri + "', defaultUri='" + this.defaultUri + "', displayOptionsBuilder=" + this.displayOptionsBuilder + ", imageFetcher=" + this.imageFetcher + ", frescoImageLoaderListener=" + this.frescoImageLoaderListener + '}';
    }

    public static class a {
        private String a;
        private String b;
        private int c;
        private DisplayImageOptions.Builder d;
        private ImageFetcher e;
        private FrescoImageLoaderListener f;

        public a(ImageFetcher imageFetcher, String str) {
            this.f = new FrescoImageLoaderListener();
            this.e = imageFetcher;
            this.a = str;
            int i = j49.d;
            this.c = i;
            this.b = h(i);
        }

        public static /* synthetic */ Unit a() {
            wq.a.debug("FrescoImage Builder uri is null");
            return Unit.a;
        }

        private static String h(int i) {
            if (z1c.l(i)) {
                i = j49.d;
            }
            return mg3.e(i, AppInfoUtils.getAppContext());
        }

        public FrescoImage g() {
            if (z1c.f(this.a)) {
                ie2.a(wq.a, new Function0() { // from class: yq3
                    public final Object invoke() {
                        return FrescoImage.a.a();
                    }
                });
            }
            return new FrescoImage(this);
        }

        public a i(int i) {
            this.c = i;
            this.b = h(i);
            return this;
        }

        public a j(DisplayImageOptions.Builder builder) {
            this.d = builder;
            return this;
        }

        public a k(FrescoImageLoaderListener frescoImageLoaderListener) {
            this.f = frescoImageLoaderListener;
            return this;
        }

        public a(ImageFetcher imageFetcher, String str, ImageSourceType imageSourceType) {
            this(imageFetcher, km.c(str, imageSourceType));
        }

        public a(ImageFetcher imageFetcher, String str, ImageSourceType imageSourceType, int i, int i2) {
            this(imageFetcher, km.d(str, imageSourceType, i, i2));
        }

        public a(ImageFetcher imageFetcher, String str, int i, int i2) {
            this(imageFetcher, km.b(str, i, i2));
        }
    }
}
