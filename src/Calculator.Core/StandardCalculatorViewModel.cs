using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using CalculatorApp.Interop;
using CalculatorApp.Services;

namespace CalculatorApp.ViewModel
{
    public sealed class StandardCalculatorViewModel : INotifyPropertyChanged
    {
        private readonly CalcManagerWrapper _calcManager;
        private readonly ICopyPasteService _copyPasteService;
        private readonly IResourceLoader _resourceLoader;
        private readonly ILocalizationSettings _localizationSettings;
        private string _displayValue = "0";
        private string _expressionText = "";
        private bool _isInError;
        private bool _isStandard = true;
        private bool _isScientific;
        private bool _isProgrammer;
        private readonly ObservableCollection<HistoryItemWrapper> _historyItems = new();
        private readonly ObservableCollection<string> _memoryItems = new();
        private int _selectedMemoryIndex = -1;

        public event PropertyChangedEventHandler PropertyChanged;

        public string DisplayValue
        {
            get => _displayValue;
            private set => SetProperty(ref _displayValue, value);
        }

        public string ExpressionText
        {
            get => _expressionText;
            private set => SetProperty(ref _expressionText, value);
        }

        public bool IsInError
        {
            get => _isInError;
            private set => SetProperty(ref _isInError, value);
        }

        public bool IsStandard
        {
            get => _isStandard;
            set
            {
                if (SetProperty(ref _isStandard, value))
                {
                    if (value) { IsScientific = false; IsProgrammer = false; }
                    if (value) _calcManager.SetStandardMode();
                    OnPropertyChanged(nameof(ModeName));
                    OnPropertyChanged(nameof(ShowScientificPanel));
                    OnPropertyChanged(nameof(ShowProgrammerPanel));
                    RefreshMemory();
                }
            }
        }

        public bool IsScientific
        {
            get => _isScientific;
            set
            {
                if (SetProperty(ref _isScientific, value))
                {
                    if (value) { IsStandard = false; IsProgrammer = false; }
                    if (value) _calcManager.SetScientificMode();
                    OnPropertyChanged(nameof(ModeName));
                    OnPropertyChanged(nameof(ShowScientificPanel));
                    OnPropertyChanged(nameof(ShowProgrammerPanel));
                    RefreshMemory();
                }
            }
        }

        public bool IsProgrammer
        {
            get => _isProgrammer;
            set
            {
                if (SetProperty(ref _isProgrammer, value))
                {
                    if (value) { IsStandard = false; IsScientific = false; }
                    if (value) _calcManager.SetProgrammerMode();
                    OnPropertyChanged(nameof(ModeName));
                    OnPropertyChanged(nameof(ShowScientificPanel));
                    OnPropertyChanged(nameof(ShowProgrammerPanel));
                    RefreshMemory();
                }
            }
        }

        public string ModeName
        {
            get
            {
                if (IsStandard) return "標準";
                if (IsScientific) return "関数";
                if (IsProgrammer) return "プログラマー";
                return "標準";
            }
        }

        public bool ShowScientificPanel => IsScientific;
        public bool ShowProgrammerPanel => IsProgrammer;

        public bool IsRightToLeft => _localizationSettings.IsRightToLeft;
        public string CurrentLanguage => _localizationSettings.CurrentLanguage;

        public IList<HistoryItemWrapper> HistoryItems => _historyItems;
        public IList<string> MemoryItems => _memoryItems;

        public int SelectedMemoryIndex
        {
            get => _selectedMemoryIndex;
            set
            {
                if (SetProperty(ref _selectedMemoryIndex, value))
                {
                    if (value >= 0 && value < _memoryItems.Count)
                    {
                        // Load memory value into calculator
                        _calcManager.MemorizedNumberLoad((uint)value);
                    }
                }
            }
        }

        public StandardCalculatorViewModel(
            ICopyPasteService copyPasteService = null,
            IResourceLoader resourceLoader = null,
            ILocalizationSettings localizationSettings = null)
        {
            _copyPasteService = copyPasteService;
            _resourceLoader = resourceLoader;
            _localizationSettings = localizationSettings ?? new LocalizationSettingsFallback();

            _calcManager = new CalcManagerWrapper(
                onSetPrimaryDisplay: (display, isError) =>
                {
                    DisplayValue = display;
                    IsInError = isError;
                },
                onSetIsInError: isError => IsInError = isError,
                onSetExpressionDisplay: (tokens, commands) =>
                {
                    if (tokens != null)
                    {
                        var expr = string.Join(" ", tokens.Select(t => t.Value));
                        ExpressionText = expr;
                    }
                },
                onSetParenthesisNumber: _ => { },
                onNoRightParenAdded: () => { },
                onMaxDigitsReached: () => { },
                onBinaryOperatorReceived: () => { },
                onHistoryItemAdded: _ => RefreshHistory(),
                onSetMemorizedNumbers: numbers =>
                {
                    _memoryItems.Clear();
                    if (numbers != null)
                    {
                        foreach (var n in numbers)
                        {
                            _memoryItems.Add(n ?? "");
                        }
                    }
                    OnPropertyChanged(nameof(MemoryItems));
                    OnPropertyChanged(nameof(SelectedMemoryIndex));
                },
                onMemoryItemChanged: index => RefreshMemory(),
                onInputChanged: () => { },
                onGetCEngineString: id => _resourceLoader?.GetString(id) ?? id
            );

            _calcManager.SetStandardMode();
            RefreshHistory();
        }

        private void RefreshHistory()
        {
            _historyItems.Clear();
            var items = _calcManager.GetHistoryItems();
            foreach (var item in items)
            {
                _historyItems.Add(item);
            }
        }

        private void RefreshMemory()
        {
            var items = _calcManager.GetHistoryItems(); // Reuse to trigger memorized numbers callback
            // The memorized numbers come through the onSetMemorizedNumbers callback
        }

        public void SendCommand(int command)
        {
            _calcManager.SendCommand((CalculatorCommand)command);
        }

        public void MemorizeNumber()
        {
            _calcManager.MemorizeNumber();
        }

        public void MemorizedNumberLoad(uint index)
        {
            _calcManager.MemorizedNumberLoad(index);
        }

        public void CopyToClipboard(string text)
        {
            _copyPasteService?.CopyToClipboard(text);
        }

        public string PasteFromClipboard()
        {
            return _copyPasteService?.PasteFromClipboard();
        }

        public bool ClipboardContainsText()
        {
            return _copyPasteService?.ContainsText() ?? false;
        }

        public void Reset(bool clearMemory = true)
        {
            _calcManager.Reset(clearMemory);
        }

        private bool SetProperty<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
        {
            if (Equals(field, value)) return false;
            field = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            return true;
        }

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    internal class LocalizationSettingsFallback : ILocalizationSettings
    {
        public bool IsRightToLeft => false;
        public string CurrentLanguage => "en";
        public string CurrentRegion => "US";
    }

    public class CopyPasteServiceFallback : ICopyPasteService
    {
        public void CopyToClipboard(string text) { }
        public string PasteFromClipboard() => null;
        public bool ContainsText() => false;
    }

    public class ResourceLoaderFallback : IResourceLoader
    {
        public string GetString(string resourceId) => resourceId;
    }
}
