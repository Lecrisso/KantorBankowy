using KantorBankowy.ViewModels;

namespace KantorBankowy;

public partial class MainPage : ContentPage
{
    private readonly MainViewModel _vm;

    public MainPage(MainViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = _vm;

        _vm.OdswiezWykresEvent += () => WykresView.Invalidate();
        _vm.PowiadomienieEvent += async (tytul, tresc) =>
        {
            await Task.Delay(500);
            await MainThread.InvokeOnMainThreadAsync(() => DisplayAlert(tytul, tresc, "OK"));
        };
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (_vm.OdswiezCommand.CanExecute(null))
            _vm.OdswiezCommand.Execute(null);
    }

    private void OnWykresDotkniety(object? sender, TouchEventArgs e)
    {
        if (e.Touches.Length == 0 || _vm.Wykres == null)
            return;

        float x = e.Touches[0].X;
        int nowyIndeks = _vm.Wykres.ObliczIndeksZPozycjiX(x, (float)WykresView.Width);

        if (_vm.Wykres.WybranyIndeks != nowyIndeks)
        {
            _vm.Wykres.WybranyIndeks = nowyIndeks;
            WykresView.Invalidate();
        }
    }
}