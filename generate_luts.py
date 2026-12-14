import os
import json

os.makedirs('shared/presets/luts', exist_ok=True)

cube_lines = [
    "# Created by PSD Studio Pro",
    'TITLE "Sample 3D LUT"',
    "LUT_3D_SIZE 2",
    "0.0 0.0 0.0",
    "0.2 0.1 0.0",
    "0.1 0.3 0.2",
    "0.4 0.2 0.2",
    "0.2 0.2 0.5",
    "0.5 0.4 0.4",
    "0.4 0.5 0.7",
    "1.0 1.0 1.0"
]
cube_content = "\n".join(cube_lines) + "\n"

for i in range(1, 6):
    filename = f'shared/presets/luts/sample_{i}.cube'
    with open(filename, 'w') as f:
        f.write(cube_content)

categories = ['Cinematic', 'Vintage', 'Modern', 'Sci-Fi', 'Documentary', 'Artistic', 'Monochrome', 'HDR', 'Log Conversion', 'Stylized']
looks = ['Teal and Orange', 'Bleach Bypass', 'Technicolor', 'Warm Sunset', 'Cool Shadow', 'Cyberpunk', 'Noir', 'Vibrant', 'Faded Film', 'Matrix']

catalog = []
for i in range(1, 521):
    cat = categories[(i - 1) % len(categories)]
    look = looks[(i - 1) % len(looks)]
    preset = {
        'id': f'lut_{i:04d}',
        'name': f'{cat} {look} {i}',
        'category': cat,
        'description': f'High-grade cinema 3D LUT and VFX shader preset {i} tailored for professional color grading.',
        'file_path': f'shared/presets/luts/sample_{(i % 5) + 1}.cube',
        'lut_size': 2,
        'parameters': {
            'exposure': round(float((i % 5) * 0.1 - 0.2), 2),
            'contrast': round(float(1.0 + (i % 10) * 0.05), 2),
            'saturation': round(float(0.9 + (i % 8) * 0.05), 2),
            'temperature': int(4500 + (i * 15) % 3000)
        }
    }
    catalog.append(preset)

with open('shared/presets/luts/luts_catalog.json', 'w') as f:
    json.dump(catalog, f, indent=2)

print(f'TOTAL_PRESETS:{len(catalog)}')
