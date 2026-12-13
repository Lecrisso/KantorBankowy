using System.Globalization;

namespace KantorBankowy.Models;

public class WykresDrawable : IDrawable
{
    public List<StawkaNbp> Punkty { get; set; } = [];
    public int? WybranyIndeks { get; set; }

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        if (Punkty == null || Punkty.Count < 2)
            return;

        // Kolory w stylu Google Finance Dark Mode
        var kolorTla = Color.FromArgb("#1F2024");
        var kolorSiatki = Color.FromArgb("#35373C");
        var kolorTekstu = Color.FromArgb("#9AA0A6");
        var kolorLinii = Color.FromArgb("#81C995"); // miętowa zieleń
        var kolorDymka = Color.FromArgb("#282A2F");

        canvas.FillColor = kolorTla;
        canvas.FillRectangle(dirtyRect);

        float marginesLewy = 48;
        float marginesPrawy = 14;
        float marginesGora = 16;
        float marginesDol = 28;

        float szerokosc = dirtyRect.Width - marginesLewy - marginesPrawy;
        float wysokosc = dirtyRect.Height - marginesGora - marginesDol;

        double min = Punkty.Min(p => p.KursSredni);
        double max = Punkty.Max(p => p.KursSredni);
        double bufor = (max - min) * 0.12;
        if (bufor == 0) bufor = 0.01;
        min -= bufor;
        max += bufor;
        double zakres = max - min;

        // 1. Poziome linie siatki i etykiety wartości po lewej (4 poziomy)
        canvas.FontSize = 11;
        canvas.FontColor = kolorTekstu;
        int liczbaLinii = 3;
        for (int i = 0; i <= liczbaLinii; i++)
        {
            float ulamek = (float)i / liczbaLinii;
            float y = marginesGora + ulamek * wysokosc;
            double wartosc = max - ulamek * zakres;

            canvas.StrokeColor = kolorSiatki;
            canvas.StrokeSize = 1;
            canvas.StrokeDashPattern = null;
            canvas.DrawLine(marginesLewy, y, marginesLewy + szerokosc, y);

            canvas.DrawString(
                wartosc.ToString("F2", new CultureInfo("pl-PL")),
                4, y - 8, marginesLewy - 10, 16,
                HorizontalAlignment.Right, VerticalAlignment.Center);
        }

        // 2. Obliczenie współrzędnych punktów
        float krokX = szerokosc / (Punkty.Count - 1);
        var wspolrzedne = new PointF[Punkty.Count];

        for (int i = 0; i < Punkty.Count; i++)
        {
            float x = marginesLewy + i * krokX;
            double znormY = (Punkty[i].KursSredni - min) / zakres;
            float y = marginesGora + wysokosc - (float)(znormY * wysokosc);
            wspolrzedne[i] = new PointF(x, y);
        }

        // 3. Wypełnienie gradientem pod linią wykresu
        var sciezkaWypelnienia = new PathF();
        sciezkaWypelnienia.MoveTo(wspolrzedne[0].X, marginesGora + wysokosc);
        foreach (var pt in wspolrzedne)
            sciezkaWypelnienia.LineTo(pt.X, pt.Y);
        sciezkaWypelnienia.LineTo(wspolrzedne[^1].X, marginesGora + wysokosc);
        sciezkaWypelnienia.Close();

        var gradient = new LinearGradientPaint
        {
            StartPoint = new Point(0, 0),
            EndPoint = new Point(0, 1),
            GradientStops =
            [
                new PaintGradientStop(0.0f, Color.FromArgb("#4D81C995")),
                new PaintGradientStop(1.0f, Color.FromArgb("#0081C995"))
            ]
        };
        canvas.SetFillPaint(gradient, new RectF(marginesLewy, marginesGora, szerokosc, wysokosc));
        canvas.FillPath(sciezkaWypelnienia);

        // 4. Główna linia wykresu
        var sciezkaLinii = new PathF();
        sciezkaLinii.MoveTo(wspolrzedne[0]);
        for (int i = 1; i < wspolrzedne.Length; i++)
            sciezkaLinii.LineTo(wspolrzedne[i]);

        canvas.StrokeColor = kolorLinii;
        canvas.StrokeSize = 2.5f;
        canvas.StrokeDashPattern = null;
        canvas.DrawPath(sciezkaLinii);

        // 5. Daty na osi X (2 etykiety w 1/3 i 2/3 szerokości)
        int idx1 = Punkty.Count / 3;
        int idx2 = (Punkty.Count * 2) / 3;
        RysujEtykieteDaty(canvas, wspolrzedne[idx1].X, marginesGora + wysokosc, Punkty[idx1].DataNotowania, kolorTekstu, kolorSiatki);
        RysujEtykieteDaty(canvas, wspolrzedne[idx2].X, marginesGora + wysokosc, Punkty[idx2].DataNotowania, kolorTekstu, kolorSiatki);

        // 6. Interaktywny wskaźnik (pionowa przerywana linia + kropka + dymek)
        int aktywnyIdx = WybranyIndeks ?? (Punkty.Count - 1);
        aktywnyIdx = Math.Clamp(aktywnyIdx, 0, Punkty.Count - 1);

        var aktywnyPunkt = wspolrzedne[aktywnyIdx];
        var aktywnaStawka = Punkty[aktywnyIdx];

        // Pionowa przerywana linia
        canvas.StrokeColor = Color.FromArgb("#70757A");
        canvas.StrokeSize = 1.2f;
        canvas.StrokeDashPattern = [3, 3];
        canvas.DrawLine(aktywnyPunkt.X, marginesGora, aktywnyPunkt.X, marginesGora + wysokosc);
        canvas.StrokeDashPattern = null;

        // Kropka na linii
        canvas.FillColor = kolorLinii;
        canvas.FillCircle(aktywnyPunkt.X, aktywnyPunkt.Y, 5);

        // Dymek z kursem i datą (np. "4,28  11 gru")
        string sformatowanaData = FormatujDate(aktywnaStawka.DataNotowania);
        string tekstDymka = $"{aktywnaStawka.KursSredni:F4} zł   {sformatowanaData}";

        float dymekSzer = 155;
        float dymekWys = 30;
        float dymekX = Math.Clamp(aktywnyPunkt.X - dymekSzer / 2, marginesLewy, marginesLewy + szerokosc - dymekSzer);
        float dymekY = marginesGora + wysokosc - dymekWys - 8;

        canvas.FillColor = kolorDymka;
        canvas.FillRoundedRectangle(dymekX, dymekY, dymekSzer, dymekWys, 8);

        canvas.FontColor = Colors.White;
        canvas.FontSize = 12;
        canvas.DrawString(tekstDymka, dymekX, dymekY, dymekSzer, dymekWys, HorizontalAlignment.Center, VerticalAlignment.Center);
    }

    private static void RysujEtykieteDaty(ICanvas canvas, float x, float yOsi, string dataIso, Color kolorTekstu, Color kolorSiatki)
    {
        canvas.StrokeColor = kolorSiatki;
        canvas.StrokeSize = 1;
        canvas.DrawLine(x, yOsi, x, yOsi + 5);

        canvas.FontColor = kolorTekstu;
        canvas.FontSize = 11;
        canvas.DrawString(FormatujDate(dataIso), x - 35, yOsi + 6, 70, 18, HorizontalAlignment.Center, VerticalAlignment.Center);
    }

    private static string FormatujDate(string dataIso)
    {
        if (DateTime.TryParse(dataIso, out var dt))
            return dt.ToString("d MMM", new CultureInfo("pl-PL")).Replace(".", "");
        return dataIso;
    }

    public int ObliczIndeksZPozycjiX(float dotykX, float calkowitaSzerokosc)
    {
        if (Punkty == null || Punkty.Count < 2)
            return 0;

        float marginesLewy = 48;
        float marginesPrawy = 14;
        float szerokosc = calkowitaSzerokosc - marginesLewy - marginesPrawy;

        float relatywnyX = Math.Clamp(dotykX - marginesLewy, 0, szerokosc);
        int indeks = (int)Math.Round((relatywnyX / szerokosc) * (Punkty.Count - 1));
        return Math.Clamp(indeks, 0, Punkty.Count - 1);
    }
}