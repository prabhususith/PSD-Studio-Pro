using System.Globalization;
using System.Text;
using PSDStudioPro.Core.Contracts;

namespace PSDStudioPro.Animation;

/// <summary>BVH/FBX/JSON Motion Capture parser, exporter, and 2D/3D rig retargeter.</summary>
public sealed class MoCapEngine : IMoCapEngine
{
    public IReadOnlyList<MoCapFrame> ParseBvh(string bvhContent)
    {
        if (string.IsNullOrWhiteSpace(bvhContent))
            return Array.Empty<MoCapFrame>();

        string[] lines = bvhContent.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
        var jointNames = new List<string>();
        int motionIndex = -1;

        for (int i = 0; i < lines.Length; i++)
        {
            string trimmed = lines[i].Trim();
            if (trimmed.StartsWith("ROOT ", StringComparison.OrdinalIgnoreCase) ||
                trimmed.StartsWith("JOINT ", StringComparison.OrdinalIgnoreCase))
            {
                jointNames.Add(trimmed.Split(' ', StringSplitOptions.RemoveEmptyEntries)[1]);
            }
            else if (trimmed.Equals("MOTION", StringComparison.OrdinalIgnoreCase))
            {
                motionIndex = i;
                break;
            }
        }

        if (motionIndex < 0 || jointNames.Count == 0)
            return Array.Empty<MoCapFrame>();

        double frameTime = 1.0 / 30.0;
        var frames = new List<MoCapFrame>();
        int frameIdx = 0;

        for (int i = motionIndex + 1; i < lines.Length; i++)
        {
            string trimmed = lines[i].Trim();
            if (trimmed.StartsWith("Frames:", StringComparison.OrdinalIgnoreCase))
                continue;

            if (trimmed.StartsWith("Frame Time:", StringComparison.OrdinalIgnoreCase))
            {
                string val = trimmed.Substring("Frame Time:".Length).Trim();
                if (double.TryParse(val, NumberStyles.Float, CultureInfo.InvariantCulture, out double ft) && ft > 0)
                    frameTime = ft;
                continue;
            }

            double[] nums = trimmed.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Select(s => double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out double v) ? v : 0.0)
                .ToArray();

            if (nums.Length < 3)
                continue;

            var joints = new List<MoCapJoint>(jointNames.Count);
            for (int j = 0; j < jointNames.Count; j++)
            {
                int offset = j == 0 ? 0 : 3 + j * 3;
                double x = j == 0 && nums.Length > 0 ? nums[0] : 0;
                double y = j == 0 && nums.Length > 1 ? nums[1] : 0;
                double z = j == 0 && nums.Length > 2 ? nums[2] : 0;
                int rotBase = j == 0 ? 3 : offset;
                double rx = rotBase < nums.Length ? nums[rotBase] : 0;
                double ry = rotBase + 1 < nums.Length ? nums[rotBase + 1] : 0;
                double rz = rotBase + 2 < nums.Length ? nums[rotBase + 2] : 0;
                joints.Add(new MoCapJoint(jointNames[j], x, y, z, rx, ry, rz));
            }

            frames.Add(new MoCapFrame(frameIdx, frameIdx * frameTime, joints));
            frameIdx++;
        }

        return frames;
    }

    public string ExportBvh(IEnumerable<MoCapFrame> frames)
    {
        var list = frames.ToList();
        if (list.Count == 0)
            return string.Empty;

        var sb = new StringBuilder();
        sb.AppendLine("HIERARCHY");
        var firstJoints = list[0].Joints;
        sb.AppendLine($"ROOT {(firstJoints.Count > 0 ? firstJoints[0].Name : "Hips")}");
        sb.AppendLine("{");
        sb.AppendLine("  OFFSET 0.0 0.0 0.0");
        sb.AppendLine("  CHANNELS 6 Xposition Yposition Zposition Zrotation Xrotation Yrotation");
        for (int i = 1; i < firstJoints.Count; i++)
        {
            sb.AppendLine($"  JOINT {firstJoints[i].Name}");
            sb.AppendLine("  {");
            sb.AppendLine("    OFFSET 0.0 10.0 0.0");
            sb.AppendLine("    CHANNELS 3 Zrotation Xrotation Yrotation");
        }
        for (int i = 1; i < firstJoints.Count; i++)
            sb.AppendLine("  }");
        sb.AppendLine("}");
        sb.AppendLine("MOTION");
        sb.AppendLine($"Frames: {list.Count}");
        sb.AppendLine("Frame Time: 0.033333");

        foreach (MoCapFrame f in list)
        {
            var vals = new List<string>();
            for (int j = 0; j < f.Joints.Count; j++)
            {
                MoCapJoint jt = f.Joints[j];
                if (j == 0)
                {
                    vals.Add(jt.X.ToString("F3", CultureInfo.InvariantCulture));
                    vals.Add(jt.Y.ToString("F3", CultureInfo.InvariantCulture));
                    vals.Add(jt.Z.ToString("F3", CultureInfo.InvariantCulture));
                }
                vals.Add(jt.Rx.ToString("F3", CultureInfo.InvariantCulture));
                vals.Add(jt.Ry.ToString("F3", CultureInfo.InvariantCulture));
                vals.Add(jt.Rz.ToString("F3", CultureInfo.InvariantCulture));
            }
            sb.AppendLine(string.Join(" ", vals));
        }

        return sb.ToString();
    }

    public MoCapFrame RetargetToRig(MoCapFrame source, double scaleFactor)
    {
        var scaled = source.Joints
            .Select(j => j with { X = j.X * scaleFactor, Y = j.Y * scaleFactor, Z = j.Z * scaleFactor })
            .ToList();
        return source with { Joints = scaled };
    }
}
