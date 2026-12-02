using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UIElements;
using Jalsa.Rules.Sessions;

namespace Jalsa.Family.UI
{
    public sealed partial class JalsaApp
    {
        // Local device artwork only. No upload, photo-library permission or change to room authority.
        private readonly Dictionary<string,Texture2D> roomPhotos=new Dictionary<string,Texture2D>();
        private bool roomPhotoPicking;
#if UNITY_EDITOR
        internal bool UseReviewArtworkOnly;
#endif
        private static string RoomPhotoPath(PreviewRoom room,bool banner)
        {
            string key=Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(room.Id)).Replace('/','_').Replace('+','-').TrimEnd('=');
            return Path.Combine(Application.persistentDataPath,"room-photos",key+(banner?"-banner.jpg":"-cover.jpg"));
        }
        private Texture2D RoomImage(PreviewRoom room,bool banner)
        {
#if UNITY_EDITOR
            if(UseReviewArtworkOnly)return null; // Capture fixtures never read an owner's private device photos.
#endif
            string path=RoomPhotoPath(room,banner);
            if(roomPhotos.TryGetValue(path,out var cached))return cached;
            if(!File.Exists(path))return null;
            try {var texture=ReadRoomPhoto(path);roomPhotos[path]=texture;return texture;}
            catch(Exception e){Debug.LogWarning("JALSA_ROOM_PHOTO: "+e.Message);return null;}
        }
        private static Texture2D ReadRoomPhoto(string path)
        {
            if(new FileInfo(path).Length>32L*1024*1024)throw new IOException("Image file exceeds 32 MB");
            var texture=new Texture2D(2,2,TextureFormat.RGBA32,false);
            try {if(!texture.LoadImage(File.ReadAllBytes(path)))throw new IOException("Invalid image");return texture;}
            catch{UnityEngine.Object.Destroy(texture);throw;}
        }
        private static Image RoomPhotoView(Texture2D photo)
        {
            var view=new Image{image=photo,scaleMode=ScaleMode.ScaleAndCrop,pickingMode=PickingMode.Ignore};
            view.style.width=Length.Percent(100);view.style.height=Length.Percent(100);return view;
        }
        private bool MayEditRoomPhoto(PreviewRoom room)=>IsRoomScreen(CurrentRoute)&&ActiveRoomStaff(room)&&room.Rank("P1")>=RoomRank.SuperAdmin;
        private void PickRoomImage(PreviewRoom room,bool banner)
        {
            if(!MayEditRoomPhoto(room)||roomPhotoPicking)return;
#if UNITY_EDITOR
            string path=UnityEditor.EditorUtility.OpenFilePanelWithFilters(L("roomPhotoPreview"),"",new[]{"Images","png,jpg,jpeg"});
            if(!string.IsNullOrEmpty(path))PreviewRoomPhoto(room,banner,path);
#elif UNITY_ANDROID
            roomPhotoPicking=true;StartCoroutine(PickRoomImageAndroid(room,banner,overlay));
#else
            Toast(L("roomPhotoUnsupported"));
#endif
        }
#if UNITY_ANDROID && !UNITY_EDITOR
        private IEnumerator PickRoomImageAndroid(PreviewRoom room,bool banner,VisualElement originalOverlay)
        {
            AndroidJavaClass picker=null;bool started=false;
            try
            {
                picker=new AndroidJavaClass("com.jalsafamily.roomphoto.RoomPhotoPicker");
                using(var player=new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using(var activity=player.GetStatic<AndroidJavaObject>("currentActivity"))
                    started=picker.CallStatic<bool>("open",activity);
            }
            catch(Exception e){Debug.LogWarning("JALSA_ROOM_PICKER: "+e.Message);}
            if(!started){picker?.Dispose();roomPhotoPicking=false;Toast(L("roomPhotoInvalid"));yield break;}
            string result=null;
            try
            {
                while(string.IsNullOrEmpty(result))
                {
                    yield return new WaitForSecondsRealtime(.2f);
                    try{result=picker.CallStatic<string>("takeResult");}catch(Exception){result="ERROR";}
                }
            }
            finally{picker.Dispose();roomPhotoPicking=false;}
            if(result=="CANCEL")yield break;
            if(result=="ERROR"){Toast(L("roomPhotoInvalid"));yield break;}
            try{if(MayEditRoomPhoto(room)&&overlay==originalOverlay&&overlay!=null&&app.Q("room-settings-cover")!=null)PreviewRoomPhoto(room,banner,result);}
            finally{try{File.Delete(result);}catch(IOException){}}
        }
#endif
        private void PreviewRoomPhoto(PreviewRoom room,bool banner,string path)
        {
            if(!MayEditRoomPhoto(room))return;
            Texture2D original=null,cropped=null;bool committed=false;
            try
            {
                original=ReadRoomPhoto(path);
                // Center crop at the approved aspect. Resample on GPU, keeping output bounded.
                int w=banner?1024:512,h=banner?576:512;
                float ratio=(float)w/h,sourceRatio=(float)original.width/original.height;
                var scale=sourceRatio>ratio?new Vector2(ratio/sourceRatio,1):new Vector2(1,sourceRatio/ratio);
                var rt=RenderTexture.GetTemporary(w,h,0,RenderTextureFormat.ARGB32);var old=RenderTexture.active;
                try
                {
                    Graphics.Blit(original,rt,scale,(Vector2.one-scale)*.5f);RenderTexture.active=rt;
                    cropped=new Texture2D(w,h,TextureFormat.RGB24,false);cropped.ReadPixels(new Rect(0,0,w,h),0,0);cropped.Apply();
                }
                finally{RenderTexture.active=old;RenderTexture.ReleaseTemporary(rt);}
            }
            catch(Exception e){if(cropped!=null)Destroy(cropped);Debug.LogWarning("JALSA_ROOM_PHOTO: "+e.Message);Toast(L("roomPhotoInvalid"));return;}
            finally{if(original!=null)Destroy(original);}
            string draftName=app.Q<TextField>("room-edit-name")?.value,draftBio=app.Q<TextField>("room-edit-bio")?.value;
            var sheet=RoomManagementSheet("roomPhotoPreview");sheet.AddToClassList("room-photo-sheet");
            var preview=Box("room-photo-preview");preview.Add(new Image{image=cropped,scaleMode=ScaleMode.ScaleToFit,pickingMode=PickingMode.Ignore});
            preview[0].style.width=Length.Percent(100);preview[0].style.height=Length.Percent(100);sheet.Add(preview);
            sheet.Add(Label(L("roomPhotoCropHint"),"room-manage-note"));
            var actions=Box("room-photo-actions");sheet.Add(actions);
            actions.Add(ActionButton("cancel",()=>{if(MayEditRoomPhoto(room))OpenRoomSettingsDraft(draftName,draftBio);},"secondary","room-photo-cancel"));
            actions.Add(ActionButton("saveRoom",()=>{
                if(!MayEditRoomPhoto(room))return;
                try
                {
                    string target=RoomPhotoPath(room,banner);Directory.CreateDirectory(Path.GetDirectoryName(target));
                    byte[] jpeg=cropped.EncodeToJPG(90);if(jpeg==null||jpeg.Length==0)throw new IOException("Image encoding failed");
                    string temporary=target+".tmp";File.WriteAllBytes(temporary,jpeg);
                    try{if(File.Exists(target))File.Replace(temporary,target,null);else File.Move(temporary,target);}
                    finally{if(File.Exists(temporary))File.Delete(temporary);}
                    if(roomPhotos.TryGetValue(target,out var previous)&&previous!=null)Destroy(previous);
                    roomPhotos[target]=cropped;committed=true;
                    Show(CurrentRoute);OpenRoomSettingsDraft(draftName,draftBio);Toast(L("roomPhotoSaved"));
                }
                catch(Exception e){Debug.LogWarning("JALSA_ROOM_PHOTO: "+e.Message);Toast(L("roomPhotoInvalid"));}
            },"primary","room-photo-save"));
            sheet.RegisterCallback<DetachFromPanelEvent>(_=>{if(!committed&&cropped!=null)Destroy(cropped);});
        }
    }
}
