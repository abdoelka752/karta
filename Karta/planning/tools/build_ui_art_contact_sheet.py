"""Renderer-capture contact sheet for art review; never a source runtime image."""
from pathlib import Path
from PIL import Image,ImageDraw

BASE=Path(__file__).resolve().parents[1]/'ui-evidence'
NAMES=['Darija-Home-390','Darija-Profile-390','Darija-Requests-390','Darija-LiveRoom-360','Darija-Ronda-390','Darija-Hez2-390','Darija-Quinza-390','Darija-Touti-390','Darija-Parchisi-390','Darija-Draughts-390','Darija-Chess-390','Darija-LiveRoom-RoomTools-360','French-Profile-390','English-Home-390','Darija-Rooms-390','Darija-Messages-390']
out=Image.new('RGB',(1040,2320),'#ded9ec');draw=ImageDraw.Draw(out)
for i,name in enumerate(NAMES):
    image=Image.open(BASE/(name+'.png')).convert('RGB');image.thumbnail((250,540),Image.Resampling.LANCZOS)
    x=(i%4)*260;y=(i//4)*580
    out.paste(image,(x,y));draw.text((x+3,y+544),name,fill='#241c36')
out.save(BASE/'reference-v2-integration-review.png')
print('Saved16-frame reference V2 renderer contact sheet')
