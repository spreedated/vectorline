using System.Text.Json.Serialization;

namespace VectorLine.Models
{
    public record RoundInfo
    {
        [JsonPropertyName("phase")]
        public string Phase { get; set; }

        [JsonPropertyName("win_team")]
        public string WinTeam { get; set; }

        [JsonPropertyName("bomb")]
        public string Bomb { get; set; }
    }
}
