#include "CalcManagerWrapper.h"
#include "CalculatorManager.h"
#include "CalculatorHistory.h"
#include "ExpressionCommandInterface.h"
#include "Header Files/ICalcDisplay.h"
#include "Header Files/IHistoryDisplay.h"
#include "Command.h"
#include "CalculatorResource.h"
#include "winerror_cross_platform.h"
#include "sal_cross_platform.h"

#include <cstring>
#include <vector>
#include <string>
#include <memory>

#ifdef __APPLE__
#include <cwchar>
#endif

namespace {

// UTF-32 (macOS wchar_t) to UTF-8 conversion
std::string wstring_to_utf8(const std::wstring& wstr)
{
    std::string result;
    result.reserve(wstr.size() * 2);
    for (wchar_t wc : wstr)
    {
        if (wc < 0x80)
        {
            result.push_back(static_cast<char>(wc));
        }
        else if (wc < 0x800)
        {
            result.push_back(static_cast<char>(0xC0 | (wc >> 6)));
            result.push_back(static_cast<char>(0x80 | (wc & 0x3F)));
        }
        else if (wc < 0x10000)
        {
            result.push_back(static_cast<char>(0xE0 | (wc >> 12)));
            result.push_back(static_cast<char>(0x80 | ((wc >> 6) & 0x3F)));
            result.push_back(static_cast<char>(0x80 | (wc & 0x3F)));
        }
        else
        {
            result.push_back(static_cast<char>(0xF0 | (wc >> 18)));
            result.push_back(static_cast<char>(0x80 | ((wc >> 12) & 0x3F)));
            result.push_back(static_cast<char>(0x80 | ((wc >> 6) & 0x3F)));
            result.push_back(static_cast<char>(0x80 | (wc & 0x3F)));
        }
    }
    return result;
}

std::wstring utf8_to_wstring(const char* str)
{
    std::wstring result;
    if (!str) return result;
    const unsigned char* p = reinterpret_cast<const unsigned char*>(str);
    while (*p)
    {
        unsigned int wc = 0;
        if ((*p & 0x80) == 0)
        {
            wc = *p++;
        }
        else if ((*p & 0xE0) == 0xC0)
        {
            wc = ((p[0] & 0x1F) << 6) | (p[1] & 0x3F);
            p += 2;
        }
        else if ((*p & 0xF0) == 0xE0)
        {
            wc = ((p[0] & 0x0F) << 12) | ((p[1] & 0x3F) << 6) | (p[2] & 0x3F);
            p += 3;
        }
        else if ((*p & 0xF8) == 0xF0)
        {
            wc = ((p[0] & 0x07) << 18) | ((p[1] & 0x3F) << 12) | ((p[2] & 0x3F) << 6) | (p[3] & 0x3F);
            p += 4;
        }
        else
        {
            p++;
        }
        result.push_back(static_cast<wchar_t>(wc));
    }
    return result;
}

// Thread-local buffer for returning strings from C functions
thread_local char g_stringBuffer[4096];

const char* to_c_string(const std::wstring& wstr)
{
    std::string utf8 = wstring_to_utf8(wstr);
    size_t len = utf8.size();
    if (len >= sizeof(g_stringBuffer)) len = sizeof(g_stringBuffer) - 1;
    std::memcpy(g_stringBuffer, utf8.data(), len);
    g_stringBuffer[len] = '\0';
    return g_stringBuffer;
}

// Callback bridge: C++ ICalcDisplay implementation that calls C function pointers
class CalcDisplayBridge : public ICalcDisplay
{
public:
    CalcDisplayBridge(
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
        CalcInputChangedCallback onInputChanged)
        : m_onSetPrimaryDisplay(onSetPrimaryDisplay)
        , m_onSetIsInError(onSetIsInError)
        , m_onSetExpressionDisplay(onSetExpressionDisplay)
        , m_onSetParenthesisNumber(onSetParenthesisNumber)
        , m_onNoRightParenAdded(onNoRightParenAdded)
        , m_onMaxDigitsReached(onMaxDigitsReached)
        , m_onBinaryOperatorReceived(onBinaryOperatorReceived)
        , m_onHistoryItemAdded(onHistoryItemAdded)
        , m_onSetMemorizedNumbers(onSetMemorizedNumbers)
        , m_onMemoryItemChanged(onMemoryItemChanged)
        , m_onInputChanged(onInputChanged)
    {
    }

    void SetPrimaryDisplay(const std::wstring& displayString, bool isError) override
    {
        if (m_onSetPrimaryDisplay)
            m_onSetPrimaryDisplay(to_c_string(displayString), isError ? 1 : 0);
    }

    void SetIsInError(bool isError) override
    {
        if (m_onSetIsInError)
            m_onSetIsInError(isError ? 1 : 0);
    }

    void SetExpressionDisplay(
        std::shared_ptr<std::vector<std::pair<std::wstring, int>>> const& tokens,
        std::shared_ptr<std::vector<std::shared_ptr<IExpressionCommand>>> const& commands) override
    {
        if (!m_onSetExpressionDisplay) return;

        int count = 0;
        if (tokens) count = static_cast<int>(tokens->size());

        thread_local const char* g_tokens[256];
        thread_local int g_commandIndices[256];

        if (count > 256) count = 256;

        for (int i = 0; i < count; ++i)
        {
            g_tokens[i] = to_c_string((*tokens)[i].first);
            g_commandIndices[i] = (*tokens)[i].second;
        }

        m_onSetExpressionDisplay(g_tokens, g_commandIndices, count);
    }

    void SetParenthesisNumber(unsigned int count) override
    {
        if (m_onSetParenthesisNumber)
            m_onSetParenthesisNumber(count);
    }

    void OnNoRightParenAdded() override
    {
        if (m_onNoRightParenAdded)
            m_onNoRightParenAdded();
    }

    void MaxDigitsReached() override
    {
        if (m_onMaxDigitsReached)
            m_onMaxDigitsReached();
    }

    void BinaryOperatorReceived() override
    {
        if (m_onBinaryOperatorReceived)
            m_onBinaryOperatorReceived();
    }

    void OnHistoryItemAdded(unsigned int addedItemIndex) override
    {
        if (m_onHistoryItemAdded)
            m_onHistoryItemAdded(addedItemIndex);
    }

    void SetMemorizedNumbers(const std::vector<std::wstring>& memorizedNumbers) override
    {
        if (!m_onSetMemorizedNumbers) return;

        int count = static_cast<int>(memorizedNumbers.size());
        if (count > 256) count = 256;

        thread_local const char* g_numbers[256];
        for (int i = 0; i < count; ++i)
        {
            g_numbers[i] = to_c_string(memorizedNumbers[i]);
        }

        m_onSetMemorizedNumbers(g_numbers, count);
    }

    void MemoryItemChanged(unsigned int indexOfMemory) override
    {
        if (m_onMemoryItemChanged)
            m_onMemoryItemChanged(indexOfMemory);
    }

    void InputChanged() override
    {
        if (m_onInputChanged)
            m_onInputChanged();
    }

    ~CalcDisplayBridge() = default;

private:
    CalcSetPrimaryDisplayCallback m_onSetPrimaryDisplay;
    CalcSetIsInErrorCallback m_onSetIsInError;
    CalcSetExpressionDisplayCallback m_onSetExpressionDisplay;
    CalcSetParenthesisNumberCallback m_onSetParenthesisNumber;
    CalcSimpleCallback m_onNoRightParenAdded;
    CalcSimpleCallback m_onMaxDigitsReached;
    CalcSimpleCallback m_onBinaryOperatorReceived;
    CalcOnHistoryItemAddedCallback m_onHistoryItemAdded;
    CalcSetMemorizedNumbersCallback m_onSetMemorizedNumbers;
    CalcMemoryItemChangedCallback m_onMemoryItemChanged;
    CalcInputChangedCallback m_onInputChanged;
};

// Resource provider bridge
class ResourceProviderBridge : public CalculationManager::IResourceProvider
{
public:
    explicit ResourceProviderBridge(CalcGetCEngineStringCallback onGetCEngineString)
        : m_onGetCEngineString(onGetCEngineString)
    {
    }

    std::wstring GetCEngineString(std::wstring_view id) override
    {
        if (!m_onGetCEngineString) return std::wstring();
        std::string utf8Id = wstring_to_utf8(std::wstring(id));
        const char* result = m_onGetCEngineString(utf8Id.c_str());
        if (!result) return std::wstring();
        return utf8_to_wstring(result);
    }

    ~ResourceProviderBridge() override = default;

private:
    CalcGetCEngineStringCallback m_onGetCEngineString;
};

// Implementation holder
struct Impl
{
    std::unique_ptr<CalculationManager::CalculatorManager> manager;
    std::unique_ptr<CalcDisplayBridge> displayBridge;
    std::unique_ptr<ResourceProviderBridge> resourceBridge;
};

} // namespace

// Exported C API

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
    CalcGetCEngineStringCallback onGetCEngineString)
{
    auto displayBridge = std::make_unique<CalcDisplayBridge>(
        onSetPrimaryDisplay, onSetIsInError, onSetExpressionDisplay,
        onSetParenthesisNumber, onNoRightParenAdded, onMaxDigitsReached,
        onBinaryOperatorReceived, onHistoryItemAdded, onSetMemorizedNumbers,
        onMemoryItemChanged, onInputChanged);
    auto resourceBridge = std::make_unique<ResourceProviderBridge>(onGetCEngineString);

    auto manager = std::make_unique<CalculationManager::CalculatorManager>(
        displayBridge.get(), resourceBridge.get());

    auto impl = new Impl();
    impl->manager = std::move(manager);
    impl->displayBridge = std::move(displayBridge);
    impl->resourceBridge = std::move(resourceBridge);

    return reinterpret_cast<CalcManagerHandle>(impl);
}

void CalcManager_Destroy(CalcManagerHandle h)
{
    if (!h) return;
    auto impl = reinterpret_cast<Impl*>(h);
    delete impl;
}

void CalcManager_Reset(CalcManagerHandle h, int clearMemory)
{
    auto impl = reinterpret_cast<Impl*>(h);
    impl->manager->Reset(clearMemory != 0);
}

void CalcManager_SetStandardMode(CalcManagerHandle h)
{
    auto impl = reinterpret_cast<Impl*>(h);
    impl->manager->SetStandardMode();
}

void CalcManager_SetScientificMode(CalcManagerHandle h)
{
    auto impl = reinterpret_cast<Impl*>(h);
    impl->manager->SetScientificMode();
}

void CalcManager_SetProgrammerMode(CalcManagerHandle h)
{
    auto impl = reinterpret_cast<Impl*>(h);
    impl->manager->SetProgrammerMode();
}

void CalcManager_SendCommand(CalcManagerHandle h, int command)
{
    auto impl = reinterpret_cast<Impl*>(h);
    impl->manager->SendCommand(static_cast<CalculationManager::Command>(command));
}

void CalcManager_MemorizeNumber(CalcManagerHandle h)
{
    auto impl = reinterpret_cast<Impl*>(h);
    impl->manager->MemorizeNumber();
}

void CalcManager_MemorizedNumberLoad(CalcManagerHandle h, unsigned int index)
{
    auto impl = reinterpret_cast<Impl*>(h);
    impl->manager->MemorizedNumberLoad(index);
}

void CalcManager_MemorizedNumberAdd(CalcManagerHandle h, unsigned int index)
{
    auto impl = reinterpret_cast<Impl*>(h);
    impl->manager->MemorizedNumberAdd(index);
}

void CalcManager_MemorizedNumberSubtract(CalcManagerHandle h, unsigned int index)
{
    auto impl = reinterpret_cast<Impl*>(h);
    impl->manager->MemorizedNumberSubtract(index);
}

void CalcManager_MemorizedNumberClear(CalcManagerHandle h, unsigned int index)
{
    auto impl = reinterpret_cast<Impl*>(h);
    impl->manager->MemorizedNumberClear(index);
}

void CalcManager_MemorizedNumberClearAll(CalcManagerHandle h)
{
    auto impl = reinterpret_cast<Impl*>(h);
    impl->manager->MemorizedNumberClearAll();
}

int CalcManager_IsEngineRecording(CalcManagerHandle h)
{
    auto impl = reinterpret_cast<Impl*>(h);
    return impl->manager->IsEngineRecording() ? 1 : 0;
}

int CalcManager_IsInputEmpty(CalcManagerHandle h)
{
    auto impl = reinterpret_cast<Impl*>(h);
    return impl->manager->IsInputEmpty() ? 1 : 0;
}

void CalcManager_SetRadix(CalcManagerHandle h, int radixType)
{
    auto impl = reinterpret_cast<Impl*>(h);
    impl->manager->SetRadix(static_cast<RadixType>(radixType));
}

void CalcManager_SetMemorizedNumbersString(CalcManagerHandle h)
{
    auto impl = reinterpret_cast<Impl*>(h);
    impl->manager->SetMemorizedNumbersString();
}

const char* CalcManager_GetResultForRadix(CalcManagerHandle h, unsigned int radix, int precision, int groupDigitsPerRadix)
{
    auto impl = reinterpret_cast<Impl*>(h);
    std::wstring result = impl->manager->GetResultForRadix(radix, precision, groupDigitsPerRadix != 0);
    return to_c_string(result);
}

void CalcManager_SetPrecision(CalcManagerHandle h, int precision)
{
    auto impl = reinterpret_cast<Impl*>(h);
    impl->manager->SetPrecision(precision);
}

void CalcManager_UpdateMaxIntDigits(CalcManagerHandle h)
{
    auto impl = reinterpret_cast<Impl*>(h);
    impl->manager->UpdateMaxIntDigits();
}

char CalcManager_DecimalSeparator(CalcManagerHandle h)
{
    auto impl = reinterpret_cast<Impl*>(h);
    return static_cast<char>(impl->manager->DecimalSeparator());
}

unsigned int CalcManager_GetHistoryCount(CalcManagerHandle h)
{
    auto impl = reinterpret_cast<Impl*>(h);
    return static_cast<unsigned int>(impl->manager->GetHistoryItems().size());
}

unsigned int CalcManager_GetHistoryCountForMode(CalcManagerHandle h, int mode)
{
    auto impl = reinterpret_cast<Impl*>(h);
    auto m = static_cast<CalculationManager::CalculatorMode>(mode);
    return static_cast<unsigned int>(impl->manager->GetHistoryItems(m).size());
}

void CalcManager_GetHistoryItem(CalcManagerHandle h, unsigned int index, char* expressionBuf, int expressionBufSize, char* resultBuf, int resultBufSize)
{
    auto impl = reinterpret_cast<Impl*>(h);
    auto item = impl->manager->GetHistoryItem(index);

    std::wstring expr = item->historyItemVector.expression;
    std::wstring res = item->historyItemVector.result;

    std::string exprUtf8 = wstring_to_utf8(expr);
    std::string resUtf8 = wstring_to_utf8(res);

    size_t eLen = exprUtf8.size();
    if (eLen >= static_cast<size_t>(expressionBufSize)) eLen = expressionBufSize - 1;
    std::memcpy(expressionBuf, exprUtf8.data(), eLen);
    expressionBuf[eLen] = '\0';

    size_t rLen = resUtf8.size();
    if (rLen >= static_cast<size_t>(resultBufSize)) rLen = resultBufSize - 1;
    std::memcpy(resultBuf, resUtf8.data(), rLen);
    resultBuf[rLen] = '\0';
}

int CalcManager_RemoveHistoryItem(CalcManagerHandle h, unsigned int index)
{
    auto impl = reinterpret_cast<Impl*>(h);
    return impl->manager->RemoveHistoryItem(index) ? 1 : 0;
}

void CalcManager_ClearHistory(CalcManagerHandle h)
{
    auto impl = reinterpret_cast<Impl*>(h);
    impl->manager->ClearHistory();
}

unsigned long long CalcManager_MaxHistorySize(CalcManagerHandle h)
{
    auto impl = reinterpret_cast<Impl*>(h);
    return static_cast<unsigned long long>(impl->manager->MaxHistorySize());
}

int CalcManager_GetCurrentDegreeMode(CalcManagerHandle h)
{
    auto impl = reinterpret_cast<Impl*>(h);
    return static_cast<int>(impl->manager->GetCurrentDegreeMode());
}

void CalcManager_SetInHistoryItemLoadMode(CalcManagerHandle h, int isLoadMode)
{
    auto impl = reinterpret_cast<Impl*>(h);
    impl->manager->SetInHistoryItemLoadMode(isLoadMode != 0);
}

unsigned int CalcManager_GetDisplayCommandCount(CalcManagerHandle h)
{
    auto impl = reinterpret_cast<Impl*>(h);
    return static_cast<unsigned int>(impl->manager->GetDisplayCommandsSnapshot().size());
}

void CalcManager_GetDisplayCommand(CalcManagerHandle h, unsigned int index, int* commandType, int* command, char* tokenBuf, int tokenBufSize)
{
    auto impl = reinterpret_cast<Impl*>(h);
    auto commands = impl->manager->GetDisplayCommandsSnapshot();

    if (index >= commands.size()) return;

    auto cmd = commands[index];
    if (commandType) *commandType = static_cast<int>(cmd->GetCommandType());
    if (command) *command = 0;

    if (tokenBuf && tokenBufSize > 0)
    {
        tokenBuf[0] = '\0';
    }
}
