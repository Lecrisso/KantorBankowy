namespace KantorBankowy;

public partial class InfoPage : ContentPage
{
    public InfoPage()
    {
        InitializeComponent();
    }

    private void OnPrzeliczClicked(object sender, EventArgs e)
    {
        if (double.TryParse(KwotaPlnEntry.Text?.Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double pln) &&
            double.TryParse(KursEntry.Text?.Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double kurs) &&
            kurs > 0)
        {
            double wynik = pln / kurs;
            WynikLabel.Text = $"Otrzymasz: {wynik:F2} jedn. waluty";
        }
        else
        {
            WynikLabel.Text = "Wpisz poprawne liczby!";
        }
    }
}