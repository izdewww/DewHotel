using DewHotel4.Data;
using DewHotel4.Data.Interfaces;
using DewHotel4.Data.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace DewHotel4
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

            builder.Services.AddMauiBlazorWebView();

#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
            builder.Logging.AddDebug();
#endif

            // 🔹 Load appsettings.json from the app package
            using var stream = FileSystem.OpenAppPackageFileAsync("appsettings.json").Result;
            builder.Configuration.AddJsonStream(stream);

            // 🔹 Read connection string with null check
            var connectionString = builder.Configuration
                                          .GetConnectionString("DefaultConnection")
                                   ?? throw new InvalidOperationException(
                                       "Connection string 'DefaultConnection' not found in appsettings.json.");

            // 🔹 Register DatabaseService
            builder.Services.AddSingleton(new DatabaseService(connectionString));

            builder.Services.AddSingleton<IUserService, UserService>();
            builder.Services.AddSingleton<IReservationService, ReservationService>();
            builder.Services.AddSingleton<ITransactionService, TransactionService>();

            builder.Services.AddSingleton<HotelFacade>();

            return builder.Build();
        }
    }
}
