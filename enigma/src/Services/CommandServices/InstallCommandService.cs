namespace Services.CommandServices {

using Event;
using UI.View.Game;
using Terminal.Gui;
using Serilog;
using Logging;
using Services.CommandServices.StartService;
using Services.CrosswordInstaller;

public class InstallCommandService {

  private static ILogger _logger = Logger.For<InstallCommandService>();
  private CrosswordInstallerService crosswordInstallerService;

  public InstallCommandService(CrosswordInstallerService crosswordInstallerService) {
    this.crosswordInstallerService = crosswordInstallerService;
  }

  public void InstallFromJsonFile(string[] args) {

    if ( args.Count() < 2 ) {
      throw new BadArgsException("invalid number of arguments");
    }

    String path = args[1];

    if (!File.Exists(path)) {
      throw new BadArgsException($"path {path} does not exist");
    }

    crosswordInstallerService.InstallFromJsonFile(path);
    Application.Shutdown();

  }

}

}
