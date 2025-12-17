using Microsoft.Extensions.Logging;
using Farmacia.Bll.Interface;
using Farmacia.Bll.Service;
using Farmacia.Bll.Model;
using Farmacia.Appt.Auth; // <--- NECESARIO para ver AuthSession y SimpleAuthStateProvider
using Microsoft.AspNetCore.Components.Authorization; // <--- NECESARIO para la seguridad de Blazor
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

        // HttpClient
        builder.Services.AddSingleton(new HttpClient
        {
            BaseAddress = new Uri(apiBase)
        });

        // --- ZONA DE SEGURIDAD (Faltaba esto) ---

        // 1. Habilita el sistema de autorización de Blazor
        builder.Services.AddAuthorizationCore();

        // 2. Registra tu sesión (Singleton para que no se borre al navegar)
        builder.Services.AddSingleton<AuthSession>();

        // 3. Conecta tu proveedor personalizado al sistema de Blazor
        builder.Services.AddScoped<AuthenticationStateProvider, SimpleAuthStateProvider>();


        // --- SERVICIOS DE DATOS ---
        builder.Services.AddScoped<IMedicamento, sMedicamento>();
        builder.Services.AddScoped<IClienteFarmacia, sClienteFarmacia>();
        builder.Services.AddScoped<IClienteMedicamento, sClienteMedicamento>();


        // ¡OJO! En tu Login usas IUsuarioFarmacia. Tienes que registrarlo aquí también.
        // Asumo que tu servicio se llama "sUsuarioFarmacia". Si tiene otro nombre, cámbialo aquí.
        builder.Services.AddScoped<IUsuarioFarmacia, sUsuarioFarmacia>();

        return builder.Build();
    }
}