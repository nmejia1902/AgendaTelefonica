using AgendaTelefonica.Services;
using AgendaTelefonica.ViewModels;
using AgendaTelefonica.Views;
using Microsoft.Extensions.Logging;

namespace AgendaTelefonica;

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

#if DEBUG
        builder.Logging.AddDebug();
#endif

        // Servicios
        builder.Services.AddSingleton<ContactService>();

        // ViewModels
        builder.Services.AddTransient<ContactListViewModel>();
        builder.Services.AddTransient<ContactDetailViewModel>();

        // Vistas
        builder.Services.AddTransient<MainPage>();
        builder.Services.AddTransient<ContactDetailPage>();

        return builder.Build();
    }
}
