import os
import json
import random

# Categories requested
CATEGORIES = [
    "Cinema Dark",
    "IMAX Gold",
    "Neon Cyber",
    "Daylight Studio",
    "Pastel Matte",
    "High Contrast",
    "Retro Film"
]

def generate_hex(is_dark, category):
    # Generate colors based on category and brightness
    if category == "Cinema Dark":
        bg = random.randint(10, 25)
        surface = bg + random.randint(5, 15)
        panel = surface + random.randint(5, 15)
        accent_hue = random.choice([0, 20, 210, 270]) # red, orange, blue, purple
        text_p = random.randint(220, 255)
        text_s = random.randint(160, 200)
        border = surface + 20
    elif category == "IMAX Gold":
        bg = random.randint(12, 22)
        surface = bg + 10
        panel = surface + 10
        text_p = random.randint(230, 255)
        text_s = random.randint(170, 210)
        border = 50
    elif category == "Neon Cyber":
        bg = random.randint(5, 15)
        surface = bg + 10
        panel = surface + 10
        text_p = 255
        text_s = 200
        border = 100
    elif category == "Daylight Studio":
        bg = random.randint(235, 255)
        surface = bg - random.randint(10, 20)
        panel = surface - random.randint(5, 15)
        text_p = random.randint(10, 40)
        text_s = random.randint(60, 100)
        border = surface - 30
    elif category == "Pastel Matte":
        bg = random.randint(220, 245)
        surface = bg - random.randint(10, 20)
        panel = surface - random.randint(5, 15)
        text_p = random.randint(40, 80)
        text_s = random.randint(100, 140)
        border = surface - 25
    elif category == "High Contrast":
        if is_dark:
            bg = 0
            surface = 20
            panel = 40
            text_p = 255
            text_s = 255
            border = 255
        else:
            bg = 255
            surface = 235
            panel = 215
            text_p = 0
            text_s = 0
            border = 0
    else: # Retro Film
        bg = random.randint(30, 50)
        surface = bg + 15
        panel = surface + 15
        text_p = random.randint(200, 230)
        text_s = random.randint(140, 180)
        border = surface + 30

    if category != "High Contrast":
        # Generate random hex colors with distinct palettes
        def r_hex(base, variance=15):
            val = max(0, min(255, base + random.randint(-variance, variance)))
            return f"#{val:02x}{val:02x}{val:02x}"
        
        # More colorful hex generation for accents
        accent = f"#{random.randint(0,255):02x}{random.randint(0,255):02x}{random.randint(0,255):02x}"
        sec_accent = f"#{random.randint(0,255):02x}{random.randint(0,255):02x}{random.randint(0,255):02x}"
        
        # Ensure proper grayscale or tone for base colors
        bg_hex = f"#{bg:02x}{bg:02x}{bg:02x}"
        surface_hex = f"#{max(0, min(255, surface)):02x}{max(0, min(255, surface)):02x}{max(0, min(255, surface)):02x}"
        panel_hex = f"#{max(0, min(255, panel)):02x}{max(0, min(255, panel)):02x}{max(0, min(255, panel)):02x}"
        text_p_hex = f"#{text_p:02x}{text_p:02x}{text_p:02x}"
        text_s_hex = f"#{text_s:02x}{text_s:02x}{text_s:02x}"
        border_hex = f"#{max(0, min(255, border)):02x}{max(0, min(255, border)):02x}{max(0, min(255, border)):02x}"
    else:
        if is_dark:
            bg_hex = "#000000"
            surface_hex = "#121212"
            panel_hex = "#242424"
            accent = "#FFFFFF"
            sec_accent = "#FFFF00"
            text_p_hex = "#FFFFFF"
            text_s_hex = "#CCCCCC"
            border_hex = "#FFFFFF"
        else:
            bg_hex = "#FFFFFF"
            surface_hex = "#EEEEEE"
            panel_hex = "#DDDDDD"
            accent = "#000000"
            sec_accent = "#0000FF"
            text_p_hex = "#000000"
            text_s_hex = "#333333"
            border_hex = "#000000"

    return bg_hex, surface_hex, panel_hex, accent, sec_accent, text_p_hex, text_s_hex, border_hex

def main():
    themes = []
    target_count = 1050
    
    # Adjectives and nouns for theme names
    adjectives = ["Cosmic", "Lunar", "Solar", "Neon", "Velvet", "Cyber", "Midnight", "Ember", "Frost", "Quantum", 
                  "Imperial", "Echo", "Zenith", "Abyss", "Titan", "Solaris", "Vortex", "Aether", "Nebula", "Spectra",
                  "Prism", "Obsidian", "Crystal", "Radiant", "Shadow", "Plasma", "Horizon", "Astral", "Kinetic", "Stellar"]
    nouns = ["Pulse", "Core", "Grid", "Matrix", "Flow", "Wave", "Nexus", "Sphere", "Vibe", "Tone",
             "Shade", "Spectrum", "Fusion", "Matrix", "Sync", "Stream", "Horizon", "Shift", "Craft", "Engine",
             "Mode", "Aspect", "Realm", "Vertex", "Index", "Vector", "Node", "Field", "Canvas", "Suite"]

    used_names = set()
    
    # Ensure even distribution across categories
    per_cat = target_count // len(CATEGORIES)
    remainder = target_count % len(CATEGORIES)

    theme_id = 1
    for i, category in enumerate(CATEGORIES):
        count_for_cat = per_cat + (1 if i < remainder else 0)
        for j in range(count_for_cat):
            # Pick unique name
            while True:
                adj = random.choice(adjectives)
                noun = random.choice(nouns)
                name = f"{adj} {noun} {theme_id}"
                if name not in used_names:
                    used_names.add(name)
                    break
            
            is_dark = category in ["Cinema Dark", "IMAX Gold", "Neon Cyber", "High Contrast"] and (category != "High Contrast" or True)
            if category == "Daylight Studio" or category == "Pastel Matte":
                is_dark = False
            elif category == "High Contrast":
                is_dark = (theme_id % 2 == 0)

            bg, surface, panel, accent, sec_accent, text_p, text_s, border = generate_hex(is_dark, category)

            theme = {
                "Id": f"theme-{theme_id:04d}",
                "Name": name,
                "Category": category,
                "IsDark": is_dark,
                "BackgroundHex": bg,
                "SurfaceHex": surface,
                "PanelHex": panel,
                "AccentHex": accent,
                "SecondaryAccentHex": sec_accent,
                "TextPrimaryHex": text_p,
                "TextSecondaryHex": text_s,
                "BorderHex": border
            }
            themes.append(theme)
            theme_id += 1

    os.makedirs("shared/themes", exist_ok=True)
    output_path = "shared/themes/themes.index.json"
    with open(output_path, "w", encoding="utf-8") as f:
        json.dump(themes, f, indent=2)

    print(f"Successfully generated {len(themes)} themes into {output_path}")

if __name__ == "__main__":
    main()
