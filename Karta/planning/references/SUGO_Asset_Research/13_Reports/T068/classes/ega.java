package defpackage;

import androidx.media3.exoplayer.upstream.CmcdData;
import androidx.media3.extractor.text.ttml.TtmlNode;
import com.common.base.sys.utils.a;
import kotlin.Metadata;
import libx.android.kvdb.mmkv.BaseMkv;
import org.json.JSONException;
import org.json.JSONObject;

/* JADX INFO: loaded from: C:\Users\TAWAB\Documents\Devs\Lego\SUGO_Asset_Research\tools\T052-me-analysis\classes2.dex */
@Metadata(d1 = {"\u0000*\n\u0002\u0018\u0002\n\u0002\u0018\u0002\n\u0002\b\u0002\n\u0002\u0018\u0002\n\u0002\b\u0002\n\u0002\u0010\u0002\n\u0002\b\u0002\n\u0002\u0010\b\n\u0000\n\u0002\u0010\u000e\n\u0002\b\u0003\bÆ\u0002\u0018\u00002\u00020\u0001B\t\b\u0002¢\u0006\u0004\b\u0002\u0010\u0003J\u001d\u0010\b\u001a\u00020\u00072\u0006\u0010\u0005\u001a\u00020\u00042\u0006\u0010\u0006\u001a\u00020\u0004¢\u0006\u0004\b\b\u0010\tJ\u0015\u0010\r\u001a\u00020\f2\u0006\u0010\u000b\u001a\u00020\n¢\u0006\u0004\b\r\u0010\u000e¨\u0006\u000f"}, d2 = {"Lega;", "Llibx/android/kvdb/mmkv/BaseMkv;", "<init>", "()V", "Lorg/json/JSONObject;", "jsonObject", "arJson", TtmlNode.ANONYMOUS_REGION_ID, "b", "(Lorg/json/JSONObject;Lorg/json/JSONObject;)V", TtmlNode.ANONYMOUS_REGION_ID, "level", TtmlNode.ANONYMOUS_REGION_ID, CmcdData.Factory.OBJECT_TYPE_AUDIO_ONLY, "(I)Ljava/lang/String;", "voicemaker-apk:sugo_v2.52.0.2_sugo_GPVoicemakerrelease"}, k = 1, mv = {2, 4, 0}, xi = 48)
public final class ega extends BaseMkv {
    public static final ega a = new ega();

    private ega() {
        super("SettingSvipMkv");
    }

    public final String a(int level) throws JSONException {
        JSONObject jSONObject = new JSONObject(a.a() ? getString("svip_tag_ar", TtmlNode.ANONYMOUS_REGION_ID) : getString("svip_tag", TtmlNode.ANONYMOUS_REGION_ID));
        if (!jSONObject.has("svip" + level)) {
            String string = jSONObject.getString("svip6");
            string.getClass();
            return string;
        }
        String string2 = jSONObject.getString("svip" + level);
        string2.getClass();
        return string2;
    }

    public final void b(JSONObject jsonObject, JSONObject arJson) {
        jsonObject.getClass();
        arJson.getClass();
        put("svip_tag", jsonObject.toString());
        put("svip_tag_ar", arJson.toString());
    }
}
