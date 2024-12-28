using System.Text.Json.Serialization;

namespace Client.Models.BaseModels;

public class BaseApiResponseVM<Type>
{
    [JsonPropertyName("valueOrDefault")]
    public Type? ValueOrDefault { get; set; }

    [JsonPropertyName("value")]
    public Type? Value { get; set; }

    [JsonPropertyName("isFailed")]
    public bool IsFailed { get; set; }

    [JsonPropertyName("isSuccess")]
    public bool IsSuccess { get; set; }

    [JsonPropertyName("reasons")]
    public List<ReasonVM> Reasons { get; set; }

    [JsonPropertyName("errors")]
    public List<ErrorVM> Errors { get; set; }

    [JsonPropertyName("successes")]
    public List<string> Successes { get; set; }
}
