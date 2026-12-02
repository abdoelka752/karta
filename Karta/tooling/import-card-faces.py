"""Preserve the owner-supplied faces byte-for-byte, with a verifiable 40-card mapping."""
import argparse
import hashlib
import json
from pathlib import Path
import shutil
from PIL import Image, ImageDraw

ROOT = Path(__file__).resolve().parents[1]
DEST = ROOT / "tooling/unity-smoke-test/Assets/JalsaFamily/Resources/JalsaCards/RedrawnV1"
EVIDENCE = ROOT / "planning/artwork/cards-redrawn-v1"
SUITS = ("coins", "cups", "swords", "clubs")
RANKS = (1, 2, 3, 4, 5, 6, 7, 10, 11, 12)


def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--source", type=Path, help="Explicit owner-supplied source; omit to verify existing import")
    args = parser.parse_args()
    if args.source:
        source = args.source.resolve(strict=True)
        assert len(list(source.glob("*.png"))) == 40, "Expected exactly forty PNG faces"
        DEST.mkdir(parents=True, exist_ok=True)
        EVIDENCE.mkdir(parents=True, exist_ok=True)
        # The handoff parent is discovered by the explicit source tree, never by a broad disk search.
        provenance = next((p / "06 - Testing and Builds/UI-010/asset-provenance.json" for p in source.parents
                           if (p / "06 - Testing and Builds/UI-010/asset-provenance.json").is_file()), None)
        if provenance:
            shutil.copyfile(provenance, EVIDENCE / "source-provenance.json")
        entries = []
        for suit_index, suit in enumerate(SUITS):
            for rank_index, rank in enumerate(RANKS):
                card_id = suit_index * 10 + rank_index
                name = f"{card_id:02d}_{suit}_{rank:02d}.png"
                original = source / name
                target = DEST / name
                if target.exists():
                    assert sha(original) == sha(target), f"Refusing to overwrite a different imported face: {name}"
                else:
                    shutil.copyfile(original, target)
                with Image.open(target) as im:
                    assert im.size == (320, 500) and im.mode == "RGBA", name
                    alpha_range = im.getchannel("A").getextrema()
                    assert alpha_range[0] == 0 and alpha_range[1] >= 254, name
                entries.append(dict(id=card_id, suit=suit, rank=rank, file=name,
                                    resource=f"JalsaCards/RedrawnV1/{Path(name).stem}", sha256=sha(original),
                                    width=320, height=500, alphaRange=list(alpha_range)))
        manifest = dict(date="2026-11-30", permission="User explicitly supplied this directory for reuse in Jalsa Family",
                        source=str(source), transform="None; identical PNG bytes. Godot .import files excluded.",
                        provenance="Generated redrawn candidates from the prior project; not original scans or a third-party license certification.",
                        sourceProvenanceSha256=sha(EVIDENCE / "source-provenance.json") if provenance else None,
                        cards=entries)
        (EVIDENCE / "manifest.json").write_text(json.dumps(manifest, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
    manifest = json.loads((EVIDENCE / "manifest.json").read_text(encoding="utf-8"))
    assert len(manifest["cards"]) == 40
    assert {e["id"] for e in manifest["cards"]} == set(range(40))
    assert {(e["suit"], e["rank"]) for e in manifest["cards"]} == {(s, r) for s in SUITS for r in RANKS}
    sheet = Image.new("RGB", (1400, 1000), "#292335")
    draw = ImageDraw.Draw(sheet)
    for e in manifest["cards"]:
        target = DEST / e["file"]
        assert sha(target) == e["sha256"], e["file"]
        with Image.open(target) as face:
            assert face.size == (e["width"], e["height"])
            thumb = face.copy()
            thumb.thumbnail((126, 210))
        x, y = (e["id"] % 10) * 140 + 7, (e["id"] // 10) * 250 + 8
        sheet.paste(thumb, (x, y), thumb)
        draw.text((x, y + 216), f'{e["id"]:02d} {e["suit"]} {e["rank"]}', fill="white")
    sheet.save(EVIDENCE / "contact-sheet.jpg", quality=92)
    result = dict(status="PASS", date="2026-11-30", count=40, hashesMatched=True, originalsUnmodified=True,
                  scope="File integrity, suit/rank ID coverage, dimensions and alpha; not pip-art correction or device validation")
    (EVIDENCE / "verification-result.json").write_text(json.dumps(result, indent=2) + "\n", encoding="utf-8")
    print("PASS: forty unchanged PNG faces, unique suit/rank IDs, hashes, dimensions and alpha verified")


if __name__ == "__main__":
    main()
