using System.Text.Json.Serialization;

namespace VectorLine.Models
{
    public record MapInfo
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("mode")]
        public string Mode { get; set; }

        [JsonPropertyName("phase")]
        public string Phase { get; set; }

        [JsonPropertyName("round")]
        public int Round { get; set; }

        [JsonPropertyName("team_ct")]
        public TeamInfo TeamCt { get; set; }

        [JsonPropertyName("team_t")]
        public TeamInfo TeamT { get; set; }
    }
}
