#pragma once

#ifdef __cplusplus
extern "C" {
#endif

typedef struct CalcManagerImpl* CalcManagerHandle;

// Callback function types (C-compatible)
typedef void (*CalcSetPrimaryDisplayCallback)(const char* display, int isError);
typedef void (*CalcSetIsInErrorCallback)(int isError);
typedef void (*CalcSetExpressionDisplayCallback)(const char** tokens, int* commandIndices, int count);
typedef void (*CalcSetParenthesisNumberCallback)(unsigned int count);
typedef void (*CalcSimpleCallback)();
typedef void (*CalcOnHistoryItemAddedCallback)(unsigned int index);
typedef void (*CalcSetMemorizedNumbersCallback)(const char** numbers, int count);
typedef void (*CalcMemoryItemChangedCallback)(unsigned int index);
typedef void (*CalcInputChangedCallback)();
typedef const char* (*CalcGetCEngineStringCallback)(const char* id);

// Creation / destruction
CalcManagerHandle CalcManager_Create(
    CalcSetPrimaryDisplayCallback onSetPrimaryDisplay,
    CalcSetIsInErrorCallback onSetIsInError,
    CalcSetExpressionDisplayCallback onSetExpressionDisplay,
    CalcSetParenthesisNumberCallback onSetParenthesisNumber,
    CalcSimpleCallback onNoRightParenAdded,
    CalcSimpleCallback onMaxDigitsReached,
    CalcSimpleCallback onBinaryOperatorReceived,
    CalcOnHistoryItemAddedCallback onHistoryItemAdded,
    CalcSetMemorizedNumbersCallback onSetMemorizedNumbers,
    CalcMemoryItemChangedCallback onMemoryItemChanged,
    CalcInputChangedCallback onInputChanged,
    CalcGetCEngineStringCallback onGetCEngineString
);
void CalcManager_Destroy(CalcManagerHandle h);

// Core calculation methods
void CalcManager_Reset(CalcManagerHandle h, int clearMemory);
void CalcManager_SetStandardMode(CalcManagerHandle h);
void CalcManager_SetScientificMode(CalcManagerHandle h);
void CalcManager_SetProgrammerMode(CalcManagerHandle h);
void CalcManager_SendCommand(CalcManagerHandle h, int command);

void CalcManager_MemorizeNumber(CalcManagerHandle h);
void CalcManager_MemorizedNumberLoad(CalcManagerHandle h, unsigned int index);
void CalcManager_MemorizedNumberAdd(CalcManagerHandle h, unsigned int index);
void CalcManager_MemorizedNumberSubtract(CalcManagerHandle h, unsigned int index);
void CalcManager_MemorizedNumberClear(CalcManagerHandle h, unsigned int index);
void CalcManager_MemorizedNumberClearAll(CalcManagerHandle h);

int CalcManager_IsEngineRecording(CalcManagerHandle h);
int CalcManager_IsInputEmpty(CalcManagerHandle h);

void CalcManager_SetRadix(CalcManagerHandle h, int radixType);
void CalcManager_SetMemorizedNumbersString(CalcManagerHandle h);
const char* CalcManager_GetResultForRadix(CalcManagerHandle h, unsigned int radix, int precision, int groupDigitsPerRadix);
void CalcManager_SetPrecision(CalcManagerHandle h, int precision);
void CalcManager_UpdateMaxIntDigits(CalcManagerHandle h);
char CalcManager_DecimalSeparator(CalcManagerHandle h);

// History
unsigned int CalcManager_GetHistoryCount(CalcManagerHandle h);
unsigned int CalcManager_GetHistoryCountForMode(CalcManagerHandle h, int mode);
void CalcManager_GetHistoryItem(CalcManagerHandle h, unsigned int index, char* expressionBuf, int expressionBufSize, char* resultBuf, int resultBufSize);
int CalcManager_RemoveHistoryItem(CalcManagerHandle h, unsigned int index);
void CalcManager_ClearHistory(CalcManagerHandle h);
unsigned long long CalcManager_MaxHistorySize(CalcManagerHandle h);
int CalcManager_GetCurrentDegreeMode(CalcManagerHandle h);
void CalcManager_SetInHistoryItemLoadMode(CalcManagerHandle h, int isLoadMode);

// Expression display snapshot
unsigned int CalcManager_GetDisplayCommandCount(CalcManagerHandle h);
void CalcManager_GetDisplayCommand(CalcManagerHandle h, unsigned int index, int* commandType, int* command, char* tokenBuf, int tokenBufSize);

#ifdef __cplusplus
}
#endif
