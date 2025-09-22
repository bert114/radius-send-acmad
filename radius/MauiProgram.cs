using Microsoft.Extensions.Logging;

namespace radius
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
                    fonts.AddFont("Ezra Bold.otf", "bold");
                    fonts.AddFont("Ezra Medium.otf", "medium");
                    fonts.AddFont("Ezra Regular.otf", "regular");
                    
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
