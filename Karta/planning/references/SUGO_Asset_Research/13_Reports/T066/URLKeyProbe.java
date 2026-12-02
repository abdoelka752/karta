import java.net.URL;
import java.nio.charset.StandardCharsets;
import java.security.MessageDigest;
public class URLKeyProbe {
 public static void main(String[] args) throws Exception {
  String[] inputs = {"https://cdn.example/A%2Fb.svga", "HTTPS://CDN.EXAMPLE/A%2Fb.svga", "https://cdn.example:443/a.svga", "https://cdn.example/a.svga?x-oss-process=image/format,webp"};
  for (String input: inputs) {
   String value = new URL(input).toString();
   byte[] hash = MessageDigest.getInstance("MD5").digest(value.getBytes(StandardCharsets.UTF_8));
   StringBuilder hex = new StringBuilder(); for(byte b: hash) hex.append(String.format("%02x", b));
   System.out.println(input + "\t" + value + "\t" + hex);
  }
 }
}
