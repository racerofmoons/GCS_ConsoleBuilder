using GCS_ConsoleBuilder.Shared;
using GCS_ConsoleBuilder.Services;
using GCS_ConsoleBuilder.Shared.Services;
using Microsoft.Extensions.Logging;
using Microsoft.Maui.LifecycleEvents;

#if WINDOWS
using Microsoft.UI;
using Microsoft.UI.Windowing;
using Windows.Graphics;
#endif

#if MACCATALYST
using UIKit;
#endif

namespace GCS_ConsoleBuilder
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();

            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                })
                .ConfigureLifecycleEvents(events =>
                {
#if WINDOWS
                    events.AddWindows(windows =>
                    {
                        windows.OnWindowCreated(window =>
                        {
                            var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(window);
                            var windowId = Win32Interop.GetWindowIdFromWindow(hwnd);
                            var appWindow = AppWindow.GetFromWindowId(windowId);

                            appWindow.Resize(new SizeInt32(1500, 1000)); // Windows initial size
                        });
                    });
#endif

#if MACCATALYST
                    events.AddiOS(maccatalyst =>
                    {
                        maccatalyst.SceneWillConnect((scene, session, options) =>
                        {
                            if (scene is UIWindowScene windowScene)
                            {
                                // Get the existing MAUI window instead of creating a new one
                                var existingWindow = UIApplication.SharedApplication
                                    .ConnectedScenes
                                    .OfType<UIWindowScene>()
                                    .SelectMany(s => s.Windows)
                                    .FirstOrDefault();

                                if (existingWindow != null)
                                {
                                    existingWindow.Frame = new CoreGraphics.CGRect(0, 0, 1500, 1000); // macOS initial size
                                }
                            }
                        });
                    });
#endif

                });

            builder.Services.AddSingleton<IFormFactor, FormFactor>();
            builder.Services.AddSingleton<SaveService>();
            builder.Services.AddScoped<ComponentLogic>();
            builder.Services.AddScoped<ToastService>();
            builder.Services.AddMauiBlazorWebView();

#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}