using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace VectorLine.Models
{
    public record AllPlayerInfo
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("team")]
        public string Team { get; set; }

        [JsonPropertyName("position")]
        public string Position { get; set; }

        [JsonPropertyName("forward")]
        public string Forward { get; set; }

        [JsonPropertyName("state")]
        public PlayerState State { get; set; }

        [JsonPropertyName("weapons")]
        public Dictionary<string, WeaponInfo> Weapons { get; set; }
    }
}
