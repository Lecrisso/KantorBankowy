using KantorBankowy.ViewModels;

namespace KantorBankowy;

public partial class PortfelPage : ContentPage
{
    private readonly PortfelViewModel _vm;

    public PortfelPage(PortfelViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = _vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (_vm.OdswiezZyskiCommand.CanExecute(null))
            _vm.OdswiezZyskiCommand.Execute(null);
    }
}