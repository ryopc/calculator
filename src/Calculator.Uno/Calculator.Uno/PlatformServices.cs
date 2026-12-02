using CalculatorApp.Services;

namespace Calculator.Uno
{
    public static class PlatformServices
    {
        public static ICopyPasteService CopyPasteService { get; set; }
        public static IResourceLoader ResourceLoader { get; set; }
        public static ILocalizationSettings LocalizationSettings { get; set; }
    }
}
