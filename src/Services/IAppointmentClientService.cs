using Client.Models.Request;
using Client.Models.Response;

namespace Client.Services;

/// <summary>
/// Represents appointment service interface
/// </summary>
public interface IAppointmentClientService
{
    /// <summary>
    /// Gets upcoming patient appointments async
    /// </summary>
    /// <param name="hinNumber">HIN number</param>
    /// <param name="lastName">Last name</param>
    /// <param name="firstName">First name</param>
    /// <param name="dob">Date of birth</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the list of patient future appointments
    /// </returns>
    Task<AppointmentsResponseVM> GetAppointmentsAsync(string hinNumber, string lastName, string firstName, DateTime dob);

    /// <summary>
    /// Changes the status of an appointment async
    /// </summary>
    /// <param name="request">Request</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the response of the status change
    /// </returns>
    Task<ChangeAppointmentStatusResponseVM> ChangeAppointmentStatusAsync(ChangeAppointmentStatusDto request);
}
