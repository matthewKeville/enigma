namespace UI.View.Game
{
    using Event;
    using Serilog;
    using Logging;
    using Terminal.Gui.Views;
    using UI.Model;
    using Terminal.Gui.Drawing;
    using Enums;
    using Terminal.Gui.ViewBase;
    using Terminal.Gui.Input;
    using static Enums.Directions;

    public abstract class AbstractGameView : FrameView {
      public abstract bool IsDebug();
    }

    public class GameView : AbstractGameView {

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
          _logger.Information("Game View Constructed");
          _logger.Information($"{Width},{Height},{X},{Y}");
        }

        public override bool IsDebug() {
          return false;
        } 


    }

    public class DebugGameView : AbstractGameView {

        private EventBus _eventBus;
        private AppModel _appModel;
        private StatusView _statusView;
        private static ILogger _logger = Logger.For<GameView>();
        private int _subviewIndex = 0;

        public DebugGameView(AppModel appModel, EventBus eventBus,StatusView statusView)
        {
          _appModel = appModel;
          _statusView = statusView;
          _eventBus = eventBus;

          Title = $" DBG : {appModel.GameModel.Title}";
          Width = Dim.Fill();
          Height = Dim.Fill();
          SetScheme(new Scheme(){ Normal = new Attribute(StandardColor.Aquamarine,StandardColor.DeepPink)});
          SetUpSubviews();


            _logger.Information("Debug GameView Constructed");
            _logger.Information($"Frame {Width},{Height},{X},{Y}");
            _logger.Information($"Viewport {Viewport.Width},{Viewport.Height},{Viewport.X},{Viewport.Y}");
            _logger.Information($"Content Size {GetContentSize()}");
        }

        protected override bool OnKeyDown(Key key) {
          if (key == Key.Tab) {
            _subviewIndex = (_subviewIndex + 1) % SubViews.Count;
            SetActiveSubview();
            _logger.Information("cycled debug subview");
          }
          return false;
        }

        public override bool IsDebug() {
          return true;
        } 

        private void SetUpSubviews() {
          ClueTable ctable = new (_appModel,Direction.Across,_eventBus);
          ctable.Width = Dim.Percent(50);
          ctable.Height = Dim.Percent(50);
          CluesSingleView csv = new CluesSingleView(_appModel,_eventBus) { Width = Dim.Percent(100), Height = Dim.Percent(100) };
          Add(_statusView);
          Add(ctable);
          Add(csv);
          _subviewIndex = SubViews.Count;
          SetActiveSubview();
        }

        private void SetActiveSubview() {
          for ( int i = 0; i < SubViews.Count; i++ ) {
            if ( i == _subviewIndex ) {
              SubViews.ElementAt(i).Visible = true;
            } else {
              SubViews.ElementAt(i).Visible = false;
            }
          }
          _logger.Information("Debug GameView after SetActiveSubview");
          _logger.Information($"Frame {Width},{Height},{X},{Y}");
          _logger.Information($"Viewport {Viewport.Width},{Viewport.Height},{Viewport.X},{Viewport.Y}");
          _logger.Information($"Content Size {GetContentSize()}");
        }


    }


}
