using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using CalculatorApp.Services;

namespace Calculator.Uno.Mobile.Services
{
    public class MacCopyPasteService : ICopyPasteService
    {
        public void CopyToClipboard(string text)
        {
            var psi = new ProcessStartInfo
            {
                FileName = "pbcopy",
                RedirectStandardInput = true,
                UseShellExecute = false
            };
            using var process = Process.Start(psi);
            if (process == null) return;
            using (var writer = process.StandardInput)
            {
                writer.Write(text);
            }
            process.WaitForExit();
        }

        public string PasteFromClipboard()
        {
            var psi = new ProcessStartInfo
            {
                FileName = "pbpaste",
                RedirectStandardOutput = true,
                UseShellExecute = false
            };
            using var process = Process.Start(psi);
            if (process == null) return null;
            var result = process.StandardOutput.ReadToEnd();
            process.WaitForExit();
            return result;
        }

        public bool ContainsText()
        {
            var text = PasteFromClipboard();
            return !string.IsNullOrEmpty(text);
        }
    }

    public class MacResourceLoader : IResourceLoader
    {
        private readonly Dictionary<string, string> _resources = new(StringComparer.Ordinal);

        public void RegisterString(string resourceId, string value)
        {
            _resources[resourceId] = value;
        }

        public string GetString(string resourceId)
        {
            return _resources.TryGetValue(resourceId, out var value) ? value : resourceId;
        }
    }

    public class MacLocalizationSettings : ILocalizationSettings
    {
        public bool IsRightToLeft
        {
            get
            {
                var ci = CultureInfo.CurrentUICulture;
                var textInfo = ci.TextInfo;
                return textInfo.IsRightToLeft;
            }
        }

        public string CurrentLanguage => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
        public string CurrentRegion => CultureInfo.CurrentUICulture.Name;
    }
}
