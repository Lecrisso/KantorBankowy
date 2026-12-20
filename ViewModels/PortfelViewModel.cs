using System.Collections.ObjectModel;
using System.Globalization;
using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using KantorBankowy.Models;
using KantorBankowy.Services;

namespace KantorBankowy.ViewModels;

public partial class PortfelViewModel : ObservableObject
{
    private readonly NbpSerwis _serwis;
    private const string KluczPreferences = "portfel_walutowy_v1";

    public PortfelViewModel(NbpSerwis serwis)
    {
        _serwis = serwis;
        WczytajPortfel();
    }

    public List<string> DostepneWaluty { get; } = ["EUR", "USD", "CHF", "GBP"];
    public ObservableCollection<PozycjaPortfela> Pozycje { get; } = [];

    [ObservableProperty]
    private string _wybranaWaluta = "EUR";

    [ObservableProperty]
    private string _iloscTekst = "";

    [ObservableProperty]
    private string _kursZakupuTekst = "";

    [ObservableProperty]
    private string _calyZyskTekst = "0,00 PLN";

    [ObservableProperty]
    private Color _kolorCalegoZysku = Colors.White;

    [ObservableProperty]
    private string _komunikat = "";

    [RelayCommand]
    private async Task DodajPozycje()
    {
        Komunikat = "";
        string iloscClean = IloscTekst?.Replace(',', '.') ?? "";
        string kursClean = KursZakupuTekst?.Replace(',', '.') ?? "";

        if (!double.TryParse(iloscClean, NumberStyles.Any, CultureInfo.InvariantCulture, out double ilosc) || ilosc <= 0 ||
            !double.TryParse(kursClean, NumberStyles.Any, CultureInfo.InvariantCulture, out double kurs) || kurs <= 0)
        {
            Komunikat = "Wpisz poprawną ilość i kurs zakupu.";
            return;
        }

        Pozycje.Add(new PozycjaPortfela
        {
            KodWaluty = WybranaWaluta,
            Ilosc = ilosc,
            KursZakupu = kurs,
            DataZakupu = DateTime.Now
        });

        IloscTekst = "";
        KursZakupuTekst = "";
        ZapiszPortfel();
        await OdswiezZyski();
    }

    [RelayCommand]
    private async Task UsunPozycje(PozycjaPortfela pozycja)
    {
        if (pozycja == null) return;
        Pozycje.Remove(pozycja);
        ZapiszPortfel();
        await OdswiezZyski();
    }

    [RelayCommand]
    private async Task OdswiezZyski()
    {
        if (Pozycje.Count == 0)
        {
            CalyZyskTekst = "0,00 PLN";
            KolorCalegoZysku = Colors.White;
            return;
        }

        if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
        {
            Komunikat = "Brak internetu – nie można przeliczyć zysków.";
            return;
        }

        var kursy = new Dictionary<string, double>();
        foreach (var kod in Pozycje.Select(p => p.KodWaluty).Distinct())
        {
            try
            {
                var dane = await _serwis.PobierzKursAsync(kod.ToLower());
                var stawka = dane?.Stawki?.FirstOrDefault();
                if (stawka != null)
                    kursy[kod] = stawka.KursSredni;
            }
            catch
            {
                Komunikat = "Błąd pobierania części kursów z NBP.";
            }
        }

        double sumaZysku = 0;
        var tymczasowa = Pozycje.ToList();
        Pozycje.Clear();

        foreach (var poz in tymczasowa)
        {
            double aktKurs = kursy.TryGetValue(poz.KodWaluty, out double k) ? k : poz.AktualnyKurs;
            var zaktualizowana = new PozycjaPortfela
            {
                KodWaluty = poz.KodWaluty,
                Ilosc = poz.Ilosc,
                KursZakupu = poz.KursZakupu,
                DataZakupu = poz.DataZakupu,
                AktualnyKurs = aktKurs
            };

            if (aktKurs > 0)
                sumaZysku += zaktualizowana.ZyskPln;

            Pozycje.Add(zaktualizowana);
        }

        string znak = sumaZysku >= 0 ? "+" : "";
        CalyZyskTekst = $"{znak}{sumaZysku:F2} PLN";
        KolorCalegoZysku = sumaZysku >= 0
            ? Color.FromArgb("#81C995")
            : Color.FromArgb("#F28B82");
    }

    private void ZapiszPortfel()
    {
        string json = JsonSerializer.Serialize(Pozycje.ToList());
        Preferences.Default.Set(KluczPreferences, json);
    }

    private void WczytajPortfel()
    {
        string json = Preferences.Default.Get(KluczPreferences, "");
        if (string.IsNullOrWhiteSpace(json)) return;

        var lista = JsonSerializer.Deserialize<List<PozycjaPortfela>>(json);
        if (lista == null) return;

        foreach (var item in lista)
            Pozycje.Add(item);
    }
}