using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using System.Text.RegularExpressions;

namespace Zellwo;

/// <summary>Tracks optional fields explicitly assigned null by a caller.</summary>
public abstract class RequestFields
{
    private HashSet<string>? assigned;
    protected void Mark(string field) => (assigned ??= []).Add(field);
    internal bool Assigned(string field) => assigned?.Contains(field) == true;
}

internal static class Wire
{
    internal static readonly JsonSerializerOptions Json = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        TypeInfoResolver = new DefaultJsonTypeInfoResolver { Modifiers = { FilterNulls } }
    };

    private static void FilterNulls(JsonTypeInfo info)
    {
        foreach (var field in info.Properties)
            field.ShouldSerialize = (owner, value) => value != null || owner is RequestFields input && input.Assigned(field.Name);
    }

    internal static Uri Origin(string workspace)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(workspace);
        const string label = "[A-Za-z0-9](?:[A-Za-z0-9-]{0,61}[A-Za-z0-9])?";
        if (Regex.IsMatch(workspace, $@"\A{label}\z"))
            return new Uri($"https://{workspace}.zellwo.com");
        if (!Regex.IsMatch(workspace, $@"\Ahttps://{label}(?:\.{label})*(?::[0-9]+)?/?\z") ||
            !Uri.TryCreate(workspace, UriKind.Absolute, out var origin) || origin.Port == 0)
            throw new ArgumentException("Expected a workspace slug or HTTPS origin.", nameof(workspace));
        return origin;
    }

    /// <summary>Keep the token on the workspace host: no origin, query, fragment or dot segment, also percent-encoded.</summary>
    internal static string ApiPath(string path)
    {
        ArgumentNullException.ThrowIfNull(path);
        if (!Regex.IsMatch(path, @"\A/api/(?:[A-Za-z0-9._~!$&'()*+,;=:@/-]|%[0-9A-Fa-f]{2})*\z") ||
            Regex.IsMatch(path, @"(?:/|%2f|%5c)(?:\.|%2e){1,2}(?:/|%2f|%5c|\z)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant))
            throw new ArgumentException("Expected a percent-encoded path under /api/ without a query, fragment or dot segments.", nameof(path));
        return path;
    }

    internal static string Segment(string id)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        if (id is "." or "..") throw new ArgumentException("Invalid path identifier.", nameof(id));
        return Uri.EscapeDataString(id);
    }

    internal static IReadOnlyList<IngestEvent> Batch(IReadOnlyList<IngestEvent> events)
    {
        ArgumentNullException.ThrowIfNull(events);
        if (events.Count is < 1 or > 100) throw new ArgumentOutOfRangeException(nameof(events));
        return events;
    }

    internal static string Query(IEnumerable<KeyValuePair<string, string?>>? query)
    {
        var values = (query ?? []).Where(pair => pair.Value != null).Select(pair => $"{Uri.EscapeDataString(pair.Key)}={Uri.EscapeDataString(pair.Value!)}");
        var encoded = string.Join("&", values);
        return encoded.Length == 0 ? "" : "?" + encoded;
    }

    internal static string Query(object? query)
    {
        if (query == null) return "";
        var fields = JsonSerializer.SerializeToElement(query, Json).EnumerateObject();
        var values = fields.Select(field => $"{field.Name}={Uri.EscapeDataString(field.Value.ToString())}");
        var encoded = string.Join("&", values);
        return encoded.Length == 0 ? "" : "?" + encoded;
    }
}
