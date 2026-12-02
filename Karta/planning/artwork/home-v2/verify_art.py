"""Check retained sources, runtime derivatives and Unity import metadata."""
from pathlib import Path
import hashlib,json,re
from PIL import Image
BASE=Path(__file__).resolve().parent
ROOT=BASE.parents[2]
def sha(path):return hashlib.sha256(path.read_bytes()).hexdigest()
def main():
    manifest=json.loads((BASE/'manifest.json').read_text(encoding='utf-8'));errors=[]
    if len(manifest['assets'])!=12:errors.append('Expected12 assets')
    for asset in manifest['assets']:
        source=BASE/asset['source'];runtime=ROOT/asset['file'];prompt=BASE/asset['prompt']
        if sha(source)!=asset['master_sha256'] or sha(runtime)!=asset['sha256']:errors.append('Hash mismatch: '+asset['name'])
        if not prompt.is_file() or not prompt.read_text(encoding='utf-8').strip():errors.append('Missing prompt')
        with Image.open(runtime) as im:
            if list(im.size)!=asset['size'] or im.mode!='RGBA':errors.append('Size/mode: '+asset['name'])
            if asset['name']=='ad-icon' and im.getchannel('A').getextrema()!=(0,255):errors.append('Ad alpha missing')
        meta=runtime.with_suffix('.png.meta').read_text(encoding='utf-8')
        for key,value in {'enableMipMap':'0','isReadable':'0','nPOTScale':'0','alphaIsTransparency':'1','maxTextureSize':'1024','textureCompression':'0'}.items():
            if not re.search(r'^\s*'+key+': '+value+r'\s*$',meta,re.M):errors.append(asset['name']+' importer: '+key)
    fonts=ROOT/'tooling/unity-smoke-test/Assets/JalsaFamily/Fonts'
    font_records=[]
    for name,url in [('BalooBhaijaan2.ttf','https://raw.githubusercontent.com/google/fonts/main/ofl/baloobhaijaan2/BalooBhaijaan2%5Bwght%5D.ttf'),('BalooBhaijaan2Bold.ttf','https://raw.githubusercontent.com/EkType/Baloo2-Variable/master/fonts/ttf/BalooBhaijaan2/BalooBhaijaan2-Bold.ttf'),('BalooBhaijaan2-OFL.txt','https://raw.githubusercontent.com/google/fonts/main/ofl/baloobhaijaan2/OFL.txt')]:
        path=fonts/name;font_records.append({'file':path.relative_to(ROOT).as_posix(),'source':url,'sha256':sha(path),'downloaded':'2026-11-30'})
    if 'SIL OPEN FONT LICENSE' not in (fonts/'BalooBhaijaan2-OFL.txt').read_text(encoding='utf-8-sig'):errors.append('Font license missing')
    result={'status':'FAIL' if errors else 'PASS','assets':12,'source_and_runtime_hashes':'checked','import_metadata':'checked','fonts':font_records,'errors':errors,'device_performance':'NOT TESTED'}
    (BASE/'verification-result.json').write_text(json.dumps(result,indent=2)+'\n',encoding='utf-8');print(json.dumps(result,indent=2))
    if errors:raise SystemExit(1)
if __name__=='__main__':main()
