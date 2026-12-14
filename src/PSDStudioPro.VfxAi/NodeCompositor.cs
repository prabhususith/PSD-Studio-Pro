using System.Globalization;
using PSDStudioPro.Core.Contracts;

namespace PSDStudioPro.VfxAi;

/// <summary>
/// Node-based CGI/VFX DAG compositor with cycle detection, 32-bit float ACES/HDR color grading,
/// and .cube 3D LUT parsing.
/// </summary>
public sealed class NodeCompositor : INodeCompositor
{
    private readonly Dictionary<string, CompositorNode> _nodes = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, List<string>> _edges = new(StringComparer.OrdinalIgnoreCase);

    public IReadOnlyDictionary<string, CompositorNode> Nodes => _nodes;

    public bool AddNode(CompositorNode node)
    {
        if (string.IsNullOrWhiteSpace(node.Id) || _nodes.ContainsKey(node.Id))
            return false;
        _nodes[node.Id] = node;
        _edges[node.Id] = new List<string>();
        return true;
    }

    public bool Connect(string sourceNodeId, string targetNodeId)
    {
        if (!_nodes.ContainsKey(sourceNodeId) || !_nodes.ContainsKey(targetNodeId) || sourceNodeId == targetNodeId)
            return false;

        if (HasPath(targetNodeId, sourceNodeId))
            return false;

        if (!_edges[sourceNodeId].Contains(targetNodeId))
            _edges[sourceNodeId].Add(targetNodeId);
        return true;
    }

    public IReadOnlyList<string> GetTopologicalOrder()
    {
        var inDegree = _nodes.Keys.ToDictionary(k => k, _ => 0, StringComparer.OrdinalIgnoreCase);
        foreach (var kv in _edges)
        {
            foreach (string target in kv.Value)
                inDegree[target]++;
        }

        var queue = new Queue<string>(inDegree.Where(kv => kv.Value == 0).Select(kv => kv.Key));
        var order = new List<string>(_nodes.Count);

        while (queue.Count > 0)
        {
            string current = queue.Dequeue();
            order.Add(current);
            foreach (string next in _edges[current])
            {
                inDegree[next]--;
                if (inDegree[next] == 0)
                    queue.Enqueue(next);
            }
        }
        return order;
    }

    public bool TryParseCubeLut(string cubeContent, out int lutSize, out float[] rgbData)
    {
        lutSize = 0;
        rgbData = Array.Empty<float>();
        if (string.IsNullOrWhiteSpace(cubeContent))
            return false;

        var values = new List<float>();
        foreach (string rawLine in cubeContent.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries))
        {
            string line = rawLine.Trim();
            if (line.Length == 0 || line.StartsWith('#'))
                continue;

            if (line.StartsWith("LUT_3D_SIZE", StringComparison.OrdinalIgnoreCase))
            {
                string[] parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 2 && int.TryParse(parts[1], out int parsedSize))
                    lutSize = parsedSize;
                continue;
            }

            if (line.StartsWith("TITLE", StringComparison.OrdinalIgnoreCase) ||
                line.StartsWith("DOMAIN_", StringComparison.OrdinalIgnoreCase))
                continue;

            string[] nums = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (nums.Length >= 3 &&
                float.TryParse(nums[0], NumberStyles.Float, CultureInfo.InvariantCulture, out float r) &&
                float.TryParse(nums[1], NumberStyles.Float, CultureInfo.InvariantCulture, out float g) &&
                float.TryParse(nums[2], NumberStyles.Float, CultureInfo.InvariantCulture, out float b))
            {
                values.Add(r);
                values.Add(g);
                values.Add(b);
            }
        }

        if (lutSize <= 1 || values.Count != lutSize * lutSize * lutSize * 3)
            return false;

        rgbData = values.ToArray();
        return true;
    }

    public (float R, float G, float B) ApplyColorGrade(float r, float g, float b, float lift, float gamma, float gain)
    {
        float safeGamma = MathF.Max(0.05f, gamma);
        return (
            GradeChannel(r, lift, safeGamma, gain),
            GradeChannel(g, lift, safeGamma, gain),
            GradeChannel(b, lift, safeGamma, gain));
    }

    private static float GradeChannel(float v, float lift, float gamma, float gain)
    {
        float x = MathF.Max(0f, (v * gain) + lift);
        return MathF.Pow(x, 1f / gamma);
    }

    private bool HasPath(string start, string goal)
    {
        var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var stack = new Stack<string>();
        stack.Push(start);

        while (stack.Count > 0)
        {
            string cur = stack.Pop();
            if (cur.Equals(goal, StringComparison.OrdinalIgnoreCase))
                return true;
            if (!visited.Add(cur))
                continue;
            foreach (string next in _edges[cur])
                stack.Push(next);
        }
        return false;
    }
}
