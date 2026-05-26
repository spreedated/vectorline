using System;
using System.Text.Json.Serialization;

namespace VectorLine.Models
{
    public record Map
    {
        [JsonPropertyName("mapName")]
        public string MapName { get; init; }

        [JsonPropertyName("displayMapName")]
        public string DisplayMapName { get; init; }

        [JsonPropertyName("version")]
        public Version Version { get; init; }

        [JsonPropertyName("author")]
        public string Author { get; init; }

        [JsonPropertyName("lastUpdated")]
        public DateTime LastUpdated { get; init; }

        [JsonPropertyName("lineups")]
        public GrenadeLineup[] Lineups { get; init; }
    }
}
