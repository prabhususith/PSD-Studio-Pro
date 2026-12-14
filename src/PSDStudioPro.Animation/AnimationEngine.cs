using PSDStudioPro.Core.Contracts;

namespace PSDStudioPro.Animation;

/// <summary>2D cel/IK/lip-sync and 3D mesh/rig animation engine.</summary>
public sealed class AnimationEngine : IAnimationEngine
{
    public double EvaluateEasing(string curveName, double t)
    {
        double x = Math.Clamp(t, 0.0, 1.0);
        return curveName.ToLowerInvariant() switch
        {
            "linear" => x,
            "easeinquad" => x * x,
            "easeoutquad" => 1.0 - (1.0 - x) * (1.0 - x),
            "easeinoutquad" => x < 0.5 ? 2 * x * x : 1 - Math.Pow(-2 * x + 2, 2) / 2,
            "easeincubic" => x * x * x,
            "easeoutcubic" => 1.0 - Math.Pow(1.0 - x, 3),
            "easeinoutcubic" => x < 0.5 ? 4 * x * x * x : 1 - Math.Pow(-2 * x + 2, 3) / 2,
            "easeoutback" => 1.0 + 2.70158 * Math.Pow(x - 1.0, 3) + 1.70158 * Math.Pow(x - 1.0, 2),
            _ => x
        };
    }

    public IReadOnlyList<(double X, double Y)> SolveTwoBoneIk(
        double rootX, double rootY, double len1, double len2, double targetX, double targetY)
    {
        double dx = targetX - rootX;
        double dy = targetY - rootY;
        double dist = Math.Sqrt(dx * dx + dy * dy);
        double maxReach = Math.Max(0.0001, len1 + len2 - 0.0001);
        double minReach = Math.Abs(len1 - len2) + 0.0001;
        dist = Math.Clamp(dist, minReach, maxReach);

        double baseAngle = Math.Atan2(dy, dx);
        double cosAngle1 = Math.Clamp((len1 * len1 + dist * dist - len2 * len2) / (2.0 * len1 * dist), -1.0, 1.0);
        double angle1 = baseAngle - Math.Acos(cosAngle1);

        double jointX = rootX + len1 * Math.Cos(angle1);
        double jointY = rootY + len1 * Math.Sin(angle1);

        double endAngle = Math.Atan2(targetY - jointY, targetX - jointX);
        double endX = jointX + len2 * Math.Cos(endAngle);
        double endY = jointY + len2 * Math.Sin(endAngle);

        return new[] { (rootX, rootY), (jointX, jointY), (endX, endY) };
    }

    public IReadOnlyList<string> MapTextToLipSyncPhonemes(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return Array.Empty<string>();

        var phonemes = new List<string>(text.Length);
        foreach (char ch in text.ToUpperInvariant())
        {
            string code = ch switch
            {
                'A' or 'E' or 'I' => "AH",
                'O' or 'U' => "OO",
                'M' or 'B' or 'P' => "MBP",
                'F' or 'V' => "FV",
                'L' or 'T' or 'D' or 'N' => "LTD",
                ' ' => "REST",
                _ => "CONS"
            };
            phonemes.Add(code);
        }
        return phonemes;
    }

    public bool Import3DMeshMetadata(string filePath, out string format, out int vertexEstimate)
    {
        string ext = Path.GetExtension(filePath).ToLowerInvariant();
        format = ext switch
        {
            ".obj" => "Wavefront OBJ",
            ".fbx" => "Autodesk FBX",
            ".gltf" or ".glb" => "Khronos glTF 2.0",
            ".usd" or ".usda" or ".usdc" => "Pixar Universal Scene Description",
            _ => "Unsupported"
        };

        if (format == "Unsupported" || !File.Exists(filePath))
        {
            vertexEstimate = 0;
            return false;
        }

        if (ext == ".obj")
        {
            vertexEstimate = File.ReadLines(filePath).Count(l => l.StartsWith("v ", StringComparison.Ordinal));
            return true;
        }

        long bytes = new FileInfo(filePath).Length;
        vertexEstimate = (int)Math.Max(1, bytes / 32);
        return true;
    }
}
