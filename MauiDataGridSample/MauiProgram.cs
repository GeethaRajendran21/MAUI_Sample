using Syncfusion.Licensing;
using Syncfusion.Maui.Core.Hosting;

namespace MauiDataGridSample;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        // Replace the placeholder with your Syncfusion license key.
        SyncfusionLicenseProvider.RegisterLicense("YOUR_SYNCFUSION_LICENSE_KEY");

        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureSyncfusionCore()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        return builder.Build();
    }
}
