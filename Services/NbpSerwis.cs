using System.Net.Http.Json;
using KantorBankowy.Models;

namespace KantorBankowy.Services;

public class NbpSerwis
{
    private readonly HttpClient _http = new()
    {
        BaseAddress = new Uri("https://api.nbp.pl/"),
        Timeout = TimeSpan.FromSeconds(10)
    };

    public Task<OdpowiedzNbp?> PobierzKursAsync(string kodWaluty = "eur") =>
        _http.GetFromJsonAsync<OdpowiedzNbp>($"api/exchangerates/rates/a/{kodWaluty}/?format=json");

    public Task<OdpowiedzNbp?> PobierzHistorieAsync(string kodWaluty = "eur", int iloscDni = 7) =>
        _http.GetFromJsonAsync<OdpowiedzNbp>($"api/exchangerates/rates/a/{kodWaluty}/last/{iloscDni}/?format=json");
}