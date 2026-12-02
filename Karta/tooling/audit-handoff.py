#!/usr/bin/env python3
"""Read-only audit of saved Unity and rules evidence; does not run Unity or tests."""
import argparse
import hashlib
import json
from pathlib import Path


def load(path):
    return json.loads(path.read_text(encoding="utf-8-sig"))


def matches(path, expected):
    return path.is_file() and hashlib.sha256(path.read_bytes()).hexdigest() == expected.lower()


def audit(root):
    evidence = root / "planning/ui-evidence"
    summary = load(evidence / "verification-result.json")
    native = load(evidence / "unity-ui-review.json")
    rules = load(root / "planning/backend/ronda-practice-test-result.json")
    images = summary["images"]
    sources = rules["sources"]
    mismatched_images = [x["file"] for x in images if not matches(evidence / x["file"], x["sha256"])]
    mismatched_sources = [x["path"] for x in sources if not matches(root / x["path"], x["sha256"])]
    native_errors = native["errors"]
    ui_consistent = (summary["status"] == native["status"] == "PASS" and not native_errors
                     and bool(images) and not mismatched_images
                     and summary["captures"] == len(images) == len(native["frames"])
                     and len(summary["native_event_checks"]) == len(native["checks"]))
    rules_consistent = rules["status"] == "PASS" and bool(sources) and not mismatched_sources
    return {
        "scope": "Saved evidence integrity only; no Unity compilation, test execution or device validation",
        "status": "PASS" if ui_consistent and rules_consistent else "FAIL",
        "rules": {"saved_status": rules["status"], "saved_passed_groups": rules["passed"],
                  "source_count": len(sources), "source_hash_mismatches": mismatched_sources,
                  "saved_evidence_consistent": rules_consistent},
        "ui": {"summary_status": summary["status"], "native_status": native["status"],
               "summary_captures": summary["captures"], "native_frames": len(native["frames"]),
               "native_checks": len(native["checks"]), "native_errors": native_errors,
               "image_count": len(images), "image_hash_mismatches": mismatched_images,
               "saved_evidence_consistent": ui_consistent}
    }


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--root", type=Path, default=Path(__file__).resolve().parents[1])
    args = parser.parse_args()
    try:
        result = audit(args.root.resolve())
    except (OSError, ValueError, KeyError, TypeError) as error:
        print(json.dumps({"status": "ERROR", "reason": str(error)}, ensure_ascii=False, indent=2))
        return 2
    print(json.dumps(result, ensure_ascii=False, indent=2))
    return 0 if result["status"] == "PASS" else 1


if __name__ == "__main__":
    raise SystemExit(main())
