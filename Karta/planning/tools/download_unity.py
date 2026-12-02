"""Download the official Windows Unity editor installer and verify release integrity."""
import base64
import hashlib
import json
from pathlib import Path
import shutil
import time
import urllib.request
from urllib.parse import urlparse

ROOT = Path(__file__).resolve().parents[2]
release = json.loads((ROOT / 'planning/unity-release-metadata.json').read_text())['results'][0]
assert release['stream'] == 'LTS' and release['version'].startswith('6000.3.')
download = next(d for d in release['downloads'] if d['platform'] == 'WINDOWS' and d['architecture'] == 'X86_64')
url = download['url']
assert urlparse(url).scheme == 'https' and urlparse(url).hostname == 'download.unity3d.com'
out = ROOT / 'downloads' / 'unity'
out.mkdir(parents=True, exist_ok=True)
target = out / url.rsplit('/', 1)[1]
partial = target.with_suffix(target.suffix + '.part')
expected_size = download['downloadSize']['value']
integrity = download['integrity']
assert integrity.startswith('md5-')
expected_md5 = base64.b64decode(integrity[4:]).hex()
last_report = 0

def verify(path):
    md5, sha = hashlib.md5(), hashlib.sha256()
    with path.open('rb') as source:
        for block in iter(lambda: source.read(8 * 1024 * 1024), b''):
            md5.update(block)
            sha.update(block)
    if path.stat().st_size != expected_size or md5.hexdigest() != expected_md5:
        raise RuntimeError('Official size or MD5 integrity verification failed')
    return sha.hexdigest()

if target.exists():
    print('Checking existing completed installer', flush=True)
else:
    offset = partial.stat().st_size if partial.exists() else 0
    if shutil.disk_usage(out).free < expected_size - offset + 1024**3:
        raise RuntimeError('Not enough free disk space for download and safety margin')
    for attempt in range(1, 5):
        try:
            offset = partial.stat().st_size if partial.exists() else 0
            if offset == expected_size:
                break
            if offset > expected_size:
                raise RuntimeError('Partial file is larger than the expected installer')
            headers = {'User-Agent': 'JalsaFamily-UnityDownloader/1.0'}
            if offset:
                headers['Range'] = f'bytes={offset}-'
            request = urllib.request.Request(url, headers=headers)
            with urllib.request.urlopen(request, timeout=60) as response:
                if offset and (response.status != 206 or not response.headers.get('Content-Range', '').startswith(f'bytes {offset}-')):
                    raise RuntimeError('Server did not return the requested resume range')
                with partial.open('ab' if offset else 'wb') as dest:
                    while True:
                        block = response.read(1024 * 1024)
                        if not block:
                            break
                        dest.write(block)
                        offset += len(block)
                        now = time.monotonic()
                        if now - last_report >= 10:
                            print(json.dumps({'status': 'downloading', 'percent': round(offset / expected_size * 100, 1), 'downloaded_mb': round(offset / 1e6), 'total_mb': round(expected_size / 1e6)}), flush=True)
                            last_report = now
            if partial.stat().st_size != expected_size:
                raise RuntimeError('Connection ended before expected download size')
            break
        except Exception as error:
            print(json.dumps({'attempt': attempt, 'error': str(error)}), flush=True)
            if attempt == 4:
                raise
            time.sleep(3)
    print('Download finished; verifying official MD5 and calculating SHA-256', flush=True)
    sha256 = verify(partial)
    partial.rename(target)

sha256 = verify(target)
receipt = {'version': release['version'], 'revision': release['shortRevision'], 'stream': release['stream'],
           'source_api': 'https://services.api.unity.com/unity/editor/release/v1/releases', 'url': url,
           'file': str(target), 'bytes': expected_size, 'official_md5': expected_md5, 'sha256': sha256,
           'integrity_check': 'PASS', 'installation': 'NOT STARTED'}
(out / 'download-receipt.json').write_text(json.dumps(receipt, indent=2), encoding='utf-8')
print(json.dumps(receipt), flush=True)
