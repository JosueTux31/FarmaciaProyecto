using Microsoft.Extensions.Logging;
using Farmacia.Bll.Interface;
using Farmacia.Bll.Service;
using Farmacia.Bll.Model;
using System.Net.Http;

namespace Farmacia.Appt;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>() // App.xaml.cs en namespace Farmacia.Appt
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        builder.Services.AddMauiBlazorWebView();

#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
        builder.Logging.AddDebug();
#endif

        var apiBase = new cApiUrl().getWebApiUrl().Trim(); // Ajusta la URL base de tu API

        // HttpClient compartido con BaseAddress a la Web API
        builder.Services.AddSingleton(new HttpClient
        {
            BaseAddress = new Uri(apiBase)
        });

        // Servicios de dominio/API
        builder.Services.AddScoped<IMedicamento, sMedicamento>();
        builder.Services.AddScoped<IClienteFarmacia, sClienteFarmacia>();
        builder.Services.AddScoped<IClienteMedicamento, sClienteMedicamento>();

        return builder.Build();
    }
}