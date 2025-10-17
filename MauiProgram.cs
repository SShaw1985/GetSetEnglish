using Microsoft.Extensions.Logging;

namespace AllSet;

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

		// DI registrations
		builder.Services.AddSingleton(new AllSet.Services.GoogleCalendarOptions
		{
			CalendarId = "allset-calendar-sa@rock-web-474507-v8.iam.gserviceaccount.com",
			ServiceAccountAssetPath = "Resources/Raw/google-service-account.json",
			ImpersonateUser = null
		});
		builder.Services.AddSingleton<AllSet.Services.IGoogleCalendarService, AllSet.Services.GoogleCalendarService>();
		builder.Services.AddTransient<AllSet.ViewModels.CalendarViewModel>();
		builder.Services.AddTransient<AllSet.ViewModels.BookingViewModel>();
		builder.Services.AddTransient<AllSet.ViewModels.BookingConfirmationViewModel>();
		builder.Services.AddTransient<AllSet.ViewModels.MyBookingsViewModel>();
		builder.Services.AddTransient<AllSet.Pages.CalendarPage>();
		builder.Services.AddTransient<AllSet.Pages.BookingPage>();
		builder.Services.AddTransient<AllSet.Pages.BookingConfirmationPage>();
		builder.Services.AddTransient<AllSet.Pages.MyBookingsPage>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
