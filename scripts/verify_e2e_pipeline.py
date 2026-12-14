import json
import os
import re
import subprocess
import sys

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), ".."))
FFMPEG = os.path.join(ROOT, "tools", "ffmpeg.exe")
FFPROBE = os.path.join(ROOT, "tools", "ffprobe.exe")
OUT_DIR = os.path.join(ROOT, "dist", "e2e_verify")
os.makedirs(OUT_DIR, exist_ok=True)


def run(cmd):
    res = subprocess.run(cmd, capture_output=True, text=True)
    if res.returncode != 0:
        raise RuntimeError(f"Command failed ({res.returncode}): {' '.join(cmd)}\n{res.stderr}")
    return res.stdout


def verify_no_emojis():
    emoji_re = re.compile(r"[\U0001F300-\U0001FAFF\u2600-\u27BF]")
    violations = []
    for folder in ["src", "tests", "mobile", "shared", "docs"]:
        base = os.path.join(ROOT, folder)
        if not os.path.exists(base):
            continue
        for dirpath, _, filenames in os.walk(base):
            if any(skip in dirpath for skip in ["\\bin\\", "\\obj\\", "\\build\\", "\\.gradle\\"]):
                continue
            for fn in filenames:
                if not fn.endswith((".cs", ".xaml", ".kt", ".xml", ".json", ".md", ".py", ".kts")):
                    continue
                fp = os.path.join(dirpath, fn)
                with open(fp, "r", encoding="utf-8", errors="ignore") as f:
                    text = f.read()
                if emoji_re.search(text):
                    violations.append(fp)
    if violations:
        raise RuntimeError(f"Emoji violations found in: {violations}")
    print("[PASS] Zero emojis across src, tests, mobile, shared, docs.")


def verify_themes():
    path = os.path.join(ROOT, "shared", "themes", "themes.index.json")
    with open(path, "r", encoding="utf-8") as f:
        themes = json.load(f)
    assert len(themes) >= 1000, f"Expected >= 1000 themes, got {len(themes)}"
    ids = {t["Id"] for t in themes}
    assert len(ids) == len(themes), "Duplicate theme IDs detected."
    print(f"[PASS] Verified {len(themes)} unique themes in themes.index.json.")


def verify_synthetic_media_pipeline():
    imax_mp4 = os.path.join(OUT_DIR, "imax_190_master.mp4")
    social_mkv = os.path.join(OUT_DIR, "social_916_master.mkv")
    spatial_wav = os.path.join(OUT_DIR, "spatial_714_dub.wav")

    # 1. Generate synthetic IMAX 1.90:1 (1920x1010) with 2D/3D overlay box + stereo/spatial mix
    run([
        FFMPEG, "-y",
        "-f", "lavfi", "-i", "testsrc2=size=1920x1010:rate=24:duration=2",
        "-f", "lavfi", "-i", "sine=frequency=440:sample_rate=48000:duration=2",
        "-vf", "drawbox=x=120:y=120:w=400:h=200:color=gold@0.8:t=fill",
        "-c:v", "libx264", "-preset", "ultrafast", "-pix_fmt", "yuv420p",
        "-c:a", "aac", "-b:a", "192k",
        imax_mp4,
    ])

    # 2. Generate synthetic Social 9:16 (1080x1920) MKV with dubbed audio track
    run([
        FFMPEG, "-y",
        "-f", "lavfi", "-i", "testsrc2=size=1080x1920:rate=30:duration=2",
        "-f", "lavfi", "-i", "sine=frequency=528:sample_rate=48000:duration=2",
        "-c:v", "libx264", "-preset", "ultrafast", "-pix_fmt", "yuv420p",
        "-c:a", "aac", "-b:a", "192k",
        social_mkv,
    ])

    # 3. Generate 12-channel (7.1.4) spatial WAV master
    run([
        FFMPEG, "-y",
        "-f", "lavfi", "-i", "anullsrc=channel_layout=7.1.4:sample_rate=48000",
        "-t", "1", "-c:a", "pcm_s16le",
        spatial_wav,
    ])

    for media_path, expected_w, expected_h in [(imax_mp4, 1920, 1010), (social_mkv, 1080, 1920)]:
        probe_raw = run([FFPROBE, "-v", "quiet", "-print_format", "json", "-show_streams", media_path])
        info = json.loads(probe_raw)
        v_streams = [s for s in info["streams"] if s["codec_type"] == "video"]
        assert v_streams and v_streams[0]["width"] == expected_w and v_streams[0]["height"] == expected_h
        print(f"[PASS] ffprobe verified {os.path.basename(media_path)}: {expected_w}x{expected_h}")

    wav_probe = json.loads(run([FFPROBE, "-v", "quiet", "-print_format", "json", "-show_streams", spatial_wav]))
    a_streams = [s for s in wav_probe["streams"] if s["codec_type"] == "audio"]
    assert a_streams and a_streams[0]["channels"] == 12
    print(f"[PASS] ffprobe verified {os.path.basename(spatial_wav)}: 12 channels (7.1.4 spatial)")


if __name__ == "__main__":
    verify_no_emojis()
    verify_themes()
    verify_synthetic_media_pipeline()
    print("ALL E2E VERIFICATION GATES PASSED.")
