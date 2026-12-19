namespace UI.View.Game
{
    using Event;
    using Serilog;
    using Logging;
    using Terminal.Gui.Views;
    using UI.Model;
    using Terminal.Gui.Drawing;
    using ColorHelper;
    using Terminal.Gui.ViewBase;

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
          Title = $"{appModel.GameModel.Title}";
          Width = 80;
          Height = 80;
          SetScheme(new Scheme(){ Normal = new Attribute(StandardColor.Aquamarine,StandardColor.DeepPink)});
          Add(_statusView);
          ClueTable ctable = new ClueTable(_appModel.GameModel.GridModel.GridClueModels,10,4);
          ctable.X = 40;
          ctable.Width = 40;
          ctable.Height = 40;
          Add(ctable);
          _logger.Information("Game View Constructed");
          _logger.Information($"{Width},{Height},{X},{Y}");
        }

    }

}
