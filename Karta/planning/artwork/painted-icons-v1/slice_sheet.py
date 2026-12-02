"""Non-destructive, pixel-preserving cuts authorized by the user's 'next'.
No redraw, resampling, thresholding of exported pixels, or alpha cleanup.
"""
from pathlib import Path
from collections import defaultdict
import hashlib,json
from PIL import Image,ImageDraw

BASE=Path(__file__).resolve().parent
MASTER=BASE/'icons-buttons-sheet.png'
ROWS=[
['Home','Rooms','Chat','Friends','Profile','Settings'],
['Back','Cards','Dice','Draughts','Chess','Mic'],
['Coin','Trophy','Sword','Club','Plus','Lock'],
['Bell','Heart','ToolsGrid','Share','Speaker','SpeakerMuted'],
['Music','Minimize','Power','Tasks','Calendar','Crown'],
['Level','People','Check','Close','Play','Shop'],
['PrimaryPurple','SecondaryCyan','AcceptGreen','DeclineCoral','RewardYellow','DisabledGray']]
CENTERS=[118,309,493,665,847,1037]

def main():
    source=Image.open(MASTER).convert('RGBA')
    original_hash=hashlib.sha256(MASTER.read_bytes()).hexdigest()
    evidence=json.loads((BASE/'verification-result.json').read_text(encoding='utf-8'))
    if evidence['sha256']!=original_hash:raise ValueError('Master changed; inspect again before slicing')
    groups=defaultdict(list)
    for item in evidence['components']:
        x0,y0,x1,y1=item['bbox'];cy=(y0+y1)/2
        row=next((i for i,v in enumerate([250,460,650,830,1015,1210]) if cy<v),6)
        col=min(range(6),key=lambda i:abs((x0+x1)/2-CENTERS[i]))
        groups[row,col].append(item['bbox'])
    if len(groups)!=42:raise ValueError(f'Expected42 semantic groups; found{len(groups)}')
    records=[];errors=[]
    for row,names in enumerate(ROWS):
        kind='buttons' if row==6 else 'icons'
        (BASE/'sliced'/kind).mkdir(parents=True,exist_ok=True)
        for col,name in enumerate(names):
            parts=groups[row,col]
            # Speaker body and detached sound waves are intentionally one asset.
            bbox=[max(0,min(p[0] for p in parts)-4),max(0,min(p[1] for p in parts)-4),min(source.width,max(p[2] for p in parts)+4),min(source.height,max(p[3] for p in parts)+4)]
            crop=source.crop(bbox)
            size=(256,128) if row==6 else (256,256)
            result=Image.new('RGBA',size,(0,0,0,0))
            offset=((size[0]-crop.width)//2,(size[1]-crop.height)//2)
            if min(offset)<8:raise ValueError(f'Insufficient export padding: {name}')
            # No mask: pasting RGBA directly preserves the original alpha exactly.
            result.paste(crop,offset)
            relative=Path('sliced')/kind/(name+'.png');path=BASE/relative;result.save(path)
            with Image.open(path) as saved:
                restored=saved.crop((offset[0],offset[1],offset[0]+crop.width,offset[1]+crop.height))
                if restored.tobytes()!=crop.tobytes():errors.append('Changed pixels: '+name)
                alpha=saved.getchannel('A')
                edges=[alpha.crop((0,0,size[0],1)),alpha.crop((0,size[1]-1,size[0],size[1])),alpha.crop((0,0,1,size[1])),alpha.crop((size[0]-1,0,size[0],size[1]))]
                if any(e.getextrema()[1]>0 for e in edges):errors.append('Nontransparent border: '+name)
                if alpha.getextrema()!=(0,255):errors.append('Alpha range: '+name)
            records.append({'name':name,'kind':kind,'row':row+1,'column':col+1,'file':relative.as_posix(),'master_crop':bbox,'paste_offset':list(offset),'size':list(size),'component_parts':len(parts),'crop_rgba_sha256':hashlib.sha256(crop.tobytes()).hexdigest(),'sha256':hashlib.sha256(path.read_bytes()).hexdigest()})
    if hashlib.sha256(MASTER.read_bytes()).hexdigest()!=original_hash:errors.append('Master was modified')
    report={'status':'FAIL' if errors else 'PASS','icons':36,'buttons':6,'master_sha256':original_hash,'method':'Alpha128 connected components group discovery; rectangular crops expanded4px. Export keeps all source RGBA pixels within each crop unchanged. No alpha threshold applied to exports.','errors':errors,'assets':records,'aliases_for_future_import':{'Cup':'Trophy'},'limits':'Not integrated in Unity. No runtime, nine-slice, touch or device test. Existing fringe pixels remain; review at small sizes before production.'}
    (BASE/'sliced-manifest.json').write_text(json.dumps(report,indent=2)+'\n',encoding='utf-8')
    figures=[]
    for r in records:
        figures.append('<figure><div class="preview"><img src="'+r['file']+'" alt="'+r['name']+'"></div><figcaption>'+r['name']+'</figcaption><div class="sizes"><img width="32" height="32" src="'+r['file']+'" alt="32px"><img width="48" height="48" src="'+r['file']+'" alt="48px"></div></figure>')
    (BASE/'sliced-gallery.html').write_text('<!doctype html><meta charset="utf-8"><title>Painted icon cuts</title><style>body{font:15px system-ui;margin:28px;background:#eeeaf8;color:#30213f}.grid{display:flex;gap:12px;flex-wrap:wrap}figure{margin:0;background:white;padding:12px;border-radius:12px;width:160px}.preview{height:130px;display:flex;align-items:center;justify-content:center;background:repeating-conic-gradient(#393249 0% 25%,#504460 0% 50%) 50%/16px 16px;border-radius:8px}.preview img{max-width:150px;max-height:120px}figcaption{margin:8px 0}.sizes{display:flex;align-items:center;gap:20px;background:#f3f0fc;padding:8px}</style><h1>36 original icon cuts +6 blank buttons</h1><p>Source pixels and alpha preserved. Small-size views below each asset are browser-scaled previews, not new source exports.</p><div class="grid">'+''.join(figures)+'</div>',encoding='utf-8')
    # Contact sheet is review evidence only; exported sprites remain unchanged.
    sheet=Image.new('RGB',(1200,7*200),(243,240,252));draw=ImageDraw.Draw(sheet)
    for r in records:
        x=(r['column']-1)*200;y=(r['row']-1)*200
        draw.rounded_rectangle((x+6,y+6,x+194,y+191),12,fill=(255,255,255))
        sprite=Image.open(BASE/r['file']);sprite.thumbnail((160,148),Image.Resampling.LANCZOS)
        sheet.paste(sprite,(x+(200-sprite.width)//2,y+12+(148-sprite.height)//2),sprite)
        draw.text((x+12,y+169),r['name'],fill=(58,43,79))
    sheet.save(BASE/'sliced-contact-sheet.png')
    print(json.dumps({k:v for k,v in report.items() if k!='assets'},indent=2))
    raise SystemExit(bool(errors))

if __name__=='__main__':main()
