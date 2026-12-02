package com.biz.user.utils;

import android.util.LruCache;
import android.view.ViewGroup;
import android.widget.ImageView;
import android.widget.TextView;
import androidx.media3.extractor.text.ttml.TtmlNode;
import com.common.base.model.Gendar;
import com.voicemaker.main.me.view.WealthView;
import com.voicemaker.protobuf.PbServiceClient;
import com.voicemaker.protobuf.PbServiceUser;
import defpackage.dm9;
import defpackage.ega;
import defpackage.m49;
import defpackage.pp5;
import java.util.Calendar;
import kotlin.Metadata;
import kotlin.jvm.internal.Intrinsics;
import libx.android.common.CommonLog;
import libx.android.image.fresco.widget.LibxFrescoImageView;
import proto.party.PartyCommon;

/* JADX INFO: loaded from: C:\Users\TAWAB\Documents\Devs\Lego\SUGO_Asset_Research\tools\T052-me-analysis\classes2.dex */
@Metadata(d1 = {"\u0000t\n\u0002\u0018\u0002\n\u0002\u0010\u0000\n\u0002\b\u0003\n\u0002\u0010\b\n\u0000\n\u0002\u0018\u0002\n\u0000\n\u0002\u0010\u000e\n\u0000\n\u0002\u0010\t\n\u0002\u0018\u0002\n\u0002\b\u0004\n\u0002\u0018\u0002\n\u0002\b\u0003\n\u0002\u0010\u0002\n\u0000\n\u0002\u0018\u0002\n\u0000\n\u0002\u0010\u000b\n\u0000\n\u0002\u0018\u0002\n\u0002\b\u0002\n\u0002\u0018\u0002\n\u0002\b\u0003\n\u0002\u0018\u0002\n\u0002\b\u0002\n\u0002\u0018\u0002\n\u0002\b\u0002\n\u0002\u0018\u0002\n\u0002\b\u0004\n\u0002\u0018\u0002\n\u0002\b\u0004\bÆ\u0002\u0018\u00002\u00020\u0001B\t\b\u0002¢\u0006\u0004\b\u0002\u0010\u0003J\u0014\u0010\b\u001a\u00020\t2\u0006\u0010\n\u001a\u00020\u000bH\u0007b\u0002\b\fJ\u000e\u0010\r\u001a\u00020\u00052\u0006\u0010\u000e\u001a\u00020\u0005J\u000e\u0010\u000f\u001a\u00020\u00052\u0006\u0010\u0010\u001a\u00020\u0011J\u000e\u0010\u0012\u001a\u00020\u00052\u0006\u0010\u000e\u001a\u00020\u0005J\u0012\u0010\u0013\u001a\u0004\u0018\u00010\t2\u0006\u0010\u000e\u001a\u00020\u0005H\u0002J0\u0010\u0014\u001a\u00020\u00152\u0006\u0010\u0016\u001a\u00020\u00172\u0006\u0010\u000e\u001a\u00020\u00052\b\b\u0002\u0010\u0018\u001a\u00020\u00192\b\b\u0002\u0010\u001a\u001a\u00020\u0019H\u0007b\u0002\b\u001bJ\u000e\u0010\u001c\u001a\u00020\u00152\u0006\u0010\u0016\u001a\u00020\u0017J&\u0010\u001d\u001a\u00020\u00152\u0006\u0010\u0016\u001a\u00020\u001e2\u0006\u0010\u000e\u001a\u00020\u00052\b\b\u0002\u0010\u0018\u001a\u00020\u0019H\u0007b\u0002\b\u001bJ&\u0010\u001f\u001a\u00020\u00152\u0006\u0010\u0016\u001a\u00020\u001e2\u0006\u0010\u000e\u001a\u00020\u00052\b\b\u0002\u0010\u0018\u001a\u00020\u0019H\u0007b\u0002\b\u001bJ&\u0010 \u001a\u00020\u00152\u0006\u0010!\u001a\u00020\"2\u0006\u0010\u000e\u001a\u00020\u00052\b\b\u0002\u0010\u0018\u001a\u00020\u0019H\u0007b\u0002\b\u001bJ \u0010#\u001a\u00020\u00152\u0006\u0010\u0016\u001a\u00020\u00172\u0006\u0010$\u001a\u00020%2\b\b\u0002\u0010\u0018\u001a\u00020\u0019J3\u0010&\u001a\u00020\u00152\b\u0010'\u001a\u0004\u0018\u00010(2\b\u0010)\u001a\u0004\u0018\u00010\u00052\b\b\u0002\u0010*\u001a\u00020\u00192\b\b\u0002\u0010+\u001a\u00020\u0005¢\u0006\u0002\u0010,J$\u0010&\u001a\u00020\u00152\b\u0010'\u001a\u0004\u0018\u00010(2\b\u0010$\u001a\u0004\u0018\u00010-2\b\b\u0002\u0010*\u001a\u00020\u0019J\u0018\u0010.\u001a\u00020\u00152\b\u0010'\u001a\u0004\u0018\u00010(2\u0006\u0010$\u001a\u00020%J\n\u0010/\u001a\u00020\u0019*\u00020\tJ\u000e\u0010\u000f\u001a\u00020\u00052\u0006\u0010\u000e\u001a\u00020\u0005J\u000e\u00100\u001a\u00020\u00052\u0006\u0010\u000e\u001a\u00020\u0005R\u000e\u0010\u0004\u001a\u00020\u0005X\u0082T¢\u0006\u0002\n\u0000R\u001a\u0010\u0006\u001a\u000e\u0012\u0004\u0012\u00020\u0005\u0012\u0004\u0012\u00020\u00050\u0007X\u0082\u0004¢\u0006\u0002\n\u0000¨\u00061"}, d2 = {"Lcom/biz/user/utils/UserInfoUtils;", TtmlNode.ANONYMOUS_REGION_ID, "<init>", "()V", "TailandAge", TtmlNode.ANONYMOUS_REGION_ID, "cache", "Landroid/util/LruCache;", "getAge", TtmlNode.ANONYMOUS_REGION_ID, "birthday", TtmlNode.ANONYMOUS_REGION_ID, "Lkotlin/jvm/JvmStatic;", "getCharmLevelIcon", "level", "getMemberLevelIcon", "info", "Lproto/party/PartyCommon$PTMemberInfo;", "getVipLevelIcon", "getSVipLevelIcon", "setVipLevel", TtmlNode.ANONYMOUS_REGION_ID, "img", "Landroid/widget/ImageView;", "isOfficial", TtmlNode.ANONYMOUS_REGION_ID, "isSelf", "Lkotlin/jvm/JvmOverloads;", "adjustVipIconWidth", "setSVipLevel", "Llibx/android/image/fresco/widget/LibxFrescoImageView;", "setSVipLevelV3", "setWealthLevel", "view", "Lcom/voicemaker/main/me/view/WealthView;", "setCharm2Img", "userInfo", "Lcom/voicemaker/protobuf/PbServiceUser$UserBasicInfo;", "setNobleTextColor", "textView", "Landroid/widget/TextView;", "nobleType", "isBox", "defaultTextColor", "(Landroid/widget/TextView;Ljava/lang/Integer;ZI)V", "Lcom/voicemaker/protobuf/PbServiceClient$MUser;", "setUserName", "isTestA", "getMemberLevelIconGray", "voicemaker-apk:sugo_v2.52.0.2_sugo_GPVoicemakerrelease"}, k = 1, mv = {2, 4, 0}, xi = 48)
public final class UserInfoUtils {
    private static final int TailandAge = 543;
    public static final UserInfoUtils INSTANCE = new UserInfoUtils();
    private static final LruCache<Integer, Integer> cache = new LruCache<>(100);

    private UserInfoUtils() {
    }

    public static final String getAge(long birthday) {
        Calendar calendar = Calendar.getInstance();
        Calendar calendar2 = Calendar.getInstance();
        calendar.setTimeInMillis(birthday);
        int i = calendar.get(1);
        int i2 = calendar2.get(1) - i;
        if (i2 >= TailandAge) {
            i2 -= 543;
            so5.a.d("UserInfoUtils-getAge-year:" + i + ",sliceYear:" + i2 + ",birthday:" + birthday);
        }
        if (i2 < 18) {
            return "18";
        }
        if (i2 > 80) {
            return "80";
        }
        String strValueOf = String.valueOf(i2);
        int i3 = calendar.get(2) + 1;
        int i4 = calendar.get(5);
        int i5 = calendar2.get(2) + 1;
        int i6 = calendar2.get(5);
        if (i3 > i5) {
            return String.valueOf(Integer.parseInt(strValueOf) - 1);
        }
        return (i3 != i5 || i4 <= i6) ? strValueOf : String.valueOf(Integer.parseInt(strValueOf) - 1);
    }

    private final String getSVipLevelIcon(int level) {
        try {
            return ega.a.a(level);
        } catch (Throwable th) {
            CommonLog.INSTANCE.e("safeThrowable", th);
            return null;
        }
    }

    public static /* synthetic */ void setCharm2Img$default(UserInfoUtils userInfoUtils, ImageView imageView, PbServiceUser.UserBasicInfo userBasicInfo, boolean z, int i, Object obj) {
        if ((i & 4) != 0) {
            z = false;
        }
        userInfoUtils.setCharm2Img(imageView, userBasicInfo, z);
    }

    public static /* synthetic */ void setNobleTextColor$default(UserInfoUtils userInfoUtils, TextView textView, Integer num, boolean z, int i, int i2, Object obj) {
        if ((i2 & 4) != 0) {
            z = false;
        }
        if ((i2 & 8) != 0) {
            i = dm9.e(c49.C);
        }
        userInfoUtils.setNobleTextColor(textView, num, z, i);
    }

    public static /* synthetic */ void setSVipLevel$default(UserInfoUtils userInfoUtils, LibxFrescoImageView libxFrescoImageView, int i, boolean z, int i2, Object obj) {
        if ((i2 & 4) != 0) {
            z = false;
        }
        userInfoUtils.setSVipLevel(libxFrescoImageView, i, z);
    }

    public static /* synthetic */ void setSVipLevelV3$default(UserInfoUtils userInfoUtils, LibxFrescoImageView libxFrescoImageView, int i, boolean z, int i2, Object obj) {
        if ((i2 & 4) != 0) {
            z = false;
        }
        userInfoUtils.setSVipLevelV3(libxFrescoImageView, i, z);
    }

    public static /* synthetic */ void setVipLevel$default(UserInfoUtils userInfoUtils, ImageView imageView, int i, boolean z, boolean z2, int i2, Object obj) {
        if ((i2 & 4) != 0) {
            z = false;
        }
        if ((i2 & 8) != 0) {
            z2 = false;
        }
        userInfoUtils.setVipLevel(imageView, i, z, z2);
    }

    public static /* synthetic */ void setWealthLevel$default(UserInfoUtils userInfoUtils, WealthView wealthView, int i, boolean z, int i2, Object obj) {
        if ((i2 & 4) != 0) {
            z = false;
        }
        userInfoUtils.setWealthLevel(wealthView, i, z);
    }

    public final void adjustVipIconWidth(ImageView img) {
        img.getClass();
        int iD = dm9.d(45.0f);
        ViewGroup.LayoutParams layoutParams = img.getLayoutParams();
        if (layoutParams != null) {
            layoutParams.width = iD;
            img.setLayoutParams(layoutParams);
        }
    }

    public final int getCharmLevelIcon(int level) {
        if (level <= 0) {
            return m49.M7;
        }
        switch (level) {
            case 1:
                return m49.N7;
            case 2:
                return m49.Y7;
            case 3:
                return m49.a8;
            case 4:
                return m49.b8;
            case 5:
                return m49.c8;
            case 6:
                return m49.d8;
            case 7:
                return m49.e8;
            case 8:
                return m49.f8;
            case 9:
                return m49.g8;
            case 10:
                return m49.O7;
            case 11:
                return m49.P7;
            case 12:
                return m49.Q7;
            case 13:
                return m49.R7;
            case 14:
                return m49.S7;
            case 15:
                return m49.T7;
            case 16:
                return m49.U7;
            case 17:
                return m49.V7;
            case 18:
                return m49.W7;
            case 19:
                return m49.X7;
            case 20:
                return m49.Z7;
            default:
                return m49.Z7;
        }
    }

    public final int getMemberLevelIcon(int level) {
        switch (level) {
            case 0:
                return m49.vd;
            case 1:
                return m49.vd;
            case 2:
                return m49.Rd;
            case 3:
                return m49.Vd;
            case 4:
                return m49.Xd;
            case 5:
                return m49.Zd;
            case 6:
                return m49.be;
            case 7:
                return m49.de;
            case 8:
                return m49.fe;
            case 9:
                return m49.he;
            case 10:
                return m49.wd;
            case 11:
                return m49.yd;
            case 12:
                return m49.Ad;
            case 13:
                return m49.Cd;
            case 14:
                return m49.Ed;
            case 15:
                return m49.Gd;
            case 16:
                return m49.Id;
            case 17:
                return m49.Kd;
            case 18:
                return m49.Md;
            case 19:
                return m49.Od;
            case 20:
                return m49.Sd;
            default:
                return m49.Sd;
        }
    }

    public final int getMemberLevelIconGray(int level) {
        switch (level) {
            case 0:
                return m49.Qd;
            case 1:
                return m49.Qd;
            case 2:
                return m49.Ud;
            case 3:
                return m49.Wd;
            case 4:
                return m49.Yd;
            case 5:
                return m49.ae;
            case 6:
                return m49.ce;
            case 7:
                return m49.ee;
            case 8:
                return m49.ge;
            case 9:
                return m49.ie;
            case 10:
                return m49.xd;
            case 11:
                return m49.zd;
            case 12:
                return m49.Bd;
            case 13:
                return m49.Dd;
            case 14:
                return m49.Fd;
            case 15:
                return m49.Hd;
            case 16:
                return m49.Jd;
            case 17:
                return m49.Ld;
            case 18:
                return m49.Nd;
            case 19:
                return m49.Pd;
            case 20:
                return m49.Td;
            default:
                return m49.Td;
        }
    }

    public final int getVipLevelIcon(int level) {
        switch (level) {
            case 0:
                return m49.Dg;
            case 1:
                return m49.Og;
            case 2:
                return m49.Qg;
            case 3:
                return m49.Rg;
            case 4:
                return m49.Sg;
            case 5:
                return m49.Tg;
            case 6:
                return m49.Ug;
            case 7:
                return m49.Vg;
            case 8:
                return m49.Wg;
            case 9:
                return m49.Xg;
            case 10:
                return m49.Eg;
            case 11:
                return m49.Fg;
            case 12:
                return m49.Gg;
            case 13:
                return m49.Hg;
            case 14:
                return m49.Ig;
            case 15:
                return m49.Jg;
            case 16:
                return m49.Kg;
            case 17:
                return m49.Lg;
            case 18:
                return m49.Mg;
            case 19:
                return m49.Ng;
            case 20:
                return m49.Pg;
            default:
                return m49.Pg;
        }
    }

    public final boolean isTestA(String str) {
        str.getClass();
        return Intrinsics.c(str, "A");
    }

    public final void setCharm2Img(ImageView img, PbServiceUser.UserBasicInfo userInfo, boolean isOfficial) {
        img.getClass();
        userInfo.getClass();
        if (isOfficial) {
            img.setVisibility(8);
            return;
        }
        boolean z = userInfo.getGender() == Gendar.Female.value() && userInfo.getCharmLevel() > 0;
        img.setVisibility(z ? 0 : 8);
        if (z) {
            pp5.f(img, getCharmLevelIcon(userInfo.getCharmLevel()));
        }
    }

    public final void setNobleTextColor(TextView textView, PbServiceClient.MUser userInfo, boolean isBox) {
        if (userInfo != null && userInfo.getIsOfficial()) {
            if (textView != null) {
                textView.setTextColor(dm9.e(c49.g0));
                return;
            }
            return;
        }
        if ((userInfo != null ? userInfo.getNobleType() : 0) < 6 || isBox) {
            if (textView != null) {
                textView.setTextColor(dm9.e(c49.C));
            }
        } else if (textView != null) {
            textView.setTextColor(dm9.e(c49.t0));
        }
    }

    public final void setSVipLevel(LibxFrescoImageView img, int level, boolean isOfficial) {
        Integer num;
        img.getClass();
        if (level <= 0 || isOfficial) {
            img.setVisibility(8);
            return;
        }
        String sVipLevelIcon = getSVipLevelIcon(level);
        if (sVipLevelIcon == null || sVipLevelIcon.length() == 0) {
            img.setVisibility(8);
            return;
        }
        int iHashCode = img.hashCode();
        LruCache<Integer, Integer> lruCache = cache;
        if (lruCache.get(Integer.valueOf(iHashCode)) == null || (num = lruCache.get(Integer.valueOf(iHashCode))) == null || num.intValue() != level) {
            lruCache.put(Integer.valueOf(iHashCode), Integer.valueOf(level));
            fo8.W(sVipLevelIcon, img);
        }
        if (img.getVisibility() == 0) {
            return;
        }
        img.setVisibility(0);
    }

    public final void setSVipLevelV3(LibxFrescoImageView img, int level, boolean isOfficial) {
        Integer num;
        img.getClass();
        if (level <= 0 || isOfficial) {
            img.setVisibility(8);
            return;
        }
        String sVipLevelIcon = getSVipLevelIcon(level);
        if (sVipLevelIcon == null || sVipLevelIcon.length() == 0) {
            img.setVisibility(8);
            return;
        }
        int iHashCode = img.hashCode();
        LruCache<Integer, Integer> lruCache = cache;
        if (lruCache.get(Integer.valueOf(iHashCode)) == null || (num = lruCache.get(Integer.valueOf(iHashCode))) == null || num.intValue() != level) {
            lruCache.put(Integer.valueOf(iHashCode), Integer.valueOf(level));
            fo8.G(sVipLevelIcon, img);
        }
        if (img.getVisibility() == 0) {
            return;
        }
        img.setVisibility(0);
    }

    public final void setUserName(TextView textView, PbServiceUser.UserBasicInfo userInfo) {
        userInfo.getClass();
        if (textView != null) {
            textView.setText(userInfo.getNickname());
        }
        setNobleTextColor$default(this, textView, Integer.valueOf(userInfo.getNobleType()), false, 0, 12, null);
    }

    public final void setVipLevel(ImageView img, int level, boolean isOfficial, boolean isSelf) {
        img.getClass();
        if ((level <= 0 && !isSelf) || isOfficial) {
            v8c.a(img, false);
            return;
        }
        v8c.a(img, true);
        pp5.g(img, getVipLevelIcon(level));
        adjustVipIconWidth(img);
    }

    public final void setWealthLevel(WealthView view, int level, boolean isOfficial) {
        view.getClass();
        if (level <= 0 || isOfficial) {
            v8c.a(view, false);
        } else {
            v8c.a(view, true);
            view.setupWith(Integer.valueOf(level));
        }
    }

    public static /* synthetic */ void setNobleTextColor$default(UserInfoUtils userInfoUtils, TextView textView, PbServiceClient.MUser mUser, boolean z, int i, Object obj) {
        if ((i & 4) != 0) {
            z = false;
        }
        userInfoUtils.setNobleTextColor(textView, mUser, z);
    }

    public final void setWealthLevel(WealthView wealthView, int i) {
        wealthView.getClass();
        setWealthLevel$default(this, wealthView, i, false, 4, null);
    }

    public final void setVipLevel(ImageView imageView, int i, boolean z) {
        imageView.getClass();
        setVipLevel$default(this, imageView, i, z, false, 8, null);
    }

    public final void setVipLevel(ImageView imageView, int i) {
        imageView.getClass();
        setVipLevel$default(this, imageView, i, false, false, 12, null);
    }

    public final void setNobleTextColor(TextView textView, Integer nobleType, boolean isBox, int defaultTextColor) {
        if ((nobleType != null ? nobleType.intValue() : 0) < 6 || isBox) {
            if (textView != null) {
                textView.setTextColor(defaultTextColor);
            }
        } else if (textView != null) {
            textView.setTextColor(dm9.e(c49.t0));
        }
    }

    public final int getMemberLevelIcon(PartyCommon.PTMemberInfo info) {
        info.getClass();
        if (info.getIsActive()) {
            return getMemberLevelIcon(info.getLevel());
        }
        return getMemberLevelIconGray(info.getLevel());
    }

    public final void setSVipLevel(LibxFrescoImageView libxFrescoImageView, int i) {
        libxFrescoImageView.getClass();
        setSVipLevel$default(this, libxFrescoImageView, i, false, 4, null);
    }

    public final void setSVipLevelV3(LibxFrescoImageView libxFrescoImageView, int i) {
        libxFrescoImageView.getClass();
        setSVipLevelV3$default(this, libxFrescoImageView, i, false, 4, null);
    }
}
