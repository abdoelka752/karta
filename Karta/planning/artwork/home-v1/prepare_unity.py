"""Export bounded runtime resolutions; preserve generation masters and prompts."""
from pathlib import Path
import hashlib,json
from PIL import Image,ImageDraw

BASE=Path(__file__).resolve().parent
ROOT=BASE.parents[2]
OUT=ROOT/'tooling/unity-smoke-test/Assets/JalsaFamily/Resources/JalsaHomeV1'
SIZES={'background':(576,1024),'logo':(512,512),'event':(768,256),'ronda':(512,320),'hez2':(512,320),'quinza':(512,320),'touti':(512,320),'parchisi':(512,320),'draughts':(512,320),'chess':(512,320)}

def main():
    OUT.mkdir(parents=True,exist_ok=True);records=[]
    review=Image.new('RGB',(1280,1100),'#27183f');draw=ImageDraw.Draw(review)
    for i,(name,size) in enumerate(SIZES.items()):
        master=BASE/'masters'/(name+'.png');original_hash=hashlib.sha256(master.read_bytes()).hexdigest()
        im=Image.open(master).convert('RGBA');original_size=im.size
        crop=None
        if name=='logo':
            crop=im.getchannel('A').getbbox();im=im.crop(crop)
        im.thumbnail(size,Image.Resampling.LANCZOS)
        target=OUT/(name+'.png');im.save(target)
        if hashlib.sha256(master.read_bytes()).hexdigest()!=original_hash:raise ValueError('Master modified')
        if name=='logo' and im.getchannel('A').getextrema()!=(0,255):raise ValueError('Logo transparency missing')
        records.append({'name':name,'source':'masters/'+name+'.png','master_sha256':original_hash,'source_size':original_size,'crop':crop,'file':target.relative_to(ROOT).as_posix(),'size':im.size,'sha256':hashlib.sha256(target.read_bytes()).hexdigest(),'prompt':'prompts/'+name+'.txt'})
        x=(i%4)*320;y=(i//4)*360
        preview=im.copy();preview.thumbnail((304,316),Image.Resampling.LANCZOS)
        review.paste(preview,(x+8+(304-preview.width)//2,y+8+(316-preview.height)//2),preview)
        draw.text((x+12,y+330),name,fill='#fff1cb')
    review.save(BASE/'asset-review.png')
    (BASE/'manifest.json').write_text(json.dumps({'status':'PASS','assets':records,'runtime_rgba_bytes':sum(r['size'][0]*r['size'][1]*4 for r in records),'method':'Each asset generated separately with built-in image_gen; masters preserved; proportional offline Lanczos downsample, logo alpha-bound crop. No runtime generation.','limits':'Illustrative banners are not playable card faces or authoritative rule diagrams. Texture byte estimate is not measured app/device memory.'},indent=2)+'\n')
    print('PASS:10 runtime art assets; all masters preserved')

if __name__=='__main__':main()
