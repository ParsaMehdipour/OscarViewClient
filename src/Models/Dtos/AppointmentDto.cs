using System.Text.Json.Serialization;

namespace Client.Models.Dtos;

public class AppointmentDto
{
    private DateTime _appointmentDate;
    private DateTime _appointmentTime;

    [JsonPropertyName("doctorName")]
    public string DoctorName { get; set; }

    [JsonPropertyName("appointmentDate")]
    public string AppointmentDate
    {
        get => _appointmentDate.ToLongDateString();
        set => _appointmentDate = DateTime.Parse(value);
    }

    [JsonPropertyName("appointmentStartTime")]
    public string AppointmentStartTime
    {
        get => _appointmentTime.ToString("hh:mm tt").ToLower();
        set => _appointmentTime = DateTime.Parse(value);

    }

    public DateTime AppointmentDateTime
    {
        get => _appointmentDate.Date + _appointmentTime.TimeOfDay;
    }

    [JsonPropertyName("appointmentLocation")]
    public string AppointmentLocation { get; set; }

    [JsonPropertyName("consultant")]
    public string Consultant { get; set; }

    [JsonPropertyName("status")]
    public int Status { get; set; }

    [JsonPropertyName("appointmentType")]
    public string AppointmentType { get; set; }

    [JsonPropertyName("children")]
    public List<ChildAppointmentDto> Children { get; set; }
}