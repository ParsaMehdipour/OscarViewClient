using System.Text.Json.Serialization;

namespace Client.Models.Dtos;

public class GetAppointmentsResponseDto
{
    [JsonPropertyName("patientId")]
    public int PatientId { get; set; }

    [JsonPropertyName("firstname")]
    public string Firstname { get; set; }

    [JsonPropertyName("lastname")]
    public string Lastname { get; set; }

    [JsonPropertyName("appointments")]
    public List<AppointmentDto> Appointments { get; set; }
}