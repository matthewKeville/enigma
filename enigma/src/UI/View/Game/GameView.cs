namespace UI.View.Game
{
    using Event;
    using Serilog;
    using Logging;
    using Terminal.Gui.Views;
    using UI.Model;

    public class GameView : FrameView {

        private EventBus _eventBus;
        private AppModel _appModel;
        private StatusView _statusView;
        private static ILogger _logger = Logger.For<GameView>();

        public GameView(AppModel appModel, EventBus eventBus,StatusView statusView)
        {
          _appModel = appModel;
          _statusView = statusView;
          _eventBus = eventBus;
          Title = "Hello Hello";
          Width = 50;
          Height = 50;
          Add(new Label { Text = "blah blah", X = 2, Y = 2 });
          Add(_statusView);
          _logger.Information("Game View Constructed");
          _logger.Information($"{Width},{Height},{X},{Y}");
        }

    }

}
