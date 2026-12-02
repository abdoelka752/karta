"""Check source provenance and the actual Unity import metadata after refresh."""
from pathlib import Path
import hashlib,json,re,sys

ROOT=Path(__file__).resolve().parents[2]
BASE=ROOT/'planning/artwork'/(sys.argv[1] if len(sys.argv)>1 else 'reference-icons-v2')
manifest=json.loads((BASE/'unity-manifest.json').read_text())
errors=[]
for item in manifest['assets']:
    path=ROOT/item['file']
    if hashlib.sha256(path.read_bytes()).hexdigest()!=item['sha256']:errors.append('Changed runtime pixels: '+item['name'])
    source=BASE/item['source']
    if hashlib.sha256(source.read_bytes()).hexdigest()!=item['source_sha256']:errors.append('Changed cleaned source: '+item['name'])
    meta=Path(str(path)+'.meta')
    if not meta.exists():errors.append('Not imported: '+item['name']);continue
    text=meta.read_text()
    for key,value in {'enableMipMap':0,'nPOTScale':0,'alphaIsTransparency':1}.items():
        values=re.findall(r'^\s*'+key+r':\s*(\d+)\s*$',text,re.M)
        if not values or any(int(v)!=value for v in values):errors.append('Wrong '+key+': '+item['name'])
    # Unity retains dormant platform values even with overridden:0. Validate the
    # default platform plus active overrides, not unused serialized legacy fields.
    platforms=re.findall(r'buildTarget: ([^\n]+)(.*?)(?=\n  - serializedVersion:|\n  spriteSheet:)',text,re.S)
    for target,block in platforms:
        overridden=re.search(r'overridden:\s*(\d+)',block)
        if target.strip()!='DefaultTexturePlatform' and (not overridden or overridden[1]=='0'):continue
        for key,value in {'textureCompression':0,'maxTextureSize':256}.items():
            found=re.search(key+r':\s*(\d+)',block)
            if not found or int(found[1])!=value:errors.append('Wrong '+target.strip()+' '+key+': '+item['name'])
    if not any(target.strip()=='DefaultTexturePlatform' for target,_ in platforms):errors.append('No default platform: '+item['name'])
report={'status':'FAIL' if errors else 'PASS','assets':len(manifest['assets']),'checks':'Runtime/source SHA256 and actual imported metadata: native NPOT, no mipmaps, alpha, uncompressed, max256.','errors':errors,'limits':'Import configuration is not mobile performance evidence.'}
(BASE/'unity-import-verification.json').write_text(json.dumps(report,indent=2)+'\n')
print(json.dumps(report,indent=2))
raise SystemExit(bool(errors))
