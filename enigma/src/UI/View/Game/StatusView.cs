namespace UI.View.Game
{
    using Event;
    using Terminal.Gui.Views;
    using Terminal.Gui.ViewBase;
    using Terminal.Gui.Drawing;
    using UI.Model;
    using static Event.Events;
    using Serilog;
    using Logging;

    public class StatusView : View
    {
        private EventBus _eventBus;
        private AppModel _appModel;
        private GameModel _gameModel;
        private Label _titleLabel;
        private Label _elapsedLabel;
        private Label _charCheckCountLabel;
        private Label _wordCheckCountLabel;
        private Label _puzzleCheckCountLabel;
        private Label _modeLabel;
        private Timer? _timer;
        private static ILogger _logger = Logger.For<StatusView>();

        public StatusView(AppModel appModel,EventBus eventBus)
        {

            // UI Flow / Command

            _appModel = appModel;
            _gameModel = appModel.GameModel;
            _eventBus = eventBus;
            _eventBus.Register(this, (args) =>
            {
                if (args is CheckChangeEventArgs)
                {
                    OnCheckChange((CheckChangeEventArgs)args);
                }
            });

            Width = Dim.Fill();
            Height = Dim.Fill();

            // Setup Views
            SetScheme(new Scheme(){ Normal = new Attribute(StandardColor.SandyBrown,StandardColor.Navy)});

            _titleLabel = new Label() { Text = _gameModel.Title, X = 2, Y = 0, Width = Dim.Fill() };
            _elapsedLabel = new Label() { X = 2, Y = 2 , Width = Dim.Fill() };
            _charCheckCountLabel = new Label() { Text = $"⊠   {_gameModel.CharacterCheckCount}", X = 2, Y = 4, Width = Dim.Fill() };
            _wordCheckCountLabel = new Label() { Text = $"   {_gameModel.WordCheckCount}", X = 2, Y = 6, Width = Dim.Fill() };
            _puzzleCheckCountLabel = new Label() { Text = $"   {_gameModel.PuzzleCheckCount} ", X = 2, Y = 8, Width = Dim.Fill() };
            _modeLabel = new Label() { Text = _appModel.IsInsertMode ? "INS" : "NRM", X = 2, Y = 10, Width = Dim.Fill() };

            Add(_titleLabel,_elapsedLabel,_charCheckCountLabel,_wordCheckCountLabel,_puzzleCheckCountLabel,_modeLabel);

            _logger.Information("Status View Constructed");
            _logger.Information($"{Width},{Height},{X},{Y}");

            Initialized += (idk1,idk2) => {
              OnInitialized();
            };

        }
        
        private void OnInitialized() {
          _timer = new Timer( 
            (e) => {
              // Terminal.Gui V2 docs warn against raw dogging UI changes on
              // another thread. If we want to maniupate the UI in the background,
              // wrap the UI actions in Application.Invoke(). See 'Multi-Tasking'
              // https://gui-cs.github.io/Terminal.GuiV2Docs/docs/mainloop.html
              App.Invoke( () => {

                // clock rendering
                TimeSpan et = 
                  DateTime.UtcNow - _gameModel.SessionStartTime + _gameModel.PrevElapsed;
                if (et.Hours > 0) {
                  _elapsedLabel.Text = $"{et.Hours}h {et.Minutes}m {et.Seconds}s";
                }  else if (et.Minutes > 0 ) {
                  _elapsedLabel.Text = $"{et.Minutes}m {et.Seconds}s";
                } else {
                  _elapsedLabel.Text = $"{et.Seconds}s";
                }

                // mode hack for proof of concept, should be mode change event
                _modeLabel.Text = _appModel.IsInsertMode ? "INS" : "NRM";

                SetNeedsDraw();
                _logger.Information("status view requested redraw");
              });
            },
            null, TimeSpan.Zero, TimeSpan.FromSeconds(1)
          );
        }

        private void OnCheckChange(CheckChangeEventArgs args)
        {
          _charCheckCountLabel.Text = $"⊠   {_gameModel?.CharacterCheckCount ?? -1}";
          _wordCheckCountLabel.Text = $"   {_gameModel?.WordCheckCount ?? -1}";
          _puzzleCheckCountLabel.Text = $"   {_gameModel?.PuzzleCheckCount ?? -1}";
        }


    }

}
