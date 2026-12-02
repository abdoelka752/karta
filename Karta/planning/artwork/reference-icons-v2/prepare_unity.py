"""Cut approved sheet into isolated assets; preserve source and retained RGBA."""
from pathlib import Path
from collections import deque,defaultdict
import hashlib,json
from PIL import Image,ImageFilter,ImageDraw

BASE=Path(__file__).resolve().parent
ROOT=BASE.parents[2]
OUT=ROOT/'tooling/unity-smoke-test/Assets/JalsaFamily/Resources/JalsaReferenceV2'
ROWS=[['Home','Rooms','Chat','Friends','Profile','Settings'],['Back','Cards','Dice','Draughts','Chess','Mic'],['Coin','Trophy','Sword','Club','Plus','Lock'],['Bell','Heart','ToolsGrid','Share','Speaker','SpeakerMuted'],['Music','Minimize','Power','Tasks','Calendar','Crown'],['Level','People','Check','Close','Play','Shop'],['PrimaryPurple','SecondaryCyan','AcceptGreen','DeclineCoral','RewardYellow','DisabledGray']]
XC=[120,310,493,678,866,1051]
YC=[135,333,527,723,912,1094,1255]

def main():
    master=BASE/'icons-buttons-review.png'
    digest=hashlib.sha256(master.read_bytes()).hexdigest()
    if digest!=json.loads((BASE/'image-inspection.json').read_text())['sha256']:raise ValueError('Master hash changed')
    source=Image.open(master).convert('RGBA');w,h=source.size
    mask=bytearray(a>=128 for a in source.getchannel('A').tobytes());groups=defaultdict(list)
    for start in range(w*h):
        if not mask[start]:continue
        mask[start]=0;q=deque([start]);part=[];x0=w;y0=h;x1=y1=0
        while q:
            p=q.popleft();y,x=divmod(p,w);part.append(p)
            x0=min(x0,x);y0=min(y0,y);x1=max(x1,x+1);y1=max(y1,y+1)
            for n in ((p-1 if x else -1),(p+1 if x<w-1 else -1),p-w,p+w):
                if 0<=n<w*h and mask[n]:mask[n]=0;q.append(n)
        if len(part)<64:continue
        row=min(range(7),key=lambda i:abs((y0+y1)/2-YC[i]));col=min(range(6),key=lambda i:abs((x0+x1)/2-XC[i]))
        if x1-x0>220 or y1-y0>220:raise ValueError('Connected neighboring shapes; inspect bounds: '+str([x0,y0,x1,y1]))
        groups[row,col].append((part,[x0,y0,x1,y1]))
    if len(groups)!=42:raise ValueError('Expected42 groups, found '+str(len(groups)))
    records=[];review=Image.new('RGB',(1200,1400),'#eeeaf8');draw=ImageDraw.Draw(review)
    for row,names in enumerate(ROWS):
        for col,name in enumerate(names):
            kind='buttons' if row==6 else 'icons';parts=groups[row,col]
            core=bytearray(w*h)
            for part,_ in parts:
                for pos in part:core[pos]=255
            support=Image.frombytes('L',(w,h),bytes(core)).filter(ImageFilter.MaxFilter(5))
            # Isolate this semantic object. Detached sound arcs are retained as
            # components of the same cell; stray exterior pixels are discarded.
            alpha=source.getchannel('A');clean=source.copy()
            clean.putalpha(Image.frombytes('L',(w,h),bytes(a if s else 0 for a,s in zip(alpha.tobytes(),support.tobytes()))))
            b=clean.getchannel('A').getbbox();crop=(max(0,b[0]-2),max(0,b[1]-2),min(w,b[2]+2),min(h,b[3]+2))
            tight=clean.crop(crop)
            if tight.width>256 or tight.height>256:raise ValueError('Runtime max256 exceeded: '+name)
            cleaned=BASE/'cleaned'/kind/(name+'.png');runtime=OUT/('Buttons' if row==6 else 'Icons')/(name+'.png')
            cleaned.parent.mkdir(parents=True,exist_ok=True);runtime.parent.mkdir(parents=True,exist_ok=True)
            tight.save(cleaned);runtime.write_bytes(cleaned.read_bytes())
            pixels=list(tight.get_flattened_data());original=list(source.crop(crop).get_flattened_data())
            if any(a>0 and p!=original[i] for i,p in enumerate(pixels) for a in [p[3]]):raise ValueError('Retained RGBA changed: '+name)
            box=tight.getchannel('A').getbbox()
            if box[0]<2 or box[1]<2 or box[2]>tight.width-2 or box[3]>tight.height-2:raise ValueError('Missing padding: '+name)
            records.append({'name':name,'source':cleaned.relative_to(BASE).as_posix(),'source_sha256':hashlib.sha256(cleaned.read_bytes()).hexdigest(),'master_crop':crop,'component_parts':len(parts),'size':tight.size,'file':runtime.relative_to(ROOT).as_posix(),'sha256':hashlib.sha256(runtime.read_bytes()).hexdigest()})
            x=col*200;y=row*200
            draw.rectangle((x+3,y+3,x+97,y+149),fill='#f9f6ff');draw.rectangle((x+100,y+3,x+197,y+149),fill='#21172d')
            small=tight.copy();small.thumbnail((91,130),Image.Resampling.LANCZOS)
            for bx in (x+4,x+101):review.paste(small,(bx+(91-small.width)//2,y+8+(130-small.height)//2),small)
            for size,bx in [(24,x+5),(32,x+40),(48,x+82)]:
                icon=tight.copy();icon.thumbnail((size,size),Image.Resampling.LANCZOS);review.paste(icon,(bx,y+151),icon)
            draw.text((x+132,y+164),name,fill='#342441')
    if hashlib.sha256(master.read_bytes()).hexdigest()!=digest:raise ValueError('Master modified')
    review.save(BASE/'prepared-review.png')
    (BASE/'unity-manifest.json').write_text(json.dumps({'status':'PASS','master_sha256':digest,'method':'Alpha128 components>=64px grouped by inspected semantic cells;2px support dilation, isolate object and crop with2px padding. No resizing or recoloring; retained RGBA exact.','assets':records},indent=2)+'\n')
    print('PASS:36 icons and6 buttons isolated with unchanged retained RGBA; master preserved')

if __name__=='__main__':main()
