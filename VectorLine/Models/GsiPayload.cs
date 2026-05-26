using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace VectorLine.Models
{
    public record GsiPayload
    {
        [JsonPropertyName("provider")]
        public ProviderInfo Provider { get; set; }

        [JsonPropertyName("map")]
        public MapInfo Map { get; set; }

        [JsonPropertyName("round")]
        public RoundInfo Round { get; set; }

        [JsonPropertyName("player")]
        public PlayerInfo Player { get; set; }

        [JsonPropertyName("auth")]
        public AuthInfo Auth { get; set; }

        [JsonPropertyName("allplayers")]
        public Dictionary<string, AllPlayerInfo> AllPlayers { get; set; }
    }
}
