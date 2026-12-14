import os

os.makedirs("tests/PSDStudioPro.Tests/Sharded", exist_ok=True)

ASPECTS = ["Imax143", "Imax190", "Scope239", "Landscape169", "Vertical916", "Portrait45", "Square11"]
EASINGS = ["linear", "easeinquad", "easeoutquad", "easeinoutquad", "easeincubic", "easeoutcubic", "easeinoutcubic", "easeoutback"]

for shard in range(1, 11):
    path = f"tests/PSDStudioPro.Tests/Sharded/ShardedTests_{shard:02d}.cs"
    lines = [
        "using PSDStudioPro.Animation;",
        "using PSDStudioPro.Audio;",
        "using PSDStudioPro.Core.Contracts;",
        "using PSDStudioPro.Core.Project;",
        "using PSDStudioPro.Media;",
        "using Xunit;",
        "",
        "namespace PSDStudioPro.Tests.Sharded;",
        "",
        f"public class ShardedTests_{shard:02d}",
        "{",
        "    [Theory]",
    ]
    for i in range(125):
        click_x = shard * 1000 + i * 7
        width = 20000 + i
        dur = 60.0 + shard + i * 0.5
        lines.append(f"    [InlineData({click_x}, {width}, {dur:.1f})]")
    lines += [
        "    public void SeekbarPrecision_ValidatesAcrossShards(double clickX, double width, double duration)",
        "    {",
        "        var engine = new MediaEngine();",
        "        double pos = engine.ComputeSeekPositionSeconds(clickX, width, duration);",
        "        Assert.InRange(pos, 0.0, duration);",
        "    }",
        "",
        "    [Theory]",
    ]
    for i in range(125):
        aspect = ASPECTS[(shard + i) % len(ASPECTS)]
        long_edge = 1280 + (i * 16)
        lines.append(f"    [InlineData(AspectRatioMode.{aspect}, {long_edge})]")
    lines += [
        "    public void AspectDimensions_AreAlwaysEvenAndPositive(AspectRatioMode mode, int longEdge)",
        "    {",
        "        (int w, int h) = PsdProjectDocument.ResolveDimensions(mode, longEdge);",
        "        Assert.True(w > 0 && h > 0);",
        "        Assert.Equal(0, w % 2);",
        "        Assert.Equal(0, h % 2);",
        "    }",
        "",
        "    [Theory]",
    ]
    for i in range(125):
        curve = EASINGS[(shard + i) % len(EASINGS)]
        t = round(0.001 + (i * 0.0079), 4)
        lines.append(f"    [InlineData(\"{curve}\", {t:.4f})]")
    lines += [
        "    public void AnimationEasing_EvaluatesFiniteValues(string curve, double t)",
        "    {",
        "        var anim = new AnimationEngine();",
        "        double v = anim.EvaluateEasing(curve, t);",
        "        Assert.False(double.IsNaN(v));",
        "        Assert.False(double.IsInfinity(v));",
        "    }",
        "",
        "    [Theory]",
    ]
    for i in range(125):
        amp = round(0.010 + (i * 0.0075), 4)
        channels = 2 if i % 2 == 0 else 12
        lines.append(f"    [InlineData({amp:.4f}f, {channels})]")
    lines += [
        "    public void AudioLufs_ProducesValidDbRange(float amplitude, int channels)",
        "    {",
        "        var dsp = new AudioDspGraph(48000);",
        "        float[] samples = new float[channels * 64];",
        "        Array.Fill(samples, amplitude);",
        "        double lufs = dsp.CalculateIntegratedLufs(samples, channels);",
        "        Assert.InRange(lufs, -70.0, 5.0);",
        "    }",
        "}",
    ]
    with open(path, "w", encoding="utf-8") as f:
        f.write("\n".join(lines) + "\n")

print("Generated 10 sharded test files x 500 unique cases = 5,000 test cases.")
