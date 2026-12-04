using Avalonia.Controls;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CM_Simulator.ViewModels;

public partial class ICC14ViewModel : ViewModelBase, ILviccPage
{
    private readonly MainViewModel _mainViewModel;
    private readonly HomeViewModel _homeViewModel;

    [ObservableProperty]
    public string _vac240V;
    [ObservableProperty]
    public string _vac240A;
    [ObservableProperty]
    public string _flashTriggerV;
    [ObservableProperty]
    public string _flashBiasV;
    [ObservableProperty]
    public string _vdc33V;
    [ObservableProperty]
    public string _vdc5V;
    [ObservableProperty]
    public string _vdc8V;
    [ObservableProperty]
    public string _vdc8A;
    [ObservableProperty]
    public string _vdc18V;
    [ObservableProperty]
    public string _vdc24V;
    [ObservableProperty]
    public string _vdc24A;
    [ObservableProperty]
    public string _cpuTemp;
    [ObservableProperty]
    public string _triggerPulseWidth;
    [ObservableProperty]
    public string _triggerPulseDelay;
    [ObservableProperty]
    public string _triggerPeriod;
    [ObservableProperty]
    public string _triggerCurrent;
    [ObservableProperty]
    public string _anodePulseWidth;
    [ObservableProperty]
    public string _anodePulseDelay;
    [ObservableProperty]
    public string _bleederV;
    [ObservableProperty]
    public string _flasherMisfires;

    [ObservableProperty]
    public IBrush _flasherMisfireBackground;

    // PLCK Short Data Response fields
    [ObservableProperty]
    public string _plckVac240V;
    [ObservableProperty]
    public string _plckVac240A;
    [ObservableProperty]
    public string _plckFlashTriggerV;
    [ObservableProperty]
    public string _plckVdc33V;
    [ObservableProperty]
    public string _plckVdc5V;
    [ObservableProperty]
    public string _plckVdc8V;
    [ObservableProperty]
    public string _plckVdc8A;
    [ObservableProperty]
    public string _plckVdc18V;
    [ObservableProperty]
    public string _plckVdc24V;
    [ObservableProperty]
    public string _plckVdc24A;
    [ObservableProperty]
    public string _plckCpuTemp;
    [ObservableProperty]
    public string _plckPercentBusy;
    [ObservableProperty]
    public string _plckMaxPercentBusy;
    [ObservableProperty]
    public string _plckTriggerPulseWidth;
    [ObservableProperty]
    public string _plckTriggerPulseDelay;
    [ObservableProperty]
    public string _plckTriggerPeriod;
    [ObservableProperty]
    public string _plckTriggerCurrent;
    [ObservableProperty]
    public string _plckAnodePulseWidth;
    [ObservableProperty]
    public string _plckAnodePulseDelay;
    [ObservableProperty]
    public string _plckBleederV;
    [ObservableProperty]
    public string _plckFlasherMisfires;
    [ObservableProperty]
    public IBrush _plckFlasherMisfireBackground;

    [ObservableProperty]
    private IBrush _offButton = new SolidColorBrush(Colors.DarkGray);

    [ObservableProperty]
    private IBrush _offForeground = new SolidColorBrush(Colors.White);

    [ObservableProperty]
    private IBrush _remButton = new SolidColorBrush(Colors.LightGray);

    [ObservableProperty]
    private IBrush _remForeground = new SolidColorBrush(Colors.Black);

    [ObservableProperty]
    private IBrush _lowButton = new SolidColorBrush(Colors.LightGray);

    [ObservableProperty]
    private IBrush _lowForeground = new SolidColorBrush(Colors.Black);

    [ObservableProperty]
    private IBrush _medButton = new SolidColorBrush(Colors.LightGray);

    [ObservableProperty]
    private IBrush _medForeground = new SolidColorBrush(Colors.Black);

    [ObservableProperty]
    private IBrush _highButton = new SolidColorBrush(Colors.LightGray);

    [ObservableProperty]
    private IBrush _highForeground = new SolidColorBrush(Colors.Black);

    [ObservableProperty]
    private IBrush _flashHeadBackground = new SolidColorBrush(Colors.LightGray);

    [ObservableProperty]
    private IBrush _mtBackground = new SolidColorBrush(Colors.LightGray);

    [ObservableProperty]
    private IBrush _modeBackground = new SolidColorBrush(Colors.LightGray);

    [ObservableProperty]
    private IBrush _controlBackground = new SolidColorBrush(Colors.LightGray);

    [ObservableProperty]
    private IBrush _elevatedBackground = new SolidColorBrush(Colors.LightGray);

    [ObservableProperty]
    private IBrush _inPavementBackground = new SolidColorBrush(Colors.LightGray);

    [ObservableProperty]
    private IBrush _compatBackground = new SolidColorBrush(Colors.LightGray);

    [ObservableProperty]
    private IBrush _enhancedBackground = new SolidColorBrush(Colors.LightGray);

    [ObservableProperty]
    private string _modeStatus = "ALSF";

    [ObservableProperty]
    private string _controlType = "Serial";

    [ObservableProperty]
    private string _startByte = "";

    [ObservableProperty]
    private IBrush _startByteBackground = new SolidColorBrush(Colors.White);

    [ObservableProperty]
    private string _destinationByte = "";

    [ObservableProperty]
    private IBrush _destinationByteBackground = new SolidColorBrush(Colors.White);

    [ObservableProperty]
    private string _sourceByte = "";

    [ObservableProperty]
    private IBrush _sourceByteBackground = new SolidColorBrush(Colors.White);

    [ObservableProperty]
    private string _endByte = "";

    [ObservableProperty]
    private IBrush _endByteBackground = new SolidColorBrush(Colors.White);

    [ObservableProperty]
    public bool _isCommandErrorVisible;

    [ObservableProperty]
    public bool _isMisfireErrorVisible;

    [ObservableProperty]
    public bool _isCommErrorVisible;

    [ObservableProperty]
    public bool _isModeErrorVisible;

    [ObservableProperty]
    public bool _isStartByteErrorVisible;

    [ObservableProperty]
    public bool _isDestinationByteErrorVisible;

    [ObservableProperty]
    public bool _isSourceByteErrorVisible;

    [ObservableProperty]
    public bool _isEndByteErrorVisible;

    public ICC14ViewModel()
    {
        // Only used for design-time, so initialize minimally or leave empty
        if (Design.IsDesignMode)
        {
            _mainViewModel = null; // Or provide a mock MainViewModel if needed
            _homeViewModel = null;
        }
        else
        {
            throw new InvalidOperationException("This constructor is for design-time only.");
        }
    }
    public ICC14ViewModel(MainViewModel mainViewModel, HomeViewModel homeViewModel)
    {
        _mainViewModel = mainViewModel;
        _homeViewModel = homeViewModel;
        IsCommandErrorVisible = false;
        IsMisfireErrorVisible = false;
        IsCommErrorVisible = false;
        IsModeErrorVisible = false;
        IsStartByteErrorVisible = false;
        IsDestinationByteErrorVisible = false;
        IsSourceByteErrorVisible = false;
        IsEndByteErrorVisible = false;
        FlasherMisfireBackground = new SolidColorBrush(Colors.White);
        FlasherMisfires = "0";
        PlckFlasherMisfireBackground = new SolidColorBrush(Colors.White);
        PlckFlasherMisfires = "0";
    }

    // LVICC SWITCH: LOW/MED/HI send a CM command addressed to this PLCK/LVICC only
    [RelayCommand]
    private Task LviccLow() => _mainViewModel.SendIccIntensityCommandAsync(14, _mainViewModel.fLowByte);

    [RelayCommand]
    private Task LviccMed() => _mainViewModel.SendIccIntensityCommandAsync(14, _mainViewModel.fMedByte);

    [RelayCommand]
    private Task LviccHigh() => _mainViewModel.SendIccIntensityCommandAsync(14, _mainViewModel.fHighByte);

    [RelayCommand]
    public void SubmitFlasherMisfires(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            _homeViewModel.AppendLog("Error ICC14: FlasherMisfires input is empty.");
            return;
        }

        if (int.TryParse(text, out int misfires))
        {
            if (misfires >= 0) // Adjust validation as needed
            {
                FlasherMisfires = misfires.ToString(); // Update property
                FlasherMisfireBackground = new SolidColorBrush(Colors.White); // Reset background
                _homeViewModel.AppendLog($"ICC14 FlasherMisfires updated to {misfires}.");

                // Update cmMessageData or other logic if needed

                _mainViewModel.SendCmCommand(); // Send updated cmMessageData

                if (misfires > 7)
                {
                    FlasherMisfireBackground = new SolidColorBrush(Colors.Red);
                    IsMisfireErrorVisible = true;
                }
                else
                {
                    IsMisfireErrorVisible = false;
                }
            }
            else
            {
                _homeViewModel.AppendLog("Error ICC14: FlasherMisfires must be non-negative.");
                FlasherMisfireBackground = new SolidColorBrush(Colors.Yellow);
            }
        }
        else
        {
            _homeViewModel.AppendLog("Error ICC14: Invalid FlasherMisfires input. Please enter a number.");
            FlasherMisfireBackground = new SolidColorBrush(Colors.Yellow);
        }
    }

    [RelayCommand]
    public void SubmitStartByte(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            _homeViewModel.AppendLog("Error ICC14: Start Byte input is empty.");
            return;
        }

        string cleanedText = text.Trim().ToLower().StartsWith("0x") ? text.Substring(2) : text;

        byte startByte;
        bool isValidInput;

        // Try parsing as hexadecimal first
        try
        {
            startByte = Convert.ToByte(cleanedText, 16);
            isValidInput = true;
        }
        catch
        {
            // Fallback to decimal parsing
            isValidInput = byte.TryParse(cleanedText, out startByte);
        }

        if (isValidInput)
        {
            StartByte = "0x" + startByte.ToString("X2"); // Update property in hex format
            StartByteBackground = new SolidColorBrush(Colors.White); // Reset background
            _homeViewModel.AppendLog($"ICC14 Start Byte updated to 0x{startByte.ToString("X2")}.");

            // Update cmMessageData or other logic if needed
            _mainViewModel.SendCmCommand(); // Send updated cmMessageData

            if (startByte != _mainViewModel.start)
            {
                StartByteBackground = new SolidColorBrush(Colors.Red);
                IsStartByteErrorVisible = true;
            }
            else
            {
                IsStartByteErrorVisible = false;
            }
        }
        else
        {
            _homeViewModel.AppendLog("Error ICC14: Invalid Start Byte input. Please enter a byte number without '0x'.");
            StartByteBackground = new SolidColorBrush(Colors.Yellow);
        }
    }

    [RelayCommand]
    public void SubmitDestinationByte(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            _homeViewModel.AppendLog("Error ICC14: Destination Byte input is empty.");
            return;
        }

        string cleanedText = text.Trim().ToLower().StartsWith("0x") ? text.Substring(2) : text;

        byte destinationByte;
        bool isValidInput;

        // Try parsing as hexadecimal first
        try
        {
            destinationByte = Convert.ToByte(cleanedText, 16);
            isValidInput = true;
        }
        catch
        {
            // Fallback to decimal parsing
            isValidInput = byte.TryParse(cleanedText, out destinationByte);
        }

        if (isValidInput)
        {
            DestinationByte = "0x" + destinationByte.ToString("X2"); // Update property in hex format
            DestinationByteBackground = new SolidColorBrush(Colors.White); // Reset background
            _homeViewModel.AppendLog($"ICC14 Destination Byte updated to 0x{destinationByte.ToString("X2")}.");

            // Update cmMessageData or other logic if needed
            _mainViewModel.SendCmCommand(); // Send updated cmMessageData

            if (destinationByte != _mainViewModel.cm)
            {
                DestinationByteBackground = new SolidColorBrush(Colors.Red);
                IsDestinationByteErrorVisible = true;
            }
            else
            {
                IsDestinationByteErrorVisible = false;
            }
        }
        else
        {
            _homeViewModel.AppendLog("Error ICC14: Invalid Destination Byte input. Please enter a byte number without '0x'.");
            DestinationByteBackground = new SolidColorBrush(Colors.Yellow);
        }
    }

    [RelayCommand]
    public void SubmitSourceByte(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            _homeViewModel.AppendLog("Error ICC14: Source Byte input is empty.");
            return;
        }

        string cleanedText = text.Trim().ToLower().StartsWith("0x") ? text.Substring(2) : text;

        byte sourceByte;
        bool isValidInput;

        // Try parsing as hexadecimal first
        try
        {
            sourceByte = Convert.ToByte(cleanedText, 16);
            isValidInput = true;
        }
        catch
        {
            // Fallback to decimal parsing
            isValidInput = byte.TryParse(cleanedText, out sourceByte);
        }

        if (isValidInput)
        {
            SourceByte = "0x" + sourceByte.ToString("X2"); // Update property in hex format
            SourceByteBackground = new SolidColorBrush(Colors.White); // Reset background
            _homeViewModel.AppendLog($"ICC14 Source Byte updated to 0x{sourceByte.ToString("X2")}.");

            // Update cmMessageData or other logic if needed
            _mainViewModel.SendCmCommand(); // Send updated cmMessageData

            if (sourceByte != _mainViewModel.icc14)
            {
                SourceByteBackground = new SolidColorBrush(Colors.Red);
                IsSourceByteErrorVisible = true;
            }
            else
            {
                IsSourceByteErrorVisible = false;
            }
        }
        else
        {
            _homeViewModel.AppendLog("Error ICC14: Invalid Source Byte input. Please enter a byte number without '0x'.");
            SourceByteBackground = new SolidColorBrush(Colors.Yellow);
        }
    }

    [RelayCommand]
    public void SubmitEndByte(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            _homeViewModel.AppendLog("Error ICC14: End Byte input is empty.");
            return;
        }

        string cleanedText = text.Trim().ToLower().StartsWith("0x") ? text.Substring(2) : text;

        byte endByte;
        bool isValidInput;

        // Try parsing as hexadecimal first
        try
        {
            endByte = Convert.ToByte(cleanedText, 16);
            isValidInput = true;
        }
        catch
        {
            // Fallback to decimal parsing
            isValidInput = byte.TryParse(cleanedText, out endByte);
        }

        if (isValidInput)
        {
            EndByte = "0x" + endByte.ToString("X2"); // Update property in hex format
            EndByteBackground = new SolidColorBrush(Colors.White); // Reset background
            _homeViewModel.AppendLog($"ICC14 End Byte updated to 0x{endByte.ToString("X2")}.");

            // Update cmMessageData or other logic if needed
            _mainViewModel.SendCmCommand(); // Send updated cmMessageData

            if (endByte != _mainViewModel.end)
            {
                EndByteBackground = new SolidColorBrush(Colors.Red);
                IsEndByteErrorVisible = true;
            }
            else
            {
                IsEndByteErrorVisible = false;
            }
        }
        else
        {
            _homeViewModel.AppendLog("Error ICC14: Invalid End Byte input. Please enter a byte number without '0x'.");
            EndByteBackground = new SolidColorBrush(Colors.Yellow);
        }
    }

    /*
    [RelayCommand]
    public void OffButtonClicked()
    {
        if (_mainViewModel.icc14On && !_mainViewModel.cmAuto)
        {
            _mainViewModel.icc14On = false;
            _mainViewModel.Icc14SideMenu = "OFF";
            _mainViewModel.Icc14BorderBrush = new SolidColorBrush(Colors.Black);
            _mainViewModel.Icc14BorderBackground = new SolidColorBrush(Colors.Black);
            _homeViewModel.Lvicc14PgBackground = new SolidColorBrush(Colors.LightGray);

            OffButton = new SolidColorBrush(Colors.DarkGray);
            OffForeground = new SolidColorBrush(Colors.White);
            OnButton = new SolidColorBrush(Colors.LightGray);
            OnForeground = new SolidColorBrush(Colors.Black);
            RemButton = new SolidColorBrush(Colors.LightGray);
            RemForeground = new SolidColorBrush(Colors.Black);
            LowButton = new SolidColorBrush(Colors.LightGray);
            LowForeground = new SolidColorBrush(Colors.Black);
            MedButton = new SolidColorBrush(Colors.LightGray);
            MedForeground = new SolidColorBrush(Colors.Black);
            HighButton = new SolidColorBrush(Colors.LightGray);
            HighForeground = new SolidColorBrush(Colors.Black);

            _mainViewModel.icc14Rem = false;

            _mainViewModel.icc14MessageData = (byte)(_mainViewModel.icc14MessageData ^ _mainViewModel.fOffByte);
            _mainViewModel.icc14MessageData = (byte)(_mainViewModel.icc14MessageData ^ _mainViewModel.fOnByte);

            if (_mainViewModel.icc14Low)
            {
                _mainViewModel.icc14Low = false;
                _mainViewModel.icc14MessageData = (byte)(_mainViewModel.icc14MessageData ^ _mainViewModel.fLowByte);
            }
            if (_mainViewModel.icc14Med)
            {
                _mainViewModel.icc14MessageData = (byte)(_mainViewModel.icc14MessageData ^ _mainViewModel.fMedByte);
                _mainViewModel.icc14Med = false;
            }
            if (_mainViewModel.icc14High)
            {
                _mainViewModel.icc14MessageData = (byte)(_mainViewModel.icc14MessageData ^ _mainViewModel.fHighByte);
                _mainViewModel.icc14High = false;
            }

            _mainViewModel.SendCmCommand();
        }

    }

    [RelayCommand]
    public void OnButtonClicked()
    {
        if (!_mainViewModel.icc14On && !_mainViewModel.cmAuto)
        {
            _mainViewModel.icc14On = true;
            _mainViewModel.Icc14SideMenu = "";
            _mainViewModel.Icc14BorderBrush = new SolidColorBrush(Colors.Green);
            _mainViewModel.Icc14BorderBackground = new SolidColorBrush(Colors.Green);
            _homeViewModel.Lvicc14PgBackground = new SolidColorBrush(Colors.Green);

            OnButton = new SolidColorBrush(Colors.Green);
            OnForeground = new SolidColorBrush(Colors.White);
            OffButton = new SolidColorBrush(Colors.LightGray);
            OffForeground = new SolidColorBrush(Colors.Black);

            _mainViewModel.icc14MessageData = (byte)(_mainViewModel.icc14MessageData ^ _mainViewModel.fOffByte);
            _mainViewModel.icc14MessageData = (byte)(_mainViewModel.icc14MessageData ^ _mainViewModel.fOnByte);

            _mainViewModel.SendCmCommand();
        }
    }

    [RelayCommand]
    public void RemButtonClicked()
    {
        if (_mainViewModel.icc14On && !_mainViewModel.cmAuto)
        {
            if (!_mainViewModel.icc14Rem)
            {
                _mainViewModel.icc14Rem = true;
                RemButton = new SolidColorBrush(Colors.Green);
                RemForeground = new SolidColorBrush(Colors.White);
            }
            else
            {
                _mainViewModel.icc14Rem = false;
                RemButton = new SolidColorBrush(Colors.LightGray);
                RemForeground = new SolidColorBrush(Colors.Black);
            }

        }
    }

    [RelayCommand]
    public void LowButtonClicked()
    {
        if (_mainViewModel.icc14On && !_mainViewModel.icc14Low && !_mainViewModel.cmAuto)
        {
            if (_mainViewModel.icc14Med)
            {
                _mainViewModel.icc14MessageData = (byte)(_mainViewModel.icc14MessageData ^ _mainViewModel.fMedByte);
                _mainViewModel.icc14Med = false;
            }
            if (_mainViewModel.icc14High)
            {
                _mainViewModel.icc14MessageData = (byte)(_mainViewModel.icc14MessageData ^ _mainViewModel.fHighByte);
                _mainViewModel.icc14High = false;
            }
            _mainViewModel.icc14Low = true;
            _mainViewModel.Icc14SideMenu = "LOW";
            _mainViewModel.Icc14BorderBrush = new SolidColorBrush(Colors.Green);
            _mainViewModel.Icc14BorderBackground = new SolidColorBrush(Colors.Green);
            _homeViewModel.Lvicc14PgBackground = new SolidColorBrush(Colors.Green);

            LowButton = new SolidColorBrush(Colors.Green);
            LowForeground = new SolidColorBrush(Colors.White);
            MedButton = new SolidColorBrush(Colors.LightGray);
            MedForeground = new SolidColorBrush(Colors.Black);
            HighButton = new SolidColorBrush(Colors.LightGray);
            HighForeground = new SolidColorBrush(Colors.Black);

            _mainViewModel.icc14MessageData = (byte)(_mainViewModel.icc14MessageData ^ _mainViewModel.fLowByte);

            _mainViewModel.SendCmCommand();
        }

    }

    [RelayCommand]
    public void MedButtonClicked()
    {
        if (_mainViewModel.icc14On && !_mainViewModel.icc14Med && !_mainViewModel.cmAuto)
        {
            if (_mainViewModel.icc14Low)
            {
                _mainViewModel.icc14MessageData = (byte)(_mainViewModel.icc14MessageData ^ _mainViewModel.fLowByte);
                _mainViewModel.icc14Low = false;
            }
            if (_mainViewModel.icc14High)
            {
                _mainViewModel.icc14MessageData = (byte)(_mainViewModel.icc14MessageData ^ _mainViewModel.fHighByte);
                _mainViewModel.icc14High = false;
            }
            _mainViewModel.icc14Med = true;
            _mainViewModel.Icc14SideMenu = "MED";
            _mainViewModel.Icc14BorderBrush = new SolidColorBrush(Colors.Orange);
            _mainViewModel.Icc14BorderBackground = new SolidColorBrush(Colors.Orange);
            _homeViewModel.Lvicc14PgBackground = new SolidColorBrush(Colors.Orange);

            MedButton = new SolidColorBrush(Colors.Orange);
            MedForeground = new SolidColorBrush(Colors.White);
            LowButton = new SolidColorBrush(Colors.LightGray);
            LowForeground = new SolidColorBrush(Colors.Black);
            HighButton = new SolidColorBrush(Colors.LightGray);
            HighForeground = new SolidColorBrush(Colors.Black);

            _mainViewModel.icc14MessageData = (byte)(_mainViewModel.icc14MessageData ^ _mainViewModel.fMedByte);

            _mainViewModel.SendCmCommand();

        }

    }

    [RelayCommand]
    public void HighButtonClicked()
    {
        if (_mainViewModel.icc14On && !_mainViewModel.icc14High && !_mainViewModel.cmAuto)
        {
            if (_mainViewModel.icc14Low)
            {
                _mainViewModel.icc14MessageData = (byte)(_mainViewModel.icc14MessageData ^ _mainViewModel.fLowByte);
                _mainViewModel.icc14Low = false;
            }
            if (_mainViewModel.icc14Med)
            {
                _mainViewModel.icc14MessageData = (byte)(_mainViewModel.icc14MessageData ^ _mainViewModel.fMedByte);
                _mainViewModel.icc14Med = false;
            }
            _mainViewModel.icc14High = true;
            _mainViewModel.Icc14SideMenu = "HIGH";
            _mainViewModel.Icc14BorderBrush = new SolidColorBrush(Colors.OrangeRed);
            _mainViewModel.Icc14BorderBackground = new SolidColorBrush(Colors.OrangeRed);
            _homeViewModel.Lvicc14PgBackground = new SolidColorBrush(Colors.OrangeRed);

            HighButton = new SolidColorBrush(Colors.OrangeRed);
            HighForeground = new SolidColorBrush(Colors.White);
            LowButton = new SolidColorBrush(Colors.LightGray);
            LowForeground = new SolidColorBrush(Colors.Black);
            MedButton = new SolidColorBrush(Colors.LightGray);
            MedForeground = new SolidColorBrush(Colors.Black);

            _mainViewModel.icc14MessageData = (byte)(_mainViewModel.icc14MessageData ^ _mainViewModel.fHighByte);

            _mainViewModel.SendCmCommand();
        }
    }
    */
}


