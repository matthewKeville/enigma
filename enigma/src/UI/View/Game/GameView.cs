namespace UI.View.Game
{
    using Event;
    using Serilog;
    using Logging;
    using Terminal.Gui.Views;
    using UI.Model;
    using Terminal.Gui.Drawing;
    using ColorHelper;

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
          Width = 40;
          Height = 40;
          SetScheme(new Scheme(){ Normal = new Attribute(StandardColor.Aquamarine,StandardColor.DeepPink)});
          Add(_statusView);
          _logger.Information("Game View Constructed");
          _logger.Information($"{Width},{Height},{X},{Y}");
        }

    }

}
