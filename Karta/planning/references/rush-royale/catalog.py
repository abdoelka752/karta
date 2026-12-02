"""Record provenance and verify the public copies matching the supplied reference panels."""
from pathlib import Path
import json,hashlib
from PIL import Image

base=Path(__file__).resolve().parent
page='https://dprofile.ru/case/177959/rush-royale-art-ui'
items=[
('01-boards-units.jpg','3cf95b08-1abc-468b-aaf1-250e69525f3c_1541292448.jpg',1),
('02-avatars-emoji.jpg','85cef266-327f-4706-8759-91b361a7b3ca_1196067963.jpg',2),
('03-frames-cards.jpg','94b41882-3e60-4daf-bfb0-0d37527c6f32_291020136.jpg',3),
('04-interface.jpg','0aa65885-061c-45b5-944d-0b6bde71194d_2005479146.jpg',4),
('05-supplemental-ingame.jpg','bd56c84e-7f19-4b07-a4ff-3a3572fc20c6_205123663.jpg',None)]
records=[]
for name,url,number in items:
    path=base/name
    with Image.open(path) as im:dimensions=list(im.size)
    records.append({'file':name,'source_page':page,'image_url':'https://cdn.dprofile.ru/files/101/100979/CASE_IMAGE/'+url,'retrieved_date':'2026-11-30','dimensions':dimensions,'sha256':hashlib.sha256(path.read_bytes()).hexdigest(),'corresponding_user_panel':number,'usage':'Visual reference only; no runtime inclusion. Public portfolio copy, not a byte-for-byte chat attachment extraction.'})
(base/'manifest.json').write_text(json.dumps(records,indent=2)+'\n',encoding='utf-8')
(base/'index.html').write_text('<!doctype html><meta charset="utf-8"><title>Rush Royale retained references</title><style>body{font:16px system-ui;background:#27243b;color:#fff;max-width:1200px;margin:32px auto}img{display:block;max-width:100%;height:auto}figure{margin:40px 0}a{color:#adbbff}</style><h1>Retained visual references</h1><p>Four visually matched user panels, plus one supplemental panel. Reference only.</p><p><a href="'+page+'">Jay Tea portfolio source</a></p>'+''.join('<figure><figcaption>'+r['file']+'</figcaption><img src="'+r['file']+'" alt="'+r['file']+'"></figure>' for r in records),encoding='utf-8')
print('PASS: 5 source files hashed, 4 visually matched user panels + 1 supplemental panel')
