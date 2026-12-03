"""Build a static gallery and validate native evidence without editing image pixels."""
import argparse, collections, hashlib, html, json, struct
from pathlib import Path

parser=argparse.ArgumentParser()
parser.add_argument('run',type=Path)
parser.add_argument('--screen',default='Full Profile')
args=parser.parse_args()
run=args.run
report=json.loads((run/'unity-ui-review.json').read_text(encoding='utf-8-sig'))
frames=report['frames']
counts=collections.Counter(f['file'] for f in frames)
errors=[]
if report['status']!='PASS' or report['errors']: errors.append('Native report did not pass')
if any(v!=1 for v in counts.values()): errors.append('Duplicate evidence filenames')
images=[]
for frame in frames:
    path=run/frame['file']
    if not path.is_file(): errors.append('Missing '+frame['file']); continue
    raw=path.read_bytes()
    if raw[:8]!=b'\x89PNG\r\n\x1a\n': errors.append('Not PNG '+path.name); continue
    width,height=struct.unpack('>II',raw[16:24])
    if (width,height)!=(frame['width']*2,frame['height']*2): errors.append('Unexpected raster dimensions '+path.name)
    images.append(dict(file=path.name,sha256=hashlib.sha256(raw).hexdigest(),width=width,height=height))
if any(f['variant'].startswith('self-tier-') for f in frames):
    expected={(lang,w,h,level,state) for lang in ('Darija','French','English') for w,h in ((360,740),(360,800),(390,844),(430,932)) for level in (3,6,10,15) for state in ('self','friend','nonfriend','blocked','honor','missing')}
    actual=set()
    for f in frames:
        if '-tier-' in f['variant']:
            state,level=f['variant'].split('-tier-')
            actual.add((f['language'],f['width'],f['height'],int(level),state))
    if expected!=actual: errors.append('Size/locale/tier/state matrix incomplete')
result=dict(status='FAIL' if errors else 'PASS',nativeChecks=len(report['checks']),reportedFrames=len(frames),uniqueScreenshots=len(counts),logicalSizes=sorted({f"{f['width']}x{f['height']}" for f in frames}),rasterScale=2,errors=errors,images=images)
(run/'evidence-verification.json').write_text(json.dumps(result,indent=2),encoding='utf-8')
options=lambda values: '<option value="">All</option>'+''.join('<option>'+html.escape(v)+'</option>' for v in sorted(set(values)))
selectors=''.join(f'<label>{label} <select id="{key}">{options(values)}</select></label>' for key,label,values in [('lang','Language',[f['language'] for f in frames]),('size','Size',[f"{f['width']}x{f['height']}" for f in frames]),('state','State',[f['variant'] for f in frames])])
cards=[]
for f in frames:
    file=html.escape(f['file'],quote=True); lang=html.escape(f['language'],quote=True); size=f"{f['width']}x{f['height']}"; state=html.escape(f['variant'],quote=True)
    cards.append(f'<article data-lang="{lang}" data-size="{size}" data-state="{state}"><h2>{lang} / {size} / {state}</h2><a href="{file}"><img loading="lazy" src="{file}" alt="{file}"></a><a href="{file}">Full screenshot</a></article>')
page='''<!doctype html><html lang="en"><meta charset="utf-8"><meta name="viewport" content="width=device-width"><title>Actual Unity Full Profile review</title><style>body{font:15px system-ui;margin:24px;background:#f4f0f7;color:#30243b}header{position:sticky;top:0;background:#f4f0f7ee;padding:12px;z-index:1}label{display:inline-block;margin:4px}select{max-width:210px;padding:6px}main{display:grid;grid-template-columns:repeat(auto-fit,minmax(260px,1fr));gap:18px}article{background:white;padding:12px;border-radius:12px}article h2{font-size:14px}img{width:100%;height:auto}article[hidden]{display:none}a{color:#66359a}</style><header><h1>Actual Unity Full Profile screenshots</h1><p>Native editor evidence; local fixtures. Logical viewport sizes; PNG raster scale 2. Not Android/device or final visual approval.</p><p>'''+html.escape(f"{report['status']} / {len(frames)} frames / {len(report['checks'])} native checks / {len(report['errors'])} errors")+'''</p><a href="unity-ui-review.json">Native report</a> · <a href="evidence-verification.json">Evidence verification</a><div>'''+selectors+'''</div><p id="count"></p></header><main>'''+''.join(cards)+'''</main><script>function filter(){let n=0;document.querySelectorAll('article').forEach(a=>{a.hidden=['lang','size','state'].some(k=>{let v=document.getElementById(k).value;return v&&v!==a.dataset[k]});if(!a.hidden)n++});document.getElementById('count').textContent=n+' screenshots shown'}document.querySelectorAll('select').forEach(s=>s.onchange=filter);filter()</script></html>'''
page=page.replace('Actual Unity Full Profile', 'Actual Unity '+html.escape(args.screen))
(run/'index.html').write_text(page,encoding='utf-8')
print(json.dumps({k:v for k,v in result.items() if k!='images'}))
raise SystemExit(bool(errors))
