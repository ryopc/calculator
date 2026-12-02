using System;
using System.Linq;
using CalculatorApp.Interop;
using CalculatorApp.Services;
using CalculatorApp.ViewModel;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;

namespace Calculator.Uno
{
    public sealed partial class MainPage : Page
    {
        private readonly StandardCalculatorViewModel _viewModel;

        public MainPage()
        {
            this.InitializeComponent();

            _viewModel = new StandardCalculatorViewModel(
                copyPasteService: PlatformServices.CopyPasteService,
                resourceLoader: PlatformServices.ResourceLoader,
                localizationSettings: PlatformServices.LocalizationSettings);

            DataContext = _viewModel;

            // Update mode indicator when mode changes
            _viewModel.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(StandardCalculatorViewModel.ModeName) ||
                    e.PropertyName == nameof(StandardCalculatorViewModel.IsStandard) ||
                    e.PropertyName == nameof(StandardCalculatorViewModel.IsScientific) ||
                    e.PropertyName == nameof(StandardCalculatorViewModel.IsProgrammer))
                {
                    ModeIndicator.Text = _viewModel.ModeName;
                }
            };

            ModeIndicator.Text = _viewModel.ModeName;

            // Enable keyboard input
            this.KeyDown += OnPageKeyDown;
            this.Focus(FocusState.Programmatic);
        }

        public StandardCalculatorViewModel ViewModel => _viewModel;

        private void OnDigitClick(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string tag)
            {
                switch (tag)
                {
                    case "0": _viewModel.SendCommand((int)CalculatorCommand.Command0); break;
                    case "1": _viewModel.SendCommand((int)CalculatorCommand.Command1); break;
                    case "2": _viewModel.SendCommand((int)CalculatorCommand.Command2); break;
                    case "3": _viewModel.SendCommand((int)CalculatorCommand.Command3); break;
                    case "4": _viewModel.SendCommand((int)CalculatorCommand.Command4); break;
                    case "5": _viewModel.SendCommand((int)CalculatorCommand.Command5); break;
                    case "6": _viewModel.SendCommand((int)CalculatorCommand.Command6); break;
                    case "7": _viewModel.SendCommand((int)CalculatorCommand.Command7); break;
                    case "8": _viewModel.SendCommand((int)CalculatorCommand.Command8); break;
                    case "9": _viewModel.SendCommand((int)CalculatorCommand.Command9); break;
                    case ".": _viewModel.SendCommand((int)CalculatorCommand.CommandPNT); break;
                }
            }
        }

        private void OnOperatorClick(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string tag)
            {
                int cmd = tag switch
                {
                    "91" => (int)CalculatorCommand.CommandDIV,
                    "92" => (int)CalculatorCommand.CommandMUL,
                    "93" => (int)CalculatorCommand.CommandADD,
                    "94" => (int)CalculatorCommand.CommandSUB,
                    "Percent" => (int)CalculatorCommand.CommandPERCENT,
                    _ => (int)CalculatorCommand.CommandNULL
                };
                _viewModel.SendCommand(cmd);
            }
        }

        private void OnScientificClick(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string tag)
            {
                int cmd = tag switch
                {
                    "Sin" => (int)CalculatorCommand.CommandSIN,
                    "Cos" => (int)CalculatorCommand.CommandCOS,
                    "Tan" => (int)CalculatorCommand.CommandTAN,
                    "LogBase10" => (int)CalculatorCommand.CommandLOG,
                    "LogBaseE" => (int)CalculatorCommand.CommandLN,
                    "SquareRoot" => (int)CalculatorCommand.CommandSQRT,
                    "XPower2" => (int)CalculatorCommand.CommandSQR,
                    "XPower3" => (int)CalculatorCommand.CommandCUB,
                    "Invert" => (int)CalculatorCommand.CommandREC,
                    "Pi" => (int)CalculatorCommand.CommandPI,
                    "PowerOfE" => (int)CalculatorCommand.CommandPOWE,
                    "Power" => (int)CalculatorCommand.CommandPWR,
                    "OpenParenthesis" => (int)CalculatorCommand.CommandOPENP,
                    "CloseParenthesis" => (int)CalculatorCommand.CommandCLOSEP,
                    "And" => (int)CalculatorCommand.CommandAnd,
                    "Or" => (int)CalculatorCommand.CommandOR,
                    "Xor" => (int)CalculatorCommand.CommandXor,
                    "Com" => (int)CalculatorCommand.CommandCOM,
                    "LShift" => (int)CalculatorCommand.CommandLSHF,
                    _ => (int)CalculatorCommand.CommandNULL
                };
                _viewModel.SendCommand(cmd);
            }
        }

        private void OnRadixClick(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string tag)
            {
                int cmd = tag switch
                {
                    "Hex" => (int)CalculatorCommand.CommandHex,
                    "Dec" => (int)CalculatorCommand.CommandDec,
                    "Oct" => (int)CalculatorCommand.CommandOct,
                    "Bin" => (int)CalculatorCommand.CommandBin,
                    _ => (int)CalculatorCommand.CommandNULL
                };
                _viewModel.SendCommand(cmd);
            }
        }

        private void OnClearClick(object sender, RoutedEventArgs e)
        {
            _viewModel.SendCommand((int)CalculatorCommand.CommandCLEAR);
        }

        private void OnClearEntryClick(object sender, RoutedEventArgs e)
        {
            _viewModel.SendCommand((int)CalculatorCommand.CommandCENTR);
        }

        private void OnEqualsClick(object sender, RoutedEventArgs e)
        {
            _viewModel.SendCommand((int)CalculatorCommand.CommandEQU);
        }

        private void OnMemoryClearClick(object sender, RoutedEventArgs e)
        {
            _viewModel.SendCommand((int)CalculatorCommand.CommandMCLEAR);
        }

        private void OnMemoryRecallClick(object sender, RoutedEventArgs e)
        {
            _viewModel.SendCommand((int)CalculatorCommand.CommandRECALL);
        }

        private void OnMemoryAddClick(object sender, RoutedEventArgs e)
        {
            _viewModel.SendCommand((int)CalculatorCommand.CommandMPLUS);
        }

        private void OnSignChangeClick(object sender, RoutedEventArgs e)
        {
            _viewModel.SendCommand((int)CalculatorCommand.CommandSIGN);
        }

        private void OnBackspaceClick(object sender, RoutedEventArgs e)
        {
            _viewModel.SendCommand((int)CalculatorCommand.CommandBACK);
        }

        private void OnStandardClick(object sender, RoutedEventArgs e)
        {
            _viewModel.IsStandard = true;
        }

        private void OnScientificModeClick(object sender, RoutedEventArgs e)
        {
            _viewModel.IsScientific = true;
        }

        private void OnProgrammerClick(object sender, RoutedEventArgs e)
        {
            _viewModel.IsProgrammer = true;
        }

        private void OnHistoryItemClick(object sender, ItemClickEventArgs e)
        {
            if (e.ClickedItem is HistoryItemWrapper item)
            {
                // Load the selected history item expression into calculator
                // Re-enter the expression by parsing it
            }
        }

        // ============ Keyboard Shortcuts ============
        private void OnPageKeyDown(object sender, KeyRoutedEventArgs e)
        {
            var key = e.Key;

            // Numpad digits
            switch (key)
            {
                case Windows.System.VirtualKey.Number0:
                    _viewModel.SendCommand((int)CalculatorCommand.Command0);
                    e.Handled = true;
                    break;
                case Windows.System.VirtualKey.Number1:
                    _viewModel.SendCommand((int)CalculatorCommand.Command1);
                    e.Handled = true;
                    break;
                case Windows.System.VirtualKey.Number2:
                    _viewModel.SendCommand((int)CalculatorCommand.Command2);
                    e.Handled = true;
                    break;
                case Windows.System.VirtualKey.Number3:
                    _viewModel.SendCommand((int)CalculatorCommand.Command3);
                    e.Handled = true;
                    break;
                case Windows.System.VirtualKey.Number4:
                    _viewModel.SendCommand((int)CalculatorCommand.Command4);
                    e.Handled = true;
                    break;
                case Windows.System.VirtualKey.Number5:
                    _viewModel.SendCommand((int)CalculatorCommand.Command5);
                    e.Handled = true;
                    break;
                case Windows.System.VirtualKey.Number6:
                    _viewModel.SendCommand((int)CalculatorCommand.Command6);
                    e.Handled = true;
                    break;
                case Windows.System.VirtualKey.Number7:
                    _viewModel.SendCommand((int)CalculatorCommand.Command7);
                    e.Handled = true;
                    break;
                case Windows.System.VirtualKey.Number8:
                    _viewModel.SendCommand((int)CalculatorCommand.Command8);
                    e.Handled = true;
                    break;
                case Windows.System.VirtualKey.Number9:
                    _viewModel.SendCommand((int)CalculatorCommand.Command9);
                    e.Handled = true;
                    break;

                // Operators (top row keys)
                case Windows.System.VirtualKey.Add:
                    _viewModel.SendCommand((int)CalculatorCommand.CommandADD);
                    e.Handled = true;
                    break;
                case Windows.System.VirtualKey.Subtract:
                    _viewModel.SendCommand((int)CalculatorCommand.CommandSUB);
                    e.Handled = true;
                    break;
                case Windows.System.VirtualKey.Multiply:
                    _viewModel.SendCommand((int)CalculatorCommand.CommandMUL);
                    e.Handled = true;
                    break;
                case Windows.System.VirtualKey.Divide:
                    _viewModel.SendCommand((int)CalculatorCommand.CommandDIV);
                    e.Handled = true;
                    break;

                // Enter = Equals
                case Windows.System.VirtualKey.Enter:
                    _viewModel.SendCommand((int)CalculatorCommand.CommandEQU);
                    e.Handled = true;
                    break;

                // Escape = Clear
                case Windows.System.VirtualKey.Escape:
                    _viewModel.SendCommand((int)CalculatorCommand.CommandCLEAR);
                    e.Handled = true;
                    break;

                // Backspace = Backspace
                case Windows.System.VirtualKey.Back:
                    _viewModel.SendCommand((int)CalculatorCommand.CommandBACK);
                    e.Handled = true;
                    break;

                // Decimal point
                case Windows.System.VirtualKey.Decimal:
                    _viewModel.SendCommand((int)CalculatorCommand.CommandPNT);
                    e.Handled = true;
                    break;
            }
        }
    }
}
