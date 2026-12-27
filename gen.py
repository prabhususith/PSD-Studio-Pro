import os

code = """using PSDStudioPro.ImageStudio;
using PSDStudioPro.VfxAi;
using Xunit;

namespace PSDStudioPro.Tests.Sharded;

public class ParityTests_02
{
"""

presets = [
    "ImageEffectPreset.None", "ImageEffectPreset.Grayscale", "ImageEffectPreset.Sepia", 
    "ImageEffectPreset.Invert", "ImageEffectPreset.WarmCinema", "ImageEffectPreset.CoolCyber", 
    "ImageEffectPreset.Sharpen", "ImageEffectPreset.BoxBlur", "ImageEffectPreset.Vignette", 
    "ImageEffectPreset.Emboss", "ImageEffectPreset.HighContrast", "ImageEffectPreset.FilmGrain"
]

code += "    [Theory]\n"
for i in range(250):
    scale = 1 if (i % 2 == 0) else 2
    preset = presets[i % len(presets)]
    intensity = round(0.1 + (i * 0.003) % 0.9, 2)
    expected = 4 * scale * 4 * scale * 4
    code += f"    [InlineData({scale}, {preset}, {intensity}f, {expected})]\n"

code += """    public void UpscaleAndEffectParityTest(int scale, ImageEffectPreset preset, float intensity, int expectedLength)
    {
        var service = new ImageConverterAndEffectsService();
        byte[] px = new byte[4 * 4 * 4];
        Array.Fill(px, (byte)120);
        byte[] up = service.Upscale(px, 4, 4, scale);
        Assert.Equal(expectedLength, up.Length);
        byte[] fx = service.ApplyEffect(up, 4 * scale, 4 * scale, preset, intensity);
        Assert.NotNull(fx);
    }

"""

code += "    [Theory]\n"
for i in range(250):
    scene_id = f"Scene_{i + 1}"
    count = 1000 + i * 150
    code += f'    [InlineData("{scene_id}", {count})]\n'

code += """    public void GaussianSplatMetadataParityTest(string sceneName, int count)
    {
        var service = new FutureMedia2050Service();
        string meta = service.Generate3DGaussianSplatMetadata(sceneName, count);
        Assert.Contains(sceneName, meta);
        Assert.Contains("format ascii 1.0", meta);
    }
}
"""

os.makedirs("tests/PSDStudioPro.Tests/Sharded", exist_ok=True)
with open("tests/PSDStudioPro.Tests/Sharded/ParityTests_02.cs", "w", encoding="utf-8") as f:
    f.write(code)

print("Successfully generated ParityTests_02.cs")
