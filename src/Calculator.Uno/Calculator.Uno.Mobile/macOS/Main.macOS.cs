using AppKit;
using Calculator.Uno.Mobile.Services;
using CalculatorApp.Services;
using System;
using System.IO;

namespace Calculator.Uno
{
    // This is the main entry point of the application.
    public class EntryPoint
    {
        static void Main(string[] args)
        {
            // Set DYLD_LIBRARY_PATH to include the MonoBundle directory so libCalcManager.dylib can be found
            var monoBundlePath = Path.Combine(AppContext.BaseDirectory, "MonoBundle");
            var existingPath = Environment.GetEnvironmentVariable("DYLD_LIBRARY_PATH") ?? "";
            var newPath = string.IsNullOrEmpty(existingPath) ? monoBundlePath : monoBundlePath + ":" + existingPath;
            Environment.SetEnvironmentVariable("DYLD_LIBRARY_PATH", newPath);

            // Initialize platform-specific services before the Uno app starts
            PlatformServices.CopyPasteService = new MacCopyPasteService();
            PlatformServices.ResourceLoader = new MacResourceLoader();
            PlatformServices.LocalizationSettings = new MacLocalizationSettings();

            NSApplication.Init();
            NSApplication.SharedApplication.Delegate = new App();
            NSApplication.Main(args);
        }
    }
}
