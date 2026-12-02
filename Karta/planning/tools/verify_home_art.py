"""Verify generated-art provenance, dimensions and actual native import settings."""
from pathlib import Path
import hashlib,json,re
from PIL import Image
ROOT=Path(__file__).resolve().parents[2]
BASE=ROOT/'planning/artwork/home-v1'
manifest=json.loads((BASE/'manifest.json').read_text());errors=[]
for item in manifest['assets']:
    master=BASE/item['source'];runtime=ROOT/item['file']
    for path,key in [(master,'master_sha256'),(runtime,'sha256')]:
        if hashlib.sha256(path.read_bytes()).hexdigest()!=item[key]:errors.append('Changed artwork: '+item['name'])
    with Image.open(runtime) as im:
        if list(im.size)!=item['size'] or max(im.size)>1024:errors.append('Wrong dimensions: '+item['name'])
        if item['name']=='logo' and im.getchannel('A').getextrema()!=(0,255):errors.append('Logo alpha missing')
    meta=Path(str(runtime)+'.meta')
    if not meta.exists():errors.append('Not imported: '+item['name']);continue
    text=meta.read_text()
    for key,value in {'enableMipMap':0,'nPOTScale':0,'alphaIsTransparency':1,'isReadable':0}.items():
        found=re.search(r'^\s*'+key+r':\s*(\d+)\s*$',text,re.M)
        if not found or int(found[1])!=value:errors.append('Wrong '+key+': '+item['name'])
    for target,block in re.findall(r'buildTarget: ([^\n]+)(.*?)(?=\n  - serializedVersion:|\n  spriteSheet:)',text,re.S):
        override=re.search(r'overridden:\s*(\d+)',block)
        if target.strip()!='DefaultTexturePlatform' and (not override or override[1]=='0'):continue
        for key,value in {'maxTextureSize':1024,'textureCompression':0}.items():
            found=re.search(key+r':\s*(\d+)',block)
            if not found or int(found[1])!=value:errors.append('Wrong '+target.strip()+' '+key+': '+item['name'])
result={'status':'FAIL' if errors else 'PASS','assets':len(manifest['assets']),'raw_rgba_bytes':manifest['runtime_rgba_bytes'],'errors':errors,'scope':'Source/runtime hashes, dimensions, logo alpha and import metadata. Not mobile memory/performance or renderer evidence.'}
(BASE/'verification-result.json').write_text(json.dumps(result,indent=2)+'\n')
print(json.dumps(result,indent=2));raise SystemExit(bool(errors))
