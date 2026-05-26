using System.Text.Json.Serialization;
using static Enumerations;

namespace VectorLine.Models
{
    public record GrenadeLineup
    {
        [JsonPropertyName("id")]
        public string Id { get; init; }

        [JsonPropertyName("name")]
        public string Name { get; init; }

        [JsonPropertyName("description")]
        public string Description { get; init; }

        [JsonPropertyName("grenadeType")]
        public GrenadeTypes GrenadeType { get; init; }

        [JsonPropertyName("side")]
        public Teamsides Side { get; init; }

        [JsonPropertyName("technique")]
        public Techniques Technique { get; init; }

        [JsonPropertyName("difficulty")]
        public Difficulties Difficulty { get; init; }

        [JsonPropertyName("tags")]
        public string[] Tags { get; init; }

        [JsonIgnore]
        public string[] Images { get; set; }

        [JsonIgnore]
        public string PreviewImage { get; set; }
    }
}
