using System.Text.Json.Serialization;

namespace Client.Models.BaseModels;

public class ErrorVM
{
    [JsonPropertyName("reasons")]
    public List<ReasonVM> Reasons { get; set; }

    [JsonPropertyName("message")]
    public string Message { get; set; }

    [JsonPropertyName("metadata")]
    public MetadataVM Metadata { get; set; }
}
