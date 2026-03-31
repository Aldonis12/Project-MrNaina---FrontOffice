namespace FrontOffice.Mvc.Services;
using FrontOffice.Mvc.Models;
using System.Net.Http.Json;

public class EventApiService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _config;

    public EventApiService(HttpClient httpClient, IConfiguration config)
    {
        _httpClient = httpClient;
        _config = config;
    }

    public async Task<List<EventDto>> GetAll()
    {
        var baseUrl = _config["ApiSettings:BaseUrl"];
        var events = await _httpClient.GetFromJsonAsync<List<EventDto>>(
            $"{baseUrl}/api/events"
        ) ?? new List<EventDto>();

        return events.OrderByDescending(e => e.Date).ToList();
    }

    public async Task<EventDto> GetEventById(int id)
    {
        var baseUrl = _config["ApiSettings:BaseUrl"];
        return await _httpClient.GetFromJsonAsync<EventDto>(
            $"{baseUrl}/api/Events/{id}"
        ) ?? new EventDto();
    }

    public async Task<List<ReservationDto>> GetReservation(int id)
    {
        var baseUrl = _config["ApiSettings:BaseUrl"];
        return await _httpClient.GetFromJsonAsync<List<ReservationDto>>(
            $"{baseUrl}/api/Reservation/{id}"
        ) ?? new List<ReservationDto>();
    }

    public async Task<bool> CreateReservation(ReservationCreateDto dto)
    {
        var baseUrl = _config["ApiSettings:BaseUrl"];

        var response = await _httpClient.PostAsJsonAsync(
            $"{baseUrl}/api/reservation",
            dto
        );

        return response.IsSuccessStatusCode;
    }


}
