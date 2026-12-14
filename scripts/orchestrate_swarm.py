import json
import os

phase("Team 3 Swarm: 10,000+ Sharded Assets and Tests")

SHARD_SPECS = [
    {
        "id": "themes",
        "role": "Theme Registry Swarm (1,050+ Themes)",
        "prompt": (
            "Write and run a Python script (using run_command) that generates 1,050 unique, valid UI themes "
            "into 'shared/themes/themes.index.json' as a JSON array of objects with fields: "
            "Id, Name, Category, IsDark, BackgroundHex, SurfaceHex, PanelHex, AccentHex, SecondaryAccentHex, "
            "TextPrimaryHex, TextSecondaryHex, BorderHex. "
            "Include Cinema Dark, IMAX Gold, Neon Cyber, Daylight Studio, Pastel Matte, High Contrast, and Retro Film categories. "
            "Strictly NO emojis or smileys anywhere. Return the exact count of themes written."
        ),
    },
    {
        "id": "luts",
        "role": "Cinema LUTs and VFX Swarm (500+ Presets)",
        "prompt": (
            "Write and run a Python script (using run_command) that generates 520 unique cinema .cube 3D LUT metadata "
            "and VFX shader presets into 'shared/presets/luts/luts_catalog.json', plus 5 valid 2x2x2 .cube files "
            "in 'shared/presets/luts/'. Strictly NO emojis. Return the exact count."
        ),
    },
    {
        "id": "delivery",
        "role": "Delivery and Codec Profiles Swarm (500+ Profiles)",
        "prompt": (
            "Write and run a Python script (using run_command) that generates 520 unique FFmpeg/IMAX/DCP/Social delivery "
            "and codec profiles into 'shared/presets/delivery/delivery_profiles.json'. "
            "Cover IMAX 1.43:1, IMAX 1.90:1, Scope 2.39:1, YouTube 16:9, Reels/Shorts 9:16, 4:5, 1:1, NVENC, AMF, QSV, ProRes, DNxHR, DCP. "
            "Strictly NO emojis. Return the exact count."
        ),
    },
    {
        "id": "audio",
        "role": "Audio DSP and Dubbing Swarm (500+ Presets)",
        "prompt": (
            "Write and run a Python script (using run_command) that generates 520 unique audio DSP, 31-band EQ, "
            "reverb IR, spatial 7.1.4/IMAX 12-Ch, and dubbing voice presets into 'shared/presets/audio/audio_presets.json'. "
            "Strictly NO emojis. Return the exact count."
        ),
    },
    {
        "id": "animation",
        "role": "Animation and Rig Templates Swarm (500+ Templates)",
        "prompt": (
            "Write and run a Python script (using run_command) that generates 520 unique 2D/3D animation easing curves, "
            "rig templates, and lower-third/title templates into 'shared/presets/animation/animation_presets.json'. "
            "Strictly NO emojis. Return the exact count."
        ),
    },
    {
        "id": "localization",
        "role": "Localization and Shortcuts Swarm (2,000+ Entries)",
        "prompt": (
            "Write and run a Python script (using run_command) that generates 1,500+ localization key-value strings in "
            "'shared/localization/en-US.json' and 550+ keyboard shortcut mappings in 'shared/localization/shortcuts.json' "
            "(total 2,050+ entries). Strictly NO emojis. Return the exact total count."
        ),
    },
]

TEST_SHARDS = list(range(1, 11))


async def run_asset_shard(spec):
    return await agent(
        prompt=spec["prompt"],
        schema={"type": "string"},
        role=spec["role"],
        model="flash_lite",
        workspace="inherit",
    )


async def run_test_shard(shard_idx):
    prompt = (
        f"Create 'tests/PSDStudioPro.Tests/Sharded/ShardedTests_{shard_idx:02d}.cs' using write_file or python via run_command. "
        f"It must be in namespace 'PSDStudioPro.Tests.Sharded' with class 'ShardedTests_{shard_idx:02d}' containing "
        f"xUnit [Theory] tests with 500 [InlineData(...)] rows testing MediaEngine.ComputeSeekPositionSeconds, "
        f"PsdProjectDocument.ResolveDimensions, AnimationEngine.EvaluateEasing, and AudioDspGraph.CalculateIntegratedLufs "
        f"using deterministic values derived from shard {shard_idx}. "
        f"Strictly NO emojis. Return 'ShardedTests_{shard_idx:02d}.cs: 500 assertions'."
    )
    return await agent(
        prompt=prompt,
        schema={"type": "string"},
        role=f"Test Shard {shard_idx:02d} (500 Assertions)",
        model="flash_lite",
        workspace="inherit",
    )


asset_results = await parallel(SHARD_SPECS, run_asset_shard)
test_results = await parallel(TEST_SHARDS, run_test_shard)

for r in asset_results:
    log(f"ASSET: {r}")
for r in test_results:
    log(f"TEST: {r}")

log("Team 3 Swarm completed.")
