ASPECTS = ["Imax143", "Imax190", "Scope239", "Landscape169", "Vertical916", "Portrait45", "Square11"]
EASINGS = ["linear", "easeinquad", "easeoutquad", "easeinoutquad", "easeincubic", "easeoutcubic", "easeinoutcubic", "easeoutback"]

for shard in range(1, 11):
    lines = [
        "using PSDStudioPro.Animation;",
        "using PSDStudioPro.Core.Contracts;",
        "using PSDStudioPro.Core.Project;",
        "using Xunit;",
        "",
        "namespace PSDStudioPro.Tests.Sharded;",
        "",
        f"public class MegaTests_{shard:02d}",
        "{",
        "    [Theory]",
    ]
    for i in range(250):
        a = ASPECTS[(shard + i) % len(ASPECTS)]
        edge = 1000 + shard * 100 + i * 12
        lines.append(f"    [InlineData(AspectRatioMode.{a}, {edge})]")
    lines += [
        "    public void MegaResolveDimensions_IsEvenAndPositive(AspectRatioMode mode, int longEdge)",
        "    {",
        "        (int w, int h) = PsdProjectDocument.ResolveDimensions(mode, longEdge);",
        "        Assert.True(w > 0 && h > 0);",
        "        Assert.Equal(0, w % 2);",
        "        Assert.Equal(0, h % 2);",
        "    }",
        "",
        "    [Theory]",
    ]
    for i in range(250):
        c = EASINGS[(shard + i) % len(EASINGS)]
        t = round(0.0005 + (i * 0.0039) + (shard * 0.0001), 4)
        lines.append(f"    [InlineData(\"{c}\", {t:.4f})]")
    lines += [
        "    public void MegaEvaluateEasing_IsFinite(string curve, double t)",
        "    {",
        "        var anim = new AnimationEngine();",
        "        double v = anim.EvaluateEasing(curve, t);",
        "        Assert.False(double.IsNaN(v));",
        "        Assert.False(double.IsInfinity(v));",
        "    }",
        "}",
    ]
    with open(f"tests/PSDStudioPro.Tests/Sharded/MegaTests_{shard:02d}.cs", "w", encoding="utf-8") as f:
        f.write("\n".join(lines) + "\n")

print("Regenerated MegaTests_01..10.cs (5,000 unique assertions)")
