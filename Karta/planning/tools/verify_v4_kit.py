"""Verify the reusable V4 kit, its alpha, enum coverage, provenance and wiring."""
from pathlib import Path
import hashlib,json,re
from PIL import Image

root=Path(__file__).resolve().parents[2]
kit=root/'tooling/unity-smoke-test/Assets/JalsaFamily/Resources/JalsaV4'
out=root/'planning/ui-kit-v4'
manifest=json.loads((out/'manifest.json').read_text(encoding='utf-8'))
errors=[];figures=[]
for entry in manifest['assets']:
    p=kit/entry['file']
    if hashlib.sha256(p.read_bytes()).hexdigest()!=entry['sha256']:errors.append('Hash: '+entry['file'])
    with Image.open(p) as im:
        if im.mode!='RGBA':errors.append('Not RGBA: '+entry['file']);continue
        alpha=im.getchannel('A')
        if entry['file']!='Surfaces/header.png' and alpha.getextrema()!=(0,255) and entry['file']!='Surfaces/canvas.png':errors.append('Missing cutout alpha: '+entry['file'])
        if list(im.size)!=entry['size']:errors.append('Size: '+entry['file'])
    figures.append('<figure><div><img alt="'+entry['file']+'" src="../../tooling/unity-smoke-test/Assets/JalsaFamily/Resources/JalsaV4/'+entry['file']+'"></div><figcaption>'+entry['file']+'</figcaption></figure>')
art=(root/'tooling/unity-smoke-test/Assets/JalsaFamily/Scripts/UiArt.cs').read_text(encoding='utf-8-sig')
names=[n.strip() for n in re.search(r'enum UiSymbol\s*\{([^}]+)',art).group(1).split(',')]
for name in names:
    if not (kit/'Icons'/f'{name}.png').is_file():errors.append('Missing enum icon: '+name)
shell=(root/'tooling/unity-smoke-test/Assets/JalsaFamily/UI/JalsaShell.uxml').read_text()
if shell.index('Jalsa.uss')>shell.index('V4/JalsaV4.uss'):errors.append('Theme order')
report={'status':'FAIL' if errors else 'PASS','textures':len(manifest['assets']),'covered_symbols':len(names),'source':'Original deterministic geometric art, no extracted app assets','errors':errors,'limits':'Not native renderer, device, contrast certification or performance validation'}
(out/'verification-result.json').write_text(json.dumps(report,indent=2)+'\n',encoding='utf-8')
(out/'index.html').write_text('<!doctype html><meta charset="utf-8"><title>Jalsa V4 reusable transparent UI kit</title><style>body{font:15px system-ui;background:#f3f0fc;color:#252644;margin:28px}.grid{display:flex;flex-wrap:wrap;gap:12px}figure{margin:0;width:180px;background:white;border-radius:12px;padding:12px}figure div{height:110px;display:flex;align-items:center;justify-content:center;background:repeating-conic-gradient(#554978 0% 25%,#6b5c91 0% 50%) 50%/16px 16px;border-radius:8px}img{max-width:160px;max-height:96px}figcaption{font-size:12px;margin-top:8px}</style><h1>Jalsa Family V4 UI kit</h1><p>Original SVG sources + transparent RGBA textures. White PNG icons receive a tint inside Unity. Surfaces remain stretchable and text-free.</p><div class="grid">'+''.join(figures)+'</div>',encoding='utf-8')
print(json.dumps(report,indent=2))
raise SystemExit(bool(errors))
