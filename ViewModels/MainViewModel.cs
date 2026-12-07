using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HealthKit;
using KantorBankowy.Services;

namespace KantorBankowy.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly NbpSerwis _serwis;

    public MainViewModel(NbpSerwis serwis)
    {
        _serwis = serwis;
    }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(OdswiezCommand))]
    private bool _isBusy;

    [ObservableProperty]
    private string _nazwaWaluty = "Ładowanie...";

    [ObservableProperty]
    private double _kurs;

    [ObservableProperty]
    private string _komunikatBledu = string.Empty;
    private bool MoznaPobrac() => !_isBusy;


}
