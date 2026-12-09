using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace TheSingularityWorkshop.Ontology;

/// <summary>
/// Encodes complete ontology addresses in an explicit, versioned JSON format.
/// Unsigned 64-bit identities and coordinates are decimal strings so consumers
/// with limited JSON-number precision can round-trip the complete UInt64 domain.
/// </summary>
public static class OntologyAddressSerializer
{
    /// <summary>The current serialized address format version.</summary>
    public const int CurrentFormatVersion = 1;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    /// <summary>Serializes every identity and index component of an address.</summary>
    public static string Serialize(OntologyAddress address)
    {
        address.Validate();

        var payload = new SerializedAddress
        {
            FormatVersion = CurrentFormatVersion,
            OntologyId = address.OntologyId.ToString(CultureInfo.InvariantCulture),
            OntologyVersion = address.OntologyVersion,
            Path = address.Path,
            IndexKind = address.Index.IsScalar ? "scalar" : "coordinates",
            Coordinates = address.Index.Coordinates
                .Select(value => value.ToString(CultureInfo.InvariantCulture))
                .ToArray()
        };

        return JsonSerializer.Serialize(payload, JsonOptions);
    }

    /// <summary>Deserializes a complete address from the versioned JSON format.</summary>
    /// <exception cref="ArgumentNullException">The JSON input is null.</exception>
    /// <exception cref="JsonException">The JSON is malformed or violates this format.</exception>
    public static OntologyAddress Deserialize(string json)
    {
        ArgumentNullException.ThrowIfNull(json);

        var payload = JsonSerializer.Deserialize<SerializedAddress>(json, JsonOptions)
            ?? throw new JsonException("An ontology address document is required.");

        if (payload.FormatVersion != CurrentFormatVersion)
            throw new JsonException($"Unsupported ontology address format version: {payload.FormatVersion}.");

        if (!ulong.TryParse(payload.OntologyId, NumberStyles.None, CultureInfo.InvariantCulture, out var ontologyId)
            || ontologyId == 0)
            throw new JsonException("Ontology ID must be a non-zero unsigned 64-bit decimal string.");

        if (string.IsNullOrWhiteSpace(payload.OntologyVersion))
            throw new JsonException("Ontology version is required.");

        if (string.IsNullOrWhiteSpace(payload.Path))
            throw new JsonException("Ontology path is required.");

        if (payload.Coordinates is not { Length: > 0 })
            throw new JsonException("At least one index coordinate is required.");

        var coordinates = new ulong[payload.Coordinates.Length];
        for (var i = 0; i < payload.Coordinates.Length; i++)
        {
            if (!ulong.TryParse(payload.Coordinates[i], NumberStyles.None, CultureInfo.InvariantCulture, out coordinates[i]))
                throw new JsonException($"Index coordinate {i} must be an unsigned 64-bit decimal string.");
        }

        OntologyIndex index;
        switch (payload.IndexKind)
        {
            case "scalar" when coordinates.Length == 1:
                index = new OntologyIndex(coordinates[0]);
                break;
            case "coordinates" when coordinates.Length > 1:
                index = OntologyIndex.Create(coordinates);
                break;
            default:
                throw new JsonException("Index kind must match the supplied coordinate count.");
        }

        var address = new OntologyAddress(ontologyId, payload.OntologyVersion, payload.Path)
        {
            Index = index
        };

        try
        {
            address.Validate();
        }
        catch (ArgumentException exception)
        {
            throw new JsonException("The serialized ontology address is invalid.", exception);
        }

        return address;
    }

    private sealed class SerializedAddress
    {
        [JsonPropertyOrder(0)]
        public int FormatVersion { get; set; }

        [JsonPropertyOrder(1)]
        public string? OntologyId { get; set; }

        [JsonPropertyOrder(2)]
        public string? OntologyVersion { get; set; }

        [JsonPropertyOrder(3)]
        public string? Path { get; set; }

        [JsonPropertyOrder(4)]
        public string? IndexKind { get; set; }

        [JsonPropertyOrder(5)]
        public string[]? Coordinates { get; set; }
    }
}
