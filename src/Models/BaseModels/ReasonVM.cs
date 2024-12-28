using System.Text.Json.Serialization;

namespace Client.Models.BaseModels;

public class ReasonVM
{
    [JsonPropertyName("message")]
    public string Message { get; set; }

    [JsonPropertyName("metadata")]
    public MetadataVM Metadata { get; set; }
}
