using Client.Models.Dtos;

namespace Client.Models.StateModels;

public class PatientAppointmentVM
{
    public int PatientId { get; set; }
    public long HINNumber { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public DateTime DateOfBirth { get; set; }

    public List<AppointmentDto> Appointments { get; set; } = new();
}
