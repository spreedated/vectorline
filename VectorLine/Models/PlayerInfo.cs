using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace VectorLine.Models
{
    public record PlayerInfo
    {
        [JsonPropertyName("steamid")]
        public string SteamId { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("observer_slot")]
        public int ObserverSlot { get; set; }

        [JsonPropertyName("team")]
        public string Team { get; set; }

        [JsonPropertyName("activity")]
        public string Activity { get; set; }

        [JsonPropertyName("state")]
        public PlayerState State { get; set; }

        [JsonPropertyName("match_stats")]
        public MatchStats MatchStats { get; set; }

        [JsonPropertyName("weapons")]
        public Dictionary<string, WeaponInfo> Weapons { get; set; }
    }
}
