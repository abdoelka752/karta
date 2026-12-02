"""Build original code-native UI graphics, transparent PNGs and editable SVG sources.
No downloaded artwork, baked labels, or screenshot crops. Requires existing Pillow.
"""
from pathlib import Path
import json, hashlib, math
from PIL import Image, ImageDraw

ROOT=Path(__file__).resolve().parents[1]
KIT=ROOT/'tooling/unity-smoke-test/Assets/JalsaFamily/Resources/JalsaV4'
SOURCE=ROOT/'planning/ui-kit-v4/source'
TOKENS={'primary':'#6961D8','ink':'#252644','canvas':'#F3F0FC','mint':'#39BFA9','peach':'#FFB698','border':'#DDD8EF'}

def build_icon(name, commands):
    scale=4; im=Image.new('RGBA',(96*scale,96*scale));d=ImageDraw.Draw(im)
    svg=[]
    for kind,values in commands:
        if kind=='line':
            points=[(values[i]*4,values[i+1]*4) for i in range(0,len(values),2)]
            d.line([(x*scale,y*scale) for x,y in points],fill='white',width=7*scale,joint='curve')
            for x,y in (points[0],points[-1]):d.ellipse((x*scale-3.5*scale,y*scale-3.5*scale,x*scale+3.5*scale,y*scale+3.5*scale),fill='white')
            svg.append('<polyline points="'+ ' '.join(f'{x},{y}' for x,y in points)+'"/>')
        elif kind=='circle':
            x,y,r=values;x*=4;y*=4;r*=4
            d.ellipse(((x-r)*scale,(y-r)*scale,(x+r)*scale,(y+r)*scale),outline='white',width=7*scale)
            svg.append(f'<circle cx="{x}" cy="{y}" r="{r}"/>')
    (KIT/'Icons').mkdir(parents=True,exist_ok=True);(SOURCE/'icons').mkdir(parents=True,exist_ok=True)
    im.resize((96,96),Image.Resampling.LANCZOS).save(KIT/'Icons'/f'{name}.png')
    (SOURCE/'icons'/f'{name}.svg').write_text('<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 96 96"><g fill="none" stroke="#6961D8" stroke-width="7" stroke-linecap="round" stroke-linejoin="round">'+''.join(svg)+'</g></svg>',encoding='utf-8')

L=lambda *v:('line',v)
C=lambda *v:('circle',v)
icons={
 'Home':[L(3,11,12,3,21,11),L(5,10,5,21,10,21,10,15,14,15,14,21,19,21,19,10)],
 'Rooms':[L(6,21,6,3,18,3,18,21),L(10,20,18,21),C(14,12,.5)],
 'Chat':[L(4,4,20,4,20,16,11,16,5,21,5,16,4,16,4,4),C(8,10,.4),C(12,10,.4),C(16,10,.4)],
 'Profile':[C(12,7,4),L(4,21,5,17,8,14,16,14,19,17,20,21)],
 'Friends':[C(8,8,3),C(17,9,2.5),L(2,20,3,16,6,14,10,14,13,16,14,20),L(16,14,20,15,22,20)],
 'People':[C(8,8,3),C(17,9,2.5),L(2,20,3,16,6,14,10,14,13,16,14,20),L(16,14,20,15,22,20)],
 'Shop':[L(5,7,19,7,21,21,3,21,5,7),L(8,7,8,4,10,2,14,2,16,4,16,7)],
 'Settings':[C(12,12,7),C(12,12,2.5)]+[L(12+math.cos(i*math.pi/4)*8,12+math.sin(i*math.pi/4)*8,12+math.cos(i*math.pi/4)*10,12+math.sin(i*math.pi/4)*10) for i in range(8)],
 'Back':[L(15,4,7,12,15,20)],'Plus':[L(12,4,12,20),L(4,12,20,12)],
 'Heart':[L(12,21,3,12,2,8,4,4,8,3,12,7,16,3,20,4,22,8,21,12,12,21)],
 'Mic':[L(9,4,9,12,10,14,14,14,15,12,15,4,14,2,10,2,9,4),L(5,10,5,14,8,18,16,18,19,14,19,10),L(12,18,12,22),L(8,22,16,22)],
 'Bell':[L(4,17,6,14,6,8,8,4,12,3,16,4,18,8,18,14,20,17,4,17),L(10,21,14,21)],
 'Share':[C(18,4,3),C(5,12,3),C(18,20,3),L(8,10,15,6),L(8,14,15,18)],
 'Speaker':[L(3,9,7,9,13,4,13,20,7,15,3,15,3,9),L(17,7,19,10,19,14,17,17),L(20,3,23,9,23,15,20,21)],
 'SpeakerMuted':[L(3,9,7,9,13,4,13,20,7,15,3,15,3,9),L(17,9,22,15),L(22,9,17,15)],
 'Music':[L(4,15,4,9,7,4,12,2,17,4,20,9,20,15),L(4,12,8,12,8,20,4,20,4,12),L(16,12,20,12,20,20,16,20,16,12)],
 'ToolsGrid':[L(3,3,9,3,9,9,3,9,3,3),L(15,3,21,3,21,9,15,9,15,3),L(3,15,9,15,9,21,3,21,3,15),L(15,15,21,15,21,21,15,21,15,15)],
 'Minimize':[L(5,12,19,12)],'Power':[L(12,2,12,12),L(6,5,3,9,3,16,7,21,17,21,21,16,21,9,18,5)],
 'Lock':[L(5,10,19,10,19,21,5,21,5,10),L(8,10,8,5,10,2,14,2,16,5,16,10),L(12,14,12,17)],
 'Coin':[C(12,12,9),C(12,12,6),L(12,8,12,16)],
 'Trophy':[L(6,3,18,3,17,11,14,15,10,15,7,11,6,3),L(6,5,2,5,3,10,7,11),L(18,5,22,5,21,10,17,11),L(12,15,12,21),L(7,21,17,21)],
 'Crown':[L(3,6,7,10,12,3,17,10,21,6,19,20,5,20,3,6)],
 'Level':[L(12,2,21,7,21,17,12,22,3,17,3,7,12,2),L(8,14,12,8,16,14)],
 'Tasks':[L(8,4,4,4,4,22,20,22,20,4,16,4),L(8,2,16,2,16,6,8,6,8,2),L(8,14,11,17,17,10)],
 'Calendar':[L(3,5,21,5,21,21,3,21,3,5),L(3,10,21,10),L(7,2,7,7),L(17,2,17,7),L(8,15,11,18,17,12)],
 'Cards':[L(7,3,21,3,21,19,7,19,7,3),L(3,7,3,22,17,22),L(14,7,18,11,14,15,10,11,14,7)],
 'Dice':[L(3,3,21,3,21,21,3,21,3,3),C(7,7,.5),C(12,12,.5),C(17,17,.5)],
 'Draughts':[L(3,3,21,3,21,21,3,21,3,3),L(9,3,9,21),L(15,3,15,21),L(3,9,21,9),L(3,15,21,15)],
 'Chess':[C(12,7,3),L(10,10,7,19,17,19,14,10),L(5,22,19,22),L(12,1,12,3)],
 'Sword':[L(12,2,10,15,14,15,12,2),L(6,16,18,16),L(12,16,12,22)],
 'Club':[C(14,6,4),L(11,9,5,21,9,22,16,10)],
}
icons['Cup']=icons['Trophy']

def surface(name,color,size=(192,64),radius=18):
    im=Image.new('RGBA',size);d=ImageDraw.Draw(im);d.rounded_rectangle((0,0,size[0]-1,size[1]-1),radius,fill=color)
    (KIT/'Surfaces').mkdir(parents=True,exist_ok=True);im.save(KIT/'Surfaces'/f'{name}.png')
    (SOURCE/f'{name}.svg').write_text(f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 {size[0]} {size[1]}"><rect width="{size[0]}" height="{size[1]}" rx="{radius}" fill="{color}"/></svg>',encoding='utf-8')

def main():
    SOURCE.mkdir(parents=True,exist_ok=True)
    for name,commands in icons.items():build_icon(name,commands)
    for name,color in [('primary','#6961D8'),('secondary','#EAE5FC'),('mint','#D1F6EC'),('coral','#FFE3DF'),('disabled','#E6E3EC')]:surface(name,color)
    canvas=Image.new('RGBA',(512,1024));d=ImageDraw.Draw(canvas)
    d.ellipse((-180,-180,350,230),fill=(183,165,241,55));d.ellipse((250,650,700,1150),fill=(91,205,195,25));canvas.save(KIT/'Surfaces/canvas.png')
    header=Image.new('RGBA',(512,100));d=ImageDraw.Draw(header)
    for y in range(100):d.line((0,y,512,y),fill=(105+int(y*.08),97+int(y*.08),216+int(y*.08),255))
    d.ellipse((250,-110,600,95),fill=(180,162,245,60));d.ellipse((-100,40,240,200),fill=(178,166,247,45));header.save(KIT/'Surfaces/header.png')
    (SOURCE/'tokens.json').write_text(json.dumps(TOKENS,indent=2)+'\n',encoding='utf-8')
    records=[]
    for p in sorted(KIT.rglob('*.png')):
        with Image.open(p) as im:
            alpha=im.getchannel('A');records.append({'file':str(p.relative_to(KIT)).replace('\\','/'),'size':list(im.size),'alpha_extrema':list(alpha.getextrema()),'sha256':hashlib.sha256(p.read_bytes()).hexdigest()})
    (SOURCE.parent/'manifest.json').write_text(json.dumps({'origin':'Original code-native geometric art; rebuild with tooling/build-v4-ui-kit.py','assets':records},indent=2)+'\n',encoding='utf-8')
    print(f'Built {len(records)} original textures and {len(icons)} editable SVG icons')

if __name__=='__main__':main()
