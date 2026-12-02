"""Contact sheet from actual native captures, never a runtime asset."""
from pathlib import Path
from PIL import Image,ImageDraw
BASE=Path(__file__).resolve().parents[1]/'ui-evidence'
names=['Darija-Home-360','Darija-Home-390','Darija-Home-430','French-Home-390','English-Home-390','Darija-Profile-390']
out=Image.new('RGB',(1080,1140),'#21143d');draw=ImageDraw.Draw(out)
for i,name in enumerate(names):
    image=Image.open(BASE/(name+'.png')).convert('RGB');image.thumbnail((250,540),Image.Resampling.LANCZOS)
    x=(i%3)*360+55;y=(i//3)*570
    out.paste(image,(x+(250-image.width)//2,y));draw.text((x,y+545),name,fill='#fff0d0')
out.save(BASE/'home-lounge-v2-review.png')
print('Saved native Home comparison')
