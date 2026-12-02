"""Build an offline reference gallery and verify dossier files and image hashes."""
from pathlib import Path
import hashlib, html, json, re
from PIL import Image, ImageDraw

ROOT = Path(__file__).resolve().parents[1]
REF = ROOT / 'references' / 'parchisi-star'
CAPTIONS = {
    'official-ps-game.png': 'طابلة اللعب من موقع المطور داخل إطار هاتف',
    'official-ps-lobby.png': 'الرئيسية من موقع المطور داخل إطار هاتف',
    'official-screenshot.png': 'عرض تسويقي مجمع من موقع المطور',
    'play-01.jpg': 'عرض تسويقي للطابلة والتفاعلات',
    'play-02.jpg': 'أنماط اللعب المعروضة فالمتجر',
    'play-03.jpg': 'تقديم مواجهة لاعبين',
    'play-04.jpg': 'أشكال الزهر والقطع',
    'play-05.jpg': 'رقعات مزوقة بمواضيع مختلفة',
    'play-06.jpg': 'عرض تسويقي للفوز والترتيب',
    'play-07.jpg': 'بانر أفقي تسويقي',
    'play-08.jpg': 'نسخة تسويقية أخرى لعرض الطابلة',
}

def main():
    records = json.loads((REF / 'manifest.json').read_text(encoding='utf-8'))
    errors, cards, dimensions = [], [], {}
    sheet = Image.new('RGB', (1200, ((len(records) + 3) // 4) * 370), '#e7e7e7')
    draw = ImageDraw.Draw(sheet)
    for i, r in enumerate(records):
        path = REF / r['file']
        data = path.read_bytes()
        if hashlib.sha256(data).hexdigest() != r['sha256']:
            errors.append('Hash mismatch: ' + r['file'])
        if len(data) != r['bytes']:
            errors.append('Size mismatch: ' + r['file'])
        with Image.open(path) as original:
            original.load()
            dimensions[r['file']] = {'width': original.width, 'height': original.height, 'format': original.format}
            im = original.convert('RGBA')
            background = Image.new('RGBA', im.size, '#e7e7e7')
            background.alpha_composite(im)
            thumb = background.convert('RGB')
            thumb.thumbnail((280, 330))
        x = (i % 4) * 300 + (300 - thumb.width) // 2
        y = (i // 4) * 370 + 26
        sheet.paste(thumb, (x, y))
        draw.text(((i % 4) * 300 + 8, (i // 4) * 370 + 6), r['file'], fill='black')
        f = html.escape(r['file'])
        caption=CAPTIONS.get(r['file'],r.get('caption',r['file']))
        cards.append(f'''<figure><a href="{f}"><img src="{f}" alt="{html.escape(caption)}" loading="lazy"></a>
<figcaption><h2>{html.escape(caption)}</h2><p dir="ltr">{f} · {dimensions[r['file']]['width']} × {dimensions[r['file']]['height']}</p>
<a href="{html.escape(r['source_page'], quote=True)}">صفحة المصدر</a><p>مرجع بصري فقط؛ ترخيص الاستعمال فالإنتاج غير مثبت.</p></figcaption></figure>''')
    sheet.save(REF / 'contact-sheet.jpg', quality=90)
    (REF / 'image-metadata.json').write_text(json.dumps(dimensions, indent=2), encoding='utf-8')
    page = '''<!doctype html><html lang="ar" dir="rtl"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
<title>مرجع Parchisi STAR للعبة الهاتف</title><style>
*{box-sizing:border-box}body{margin:0;background:#f4f1f7;color:#231d2b;font:17px/1.8 Tahoma,Arial,sans-serif}
header,main{max-width:1240px;margin:auto;padding:24px}h1{font-size:28px}h2{font-size:18px}a{color:#593080}
.grid{display:grid;grid-template-columns:repeat(auto-fit,minmax(270px,1fr));gap:20px}figure{margin:0;background:white;border:1px solid #d8d0e0;border-radius:12px;overflow:hidden}
figure>a{display:flex;height:380px;justify-content:center;background:#e9e5ed}img{max-width:100%;height:100%;object-fit:contain}figcaption{padding:18px}figcaption p{font-size:14px;overflow-wrap:anywhere}
</style><header><h1>مرجع Parchisi STAR للعبة الهاتف</h1><p>صور من Gameberry Labs وGoogle Play، مجمعة 29 نونبر 2026. اضغط على الصورة لفتح الملف الأصلي المحفوظ. صور المتجر تسويقية؛ صور الموقع فيها إطار هاتف.</p>
<p><a href="../../README.md">فهرس التخطيط</a> · <a href="../../03-parchisi-reference.md">التحليل البصري</a> · <a href="manifest.json">سجل المصادر والبصمات</a> · <a href="contact-sheet.jpg">جميع الصور فلوحة واحدة</a></p>
<p>هاد المعرض مرجع بحثي، وماشي واجهة اللعبة المقترحة. ما تحملات حتى صورة من لعبة أخرى.</p></header><main class="grid">'''
    (REF / 'gallery.html').write_text(page + ''.join(cards) + '</main></html>', encoding='utf-8')
    checked_links = 0
    docs = list(ROOT.rglob('*.md'))
    for doc in docs:
        content = doc.read_text(encoding='utf-8')
        if '\ufffd' in content:
            errors.append('Unicode replacement character: ' + str(doc.relative_to(ROOT)))
        for link in re.findall(r'\]\(([^)]+)\)', content):
            if re.match(r'https?://', link):
                continue
            target = doc.parent / link.split('#')[0]
            checked_links += 1
            if not target.exists():
                errors.append(f'Broken local link: {doc.name} -> {link}')
    result = {'status': 'PASS' if not errors else 'FAIL', 'documents': len(docs),
              'original_images': len(records), 'hashes_verified': len(records),
              'local_links_checked': checked_links, 'errors': errors,
              'visual_review': '19-file contact sheet, official lobby/game and additional App Store lobby reviewed full-size; HTML browser preview not tested',
              'gameplay_device_export_checks': 'NOT TESTED: planning phase'}
    (ROOT / 'verification-result.json').write_text(json.dumps(result, indent=2), encoding='utf-8')
    print(json.dumps(result, indent=2))
    if errors:
        raise SystemExit(1)

if __name__ == '__main__':
    main()
