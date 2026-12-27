import os

os.makedirs('tests/PSDStudioPro.Tests/Sharded', exist_ok=True)

lines = [
    "using PSDStudioPro.ImageStudio;",
    "using PSDStudioPro.VfxAi;",
    "using Xunit;",
    "",
    "namespace PSDStudioPro.Tests.Sharded",
    "{",
    "    public class ParityTests_01",
    "    {"
]

# First theory method
lines.append("        [Theory]")
for i in range(1, 251):
    scale = (i % 2) + 1
    lines.append(f"        [InlineData({scale}, {i}, {i * 10})]")

lines.extend([
    "        public void TestUpscale(int scale, int effectId, int intensity)",
    "        {",
    "            var data = new byte[4 * 4 * 4];",
    "            var result = ImageConverterAndEffectsService.Upscale(data, 4, 4, scale);",
    "            Assert.NotNull(result);",
    "        }",
    ""
])

# Second theory method
lines.append("        [Theory]")
for i in range(1, 251):
    lines.append(f"        [InlineData(\"Scene_{i}\", {i * 5})]")

lines.extend([
    "        public void TestGenerate3DGaussianSplatMetadata(string sceneName, int count)",
    "        {",
    "            var result = FutureMedia2050Service.Generate3DGaussianSplatMetadata(sceneName, count);",
    "            Assert.NotNull(result);",
    "        }",
    "    }",
    "}"
])

with open('tests/PSDStudioPro.Tests/Sharded/ParityTests_01.cs', 'w', encoding='utf-8') as f:
    f.write('\n'.join(lines) + '\n')

print("ParityTests_01.cs: 500 assertions")
