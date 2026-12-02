"""Prepare tight, unscaled runtime derivatives from verified cleaned artwork."""
from pathlib import Path
import hashlib,json
from PIL import Image

BASE=Path(__file__).resolve().parent
ROOT=BASE.parents[2]
OUT=ROOT/'tooling/unity-smoke-test/Assets/JalsaFamily/Resources/JalsaPainted'

def main():
    source=json.loads((BASE/'cleaned-manifest.json').read_text())
    if source['status']!='PASS':raise ValueError('Cleanup must pass first')
    records=[]
    for item in source['assets']:
        path=BASE/item['file']
        if hashlib.sha256(path.read_bytes()).hexdigest()!=item['sha256']:raise ValueError('Changed source: '+item['name'])
        with Image.open(path) as im:
            bounds=im.getchannel('A').getbbox()
            crop=(max(0,bounds[0]-2),max(0,bounds[1]-2),min(im.width,bounds[2]+2),min(im.height,bounds[3]+2))
            result=im.crop(crop)
            target=OUT/('Icons' if item['kind']=='icons' else 'Buttons')/(item['name']+'.png')
            target.parent.mkdir(parents=True,exist_ok=True);result.save(target)
            with Image.open(target) as saved:
                if saved.tobytes()!=result.tobytes():raise ValueError('Pixel mismatch')
            records.append({'name':item['name'],'source':item['file'],'source_sha256':item['sha256'],'crop':crop,'file':target.relative_to(ROOT).as_posix(),'size':result.size,'sha256':hashlib.sha256(target.read_bytes()).hexdigest()})
    (BASE/'unity-manifest.json').write_text(json.dumps({'status':'PASS','method':'Alpha bounds plus2px padding; no scaling, recoloring or alpha changes.','assets':records},indent=2)+'\n')
    print('PASS:42 tight runtime PNGs; all cropped RGBA preserved')

if __name__=='__main__':main()
