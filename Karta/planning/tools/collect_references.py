"""Download public Parchisi STAR reference images; preserve bytes and provenance."""
from pathlib import Path
import concurrent.futures, hashlib, html, json, re, urllib.request
from datetime import datetime, timezone

ROOT = Path(__file__).resolve().parents[1]
OUT = ROOT / 'references' / 'parchisi-star'
OUT.mkdir(parents=True, exist_ok=True)
SITE = 'https://gameberrylabs.com/games/parchisistar'
PLAY = 'https://play.google.com/store/apps/details?id=com.superking.parchisi.star&hl=en'

def get(url):
    req = urllib.request.Request(url, headers={'User-Agent': 'Mozilla/5.0'})
    with urllib.request.urlopen(req, timeout=45) as response:
        return response.read(), response.headers.get('Content-Type', ''), response.geturl()

def collect():
    records = []
    site, _, _ = get(SITE)
    play, _, _ = get(PLAY)
    jobs = []
    for name in ['ps-game.png', 'ps-lobby.png', 'screenshot.png']:
        path = '/images/app-parchisi/compressed/' + name
        if path not in site.decode():
            raise RuntimeError('Image is no longer linked on official page: ' + path)
        jobs.append(('official-' + name, 'https://gameberrylabs.com' + path, SITE))
    urls = list(dict.fromkeys(html.unescape(u) for u in re.findall(
        r'https://play-lh.googleusercontent.com/[^"\s<>]+', play.decode()) if u.endswith('=w1052-h592')))
    for i, url in enumerate(urls[:8], 1):
        jobs.append((f'play-{i:02}.jpg', url, PLAY))
    def download(job):
        filename, url, page = job
        data, mime, final_url = get(url)
        if not mime.startswith('image/'):
            raise RuntimeError('Expected image: ' + url)
        if data.startswith(b'\x89PNG'):
            filename = str(Path(filename).with_suffix('.png'))
        elif data.startswith(b'RIFF') and data[8:12] == b'WEBP':
            filename = str(Path(filename).with_suffix('.webp'))
        (OUT / filename).write_bytes(data)
        return {'file': filename, 'source_page': page, 'image_url': url,
                'resolved_url': final_url, 'retrieved_at_utc': datetime.now(timezone.utc).isoformat(),
                'mime': mime, 'bytes': len(data), 'sha256': hashlib.sha256(data).hexdigest(),
                'usage': 'Reference and analysis only; no production reuse license established',
                'publisher': 'Gameberry Labs via official website or Google Play'}
    with concurrent.futures.ThreadPoolExecutor(max_workers=4) as pool:
        records = list(pool.map(download, jobs))
    (OUT / 'manifest.json').write_text(json.dumps(records, indent=2, ensure_ascii=False), encoding='utf-8')
    print(json.dumps({'downloaded': len(records), 'bytes': sum(r['bytes'] for r in records)}))

if __name__ == '__main__':
    collect()
