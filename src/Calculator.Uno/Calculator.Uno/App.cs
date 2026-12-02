using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using CalculatorApp.Services;

namespace Calculator.Uno
{
    public partial class App : Application
    {
        internal static Window MainWindow { get; private set; }

        public App()
        {
            PlatformServices.CopyPasteService ??= new FallbackCopyPasteService();
            PlatformServices.ResourceLoader ??= new FallbackResourceLoader();
            PlatformServices.LocalizationSettings ??= new FallbackLocalizationSettings();
        }

        protected override void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
        {
#if DEBUG
            if (System.Diagnostics.Debugger.IsAttached) { }
#endif

            MainWindow = Microsoft.UI.Xaml.Window.Current;

            if (MainWindow.Content is not Frame rootFrame)
            {
                rootFrame = new Frame();
                rootFrame.NavigationFailed += OnNavigationFailed;
                MainWindow.Content = rootFrame;
            }

            if (rootFrame.Content == null)
            {
                rootFrame.Navigate(typeof(MainPage), args.Arguments);
            }

            MainWindow.Activate();
        }

        void OnNavigationFailed(object sender, NavigationFailedEventArgs e)
        {
            throw new InvalidOperationException($"Failed to load {e.SourcePageType.FullName}: {e.Exception}");
        }
    }

    internal class FallbackCopyPasteService : ICopyPasteService
    {
        public void CopyToClipboard(string text) { }
        public string PasteFromClipboard() => null;
        public bool ContainsText() => false;
    }

    internal class FallbackResourceLoader : IResourceLoader
    {
        public string GetString(string resourceId) => resourceId;
    }

    internal class FallbackLocalizationSettings : ILocalizationSettings
    {
        public bool IsRightToLeft => false;
        public string CurrentLanguage => "en";
        public string CurrentRegion => "US";
    }
}
