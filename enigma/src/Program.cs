using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Services.CommandServices;
using Microsoft.Extensions.Configuration;
using Logging;
using Serilog;
using Exceptions;

IHost host;
ILogger _logger = Logger.For<object>();

try {
  Startup.AddStreamTee();
  HostApplicationBuilder builder = Host.CreateEmptyApplicationBuilder(new HostApplicationBuilderSettings());
  IServiceCollection services = builder.Services;
  IConfigurationBuilder config = builder.Configuration;
  Startup.AddServices(services,true);
  Startup.AddConfigs(config);
  Startup.AddTerminalGuiApplicationService(services);
  host = builder.Build();
  DatabaseContext dbContext = host.Services.GetRequiredService<DatabaseContext>();
  Startup.UpdateOrCreateDB(dbContext);
  host.Start();

  try {

    if ( args.Length == 0 ) {
      Console.Error.WriteLine("invalid arguments");
      Console.Error.WriteLine($"see help for available commands");
      return;
    }

    switch ( args[0] ) {

      case "list":
        host.Services.GetRequiredService<ListCommandService>().List(args);
        break;
      case "help":
        HelpCommandService.Help();
        break;
      case "start":
        host.Services.GetRequiredService<StartCommandService>().Start(args);
        break;
      case "install":
        host.Services.GetRequiredService<InstallCommandService>().InstallFromJsonFile(args);
        break;
      default:
        Console.Error.WriteLine($"unknown command {args[0]}");
        Console.WriteLine($"see help for available commands");
        break;
    }

  } catch (CommandServiceException ex) {

    if ( ex is BadArgsException ) {
      Console.Error.WriteLine("invalid arguments\n" + ex.Message);
    } else {
      Console.Error.WriteLine("command failed\n" + ex.Message);
    }

  } catch (EnigmaException ex) {
    Console.Error.WriteLine("enigma error, see logs");
    _logger.Error(ex.ToString());

  } catch (Exception ex) {
    Console.Error.WriteLine("unexpected error, see logs");
    _logger.Error(ex.ToString());

  }
} catch (EnigmaException ex) {
  Console.Error.WriteLine("enigma startup error, see logs");
  _logger.Error(ex.ToString());
} catch (Exception ex) {
  Console.Error.WriteLine("unexpected startup error, see logs");
  _logger.Error(ex.ToString());
}


