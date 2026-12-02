"""Bounded derivatives only; retain generation masters unchanged."""
from pathlib import Path
import hashlib,json
from PIL import Image,ImageDraw
BASE=Path(__file__).resolve().parent
ROOT=BASE.parents[2]
OUT=ROOT/'tooling/unity-smoke-test/Assets/JalsaFamily/Resources/JalsaHomeV2'
SIZES={'background':(683,1024),'ad-icon':(128,128),**{n:(512,342) for n in ['ronda','hez2','quinza','touti','parchisi','draughts','chess']},**{n:(768,320) for n in ['event-cards','event-parchisi','event-friends']}}
def sha(path):return hashlib.sha256(path.read_bytes()).hexdigest()
def main():
    OUT.mkdir(parents=True,exist_ok=True);records=[]
    review=Image.new('RGB',(1280,1080),'#27183f');draw=ImageDraw.Draw(review)
    for i,(name,size) in enumerate(SIZES.items()):
        source=BASE/'masters'/(name+'.png');source_sha=sha(source)
        im=Image.open(source).convert('RGBA');source_size=im.size;crop=None
        if name=='ad-icon':crop=im.getchannel('A').getbbox();im=im.crop(crop)
        im.thumbnail(size,Image.Resampling.LANCZOS);target=OUT/(name+'.png');im.save(target)
        assert sha(source)==source_sha,'Master changed'
        if name=='ad-icon':assert im.getchannel('A').getextrema()==(0,255),'Missing alpha'
        records.append({'name':name,'source':'masters/'+name+'.png','master_sha256':source_sha,'source_size':source_size,'crop':crop,'file':target.relative_to(ROOT).as_posix(),'size':im.size,'sha256':sha(target),'prompt':'prompts/'+name+'.txt'})
        preview=im.copy();preview.thumbnail((304,312),Image.Resampling.LANCZOS);x=i%4*320;y=i//4*360
        review.paste(preview,(x+8+(304-preview.width)//2,y+8+(312-preview.height)//2),preview);draw.text((x+12,y+330),name,fill='#fff1cb')
    review.save(BASE/'asset-review.png')
    (BASE/'manifest.json').write_text(json.dumps({'status':'PASS','assets':records,'runtime_rgba_bytes':sum(r['size'][0]*r['size'][1]*4 for r in records),'method':'12 separate built-in image_gen calls. Proportional Lanczos downsample; ad icon alpha-bound crop. V1 logo reused unchanged.','limits':'Discovery illustrations only, not playable decks or rule diagrams. Storage estimate is not device memory measurement.'},indent=2)+'\n',encoding='utf-8')
    print('PASS:12 Home V2 exports, original masters preserved')
if __name__=='__main__':main()
