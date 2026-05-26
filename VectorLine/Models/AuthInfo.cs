using System.Text.Json.Serialization;

namespace VectorLine.Models
{
    public record AuthInfo
    {
        [JsonPropertyName("token")]
        public string Token { get; set; }
    }
}
