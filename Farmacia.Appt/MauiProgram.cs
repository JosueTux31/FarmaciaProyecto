using Microsoft.Extensions.Logging;
using Farmacia.Bll.Interface;
using Farmacia.Bll.Service;
using Farmacia.Bll.Model;
using Farmacia.Appt.Auth; 
using Microsoft.AspNetCore.Components.Authorization; 
using System.Net.Http;

namespace Farmacia.Appt;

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
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        builder.Services.AddMauiBlazorWebView();

#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
        builder.Logging.AddDebug();
#endif

        var apiBase = new cApiUrl().getWebApiUrl().Trim();

     
        builder.Services.AddSingleton(new HttpClient
        {
            BaseAddress = new Uri(apiBase)
        });

      
        builder.Services.AddAuthorizationCore();

  
        builder.Services.AddSingleton<AuthSession>();


        builder.Services.AddScoped<AuthenticationStateProvider, SimpleAuthStateProvider>();


        builder.Services.AddScoped<IMedicamento, sMedicamento>();
        builder.Services.AddScoped<IClienteFarmacia, sClienteFarmacia>();
        builder.Services.AddScoped<IClienteMedicamento, sClienteMedicamento>();

        builder.Services.AddScoped<IUsuarioFarmacia, sUsuarioFarmacia>();

        return builder.Build();
    }
}