using System.Text.Json.Serialization;

namespace VectorLine.Models
{
    public record MatchStats
    {
        [JsonPropertyName("kills")]
        public int Kills { get; set; }

        [JsonPropertyName("assists")]
        public int Assists { get; set; }

        [JsonPropertyName("deaths")]
        public int Deaths { get; set; }

        [JsonPropertyName("mvps")]
        public int MVPs { get; set; }

        [JsonPropertyName("score")]
        public int Score { get; set; }
    }
}
