
namespace Services.CommandServices {

using Event;
using Terminal.Gui.App;
using Serilog;
using Logging;
using Services.CommandServices.StartService;
using Services.CrosswordService;
using UI.View;
using Microsoft.Extensions.DependencyInjection;
using Terminal.Gui.Input;
using UI.Controller;

    public class StartCommandService {

  private EventBus eventBus;
  private CrosswordService crosswordService;
  private IApplication app;
  private UI.Model.AppModel _appModel;
  private static ILogger _logger = Logger.For<StartCommandService>();
  private IServiceProvider _serviceProvider;

  public StartCommandService(IServiceProvider serviceProvider, IApplication app, EventBus eventBus,CrosswordService crosswordService,UI.Model.AppModel appModel) {
    this.eventBus = eventBus;
    this.crosswordService = crosswordService;
    this.app = app;
    this._appModel = appModel;
    this._serviceProvider = serviceProvider;
  }

  /// <summary>
  /// start the crossword with a given ID
  /// </summary>
  /// <exception cref="BadArgsException"></exception>
  /// <exception cref="CrosswordNotFoundException"></exception>
  public void Start(string[] args) {

    if ( args.Count() < 2 ) {
      throw new BadArgsException("invalid number of arguments");
    }

    int crosswordId = -1;

    try {
      crosswordId = Int32.Parse(args[1]);
    } catch (Exception exception) {
      _logger.Error(exception.ToString());
      throw new BadArgsException($"invalid argument '{args[1]}', for crosswordId",exception);
    }

    if (!crosswordService.CrosswordExists(crosswordId)) {
      throw new CrosswordNotFoundException($"crossword {crosswordId} does not exist");
    }

    var ctr = _serviceProvider.GetRequiredService<AppController>();
    ctr.Load(crosswordId);
    var tgr = _serviceProvider.GetRequiredService<TerminalGuiRunner>();
    tgr.wireInputFunction = (Key key) => {
      ctr.OnKeyDown(key);
    };
    app.Run(_serviceProvider.GetRequiredService<TerminalGuiRunner>());
    app.RequestStop();
    app.Dispose();

  }

}

}
