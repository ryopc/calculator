using System;
using System.Collections.Generic;

namespace CalculatorApp.Services
{
    public interface ICopyPasteService
    {
        void CopyToClipboard(string text);
        string PasteFromClipboard();
        bool ContainsText();
    }

    public interface IResourceLoader
    {
        string GetString(string resourceId);
    }

    public interface ILocalizationSettings
    {
        bool IsRightToLeft { get; }
        string CurrentLanguage { get; }
        string CurrentRegion { get; }
    }
}
