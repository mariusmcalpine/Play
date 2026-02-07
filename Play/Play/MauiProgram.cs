using CommunityToolkit.Maui;
using Fonts;
using Microsoft.Extensions.Logging;
using Play.Pages;
using Play.ViewModels;

namespace Play
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
				.UseMauiCommunityToolkit()
				.ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
					fonts.AddFont("FluentSystemIcons-Regular.ttf", FluentUI.FontFamily);
				});

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            builder.Services.AddSingleton<AppShellViewModel>();
			builder.Services.AddSingleton<LoadingViewModel>();
			builder.Services.AddSingleton<LoginViewModel>();
			builder.Services.AddSingleton<RegisterViewModel>();
			builder.Services.AddSingleton<OnboardingViewModel>();
			builder.Services.AddSingleton<ChildListViewModel>();
			builder.Services.AddSingleton<ChildDetailViewModel>();
			builder.Services.AddSingleton<DashboardViewModel>();
			builder.Services.AddSingleton<CategoryListViewModel>();

			builder.Services.AddTransient<AppShell>();
			builder.Services.AddTransient<LoadingPage>();
			builder.Services.AddTransient<LoginPage>();
			builder.Services.AddTransient<RegisterPage>();
			builder.Services.AddTransient<OnboardingPage>();
			builder.Services.AddTransient<ChildListPage>();
			builder.Services.AddTransient<ChildDetailPage>();

			return builder.Build();
        }
    }
}
