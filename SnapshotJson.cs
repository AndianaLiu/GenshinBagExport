using System.Globalization;
using System.Text.Json;
using System.Text.Encodings.Web;
namespace GenshinBagExport;

public static class SnapshotJson
{
    public const string LunarisApp = "LUNARIS";
    public const string DefaultLunarisVersion = "7.2.53";

    public static string Serialize(List<BagRow> rows, string? sourceJson)
    {
        var snapshot = new Dictionary<string, object?>();
        string version = DefaultLunarisVersion;
        object plans = Array.Empty<object>();
        var metadata = new Dictionary<string, JsonElement>();

        if (sourceJson != null)
        {
            using var doc = JsonDocument.Parse(sourceJson);
            if (doc.RootElement.ValueKind == JsonValueKind.Object)
            {
                if (doc.RootElement.TryGetProperty("version", out var v) && v.ValueKind == JsonValueKind.String && !string.IsNullOrWhiteSpace(v.GetString()))
                    version = v.GetString()!;
                if (doc.RootElement.TryGetProperty("plans", out var p) && p.ValueKind == JsonValueKind.Array)
                    plans = p.Clone();
                foreach (var key in new[] { "uid", "capturedAt", "gameVersion" })
                    if (doc.RootElement.TryGetProperty(key, out var value)) metadata[key] = value.Clone();
            }
        }

        snapshot["app"] = LunarisApp;
        snapshot["version"] = version;
        snapshot["plans"] = plans;
        foreach (var (key, value) in metadata)
            snapshot[key] = value;

        var inventory = new Dictionary<string, long>();
        foreach (var item in rows.GroupBy(x => x.Id).Select(g => (Id: g.Key, Count: g.Sum(x => x.Count))).OrderBy(x => x.Id))
            inventory[item.Id.ToString(CultureInfo.InvariantCulture)] = item.Count;
        snapshot["inventory"] = inventory;

        return JsonSerializer.Serialize(snapshot, new JsonSerializerOptions { WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping });
    }
}
