using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Logging;
using Event;
using UI.View.Game;
using UI.KeyMapping;
using Settings.Theme;
using Services.CrosswordService;
using Services.CommandServices;
using Services.CrosswordInstaller;
using Settings.App;
using Settings.User;
using UI.View;
using UI.Model;
using UI.Controller;

public class Startup() {

  public static void AddServices(IServiceCollection services,bool debug) {

    services.AddSingleton<DatabaseContext, DatabaseContext>();

    services.AddSingleton<ListCommandService, ListCommandService>();
    services.AddSingleton<StartCommandService, StartCommandService>();
    services.AddSingleton<InstallCommandService, InstallCommandService>();
    services.AddSingleton<CrosswordInstallerService, CrosswordInstallerService>();
    services.AddSingleton<CrosswordService, CrosswordService>();

    services.AddSingleton<EventBus, EventBus>();
    services.AddSingleton<KeyMaps, KeyMaps>();
    services.AddSingleton<Theme, Theme>();
    services.AddSingleton<AppSettings,AppSettings>();
    services.AddSingleton<UserSettings,UserSettings>();
    services.AddSingleton<Settings.Settings, Settings.Settings>();

    services.AddSingleton<AppModel,AppModel>();

    services.AddSingleton<TerminalGuiRunner, TerminalGuiRunner>();

    if ( debug ) {
      services.AddSingleton<AbstractGameView, DebugGameView>();
    } else {
      services.AddSingleton<AbstractGameView, GameView>();
    }

    services.AddSingleton<StatusView, StatusView>();
    services.AddSingleton<TimerView, TimerView>();

    services.AddSingleton<AppController, AppController>();

    // services.AddSingleton<GridView, GridView>();
    // services.AddSingleton<KeyBindsView, KeyBindsView>();
    // services.AddSingleton<CluesView, CluesView>();
    // services.AddSingleton<CluesSingleView, CluesSingleView>();
    // services.AddSingleton<CluesSplitView, CluesSplitView>();

  }

  public static void AddTerminalGuiApplicationService(IServiceCollection services) {
    var app = Terminal.Gui.App.Application.Create();
    app.Init();
    services.AddSingleton<Terminal.Gui.App.IApplication>(app);
  }

  public static void AddConfigs(IConfigurationBuilder builder) {
    builder.AddJsonFile("appsettings.json");
    builder.AddEnvironmentVariables();
  }

  public static void UpdateOrCreateDB(DatabaseContext dbContext) {
    dbContext.Database.Migrate();
  }

  public static void AddStreamTee() {
    var originalOut = Console.Out;
    var originalErr = Console.Error;
    Console.SetOut(new TeeTextWriter(originalOut, Logger.For<Object>(), TeeTextWriter.StreamType.OUT));
    Console.SetError(new TeeTextWriter(originalErr, Logger.For<Object>(), TeeTextWriter.StreamType.ERR));
  }

}
