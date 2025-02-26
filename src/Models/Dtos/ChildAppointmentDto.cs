using System.Text.Json.Serialization;

namespace Client.Models.Dtos;

public class ChildAppointmentDto
{
    [JsonPropertyName("doctorName")]
    public string DoctorName { get; set; }

    [JsonPropertyName("appointmentStartTime")]
    public string AppointmentStartTime { get; set; }

    [JsonPropertyName("appointmentLocation")]
    public string AppointmentLocation { get; set; }

    [JsonPropertyName("appointmentType")]
    public string AppointmentType { get; set; }

    [JsonPropertyName("consultant")]
    public string Consultant { get; set; }
}
