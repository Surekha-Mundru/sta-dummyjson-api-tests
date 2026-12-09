using System.Text.Json.Nodes;

namespace DummyJson.ApiTests.Core;

/// <summary>
/// Minimal dotted-path navigation for JSON, e.g. "address.coordinates.lat" or "products[0].title".
/// Used where the suite checks that a payload was echoed back field by field.
/// </summary>
public static class JsonPath
{
    public static JsonNode? Select(this JsonNode? root, string path)
    {
        var current = root;
        foreach (var rawSegment in path.Split('.'))
        {
            if (current is null) return null;

            var segment = rawSegment;
            int? index = null;
            var bracket = segment.IndexOf('[');
            if (bracket >= 0)
            {
                index = int.Parse(segment[(bracket + 1)..segment.IndexOf(']')]);
                segment = segment[..bracket];
            }

            if (segment.Length > 0)
                current = current is JsonObject obj && obj.TryGetPropertyValue(segment, out var child) ? child : null;

            if (index is not null)
                current = current is JsonArray arr && index < arr.Count ? arr[index.Value] : null;
        }

        return current;
    }

    public static JsonNode Required(this JsonNode root, string path) =>
        root.Select(path) ?? throw new KeyNotFoundException($"JSON path '{path}' was not found in the response.");
}
