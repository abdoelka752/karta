"""Authorized edge cleanup, saved as new derivatives. Never overwrites source cuts.
Retain substantial alpha128 components, plus a two-pixel antialias safety margin.
No resizing, recoloring of visible pixels, silhouette erosion, sharpening or repaint.
"""
from pathlib import Path
from collections import deque
import json,hashlib,zipfile
from PIL import Image,ImageDraw,ImageFilter

BASE=Path(__file__).resolve().parent

def retained_core(alpha):
    w,h=alpha.size;mask=bytearray(1 if v>=128 else 0 for v in alpha.tobytes())
    core=bytearray(w*h);kept=[];discarded=[]
    for start in range(w*h):
        if not mask[start]:continue
        mask[start]=0;q=deque([start]);part=[]
        while q:
            p=q.popleft();part.append(p);y,x=divmod(p,w)
            for n in ((p-1 if x else -1),(p+1 if x<w-1 else -1),p-w,p+w):
                if 0<=n<w*h and mask[n]:mask[n]=0;q.append(n)
        if len(part)>=64:
            kept.append(len(part))
            for p in part:core[p]=255
        else:discarded.append(len(part))
    im=Image.frombytes('L',(w,h),bytes(core))
    return im,kept,discarded

def build_evidence(records):
    # Paired compositing/size evidence; these sheets are never sprite sources.
    page=Image.new('RGB',(1440,7*222),(230,226,239));d=ImageDraw.Draw(page)
    for i,r in enumerate(records):
        x=(i%6)*240;y=(i//6)*222
        d.rectangle((x+3,y+3,x+117,y+166),fill='#F7F4FC');d.rectangle((x+120,y+3,x+236,y+166),fill='#21172D')
        clean=Image.open(BASE/r['file']);preview=clean.copy();preview.thumbnail((112,150),Image.Resampling.LANCZOS)
        for bx in (x+4,x+121):page.paste(preview,(bx+(112-preview.width)//2,y+9+(150-preview.height)//2),preview)
        # Actual icon graphic scaled into32/48 boxes; square source remains unchanged.
        for n,bx in [(32,x+8),(48,x+57)]:
            small=clean.copy();small.thumbnail((n,n),Image.Resampling.LANCZOS);page.paste(small,(bx,y+169),small)
        d.text((x+116,y+184),r['name'],fill='#352642')
    page.save(BASE/'cleaned-light-dark-review.png')
    names=['Trophy','Speaker','Friends','Mic','PrimaryPurple']
    compare=Image.new('RGB',(1000,len(names)*220),'#E6E2EF');draw=ImageDraw.Draw(compare)
    for row,name in enumerate(names):
        r=next(r for r in records if r['name']==name)
        for col,(file,bg) in enumerate([(r['input'],'#F7F4FC'),(r['file'],'#F7F4FC'),(r['input'],'#21172D'),(r['file'],'#21172D')]):
            draw.rectangle((col*250+4,row*220+4,col*250+246,row*220+196),fill=bg)
            sprite=Image.open(BASE/file);sprite.thumbnail((230,184),Image.Resampling.LANCZOS)
            compare.paste(sprite,(col*250+(250-sprite.width)//2,row*220+8+(184-sprite.height)//2),sprite)
            draw.text((col*250+10,row*220+200),name+(' BEFORE' if col%2==0 else ' AFTER'),fill='#352642')
    compare.save(BASE/'edge-cleanup-before-after.png')

def main():
    source=json.loads((BASE/'sliced-manifest.json').read_text(encoding='utf-8'))
    records=[];errors=[]
    for item in source['assets']:
        inp=BASE/item['file'];before_hash=hashlib.sha256(inp.read_bytes()).hexdigest()
        if before_hash!=item['sha256']:raise ValueError('Source changed: '+item['name'])
        original=Image.open(inp).convert('RGBA');alpha=original.getchannel('A')
        core,kept,discarded=retained_core(alpha)
        support=core.filter(ImageFilter.MaxFilter(5)).tobytes();corebytes=core.tobytes()
        before=list(original.get_flattened_data());after=[];removed=0;protected=0
        for idx,(red,green,blue,a) in enumerate(before):
            new_a=a if support[idx] else 0
            if a>0 and new_a==0:removed+=1
            if corebytes[idx] and a!=new_a:protected+=1
            after.append((red,green,blue,new_a) if new_a else (0,0,0,0))
        result=Image.new('RGBA',original.size);result.putdata(after)
        relative=Path('cleaned')/item['kind']/(item['name']+'.png');out=BASE/relative;out.parent.mkdir(parents=True,exist_ok=True);result.save(out)
        with Image.open(out) as saved:
            pixels=list(saved.get_flattened_data())
            if any(a>0 and (r,g,b)!=(before[i][0],before[i][1],before[i][2]) for i,(r,g,b,a) in enumerate(pixels)):errors.append('Visible RGB changed: '+item['name'])
            if any(a>before[i][3] for i,(_,_,_,a) in enumerate(pixels)):errors.append('Alpha increased: '+item['name'])
            if protected:errors.append('Protected silhouette removed: '+item['name'])
            a=saved.getchannel('A');box=a.getbbox()
            if box is None or box[0]<8 or box[1]<8 or box[2]>saved.width-8 or box[3]>saved.height-8:errors.append('Missing safe padding: '+item['name'])
        if hashlib.sha256(inp.read_bytes()).hexdigest()!=before_hash:errors.append('Input modified: '+item['name'])
        records.append({'name':item['name'],'kind':item['kind'],'input':item['file'],'file':relative.as_posix(),'size':list(result.size),'source_sha256':before_hash,'sha256':hashlib.sha256(out.read_bytes()).hexdigest(),'removed_exterior_pixels':removed,'kept_core_component_areas':kept,'discarded_small_core_areas':discarded,'protected_pixels_removed':protected})
    if hashlib.sha256((BASE/'icons-buttons-sheet.png').read_bytes()).hexdigest()!=source['master_sha256']:errors.append('Master modified')
    report={'status':'FAIL' if errors else 'PASS','assets':records,'icons':36,'buttons':6,'removed_exterior_pixels':sum(r['removed_exterior_pixels'] for r in records),'method':'Alpha-only exterior speck removal. Keep components>=64 pixels at alpha>=128, then expand support2px. Original alpha and RGB preserved for retained visible pixels; transparent pixels zero-filled. No resampling or repaint.','errors':errors,'limits':'Desktop compositing and static size review only; no Unity/device integration or universal edge-quality certification.'}
    (BASE/'cleaned-manifest.json').write_text(json.dumps(report,indent=2)+'\n',encoding='utf-8')
    build_evidence(records)
    with zipfile.ZipFile(BASE/'painted-icons-cleaned-v1.zip','w',zipfile.ZIP_DEFLATED) as z:
        for r in records:z.write(BASE/r['file'],r['file'])
        z.write(BASE/'cleaned-manifest.json','cleaned-manifest.json')
        z.write(BASE/'cleaned/README.md','cleaned/README.md')
    print(json.dumps({k:v for k,v in report.items() if k!='assets'},indent=2))
    raise SystemExit(bool(errors))

if __name__=='__main__':main()
