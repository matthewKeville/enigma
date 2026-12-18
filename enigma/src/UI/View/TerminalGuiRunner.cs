namespace UI.View
{
    using Event;
    using UI.KeyMapping;
    using UI.Model;
    using UI.View.Game;
    using UI.KeyMapping;
    using Serilog;
    using Logging;
    using Terminal.Gui.Views;
    using Terminal.Gui.Input;
    using Terminal.Gui.ViewBase;

    public class TerminalGuiRunner : Runnable
    {

        private EventBus _eventBus;
        private GameView _gameView;
        private AppModel _appModel;
        private static ILogger _logger = Logger.For<TerminalGuiRunner>();

        private KeySequenceInterpreter _insertKeySequenceInterpreter;
        private KeySequenceInterpreter _normalKeySequenceInterpreter;

        public TerminalGuiRunner(AppModel appModel, EventBus eventBus,KeyMaps keyMaps, GameView gameView)
        {
            _appModel = appModel;
            _normalKeySequenceInterpreter = new KeySequenceInterpreter(
                keyMaps.NormalKeyMaps.SelectMany( km => km.Bindings ).ToList());
            _insertKeySequenceInterpreter = new KeySequenceInterpreter(
                keyMaps.InsertKeyMaps.SelectMany( km => km.Bindings ).ToList());
            Add(_gameView);
            Width = Dim.Percent(100);
            Height = Dim.Percent(100);
            _logger.Information("Terminal Gui View Constructed");
            _logger.Information($"{Width},{Height},{X},{Y}");
        }

        protected override bool OnKeyDown(Key key)
        {

            // failsafe
            if ( key == Key.F9 ) {
              App.RequestStop();
            }

            (bool partialMatch, UICommand? command) = _appModel.IsInsertMode ?
              _insertKeySequenceInterpreter.ProcessKey(key) :
              _normalKeySequenceInterpreter.ProcessKey(key);

            if (command != null) {
              _appModel.ProcessUICommand(command);
            }

            return true;

        }


    }

}
