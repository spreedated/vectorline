using System.Text.Json.Serialization;

namespace VectorLine.Models
{
    public record TeamInfo
    {
        [JsonPropertyName("score")]
        public int Score { get; set; }

        [JsonPropertyName("timeouts_remaining")]
        public int TimeoutsRemaining { get; set; }

        [JsonPropertyName("matches_won_this_series")]
        public int MatchesWonThisSeries { get; set; }
    }
}
