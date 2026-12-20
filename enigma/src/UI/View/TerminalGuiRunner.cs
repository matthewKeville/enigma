namespace UI.View
{
    using Event;
    using UI.Model;
    using UI.View.Game;
    using Serilog;
    using Logging;
    using Terminal.Gui.Views;
    using Terminal.Gui.Input;
    using Terminal.Gui.ViewBase;
    using static Event.ApplicationEvents;

    public class TerminalGuiRunner : Runnable
    {

        private EventBus _eventBus;
        private AbstractGameView _gameView;
        private AppModel _appModel;
        private static ILogger _logger = Logger.For<TerminalGuiRunner>();
        public delegate void WireInputFunction(Key key);
        public WireInputFunction wireInputFunction;
          

        public TerminalGuiRunner(AppModel appModel, EventBus eventBus,AbstractGameView gameView)
        {

            //Projection & Command

            _appModel = appModel;
            _eventBus = eventBus;
            _eventBus = eventBus;
            _eventBus.Register(this, (args) =>
            {
              if ( args is RequestedEnd) {
                RequestStop();
              }
            });

            //View

            _gameView = gameView;
            Add(_gameView);
            Width = Dim.Percent(100);
            Height = Dim.Percent(100);
            _logger.Information("Terminal Gui View Constructed");
            _logger.Information($"{Width},{Height},{X},{Y}");

        }

        protected override bool OnKeyDown(Key key)
        {

          if ( _gameView.IsDebug() && key == Key.Tab ) {
            return false;
          }

          if (wireInputFunction == null) {
            throw new Exception("Wire input function missing");
          }
            wireInputFunction(key);
            return true;
        }


    }

}
