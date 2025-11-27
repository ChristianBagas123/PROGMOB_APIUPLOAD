using Microsoft.Extensions.Logging;
using OnlineTraining.Services;
using OnlineTraining.Shared.Services;
using System.Net.Http;

namespace OnlineTraining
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
                });

            // Add device-specific services used by the OnlineTraining.Shared project
            builder.Services.AddSingleton<IFormFactor, FormFactor>();

            builder.Services.AddMauiBlazorWebView();

#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
            builder.Logging.AddDebug();
#endif

            // --- INI BAGIAN PENTING UNTUK MENGHUBUNGKAN KE API ---
            builder.Services.AddScoped(sp =>
            {
                var http = new HttpClient();

                // Ganti port '5111' di bawah ini agar SAMA PERSIS
                // dengan port 'http' di launchSettings.json PROYEK API ANDA.
                const string apiHttpPort = "5201";

                string baseAddress;
                if (DeviceInfo.Current.Platform == DevicePlatform.Android)
                {
                    // Emulator Android menggunakan IP 10.0.2.2 untuk 'localhost'
                    baseAddress = $"http://10.0.2.2:5201";
                }
                else
                {
                    // Windows, iOS, Mac
                    baseAddress = $"http://localhost:5201";
                }

                http.BaseAddress = new Uri(baseAddress);
                return http;
            });
            // -------------------------------------------------

            builder.Services.AddScoped(sp => new HttpClient
            {
                BaseAddress = new Uri("https://localhost:7176/")
            });


            return builder.Build();
        }
    }
}
