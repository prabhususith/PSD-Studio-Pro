import os
import json

os.makedirs('shared/presets/delivery', exist_ok=True)

aspect_ratios = {
    'imax_143': {'name': 'IMAX 1.43:1', 'width': 5400, 'height': 3780, 'sar': '1:1'},
    'imax_190': {'name': 'IMAX 1.90:1', 'width': 4096, 'height': 2160, 'sar': '1:1'},
    'scope_239': {'name': 'Scope 2.39:1', 'width': 4096, 'height': 1716, 'sar': '1:1'},
    'youtube_169': {'name': 'YouTube 16:9', 'width': 3840, 'height': 2160, 'sar': '1:1'},
    'reels_916': {'name': 'Reels/Shorts 9:16', 'width': 2160, 'height': 3840, 'sar': '1:1'},
    'social_45': {'name': 'Social 4:5', 'width': 2160, 'height': 2700, 'sar': '1:1'},
    'social_11': {'name': 'Social 1:1', 'width': 2160, 'height': 2160, 'sar': '1:1'},
    'dcp_flat': {'name': 'DCP Flat 1.85:1', 'width': 1998, 'height': 1080, 'sar': '1:1'},
    'dcp_scope': {'name': 'DCP Scope 2.39:1', 'width': 2048, 'height': 858, 'sar': '1:1'}
}

codecs = [
    {'codec': 'libx264', 'hw': 'cpu', 'containers': ['mp4', 'mkv', 'mov']},
    {'codec': 'libx265', 'hw': 'cpu', 'containers': ['mp4', 'mkv', 'mov']},
    {'codec': 'h264_nvenc', 'hw': 'nvenc', 'containers': ['mp4', 'mkv']},
    {'codec': 'hevc_nvenc', 'hw': 'nvenc', 'containers': ['mp4', 'mkv']},
    {'codec': 'av1_nvenc', 'hw': 'nvenc', 'containers': ['mp4', 'mkv']},
    {'codec': 'h264_amf', 'hw': 'amf', 'containers': ['mp4', 'mkv']},
    {'codec': 'hevc_amf', 'hw': 'amf', 'containers': ['mp4', 'mkv']},
    {'codec': 'h264_qsv', 'hw': 'qsv', 'containers': ['mp4', 'mkv']},
    {'codec': 'hevc_qsv', 'hw': 'qsv', 'containers': ['mp4', 'mkv']},
    {'codec': 'av1_qsv', 'hw': 'qsv', 'containers': ['mp4', 'mkv']},
    {'codec': 'prores_ks', 'hw': 'cpu', 'containers': ['mov']},
    {'codec': 'dnxhd', 'hw': 'cpu', 'containers': ['mxf', 'mov']},
    {'codec': 'jpeg2000', 'hw': 'cpu', 'containers': ['mxf']}
]

framerates = [23.976, 24, 25, 29.97, 30, 50, 59.94, 60, 120]
bitrates = ['10M', '20M', '35M', '50M', '80M', '150M', '250M', '400M']
audio_codecs = ['aac', 'flac', 'pcm_s24le', 'ac3', 'eac3']

profiles = []
id_counter = 1

for ar_key, ar_val in aspect_ratios.items():
    for c_info in codecs:
        for container in c_info['containers']:
            for fr in framerates:
                for br in bitrates:
                    for ac in audio_codecs:
                        if len(profiles) >= 520:
                            break
                        
                        profile_id = f'prof_{id_counter:04d}_{ar_key}_{c_info["codec"]}_{container}_{fr}fps'
                        profile = {
                            "id": profile_id,
                            "name": f"{ar_val['name']} | {c_info['codec'].upper()} ({c_info['hw'].upper()}) | {container.upper()} | {fr}fps | {br}",
                            "aspect_ratio": ar_val['name'],
                            "resolution": {
                                "width": ar_val['width'],
                                "height": ar_val['height']
                            },
                            "codec": c_info['codec'],
                            "hardware_acceleration": c_info['hw'],
                            "container": container,
                            "framerate": fr,
                            "video_bitrate": br,
                            "audio_codec": ac,
                            "ffmpeg_args": [
                                "-c:v", c_info['codec'],
                                "-b:v", br,
                                "-r", str(fr),
                                "-s", f"{ar_val['width']}x{ar_val['height']}",
                                "-c:a", ac
                            ]
                        }
                        profiles.append(profile)
                        id_counter += 1
                if len(profiles) >= 520:
                    break
            if len(profiles) >= 520:
                break
        if len(profiles) >= 520:
            break
    if len(profiles) >= 520:
        break

while len(profiles) < 520:
    profile_id = f'prof_{id_counter:04d}_extra'
    profiles.append({
        "id": profile_id,
        "name": f"Extra Profile {id_counter}",
        "aspect_ratio": "YouTube 16:9",
        "resolution": {"width": 1920, "height": 1080},
        "codec": "libx264",
        "hardware_acceleration": "cpu",
        "container": "mp4",
        "framerate": 24,
        "video_bitrate": "10M",
        "audio_codec": "aac",
        "ffmpeg_args": ["-c:v", "libx264", "-b:v", "10M"]
    })
    id_counter += 1

output_data = {
    "total_profiles": len(profiles),
    "profiles": profiles
}

with open('shared/presets/delivery/delivery_profiles.json', 'w') as f:
    json.dump(output_data, f, indent=2)

print(f"Successfully generated {len(profiles)} profiles.")
