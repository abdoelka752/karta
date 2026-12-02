using System;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using UnityEditor;
using Unity.VectorGraphics.Editor;
using UnityEngine;
using UnityEngine.UIElements;
using Jalsa.Family.UI;

namespace Jalsa.Family.Editor
{
    // Explicit editor-only import, no runtime network or package changes.
    public static class RoomLucideImport
    {
        private const string BaseUrl="https://raw.githubusercontent.com/lucide-icons/lucide/0.468.0/";
        private const string Folder="Assets/JalsaFamily/Resources/JalsaLucide";
        private static bool running;
        [MenuItem("Jalsa Family/Install Lucide Room Icons")]
        private static async void Install()
        {
            if(running||EditorApplication.isPlayingOrWillChangePlaymode)return;
            if(!EditorUtility.DisplayDialog("Lucide room icons","Import the pinned Lucide 0.468.0 SVGs from GitHub? No Unity package or project settings change.","Import","Cancel"))return;
            running=true;string temp=null;
            try
            {
                temp=Path.Combine(Path.GetTempPath(),"KartaLucide-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(temp);
                var icons=Enum.GetValues(typeof(RoomIcon)).Cast<RoomIcon>().Select(RoomGlyph.LucideName).Where(n=>n!=null).Distinct().OrderBy(n=>n).ToArray();
                using(var client=new HttpClient{Timeout=TimeSpan.FromSeconds(30)})
                {
                    client.DefaultRequestHeaders.UserAgent.ParseAdd("Karta-Unity-Editor/10.5.2");
                    for(int i=0;i<icons.Length;i++)
                    {
                        string name=icons[i];
                        if(EditorUtility.DisplayCancelableProgressBar("Lucide",name,(float)i/icons.Length))return;
                        string raw=await client.GetStringAsync(BaseUrl+"icons/"+name+".svg");
                        if(raw.Length>32768)throw new InvalidDataException(name+": oversized SVG");
                        using(var reader=XmlReader.Create(new StringReader(raw),new XmlReaderSettings{DtdProcessing=DtdProcessing.Prohibit,XmlResolver=null}))
                        {
                            var svg=XDocument.Load(reader);var node=svg.Root;
                            if(node==null||node.Name.LocalName!="svg"||node.Attribute("viewBox")?.Value!="0 0 24 24")throw new InvalidDataException(name+": unexpected SVG");
                            // Only recolor/stroke normalization; preserve upstream geometry.
                            node.SetAttributeValue("stroke","#ffffff");node.SetAttributeValue("stroke-width","1.75");
                            File.WriteAllText(Path.Combine(temp,name+".svg"),svg.ToString());
                        }
                    }
                }
                Directory.CreateDirectory(Folder);
                foreach(string file in Directory.GetFiles(temp,"*.svg"))File.Copy(file,Path.Combine(Folder,Path.GetFileName(file)),true);
                AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
                foreach(string name in icons)
                {
                    string path=Folder+"/"+name+".svg";
                    if(AssetImporter.GetAtPath(path) is SVGImporter importer&&importer.SvgType!=SVGType.VectorImage)
                    {importer.SvgType=SVGType.VectorImage;importer.SaveAndReimport();}
                }
                RoomGlyph.ClearLucideCache();
                // Do not claim success unless Unity can actually load all vector assets.
                var missing=icons.Where(n=>AssetDatabase.LoadAssetAtPath<VectorImage>(Folder+"/"+n+".svg")==null).ToArray();
                if(missing.Length>0)
                {
                    Debug.LogWarning("Lucide SVGs downloaded; set Generated Asset Type = UI Toolkit Vector Image for: "+string.Join(", ",missing)+". Existing RoomGlyph fallback remains available.");
                    EditorUtility.DisplayDialog("Lucide","SVGs downloaded. Some need UI Toolkit Vector Image import settings; see Console. Existing icons still work.","OK");
                }
                else EditorUtility.DisplayDialog("Lucide","All "+icons.Length+" vector icons imported. Re-enter Play Mode to see them.","OK");
            }
            catch(Exception e){Debug.LogWarning("Lucide import incomplete; existing icons remain available: "+e.Message);EditorUtility.DisplayDialog("Lucide","Import incomplete. See Console; retry when GitHub is reachable.","OK");}
            finally {EditorUtility.ClearProgressBar();running=false;if(temp!=null&&Directory.Exists(temp))try{Directory.Delete(temp,true);}catch(IOException){}}
        }
    }
}
