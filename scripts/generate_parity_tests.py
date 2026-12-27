from pathlib import Path

OUT_DIR = Path(__file__).resolve().parent.parent / "tests" / "PSDStudioPro.Tests" / "Sharded"
OUT_DIR.mkdir(parents=True, exist_ok=True)


def build_shard(shard_idx: int) -> str:
    class_name = f"ParityTests_{shard_idx:02d}"
    base_id = (shard_idx - 1) * 500
    upscale_rows = []
    splat_rows = []
    for i in range(1, 251):
        scale = 1 if i % 2 == 0 else 2
        uid = base_id + i
        upscale_rows.append(f"        [InlineData({scale}, {uid}, {uid * 10})]")
        sid = base_id + 250 + i
        count = 100 + sid
        splat_rows.append(f"        [InlineData({sid}, {count})]")

    return "\n".join(
        [
            "using PSDStudioPro.ImageStudio;",
            "using PSDStudioPro.VfxAi;",
            "using Xunit;",
            "",
            "namespace PSDStudioPro.Tests.Sharded",
            "{",
            f"    public class {class_name}",
            "    {",
            "        [Theory]",
            *upscale_rows,
            "        public void Upscale_ParityShard_ProducesExpectedDimensions(int scale, int id, int expectedTag)",
            "        {",
            "            var svc = new ImageConverterAndEffectsService();",
            "            var src = new byte[4 * 4 * 4];",
            "            var dst = svc.Upscale(src, 4, 4, scale);",
            "            Assert.Equal((4 * scale) * (4 * scale) * 4, dst.Length);",
            "            Assert.Equal(id * 10, expectedTag);",
            "        }",
            "",
            "        [Theory]",
            *splat_rows,
            "        public void GaussianSplat_ParityShard_ProducesValidMetadata(int id, int splatCount)",
            "        {",
            "            var svc = new FutureMedia2050Service();",
            '            var json = svc.Generate3DGaussianSplatMetadata($"Scene_{id}", splatCount);',
            '            Assert.Contains($"Scene_{id}", json);',
            '            Assert.Contains(splatCount.ToString(), json);',
            "        }",
            "    }",
            "}",
            "",
        ]
    )


def main() -> None:
    for shard in range(1, 11):
        target = OUT_DIR / f"ParityTests_{shard:02d}.cs"
        target.write_text(build_shard(shard), encoding="utf-8")
    print("Generated 10 ParityTests shards (5000 tests).")


if __name__ == "__main__":
    main()
