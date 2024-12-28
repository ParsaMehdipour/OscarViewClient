using Blazored.LocalStorage;
using Client.Models.StateModels;
using Client.Services;

namespace Client.Models;

public class AppointmentState
{
    private readonly IAppointmentClientService _appointmentClientService;
    private readonly ILocalStorageService _localStorageService;
    private PatientAppointmentVM _patientAppointmentsVM = new();
    public event Action? OnChange;

    public AppointmentState(IAppointmentClientService appointmentClientService,
        ILocalStorageService localStorageService)
    {
        _appointmentClientService = appointmentClientService;
        _localStorageService = localStorageService;
    }

    public PatientAppointmentVM PatientAppointmentsVM
    {
        get => _patientAppointmentsVM;
        set
        {
            _patientAppointmentsVM = value;
            NotifyStateChanged();
        }
    }

    public async Task RefreshAppointments()
    {
        try
        {
            // Fetch from local storage if not already loaded
            var storedHIN = await _localStorageService.GetItemAsync<string>("HINNumber");
            var storedFirstName = await _localStorageService.GetItemAsync<string>("FirstName");
            var storedLastName = await _localStorageService.GetItemAsync<string>("LastName");
            var storedDOB = await _localStorageService.GetItemAsync<string>("DateOfBirth");

            if (!string.IsNullOrEmpty(storedHIN) && !string.IsNullOrEmpty(storedFirstName) && !string.IsNullOrEmpty(storedLastName) && !string.IsNullOrEmpty(storedDOB))
            {
                _patientAppointmentsVM.HINNumber = Convert.ToInt64(storedHIN);
                _patientAppointmentsVM.FirstName = storedFirstName;
                _patientAppointmentsVM.LastName = storedLastName;
                _patientAppointmentsVM.DateOfBirth = DateTime.Parse(storedDOB);
            }

            // Fetch updated appointments from the service
            var response = await _appointmentClientService.GetAppointmentsAsync(
                hinNumber: _patientAppointmentsVM.HINNumber.ToString(),
                firstName: _patientAppointmentsVM.FirstName,
                lastName: _patientAppointmentsVM.LastName,
                dob: _patientAppointmentsVM.DateOfBirth);

            if (response.IsSuccess)
            {
                // Update the state with new data
                _patientAppointmentsVM.PatientId = response.Value.PatientId;
                _patientAppointmentsVM.Appointments = response.Value.Appointments;

                // Save the updated state to local storage
                await SaveToLocalStorage();
            }
            else
            {
                Console.WriteLine($"Failed to refresh appointments: {response.Errors?.FirstOrDefault()?.Message}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error refreshing appointments: {ex.Message}");
            throw;
        }

    }

    private async Task SaveToLocalStorage()
    {
        await _localStorageService.SetItemAsync("HINNumber", _patientAppointmentsVM.HINNumber);
        await _localStorageService.SetItemAsync("FirstName", _patientAppointmentsVM.FirstName);
        await _localStorageService.SetItemAsync("LastName", _patientAppointmentsVM.LastName);
        await _localStorageService.SetItemAsync("DateOfBirth", _patientAppointmentsVM.DateOfBirth.ToString("o"));
    }

    private void NotifyStateChanged() => OnChange?.Invoke();

}
