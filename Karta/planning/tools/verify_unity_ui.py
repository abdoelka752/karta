"""Check native Unity UI capture evidence; never interprets it as device/gameplay QA."""
from pathlib import Path
import argparse
import hashlib
import html
import json
from PIL import Image, ImageStat

ROOT = Path(__file__).resolve().parents[2]
EVIDENCE = ROOT / 'planning' / 'ui-evidence'


def main():
    global EVIDENCE
    parser = argparse.ArgumentParser(description='Verify one explicit native Unity capture run.')
    parser.add_argument('--evidence-dir', required=True, type=Path)
    args = parser.parse_args()
    EVIDENCE = args.evidence_dir.resolve()
    if not EVIDENCE.is_relative_to(ROOT / 'planning' / 'ui-evidence-runs'):
        parser.error('Use a current directory under planning/ui-evidence-runs; historical evidence stays untouched.')
    report = json.loads((EVIDENCE / 'unity-ui-review.json').read_text(encoding='utf-8'))
    errors, images = [], []
    if report.get('theme') != 'Unified social material / artwork catalog 10.6':
        errors.append('Expected a current native review using the unified10.6 theme and artwork catalog')
    if report['status'] != 'PASS' or report.get('phase') != 'complete' or report['errors']:
        errors.append('Unity runtime review reported a failure')
    if len(report['frames']) < 340:
        errors.append('Expected current room/profile/interaction captures and all approved portrait viewports')
    if report.get('cardArtwork') != 'redrawn-v1':
        errors.append('Expected a fresh native review with supplied card artwork')
    if report.get('rondaTable') != 'app-unified-v10.6':
        errors.append('Expected fresh Ronda felt and practice evidence')
    if report.get('roomStyle') != 'garden-line-v1 / compact-management-v4':
        errors.append('Expected fresh garden background and line room icon evidence')
    if len(report['checks']) < 320 or not all(c.startswith('PASS:') for c in report['checks']):
        errors.append('Expected complete current native interaction checks, not just screenshots')
    required_routes = {'LiveRoom', 'Ronda', 'Hez2', 'Quinza', 'Touti', 'Parchisi', 'Draughts', 'Chess'}
    for width, height in [(360, 740), (360, 800), (390, 844), (430, 932)]:
        covered = {f['route'] for f in report['frames'] if f['language'] == 'Darija' and abs(f['contentWidth']-width) < .5 and abs(f['contentHeight']-height) < .5}
        if not required_routes.issubset(covered):
            errors.append(f'Missing room/table coverage at {width}x{height}: {sorted(required_routes-covered)}')
    application_routes = {'Home', 'Rooms', 'CreateRoom', 'Result', 'Friends', 'Shop', 'Profile', 'Settings', 'Ranking', 'Rewards', 'GameSetup', 'Messages', 'Conversation', 'PersonProfile', 'Requests'}
    for language in ['Darija', 'French', 'English']:
        for width, height in [(360, 740), (430, 932)]:
            covered = {f['route'] for f in report['frames'] if f['language'] == language and abs(f['contentWidth']-width) < .5 and abs(f['contentHeight']-height) < .5}
            if not application_routes.issubset(covered):
                errors.append(f'Missing unified application routes for {language} at {width}x{height}: {sorted(application_routes-covered)}')
    for required in ['rendered trophy image uses shared replacement', 'rendered USS action uses shared replacement', 'rendered Home stylesheet background uses shared replacement', 'card art cache invalidates', 'shared ordinary drawer closes']:
        if not any(c.startswith('PASS:') and required in c for c in report['checks']):
            errors.append('Missing native shared artwork/drawer check: ' + required)
    for frame in report['frames']:
        path = EVIDENCE / frame['file']
        if not path.is_file():
            errors.append('Missing capture: ' + frame['file'])
            continue
        with Image.open(path) as image:
            image.load()
            if image.size != (frame['width'], frame['height']):
                errors.append('Wrong image dimensions: ' + frame['file'])
            if sum(ImageStat.Stat(image.convert('RGB')).var) < 5:
                errors.append('Blank image: ' + frame['file'])
        if abs(frame['contentWidth']-frame['width']/2) > .5 or abs(frame['contentHeight']-frame['height']/2) > .5:
            errors.append('Capture did not test the requested logical viewport: ' + frame['file'])
        if frame['horizontalOverflow']:
            errors.append('Button outside viewport horizontally: ' + frame['file'])
        if frame.get('blankRoomCovers', 0):
            errors.append('Blank white room cover regression: ' + frame['file'])
        if frame.get('blankHomeBanners', 0):
            errors.append('Blank white Home banner regression: ' + frame['file'])
        if not frame.get('footerVisible', False):
            errors.append('Missing or clipped fixed footer: ' + frame['file'])
        images.append({**frame, 'sha256': hashlib.sha256(path.read_bytes()).hexdigest()})
    result = {
        'status': 'FAIL' if errors else 'PASS',
        'scope': f"Native UI renderer and {len(report['checks'])} local checks; no device or server authorization proof",
        'unity_version': report['unityVersion'],
        'screens': len({f['route'] for f in report['frames']}),
        'captures': len(images),
        'language_samples': sorted({f['language'] for f in report['frames']}),
        'logical_widths': sorted({f['width'] // 2 for f in report['frames']}),
        'native_event_checks': report['checks'],
        'errors': errors,
        'device_export_audio_backend': 'NOT TESTED',
        'ronda_local_gameplay': 'Native local practice checks only; not online or device validation',
        'images': images,
    }
    (EVIDENCE / 'verification-result.json').write_text(json.dumps(result, indent=2), encoding='utf-8')
    cards = []
    for frame in images:
        f = html.escape(frame['file'], quote=True)
        caption = html.escape(f"{frame['language']} / {frame['route']} / {frame.get('variant', '')} / {frame['width']//2}x{frame['height']//2} logical")
        cards.append(f'<figure data-language="{frame["language"]}"><a href="{f}"><img src="{f}" loading="lazy" alt="{caption}"></a><figcaption>{caption}</figcaption></figure>')
    page = '''<!doctype html><html lang="en"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
<title>Jalsa Family â€” native Unity UI review</title><style>
body{margin:0;background:#211330;color:#fff2d4;font:16px/1.6 system-ui,sans-serif}header,main{max-width:1600px;margin:auto;padding:24px}a{color:#f1c86b}.grid{display:grid;grid-template-columns:repeat(auto-fit,minmax(240px,1fr));gap:20px}figure{margin:0;background:#352040;padding:12px;border-radius:12px}img{width:100%;height:auto;display:block}figcaption{padding-top:10px;font-size:13px}button{padding:10px 16px;margin:5px;background:#f1c86b;border:0;border-radius:8px;color:#211330}
</style><header><h1>Jalsa Family â€” native Unity UI</h1><p>Actual UI Toolkit render captures, sample data. These are not gameplay, device or backend tests.</p><p><a href="../15-unity-ui.md">Implementation notes</a> Â· <a href="verification-result.json">Verification evidence</a></p><nav><button onclick="filter('all')">All</button><button onclick="filter('Darija')">Darija</button><button onclick="filter('French')">FranÃ§ais</button><button onclick="filter('English')">English</button></nav></header><main class="grid">'''
    page += ''.join(cards) + '''</main><script>function filter(language){document.querySelectorAll('figure').forEach(f=>f.hidden=language!=='all'&&f.dataset.language!==language)}</script></html>'''
    (EVIDENCE / 'index.html').write_text(page, encoding='utf-8')
    print(json.dumps({k:v for k,v in result.items() if k != 'images'}, indent=2))
    if errors:
        raise SystemExit(1)


if __name__ == '__main__':
    main()
