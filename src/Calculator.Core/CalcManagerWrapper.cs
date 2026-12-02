using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace CalculatorApp.Interop
{
    public enum CalculatorCommand
    {
        CommandNULL = 0,
        CommandSIGN = 80,
        CommandCLEAR = 81,
        CommandCENTR = 82,
        CommandBACK = 83,
        CommandPNT = 84,
        CommandAnd = 86,
        CommandOR = 87,
        CommandXor = 88,
        CommandLSHF = 89,
        CommandRSHF = 90,
        CommandDIV = 91,
        CommandMUL = 92,
        CommandADD = 93,
        CommandSUB = 94,
        CommandMOD = 95,
        CommandROOT = 96,
        CommandPWR = 97,
        CommandCHOP = 98,
        CommandROL = 99,
        CommandROR = 100,
        CommandCOM = 101,
        CommandSIN = 102,
        CommandCOS = 103,
        CommandTAN = 104,
        CommandSINH = 105,
        CommandCOSH = 106,
        CommandTANH = 107,
        CommandLN = 108,
        CommandLOG = 109,
        CommandSQRT = 110,
        CommandSQR = 111,
        CommandCUB = 112,
        CommandFAC = 113,
        CommandREC = 114,
        CommandDMS = 115,
        CommandCUBEROOT = 116,
        CommandPOW10 = 117,
        CommandPERCENT = 118,
        CommandFE = 119,
        CommandPI = 120,
        CommandEQU = 121,
        CommandMCLEAR = 122,
        CommandRECALL = 123,
        CommandSTORE = 124,
        CommandMPLUS = 125,
        CommandMMINUS = 126,
        CommandEXP = 127,
        CommandOPENP = 128,
        CommandCLOSEP = 129,
        Command0 = 130,
        Command1 = 131,
        Command2 = 132,
        Command3 = 133,
        Command4 = 134,
        Command5 = 135,
        Command6 = 136,
        Command7 = 137,
        Command8 = 138,
        Command9 = 139,
        CommandA = 140,
        CommandB = 141,
        CommandC = 142,
        CommandD = 143,
        CommandE = 144,
        CommandF = 145,
        CommandINV = 146,
        CommandSET_RESULT = 147,
        ModeBasic = 200,
        ModeScientific = 201,
        CommandASIN = 202,
        CommandACOS = 203,
        CommandATAN = 204,
        CommandPOWE = 205,
        CommandASINH = 206,
        CommandACOSH = 207,
        CommandATANH = 208,
        ModeProgrammer = 209,
        CommandHex = 313,
        CommandDec = 314,
        CommandOct = 315,
        CommandBin = 316,
        CommandQword = 317,
        CommandDword = 318,
        CommandWord = 319,
        CommandByte = 320,
    }

    public enum CalculatorMode
    {
        Standard = 0,
        Scientific = 1,
    }

    public struct HistoryToken
    {
        public string Value;
        public int CommandIndex;
    }

    public class ExpressionCommandWrapper
    {
        public int Type;
        public int Command;
        public int[] Commands;
        public bool IsNegative;
        public bool IsDecimalPresent;
        public bool IsSciFmt;
    }

    public class HistoryItemWrapper
    {
        public HistoryToken[] Tokens;
        public ExpressionCommandWrapper[] Commands;
        public string Expression;
        public string Result;
    }

    public sealed class CalcManagerWrapper : IDisposable
    {
        private IntPtr _handle;
        private bool _disposed;

        // Callback delegates (kept alive to prevent GC collection)
        private CalcManagerInterop.SetPrimaryDisplayCallback _cbSetPrimaryDisplay;
        private CalcManagerInterop.SetIsInErrorCallback _cbSetIsInError;
        private CalcManagerInterop.SetExpressionDisplayCallback _cbSetExpressionDisplay;
        private CalcManagerInterop.SetParenthesisNumberCallback _cbSetParenthesisNumber;
        private CalcManagerInterop.SimpleCallback _cbNoRightParenAdded;
        private CalcManagerInterop.SimpleCallback _cbMaxDigitsReached;
        private CalcManagerInterop.SimpleCallback _cbBinaryOperatorReceived;
        private CalcManagerInterop.OnHistoryItemAddedCallback _cbOnHistoryItemAdded;
        private CalcManagerInterop.SetMemorizedNumbersCallback _cbSetMemorizedNumbers;
        private CalcManagerInterop.MemoryItemChangedCallback _cbMemoryItemChanged;
        private CalcManagerInterop.InputChangedCallback _cbInputChanged;
        private CalcManagerInterop.GetCEngineStringCallback _cbGetCEngineString;

        // Event callbacks provided by the ViewModel
        public Action<string, bool> OnSetPrimaryDisplay;
        public Action<bool> OnSetIsInError;
        public Action<HistoryToken[], ExpressionCommandWrapper[]> OnSetExpressionDisplay;
        public Action<uint> OnSetParenthesisNumber;
        public Action OnNoRightParenAdded;
        public Action OnMaxDigitsReached;
        public Action OnBinaryOperatorReceived;
        public Action<uint> OnHistoryItemAdded;
        public Action<string[]> OnSetMemorizedNumbers;
        public Action<uint> OnMemoryItemChanged;
        public Action OnInputChanged;
        public Func<string, string> OnGetCEngineString;

        public CalcManagerWrapper(
            Action<string, bool> onSetPrimaryDisplay,
            Action<bool> onSetIsInError,
            Action<HistoryToken[], ExpressionCommandWrapper[]> onSetExpressionDisplay,
            Action<uint> onSetParenthesisNumber,
            Action onNoRightParenAdded,
            Action onMaxDigitsReached,
            Action onBinaryOperatorReceived,
            Action<uint> onHistoryItemAdded,
            Action<string[]> onSetMemorizedNumbers,
            Action<uint> onMemoryItemChanged,
            Action onInputChanged,
            Func<string, string> onGetCEngineString)
        {
            OnSetPrimaryDisplay = onSetPrimaryDisplay;
            OnSetIsInError = onSetIsInError;
            OnSetExpressionDisplay = onSetExpressionDisplay;
            OnSetParenthesisNumber = onSetParenthesisNumber;
            OnNoRightParenAdded = onNoRightParenAdded;
            OnMaxDigitsReached = onMaxDigitsReached;
            OnBinaryOperatorReceived = onBinaryOperatorReceived;
            OnHistoryItemAdded = onHistoryItemAdded;
            OnSetMemorizedNumbers = onSetMemorizedNumbers;
            OnMemoryItemChanged = onMemoryItemChanged;
            OnInputChanged = onInputChanged;
            OnGetCEngineString = onGetCEngineString;

            // Create managed delegate instances and pin them
            _cbSetPrimaryDisplay = (display, isError) => OnSetPrimaryDisplay?.Invoke(display, isError != 0);
            _cbSetIsInError = isError => OnSetIsInError?.Invoke(isError != 0);
            _cbSetExpressionDisplay = (tokens, commandIndices, count) =>
            {
                var tokenList = new HistoryToken[count];
                for (int i = 0; i < count; i++)
                {
                    var valPtr = Marshal.ReadIntPtr(tokens, i * IntPtr.Size);
                    var cmdIdx = Marshal.ReadInt32(commandIndices, i * 4);
                    tokenList[i] = new HistoryToken
                    {
                        Value = Marshal.PtrToStringAnsi(valPtr),
                        CommandIndex = cmdIdx
                    };
                }
                OnSetExpressionDisplay?.Invoke(tokenList, null);
            };
            _cbSetParenthesisNumber = count => OnSetParenthesisNumber?.Invoke(count);
            _cbNoRightParenAdded = () => OnNoRightParenAdded?.Invoke();
            _cbMaxDigitsReached = () => OnMaxDigitsReached?.Invoke();
            _cbBinaryOperatorReceived = () => OnBinaryOperatorReceived?.Invoke();
            _cbOnHistoryItemAdded = index => OnHistoryItemAdded?.Invoke(index);
            _cbSetMemorizedNumbers = (numbers, count) =>
            {
                var list = new string[count];
                for (int i = 0; i < count; i++)
                {
                    var ptr = Marshal.ReadIntPtr(numbers, i * IntPtr.Size);
                    list[i] = Marshal.PtrToStringAnsi(ptr);
                }
                OnSetMemorizedNumbers?.Invoke(list);
            };
            _cbMemoryItemChanged = index => OnMemoryItemChanged?.Invoke(index);
            _cbInputChanged = () => OnInputChanged?.Invoke();
            _cbGetCEngineString = id =>
            {
                var result = OnGetCEngineString?.Invoke(id);
                if (result == null) return IntPtr.Zero;
                var bytes = Encoding.UTF8.GetBytes(result + "\0");
                var ptr = Marshal.AllocHGlobal(bytes.Length);
                Marshal.Copy(bytes, 0, ptr, bytes.Length);
                return ptr;
            };

            _handle = CalcManagerInterop.CalcManager_Create(
                _cbSetPrimaryDisplay,
                _cbSetIsInError,
                _cbSetExpressionDisplay,
                _cbSetParenthesisNumber,
                _cbNoRightParenAdded,
                _cbMaxDigitsReached,
                _cbBinaryOperatorReceived,
                _cbOnHistoryItemAdded,
                _cbSetMemorizedNumbers,
                _cbMemoryItemChanged,
                _cbInputChanged,
                _cbGetCEngineString);
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            if (_handle != IntPtr.Zero)
            {
                CalcManagerInterop.CalcManager_Destroy(_handle);
                _handle = IntPtr.Zero;
            }
        }

        public void Reset(bool clearMemory) => CalcManagerInterop.CalcManager_Reset(_handle, clearMemory ? 1 : 0);
        public void SetStandardMode() => CalcManagerInterop.CalcManager_SetStandardMode(_handle);
        public void SetScientificMode() => CalcManagerInterop.CalcManager_SetScientificMode(_handle);
        public void SetProgrammerMode() => CalcManagerInterop.CalcManager_SetProgrammerMode(_handle);
        public void SendCommand(CalculatorCommand command) => CalcManagerInterop.CalcManager_SendCommand(_handle, (int)command);
        public void MemorizeNumber() => CalcManagerInterop.CalcManager_MemorizeNumber(_handle);
        public void MemorizedNumberLoad(uint index) => CalcManagerInterop.CalcManager_MemorizedNumberLoad(_handle, index);
        public void MemorizedNumberAdd(uint index) => CalcManagerInterop.CalcManager_MemorizedNumberAdd(_handle, index);
        public void MemorizedNumberSubtract(uint index) => CalcManagerInterop.CalcManager_MemorizedNumberSubtract(_handle, index);
        public void MemorizedNumberClear(uint index) => CalcManagerInterop.CalcManager_MemorizedNumberClear(_handle, index);
        public void MemorizedNumberClearAll() => CalcManagerInterop.CalcManager_MemorizedNumberClearAll(_handle);

        public bool IsEngineRecording => CalcManagerInterop.CalcManager_IsEngineRecording(_handle) != 0;
        public bool IsInputEmpty => CalcManagerInterop.CalcManager_IsInputEmpty(_handle) != 0;

        public void SetRadix(int radixType) => CalcManagerInterop.CalcManager_SetRadix(_handle, radixType);
        public void SetMemorizedNumbersString() => CalcManagerInterop.CalcManager_SetMemorizedNumbersString(_handle);
        public string GetResultForRadix(uint radix, int precision, bool groupDigitsPerRadix)
        {
            var ptr = CalcManagerInterop.CalcManager_GetResultForRadix(_handle, radix, precision, groupDigitsPerRadix ? 1 : 0);
            return ptr == IntPtr.Zero ? "" : Marshal.PtrToStringAnsi(ptr);
        }
        public void SetPrecision(int precision) => CalcManagerInterop.CalcManager_SetPrecision(_handle, precision);
        public void UpdateMaxIntDigits() => CalcManagerInterop.CalcManager_UpdateMaxIntDigits(_handle);
        public char DecimalSeparator => (char)CalcManagerInterop.CalcManager_DecimalSeparator(_handle);

        public HistoryItemWrapper[] GetHistoryItems()
        {
            var count = CalcManagerInterop.CalcManager_GetHistoryCount(_handle);
            var result = new HistoryItemWrapper[count];
            for (uint i = 0; i < count; i++)
            {
                result[i] = GetHistoryItem(i);
            }
            return result;
        }

        public HistoryItemWrapper[] GetHistoryItemsForMode(CalculatorMode mode)
        {
            var count = CalcManagerInterop.CalcManager_GetHistoryCountForMode(_handle, (int)mode);
            var result = new HistoryItemWrapper[count];
            for (uint i = 0; i < count; i++)
            {
                result[i] = GetHistoryItem(i);
            }
            return result;
        }

        public void SetHistoryItems(HistoryItemWrapper[] historyItems)
        {
            // Not implemented in C wrapper - history items are write-only from native side
            // For now, this is a no-op
        }

        public HistoryItemWrapper GetHistoryItem(uint index)
        {
            const int BufSize = 1024;
            var exprBuf = Marshal.AllocHGlobal(BufSize);
            var resBuf = Marshal.AllocHGlobal(BufSize);
            try
            {
                CalcManagerInterop.CalcManager_GetHistoryItem(_handle, index, exprBuf, BufSize, resBuf, BufSize);
                var expression = Marshal.PtrToStringAnsi(exprBuf);
                var result = Marshal.PtrToStringAnsi(resBuf);
                return new HistoryItemWrapper
                {
                    Expression = expression ?? "",
                    Result = result ?? "",
                    Tokens = Array.Empty<HistoryToken>(),
                    Commands = Array.Empty<ExpressionCommandWrapper>()
                };
            }
            finally
            {
                Marshal.FreeHGlobal(exprBuf);
                Marshal.FreeHGlobal(resBuf);
            }
        }

        public bool RemoveHistoryItem(uint index) => CalcManagerInterop.CalcManager_RemoveHistoryItem(_handle, index) != 0;
        public void ClearHistory() => CalcManagerInterop.CalcManager_ClearHistory(_handle);
        public ulong MaxHistorySize => CalcManagerInterop.CalcManager_MaxHistorySize(_handle);
        public CalculatorCommand GetCurrentDegreeMode() => (CalculatorCommand)CalcManagerInterop.CalcManager_GetCurrentDegreeMode(_handle);
        public void SetInHistoryItemLoadMode(bool isLoadMode) => CalcManagerInterop.CalcManager_SetInHistoryItemLoadMode(_handle, isLoadMode ? 1 : 0);
        public ExpressionCommandWrapper[] GetDisplayCommandsSnapshot()
        {
            var count = CalcManagerInterop.CalcManager_GetDisplayCommandCount(_handle);
            var result = new ExpressionCommandWrapper[count];
            for (uint i = 0; i < count; i++)
            {
                var cmd = new ExpressionCommandWrapper();
                CalcManagerInterop.CalcManager_GetDisplayCommand(_handle, i, out cmd.Type, out cmd.Command, IntPtr.Zero, 0);
                result[i] = cmd;
            }
            return result;
        }
    }
}
