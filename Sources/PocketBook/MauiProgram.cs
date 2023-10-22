using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using Model;
using PocketBook.Pages;
using PocketBook.ViewModelApp;
using StubLib;
using ViewModelWrapper;
using VMWrapper;

namespace PocketBook;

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
				fonts.AddFont("SF-Compact-Display-Black.otf", "SF Compact Display Black");
				fonts.AddFont("SF-Compact-Display-Bold.otf", "SF Compact Display Bold");
				fonts.AddFont("SF-Compact-Display-Heavy.otf", "SF Compact Display Heavy");
				fonts.AddFont("SF-Compact-Display-Semibold.otf", "SF Compact Display Semibold");
				fonts.AddFont("SF-Compact-Text-Black.otf", "SF Compact Text Black");
				fonts.AddFont("SF-Compact-Text-Bold.otf", "SF Compact Text Bold");
				fonts.AddFont("SF-Compact-Text-Heavy.otf", "SF Compact Text Heavy");
				fonts.AddFont("SF-Compact-Text-Semibold.otf", "SF Compact Text Semibold");
				fonts.AddFont("SF-Pro-Display-Black.otf", "SF Pro Display Black");
				fonts.AddFont("SF-Pro-Display-Bold.otf", "SF Pro Display Bold");
				fonts.AddFont("SF-Pro-Display-Heavy.otf", "SF Pro Display Heavy");
				fonts.AddFont("SF-Pro-Display-Semibold.otf", "SF Pro Display Semibold");
				fonts.AddFont("SF-Pro-Text-Black.otf", "SF Pro Text Black");
				fonts.AddFont("SF-Pro-Text-Bold.otf", "SF Pro Text Bold");
				fonts.AddFont("SF-Pro-Text-Heavy.otf", "SF Pro Text Heavy");
				fonts.AddFont("SF-Pro-Text-Semibold.otf", "SF Pro Text Semibold");

			});

		builder.Services.AddSingleton<NavigatorVM>();
        builder.Services.AddSingleton<MyLibraryPage>();
		builder.Services.AddScoped<ILibraryManager, LibraryStub>();
        builder.Services.AddScoped<IUserLibraryManager, UserLibraryStub>();
        //builder.Services.AddSingleton<stub>
        builder.Services.AddSingleton<Manager>();
        builder.Services.AddSingleton<ManagerVM>(provider =>
        {
            // Utilisez le fournisseur (provider) pour résoudre la dépendance de Manager.
            var manager = provider.GetRequiredService<Manager>();

            // Créez une instance de ManagerVM en passant la dépendance Manager.
            return new ManagerVM(manager);
        });
        //builder.Services.AddSingleton<BooksPageVM>();
        //builder.Services.AddSingleton<BooksPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}

