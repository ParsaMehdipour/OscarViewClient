using Client.Models.Request;
using Client.Models.Response;
using System.Text;
using System.Text.Json;

namespace Client.Services;

/// <summary>
/// Represents appointment service implementation
/// </summary>
public class AppointmentClientService : IAppointmentClientService
{
    private readonly HttpClient _httpClient;

    public AppointmentClientService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    /// <summary>
    /// Gets upcoming patient appointments
    /// </summary>
    /// <param name="hinNumber">HIN number</param>
    /// <param name="lastName">Last name</param>
    /// <param name="firstName">First name</param>
    /// <param name="dob">Date of birth</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the list of patient future appointments
    /// </returns>
    public async Task<AppointmentsResponseVM> GetAppointmentsAsync(string hinNumber, string lastName, string firstName, DateTime dob)
    {
        var url = $"api/Appointments?HealthCardNumber={hinNumber}&FirstName={firstName}&LastName={lastName}&DOB={dob}";

        var request = new HttpRequestMessage(HttpMethod.Get, url);

        var response = await _httpClient.SendAsync(request);

        var jsonString = await response.Content.ReadAsStringAsync();

        // Deserialize the JSON string
        var result = JsonSerializer.Deserialize<AppointmentsResponseVM>(
            jsonString,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );

        return result;
    }

    /// <summary>
    /// Changes the status of an appointment async
    /// </summary>
    /// <param name="request">Request</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the response of the status change
    /// </returns>
    public async Task<ChangeAppointmentStatusResponseVM> ChangeAppointmentStatusAsync(ChangeAppointmentStatusDto request)
    {
        var url = "api/Appointments/ChangeStatus";
        var jsonContent = JsonSerializer.Serialize(request, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        var httpContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");
        var httpRequest = new HttpRequestMessage(HttpMethod.Put, url)
        {
            Content = httpContent
        };

        var response = await _httpClient.SendAsync(httpRequest);
        var jsonString = await response.Content.ReadAsStringAsync();

        // Deserialize the JSON string
        var result = JsonSerializer.Deserialize<ChangeAppointmentStatusResponseVM>(
            jsonString,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );

        return result;
    }
}
