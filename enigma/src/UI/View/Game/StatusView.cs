namespace UI.View.Game
{
    using Event;
    using Terminal.Gui.Views;
    using Terminal.Gui.ViewBase;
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
        private Timer? _timer;
        private static ILogger _logger = Logger.For<StatusView>();

        public StatusView(AppModel appModel,EventBus eventBus)
        {
            _appModel = appModel;
            _gameModel = appModel.GameModel;
            _eventBus = eventBus;
            _eventBus.Register(this, (args) =>
            {
                if (args is CrosswordLoadedEventArgs)
                {
                    OnPuzzleLoaded((CrosswordLoadedEventArgs)args);
                }
                if (args is CheckChangeEventArgs)
                {
                    OnCheckChange((CheckChangeEventArgs)args);
                }
            });

            // Setup Views

            _titleLabel = new Label();
            _titleLabel.X = 2;
            _titleLabel.Y = 0;
            // _titleLabel.Width = 6;
            _titleLabel.Width = Dim.Fill();

            _elapsedLabel = new Label();
            _elapsedLabel.X = 2;
            _elapsedLabel.Y = 2;
            _elapsedLabel.Width = Dim.Fill();
            // _elapsedLabel.Width = 6;

            _charCheckCountLabel = new Label();
            _charCheckCountLabel.X = 2;
            _charCheckCountLabel.Y = 4;
            _charCheckCountLabel.Width = Dim.Fill();
            // _charCheckCountLabel.Width = 6;

            _wordCheckCountLabel = new Label();
            _wordCheckCountLabel.X = 2;
            _wordCheckCountLabel.Y = 6;
            _wordCheckCountLabel.Width = Dim.Fill();
            // _wordCheckCountLabel.Width = 6;

            _puzzleCheckCountLabel = new Label();
            _puzzleCheckCountLabel.X = 2;
            _puzzleCheckCountLabel.Y = 8;
            _puzzleCheckCountLabel.Width = Dim.Fill();
            // _puzzleCheckCountLabel.Width = 6;
            
            _timer = new Timer( 
              (e) => {
                // Terminal.Gui V2 docs warn against raw dogging UI changes on
                // another thread. If we want to maniupate the UI in the background,
                // wrap the UI actions in Application.Invoke(). See 'Multi-Tasking'
                // https://gui-cs.github.io/Terminal.GuiV2Docs/docs/mainloop.html

                // migration
                /**
                App.Invoke( () => {
                  TimeSpan et = 
                    (DateTime.UtcNow - _gameModel.SessionStartTime) 
                    + _gameModel.PrevElapsed;
                  if (et.Hours > 0) {
                    _elapsedLabel.Text = $"{et.Hours}h {et.Minutes}m {et.Seconds}s";
                  }  else if (et.Minutes > 0 ) {
                    _elapsedLabel.Text = $"{et.Minutes}m {et.Seconds}s";
                  } else {
                    _elapsedLabel.Text = $"{et.Seconds}s";
                  }
                  //migration
                  //SetNeedsDisplay();
                });
                */
                SetNeedsDraw();
              },
              null, TimeSpan.Zero, TimeSpan.FromSeconds(1)
            );
            _titleLabel.Text = _gameModel.Title;
            _charCheckCountLabel.Text = $"⊠   {_gameModel.CharacterCheckCount}";
            _wordCheckCountLabel.Text = $"   {_gameModel.WordCheckCount}";
            _puzzleCheckCountLabel.Text = $"   {_gameModel.PuzzleCheckCount}";


            Add(_titleLabel);
            Add(_elapsedLabel);
            Add(_charCheckCountLabel);
            Add(_wordCheckCountLabel);
            Add(_puzzleCheckCountLabel);

            _logger.Information("Status View Constructed");
            _logger.Information($"{Width},{Height},{X},{Y}");

        }

        private void OnPuzzleLoaded(CrosswordLoadedEventArgs args)
        {
            _gameModel = args.AppModel.GameModel;
        }

        private void OnCheckChange(CheckChangeEventArgs args)
        {
          _charCheckCountLabel.Text = $"⊠   {_gameModel?.CharacterCheckCount ?? -1}";
          _wordCheckCountLabel.Text = $"   {_gameModel?.WordCheckCount ?? -1}";
          _puzzleCheckCountLabel.Text = $"   {_gameModel?.PuzzleCheckCount ?? -1}";
        }


    }

}
