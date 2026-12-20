using System.Text.Json.Serialization;

namespace KantorBankowy.Models;

public class PozycjaPortfela
{
    public string KodWaluty { get; set; } = "EUR";
    public double Ilosc { get; set; }
    public double KursZakupu { get; set; }
    public DateTime DataZakupu { get; set; } = DateTime.Now;

    [JsonIgnore]
    public double AktualnyKurs { get; set; }

    [JsonIgnore]
    public double ZyskPln => (AktualnyKurs - KursZakupu) * Ilosc;

    [JsonIgnore]
    public double ZyskProcent => KursZakupu > 0 ? ((AktualnyKurs - KursZakupu) / KursZakupu) * 100 : 0;

    [JsonIgnore]
    public string DataTekst => DataZakupu.ToString("dd.MM.yyyy");

    [JsonIgnore]
    public string PodsumowanieZysku
    {
        get
        {
            if (AktualnyKurs <= 0) return "Ładowanie aktualnego kursu...";
            string znak = ZyskPln >= 0 ? "+" : "";
            return $"{znak}{ZyskPln:F2} PLN ({znak}{ZyskProcent:F2}%)";
        }
    }

    [JsonIgnore]
    public Color KolorZysku => ZyskPln >= 0
        ? Color.FromArgb("#81C995")
        : Color.FromArgb("#F28B82");
}