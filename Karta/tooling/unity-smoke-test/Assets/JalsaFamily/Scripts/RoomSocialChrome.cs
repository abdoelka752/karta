using System.Linq;
using Jalsa.Rules.Sessions;
using UnityEngine;
using UnityEngine.UIElements;

namespace Jalsa.Family.UI
{
    public sealed partial class JalsaApp
    {
        private Button RoomIconButton(RoomIcon icon,System.Action action,string id,string tooltip,float size=20)
        {
            var button=Button("",action,"room-line-button",id);button.tooltip=tooltip;button.Add(new RoomGlyph(icon,size));return button;
        }
        private void ApplyRoomSocialStyle()
        {
            app.AddToClassList("room-social");
            ApplyRoomBackground(social.Room);
            var shade=Box("room-background-shade");shade.pickingMode=PickingMode.Ignore;app.Insert(0,shade);
        }
        private string ChatAuthor(string id)=>id=="P1"?L("you"):RoomProfileDetails(id)?.DisplayName??id;
        private string[] ChatPresent(PreviewRoom room)=>new[]{"P1",room.Owner}.Concat(room.AudienceIds).Concat(social.People.Keys)
            .Distinct().Where(id=>!room.AbsentParticipants.Contains(id)&&!room.IsRestricted(id,ModerationNow)&&
                (room.MicSeats?.IsPresent(id)==true||room.GameSeats?.IsPresent(id)==true)).ToArray();
        private string MentionDisplay(string id)
        {
            string value=ChatAuthor(id).Replace('\r',' ').Replace('\n',' ').Trim();
            if(string.IsNullOrWhiteSpace(value))value=id;
            var info=new System.Globalization.StringInfo(value);
            if(info.LengthInTextElements>32)value=info.SubstringByTextElements(0,32)+"…";
            // Keep the preview and the stored snapshot within the same UTF-16 budget.
            while(value.Length>64)value=new System.Globalization.StringInfo(value).SubstringByTextElements(0,new System.Globalization.StringInfo(value).LengthInTextElements-1);
            return string.IsNullOrEmpty(value)?id:value;
        }
        private bool CanMentionRoomPerson(PreviewRoom room,string person)=>room==social.Room&&person!="P1"&&ChatPresent(room).Contains("P1")&&ChatPresent(room).Contains(person);
        private void MentionRoomPerson(PreviewRoom room,string person)
        {
            if(!CanMentionRoomPerson(room,person)){Toast(L("roomMentionUnavailable"));return;}
            var input=app.Q<TextField>("room-chat-input");if(input==null)return;
            room.ChatMentionTarget=person;
            if(overlay!=null)CloseSheet(overlay);
            PaintChatMention(room);
            input.Focus();
            input.schedule.Execute(()=>{if(input.panel==null||social.Room!=room||overlay!=null)return;input.Focus();int length=input.value?.Length??0;input.SelectRange(length,length);});
        }
        private void PaintChatMention(PreviewRoom room)
        {
            var prefix=app.Q<Label>("room-chat-mention-prefix");var clear=app.Q("room-chat-mention-clear");var pencil=app.Q(className:"room-chat-pencil-decoration");
            if(prefix==null||clear==null||pencil==null)return;
            bool has=!string.IsNullOrEmpty(room.ChatMentionTarget);
            prefix.text=has?"@"+MentionDisplay(room.ChatMentionTarget):"";ApplyTextFont(prefix,prefix.text);
            prefix.style.display=has?DisplayStyle.Flex:DisplayStyle.None;clear.style.display=has?DisplayStyle.Flex:DisplayStyle.None;pencil.style.display=has?DisplayStyle.None:DisplayStyle.Flex;
        }
        private void OpenRoomChatProfile(PreviewRoom room,string person)
        {
            if(room==social.Room&&RoomPresent(room,person)){RoomParticipantSheet(person);return;}
            Toast(L("roomMentionUnavailable"));
        }
        private VisualElement RoomChatMessage(PreviewRoom room,string author,string text,RoomChatEntry message)
        {
            var row=Box("room-chat-message");row.name="room-chat-message-"+message.Id;
            var avatar=Button("",()=>OpenRoomChatProfile(room,author),"room-chat-avatar",row.name+"-avatar");
            avatar.Add(RoomProfilePortrait(author,24));avatar.tooltip=ChatAuthor(author);row.Add(avatar);
            var copy=Box("room-chat-copy");var name=Box("room-chat-author");var authorLabel=Label(ChatAuthor(author),"room-chat-name");authorLabel.enableRichText=false;name.Add(authorLabel);
            name.Add(Label(L("previewShort"),"room-chat-preview-tag"));copy.Add(name);
            var body=Box("room-chat-message-body");
            if(!string.IsNullOrEmpty(message?.MentionTarget))
            {
                var mention=Button("@"+message.MentionName,()=>OpenRoomChatProfile(room,message.MentionTarget),"room-chat-mention-link",row.name+"-mention");
                mention.enableRichText=false;body.Add(mention);
            }
            var label=Label(text,"wire-message");label.enableRichText=false;body.Add(label);copy.Add(body);row.Add(copy);
            return row;
        }
        private void BuildRoomChat()
        {
            var room=social.Room;var chat=Box("wire-chat");chat.name="room-chat";
            var history=new ScrollView(ScrollViewMode.Vertical){name="room-chat-history",verticalScrollerVisibility=ScrollerVisibility.Hidden,horizontalScrollerVisibility=ScrollerVisibility.Hidden};
            history.AddToClassList("wire-chat-history");chat.Add(history);
            var suggestions=new ScrollView(ScrollViewMode.Vertical){name="room-chat-mention-suggestions",verticalScrollerVisibility=ScrollerVisibility.Hidden,horizontalScrollerVisibility=ScrollerVisibility.Hidden};
            suggestions.AddToClassList("room-chat-mention-suggestions");suggestions.style.display=DisplayStyle.None;chat.Add(suggestions);
            var composer=Box("chatbar");chat.Add(composer);
            var entry=Box("room-chat-entry");composer.Add(entry);
            var pencil=new RoomGlyph(RoomIcon.Pencil,16);pencil.AddToClassList("room-chat-pencil-decoration");entry.Add(pencil);
            var prefix=Label("","room-chat-mention-prefix");prefix.name="room-chat-mention-prefix";prefix.enableRichText=false;prefix.pickingMode=PickingMode.Ignore;entry.Add(prefix);
            var input=new TextField {name="room-chat-input",maxLength=RoomChatLog.MaxLength,value=room.ChatDraft,userData=room.Id};input.AddToClassList("room-chat-input");input.tooltip=L("roomDraftHint");
            input.textEdition.placeholder=L("roomSaySomething");input.textEdition.hidePlaceholderOnFocus=false;BindInputDirection(input);
            Button clear=null;clear=RoomIconButton(RoomIcon.Close,()=>{room.ChatMentionTarget=null;PaintChatMention(room);input.Focus();},"room-chat-mention-clear",L("cancel"),14);entry.Add(clear);entry.Add(input);
            bool editing=false,scrollPending=false;
            Button send=null;
            void ScrollLatest()
            {
                scrollPending=true;
                history.schedule.Execute(()=>{if(history.panel==null||!scrollPending)return;scrollPending=false;history.scrollOffset=new Vector2(0,history.verticalScroller.highValue);});
            }
            history.contentContainer.RegisterCallback<GeometryChangedEvent>(e=>{if(scrollPending)ScrollLatest();});
            void PaintSuggestions()
            {
                suggestions.Clear();suggestions.style.display=DisplayStyle.None;
                if(!editing||!string.IsNullOrEmpty(room.ChatMentionTarget)||room!=social.Room)return;
                var value=input.value??"";int at=value.LastIndexOf('@');
                if(at<0||(at>0&&!char.IsWhiteSpace(value[at-1])))return;
                string query=value.Substring(at+1);if(query.Length>32||query.Any(char.IsWhiteSpace))return;
                foreach(var id in ChatPresent(room).Where(p=>p!="P1"&&CanMentionRoomPerson(room,p)&&
                    (ChatAuthor(p).IndexOf(query,System.StringComparison.OrdinalIgnoreCase)>=0||p.IndexOf(query,System.StringComparison.OrdinalIgnoreCase)>=0)).Take(24))
                {
                    string target=id;var row=Button("",()=>{
                        if(!CanMentionRoomPerson(room,target))return;
                        room.ChatMentionTarget=target;input.value=value.Substring(0,at);PaintChatMention(room);suggestions.style.display=DisplayStyle.None;input.Focus();
                        input.schedule.Execute(()=>{if(input.panel!=null)input.SelectRange(input.value.Length,input.value.Length);});
                    },"room-mention-suggestion","room-mention-suggestion-"+target);
                    row.Add(RoomProfilePortrait(target,28));row.Add(Label(ChatAuthor(target),"room-mention-suggestion-name"));suggestions.Add(row);
                }
                if(suggestions.contentContainer.childCount>0){suggestions.style.height=Mathf.Min(132,46*suggestions.contentContainer.childCount+4);suggestions.style.display=DisplayStyle.Flex;}
            }
            void SetEditing(bool value)
            {
                editing=value;composer.EnableInClassList("room-chat-editing",value);
                foreach(var child in composer.Children())if(child!=entry)child.style.display=value?DisplayStyle.None:DisplayStyle.Flex;
                if(send!=null)send.style.display=value||!string.IsNullOrWhiteSpace(input.value)?DisplayStyle.Flex:DisplayStyle.None;
                PaintChatMention(room);PaintSuggestions();
            }
            // One fixed system block and one welcome block; neither consumes the user-message limit.
            var rules=Label(L("roomChatRules"),"room-chat-system-note");rules.name="room-chat-rules";rules.enableRichText=false;history.Add(rules);
            var welcome=Label(string.IsNullOrWhiteSpace(room.Welcome)?L("welcome"):room.Welcome,"room-chat-system-note room-chat-welcome-note");welcome.name="room-chat-welcome";welcome.enableRichText=false;history.Add(welcome);
            foreach(var message in room.Chat.Messages)history.Add(RoomChatMessage(room,message.Author,message.Text,message));
            if(room.Chat.Messages.Count>0)ScrollLatest();
            void SendMessage()
            {
                if(room!=social.Room||string.IsNullOrWhiteSpace(input.value))return;
                string target=room.ChatMentionTarget;
                var result=room.Chat.TrySendMention("P1",input.value,target,string.IsNullOrEmpty(target)?null:MentionDisplay(target),SeatNow,ChatPresent(room),out var message);
                if(result!=RoomChatResult.Sent){Toast(L(result==RoomChatResult.Duplicate?"roomChatDuplicate":result==RoomChatResult.TooFast?"roomChatSlow":result==RoomChatResult.MentionUnavailable?"roomMentionUnavailable":result==RoomChatResult.TooLong?"roomMentionTooLong":"roomChatUnavailable"));return;}
                if(history.contentContainer.childCount>=RoomChatLog.Capacity+2)history.contentContainer[2].RemoveFromHierarchy();
                history.Add(RoomChatMessage(room,message.Author,message.Text,message));
                room.ChatDraft="";room.ChatMentionTarget=null;input.value="";input.Blur();SetEditing(false);ScrollLatest();
            }
            send=RoomIconButton(RoomIcon.Send,SendMessage,"room-chat-send",L("roomDraftHint"),16);entry.Add(send);
            send.style.display=string.IsNullOrWhiteSpace(input.value)?DisplayStyle.None:DisplayStyle.Flex;
            input.RegisterValueChangedCallback(e=>{room.ChatDraft=e.newValue;send.style.display=editing||!string.IsNullOrWhiteSpace(e.newValue)?DisplayStyle.Flex:DisplayStyle.None;PaintSuggestions();});
            if(SeatedForVoice)
            {
                var mic=RoomIconButton(RoomIcon.MicMuted,ToggleRoomMicrophone,"room-voice-toggle",L("micMute"));composer.Add(mic);PaintPersonalMic(mic,room);
            }
            composer.Add(RoomIconButton(RoomIcon.Chat,RoomMessagesSheet,"room-private-messages",L("messages")));
            composer.Add(RoomIconButton(RoomIcon.Grid,RoomToolsSheet,"room-tools",L("roomTools")));
            var gift=RoomIconButton(RoomIcon.Gift,()=>{var sheet=Sheet("roomGiftPreview");sheet.Add(Label(L("roomGiftsDeferred"),"sub"));},"room-gift",L("roomGiftPreview"),28);
            gift.AddToClassList("room-gift-button");composer.Add(gift);app.Add(chat);PaintChatMention(room);
            input.RegisterCallback<FocusInEvent>(e=>SetEditing(true));
            chat.RegisterCallback<FocusOutEvent>(e=>composer.schedule.Execute(()=>{
                if(composer.panel==null)return;var focused=composer.panel.focusController.focusedElement as VisualElement;
                if(focused==null||(!entry.Contains(focused)&&!suggestions.Contains(focused)))SetEditing(false);
            }));
            input.RegisterCallback<KeyDownEvent>(e=>{if(e.keyCode==KeyCode.Escape){input.Blur();SetEditing(false);e.StopPropagation();}});
        }
        private void PaintPersonalMic(Button button,PreviewRoom room)
        {
            bool forced=room.ForcedMuted.Contains("P1");if(forced)room.LocalMicMuted=true;
            bool muted=forced||room.LocalMicMuted;
            button.Clear();button.Add(new RoomGlyph(muted?RoomIcon.MicMuted:RoomIcon.Mic,18));button.EnableInClassList("room-voice-active",!muted);
            button.SetEnabled(!forced);button.tooltip=L(forced?"roomForceMute":muted?"micUnmute":"micMute");
        }
    }
}
