using System;
using System.Runtime.InteropServices;

namespace CalculatorApp.Interop
{
    public static class CalcManagerInterop
    {
        private const string DllName = "libCalcManager.dylib";

        [DllImport(DllName)]
        public static extern IntPtr CalcManager_Create(
            SetPrimaryDisplayCallback onSetPrimaryDisplay,
            SetIsInErrorCallback onSetIsInError,
            SetExpressionDisplayCallback onSetExpressionDisplay,
            SetParenthesisNumberCallback onSetParenthesisNumber,
            SimpleCallback onNoRightParenAdded,
            SimpleCallback onMaxDigitsReached,
            SimpleCallback onBinaryOperatorReceived,
            OnHistoryItemAddedCallback onHistoryItemAdded,
            SetMemorizedNumbersCallback onSetMemorizedNumbers,
            MemoryItemChangedCallback onMemoryItemChanged,
            InputChangedCallback onInputChanged,
            GetCEngineStringCallback onGetCEngineString);

        [DllImport(DllName)]
        public static extern void CalcManager_Destroy(IntPtr handle);

        [DllImport(DllName)]
        public static extern void CalcManager_Reset(IntPtr handle, int clearMemory);

        [DllImport(DllName)]
        public static extern void CalcManager_SetStandardMode(IntPtr handle);

        [DllImport(DllName)]
        public static extern void CalcManager_SetScientificMode(IntPtr handle);

        [DllImport(DllName)]
        public static extern void CalcManager_SetProgrammerMode(IntPtr handle);

        [DllImport(DllName)]
        public static extern void CalcManager_SendCommand(IntPtr handle, int command);

        [DllImport(DllName)]
        public static extern void CalcManager_MemorizeNumber(IntPtr handle);

        [DllImport(DllName)]
        public static extern void CalcManager_MemorizedNumberLoad(IntPtr handle, uint index);

        [DllImport(DllName)]
        public static extern void CalcManager_MemorizedNumberAdd(IntPtr handle, uint index);

        [DllImport(DllName)]
        public static extern void CalcManager_MemorizedNumberSubtract(IntPtr handle, uint index);

        [DllImport(DllName)]
        public static extern void CalcManager_MemorizedNumberClear(IntPtr handle, uint index);

        [DllImport(DllName)]
        public static extern void CalcManager_MemorizedNumberClearAll(IntPtr handle);

        [DllImport(DllName)]
        public static extern int CalcManager_IsEngineRecording(IntPtr handle);

        [DllImport(DllName)]
        public static extern int CalcManager_IsInputEmpty(IntPtr handle);

        [DllImport(DllName)]
        public static extern void CalcManager_SetRadix(IntPtr handle, int radixType);

        [DllImport(DllName)]
        public static extern void CalcManager_SetMemorizedNumbersString(IntPtr handle);

        [DllImport(DllName)]
        public static extern IntPtr CalcManager_GetResultForRadix(IntPtr handle, uint radix, int precision, int groupDigitsPerRadix);

        [DllImport(DllName)]
        public static extern void CalcManager_SetPrecision(IntPtr handle, int precision);

        [DllImport(DllName)]
        public static extern void CalcManager_UpdateMaxIntDigits(IntPtr handle);

        [DllImport(DllName)]
        public static extern byte CalcManager_DecimalSeparator(IntPtr handle);

        [DllImport(DllName)]
        public static extern uint CalcManager_GetHistoryCount(IntPtr handle);

        [DllImport(DllName)]
        public static extern uint CalcManager_GetHistoryCountForMode(IntPtr handle, int mode);

        [DllImport(DllName)]
        public static extern void CalcManager_GetHistoryItem(IntPtr handle, uint index, IntPtr expressionBuf, int expressionBufSize, IntPtr resultBuf, int resultBufSize);

        [DllImport(DllName)]
        public static extern int CalcManager_RemoveHistoryItem(IntPtr handle, uint index);

        [DllImport(DllName)]
        public static extern void CalcManager_ClearHistory(IntPtr handle);

        [DllImport(DllName)]
        public static extern ulong CalcManager_MaxHistorySize(IntPtr handle);

        [DllImport(DllName)]
        public static extern int CalcManager_GetCurrentDegreeMode(IntPtr handle);

        [DllImport(DllName)]
        public static extern void CalcManager_SetInHistoryItemLoadMode(IntPtr handle, int isLoadMode);

        [DllImport(DllName)]
        public static extern uint CalcManager_GetDisplayCommandCount(IntPtr handle);

        [DllImport(DllName)]
        public static extern void CalcManager_GetDisplayCommand(IntPtr handle, uint index, out int commandType, out int command, IntPtr tokenBuf, int tokenBufSize);

        // Callback delegates
        public delegate void SetPrimaryDisplayCallback(string display, int isError);
        public delegate void SetIsInErrorCallback(int isError);
        public delegate void SetExpressionDisplayCallback(IntPtr tokens, IntPtr commandIndices, int count);
        public delegate void SetParenthesisNumberCallback(uint count);
        public delegate void SimpleCallback();
        public delegate void OnHistoryItemAddedCallback(uint index);
        public delegate void SetMemorizedNumbersCallback(IntPtr numbers, int count);
        public delegate void MemoryItemChangedCallback(uint index);
        public delegate void InputChangedCallback();
        public delegate IntPtr GetCEngineStringCallback(string id);
    }
}
