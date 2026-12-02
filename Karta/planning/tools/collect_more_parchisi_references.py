"""Append official App Store screenshots without replacing existing reference bytes."""
from pathlib import Path
from datetime import datetime, timezone
from urllib.request import Request, urlopen
import hashlib, json
from PIL import Image
from io import BytesIO

ROOT=Path(__file__).resolve().parents[1]
OUT=ROOT/'references'/'parchisi-star'
LOOKUP='https://itunes.apple.com/lookup?id=1211118856&country=gb'
PAGE='https://apps.apple.com/gb/app/parchisi-star/id1211118856'

def fetch(url):
    with urlopen(Request(url,headers={'User-Agent':'Mozilla/5.0'}),timeout=30) as response:
        return response.read(),response.headers.get('Content-Type',''),response.geturl()

def main():
    data,_,_=fetch(LOOKUP)
    app=json.loads(data)['results'][0]
    if app.get('trackId')!=1211118856 or 'Gameberry' not in app.get('artistName',''):
        raise RuntimeError('Unexpected publisher or app')
    records=json.loads((OUT/'manifest.json').read_text(encoding='utf-8'))
    known={r['sha256'] for r in records}
    urls=list(dict.fromkeys(app.get('screenshotUrls',[])+app.get('ipadScreenshotUrls',[])))[:8]
    added=[]
    for index,url in enumerate(urls,1):
        if not url.startswith('https://') or 'mzstatic.com/' not in url:
            raise RuntimeError('Unexpected public screenshot host')
        image,mime,resolved=fetch(url)
        digest=hashlib.sha256(image).hexdigest()
        if digest in known: continue
        with Image.open(BytesIO(image)) as decoded:
            decoded.load();width,height=decoded.size;ext={'PNG':'png','JPEG':'jpg','WEBP':'webp'}[decoded.format]
        filename=f'appstore-gb-{index:02}.{ext}'
        path=OUT/filename
        if path.exists() and path.read_bytes()!=image:
            filename=f'appstore-gb-{index:02}-{digest[:8]}.{ext}';path=OUT/filename
        path.write_bytes(image)
        record={'file':filename,'source_page':PAGE,'metadata_url':LOOKUP,'image_url':url,'resolved_url':resolved,
            'retrieved_at_utc':datetime.now(timezone.utc).isoformat(),'mime':mime,'bytes':len(image),
            'sha256':digest,'width':width,'height':height,'caption':'Official App Store Parchisi STAR promotional screenshot',
            'usage':'Reference and analysis only; no production reuse license established','publisher':'Gameberry Labs via Apple App Store'}
        records.append(record);added.append(filename);known.add(digest)
    (OUT/'manifest.json').write_text(json.dumps(records,indent=2,ensure_ascii=False),encoding='utf-8')
    print(json.dumps({'added':added,'total_references':len(records),'app':app.get('trackName'),'publisher':app.get('artistName')}))

if __name__=='__main__':main()
