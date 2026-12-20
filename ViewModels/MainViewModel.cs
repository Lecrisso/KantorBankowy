using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using KantorBankowy.Models;
using KantorBankowy.Services;

namespace KantorBankowy.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly NbpSerwis _serwis;

    public MainViewModel(NbpSerwis serwis)
    {
        _serwis = serwis;
    }

    public List<string> DostepneWaluty { get; } = ["EUR", "USD", "CHF", "GBP"];

    [ObservableProperty]
    private string _wybranaWaluta = "EUR";

    [ObservableProperty]
    private string _wybranyZakres = "1M";

    public Color Kolor5D => WybranyZakres == "5D" ? Color.FromArgb("#3C4043") : Colors.Transparent;
    public Color Kolor1M => WybranyZakres == "1M" ? Color.FromArgb("#3C4043") : Colors.Transparent;
    public Color Kolor3M => WybranyZakres == "3M" ? Color.FromArgb("#3C4043") : Colors.Transparent;
    public Color Kolor1R => WybranyZakres == "1R" ? Color.FromArgb("#3C4043") : Colors.Transparent;

    public Color Tekst5D => WybranyZakres == "5D" ? Color.FromArgb("#8AB4F8") : Color.FromArgb("#9AA0A6");
    public Color Tekst1M => WybranyZakres == "1M" ? Color.FromArgb("#8AB4F8") : Color.FromArgb("#9AA0A6");
    public Color Tekst3M => WybranyZakres == "3M" ? Color.FromArgb("#8AB4F8") : Color.FromArgb("#9AA0A6");
    public Color Tekst1R => WybranyZakres == "1R" ? Color.FromArgb("#8AB4F8") : Color.FromArgb("#9AA0A6");

    [RelayCommand]
    private async Task WybierzZakres(string zakres)
    {
        WybranyZakres = zakres;
        OnPropertyChanged(nameof(Kolor5D));
        OnPropertyChanged(nameof(Kolor1M));
        OnPropertyChanged(nameof(Kolor3M));
        OnPropertyChanged(nameof(Kolor1R));
        OnPropertyChanged(nameof(Tekst5D));
        OnPropertyChanged(nameof(Tekst1M));
        OnPropertyChanged(nameof(Tekst3M));
        OnPropertyChanged(nameof(Tekst1R));

        await Odswiez();
    }

    [ObservableProperty]
    private WykresDrawable _wykres = new();

    [ObservableProperty]
    private string _kwotaWejsciowa = "100";

    [ObservableProperty]
    private string _wynikPrzeliczenia = "-";

    public event Action? OdswiezWykresEvent;

    public event Action<string, string>? PowiadomienieEvent;
    private string _ostatniTypPowiadomienia = "";

    partial void OnWybranaWalutaChanged(string value)
    {
        if (OdswiezCommand.CanExecute(null))
            OdswiezCommand.Execute(null);
    }

    partial void OnKwotaWejsciowaChanged(string value) => PrzeliczKwote();

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(OdswiezCommand))]
    private bool _isBusy;

    [ObservableProperty]
    private string _nazwaWaluty = "EURO (EUR)";

    [ObservableProperty]
    private double _kurs;

    [ObservableProperty]
    private string _zmianaOkresuTekst = "";

    [ObservableProperty]
    private Color _kolorZmiany = Color.FromArgb("#81C995");

    [ObservableProperty]
    private string _ocenaKursu = "Brak danych";

    [ObservableProperty]
    private Color _kolorKursu = Color.FromArgb("#81C995");

    [ObservableProperty]
    private string _komunikatBledu = string.Empty;

    [ObservableProperty]
    private string _ostatniaAktualizacjaTekst = "Ostatnia aktualizacja: --:--:--";

    private bool MoznaPobrac() => !IsBusy;

    [RelayCommand(CanExecute = nameof(MoznaPobrac))]
    private async Task Odswiez()
    {
        KomunikatBledu = string.Empty;

        if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
        {
            KomunikatBledu = "Brak internetu. Sprawdź połączenie i spróbuj ponownie.";
            return;
        }

        IsBusy = true;
        try
        {
            int iloscNotowan = WybranyZakres switch
            {
                "5D" => 5,
                "1M" => 22,
                "3M" => 66,
                "1R" => 250,
                _ => 22
            };

            var dane = await _serwis.PobierzHistorieAsync(WybranaWaluta.ToLower(), iloscNotowan);
            var stawki = dane?.Stawki;

            if (dane != null && stawki != null && stawki.Count > 0)
            {
                var pierwsza = stawki.First();
                var ostatnia = stawki.Last();

                NazwaWaluty = $"{dane.Waluta.ToUpper()} ({dane.Kod})";
                Kurs = ostatnia.KursSredni;

                double roznica = ostatnia.KursSredni - pierwsza.KursSredni;
                double procent = (roznica / pierwsza.KursSredni) * 100;
                string znak = roznica >= 0 ? "+" : "";
                ZmianaOkresuTekst = $"{znak}{roznica:F4} ({znak}{procent:F2}%) w okresie {WybranyZakres}";
                KolorZmiany = roznica >= 0 ? Color.FromArgb("#81C995") : Color.FromArgb("#F28B82");

                UstawOceneIKolor(dane.Kod, Kurs);
                PrzeliczKwote();
                OstatniaAktualizacjaTekst = $"Ostatnia aktualizacja: {DateTime.Now:HH:mm:ss}";

                Wykres = new WykresDrawable
                {
                    Punkty = stawki,
                    WybranyIndeks = stawki.Count - 1
                };
                OdswiezWykresEvent?.Invoke();
            }
        }
        catch (HttpRequestException)
        {
            KomunikatBledu = "Błąd połączenia z serwerem NBP.";
        }
        catch (TaskCanceledException)
        {
            KomunikatBledu = "Przekroczono limit czasu (10s).";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void PrzeliczKwote()
    {
        if (Kurs <= 0) return;

        string oczyszczony = KwotaWejsciowa?.Replace(',', '.') ?? "";
        if (double.TryParse(oczyszczony, NumberStyles.Any, CultureInfo.InvariantCulture, out double kwota) && kwota >= 0)
        {
            double zPlnNaWalute = kwota / Kurs;
            double zWalutyNaPln = kwota * Kurs;
            WynikPrzeliczenia = $"{kwota:F2} PLN  =  {zPlnNaWalute:F2} {WybranaWaluta}\n" +
                                $"{kwota:F2} {WybranaWaluta}  =  {zWalutyNaPln:F2} PLN";
        }
        else
        {
            WynikPrzeliczenia = "Wpisz poprawną kwotę.";
        }
    }

    private void UstawOceneIKolor(string kod, double kurs)
    {
        (double niski, double wysoki) = kod switch
        {
            "EUR" => (4.25, 4.35),
            "USD" => (3.95, 4.10),
            "CHF" => (4.50, 4.65),
            "GBP" => (5.00, 5.20),
            _ => (4.00, 4.50)
        };

        if (kurs < niski)
        {
            OcenaKursu = "Kurs bardzo korzystny – dobry moment na zakup";
            KolorKursu = Color.FromArgb("#81C995");
        }
        else if (kurs <= wysoki)
        {
            OcenaKursu = "Kurs neutralny – kupuj na bieżące potrzeby";
            KolorKursu = Color.FromArgb("#FDD663");
        }
        else
        {
            OcenaKursu = "Kurs wysoki – wstrzymaj się z większą wymianą";
            KolorKursu = Color.FromArgb("#F28B82");
        }

        string klucz;
        if (kurs < niski)
        {
            klucz = $"{kod}_KUPNO";
            if (_ostatniTypPowiadomienia != klucz)
            {
                _ostatniTypPowiadomienia = klucz;
                PowiadomienieEvent?.Invoke(
                    "Dobry moment na KUPNO",
                    $"Kurs {kod} spadł do {kurs:F4} PLN (poniżej {niski:F2} PLN).");
            }
        }
        else if (kurs > wysoki)
        {
            klucz = $"{kod}_SPRZEDAZ";
            if (_ostatniTypPowiadomienia != klucz)
            {
                _ostatniTypPowiadomienia = klucz;
                PowiadomienieEvent?.Invoke(
                    "Dobry moment na SPRZEDAŻ",
                    $"Kurs {kod} wzrósł do {kurs:F4} PLN (powyżej {wysoki:F2} PLN).");
            }
        }
    }
}