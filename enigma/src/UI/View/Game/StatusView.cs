namespace UI.View.Game
{
    using Event;
    using Terminal.Gui.Views;
    using Terminal.Gui.ViewBase;
    using Terminal.Gui.Drawing;
    using UI.Model;
    using Serilog;
    using Logging;
    using static Event.GridModelEvents;

    public class StatusView : FrameView
    {
        private EventBus _eventBus;
        private AppModel _appModel;
        private GameModel _gameModel;
        private TimerView _timerView;
        private Label _charCheckCountLabel;
        private Label _wordCheckCountLabel;
        private Label _puzzleCheckCountLabel;

        private static ILogger _logger = Logger.For<StatusView>();

        public StatusView(AppModel appModel,EventBus eventBus, TimerView timerView)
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

            Width = Dim.Auto(DimAutoStyle.Content);
            Height = Dim.Auto(DimAutoStyle.Content);

            // Setup Views
            SetScheme(new Scheme(){ Normal = new Attribute(StandardColor.SandyBrown,StandardColor.Navy)});

            _charCheckCountLabel = new Label() { Text = $"⊠   {_gameModel.CharacterCheckCount}", X = 2, Y = 1, Width = Dim.Auto(DimAutoStyle.Text), Height = Dim.Auto(DimAutoStyle.Text) };
            _wordCheckCountLabel = new Label() { Text = $"   {_gameModel.WordCheckCount}", X = 2, Y = 3, Width = Dim.Auto(DimAutoStyle.Text), Height = Dim.Auto(DimAutoStyle.Text) };
            _puzzleCheckCountLabel = new Label() { Text = $"   {_gameModel.PuzzleCheckCount} ", X = 2, Y = 5, Width = Dim.Auto(DimAutoStyle.Text), Height = Dim.Auto(DimAutoStyle.Text) };
            _timerView = timerView;
            _timerView.X = 2;
            _timerView.Y = 7;
            var oneCellVSpacer = new View { X = 2, Y = 8, Height = 1, Width = 1 };

            Add(_timerView,_charCheckCountLabel,_wordCheckCountLabel,_puzzleCheckCountLabel,oneCellVSpacer);

            _logger.Information("Status View Constructed");
            _logger.Information($"Frame {Width},{Height},{X},{Y}");
            _logger.Information($"Viewport {Viewport.Width},{Viewport.Height},{Viewport.X},{Viewport.Y}");
            _logger.Information($"Content Size {GetContentSize()}");


        }
        

        private void OnCheckChange(CheckChangeEventArgs args)
        {
          _charCheckCountLabel.Text = $"⊠   {_gameModel?.CharacterCheckCount ?? -1}";
          _wordCheckCountLabel.Text = $"   {_gameModel?.WordCheckCount ?? -1}";
          _puzzleCheckCountLabel.Text = $"   {_gameModel?.PuzzleCheckCount ?? -1}";
        }



    }

      public class TimerView : Label { 
        private GameModel _gameModel;
        private Timer? _timer;
        private static ILogger _logger = Logger.For<TimerView>();
        public TimerView(AppModel appModel) {
          _gameModel = appModel.GameModel;
          Width = Dim.Auto(DimAutoStyle.Text);
          Height = Dim.Auto(DimAutoStyle.Text);
          Initialized += (_,_) => {
            OnInitialized();
          };
          _logger.Information("in cons");
        }

        private void OnInitialized() {

          _logger.Information("in OnInit");
          _logger.Information($"{App == null}");
          _timer = new Timer( 
            (e) => {

              App.Invoke( () => {

                TimeSpan et = 
                  DateTime.UtcNow - _gameModel.SessionStartTime + _gameModel.PrevElapsed;

                //could condense this into one function 
                
                              //HHh
                var hoursStr = "00h";
                if (et.Hours > 0) {
                }  else if (et.Minutes > 0 ) {
                  hoursStr = et.Hours > 9 ? $"{et.Hours}h" : $" {et.Hours}h";
                } 
                              //MMm
                var minsStr = "00m";
                if (et.Minutes > 0) {
                  minsStr = et.Minutes > 9 ? $"{et.Minutes}m" : $" {et.Minutes}m";
                } 

                              //MMm
                var secsStr = "00s";
                if (et.Seconds > 0) {
                  secsStr = et.Seconds > 9 ? $"{et.Seconds}s" : $" {et.Seconds}s";
                } 

                Text = $"    {hoursStr} {minsStr} {secsStr} ";
                SetNeedsDraw();

              });
            },
            null, TimeSpan.Zero, TimeSpan.FromSeconds(1)
          );
        }

      }

}
