namespace Client.Models.Request;

public class ChangeAppointmentStatusDto
{
    /// <summary>
    /// Gets or sets patient identifier
    /// </summary>
    public int PatientId { get; set; }

    /// <summary>
    /// Gets or sets HIN number
    /// </summary>
    public long HINNumber { get; set; }

    /// <summary>
    /// Gets or sets appointment date and time
    /// </summary>
    public DateTime AppointmentDateTime { get; set; }

    /// <summary>
    /// Gets or sets appointment status
    /// </summary>
    public int Status { get; set; }
}
