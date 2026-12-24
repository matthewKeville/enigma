namespace UI.View.Game
{
    using Logging;
    using Serilog;
    using Terminal.Gui.Drawing;
    using Terminal.Gui.Views;
    using Terminal.Gui.ViewBase;
    using UI.Model;
    using Enums;
    using Event;
    using static Event.GridModelEvents;
    using System.Drawing;
    using Entity;
    using static Enums.Directions;

    public class ClueTable : FrameView
    {

        private readonly AppModel _appModel;
        public readonly IList<ClueTableRow> _clueTableRows;
        public readonly int VGap = 1;    //Gap Between Rows
        private static ILogger _logger = Logger.For<ClueTable>();
        private EventBus _eventBus;

        public ClueTable(AppModel appModel, Direction direction,EventBus eventBus) {

          _appModel = appModel;
          _eventBus = eventBus;
          _eventBus.Register(this, (args) =>
          {

            //Adjust the viewport to ensure the focused clue is visible
            //TODO Adjust the viewport to ensure Offset is respected

            if ( args is ActiveGridClueModelChanged) {
              var row = _clueTableRows.FirstOrDefault( x => x._clue.IsActiveClue());
              if ( row == null ) {
                return;
              }

              //Is Focused Clue in Viewport?
              ////Scroll Up off by 2 sometimes idk, skips a clue
              if ( !RowInViewport(row))  {
                if  (row.Frame.Y < Viewport.Location.Y) { // ABOVE VIEWPORT 
                  var yf = row.Frame.Y - Viewport.Size.Height;
                  var dy = yf - Viewport.Location.Y;
                  ScrollVertical(dy);
                  _logger.Information($"Scrolling UP ${dy}");
                } else { // BELOW VIEWPORT
                  var yf = row.Frame.Y;
                  var dy = yf - Viewport.Location.Y;
                  ScrollVertical(dy);
                  _logger.Information($"Scrolling Down {dy}");
                }
              } else {
                  _logger.Information($"in viewport");
              }

            }
          });

          //Make the content Area as large as can be
          ContentSizeTracksViewport = false;
          SetContentSize(new Size(Int32.MaxValue,Int32.MaxValue));

          //Build & Add Rows
          _clueTableRows = 
            _appModel.GameModel.GridModel.GridClueModels
            .Where( x => x.Direction == direction)
            .OrderBy( x => x.I)
            .Select( x => new ClueTableRow(x,_eventBus))
          .ToList();
          for ( int i = 0; i < _clueTableRows.Count(); i++ ) {
            var row = _clueTableRows[i];
            row.X = 1;
            row.Y = (VGap+1)*i;
            Add(row);
          }

          SetScheme(new Scheme(){ Normal = new Attribute(StandardColor.Black,StandardColor.Black)});

        }

        private bool RowInViewport(ClueTableRow r) {
            return Viewport.Location.Y < r.Frame.Y && r.Frame.Y < Viewport.Location.Y + Viewport.Size.Height;
        }

        public class ClueTableRow : View {

          public GridClueModel _clue;
          private static ILogger _logger = Logger.For<ClueTableRow>();
          private ClueTableRowPrompt _promptLabel;
          private Label _indexLabel;
          private EventBus _eventBus;

          public ClueTableRow(GridClueModel clue,EventBus eventBus) {


            _eventBus = eventBus;
            _clue = clue;
            _promptLabel = new ClueTableRowPrompt(clue) { X = 3, Y = 0 };
            _indexLabel = new Label () { X = 0, Y = 0, Text = $"{_clue.I} ", Width = Dim.Auto(DimAutoStyle.Text), Height = Dim.Auto(DimAutoStyle.Text) };

            Add(_indexLabel);
            Add(_promptLabel);

            _eventBus.Register(this, (args) =>
            {
              if ( args is ActiveGridClueModelChanged) {
                _promptLabel.Update();
              }
            });

            Height = Dim.Absolute(1);
            Width = Dim.Auto(DimAutoStyle.Content);

            SetScheme(new Scheme() {Normal = new Attribute(StandardColor.SlateGray,StandardColor.Beige)});

          }

          private class ClueTableRowPrompt : Label {

            private GridClueModel _clue;
            public Scheme UnfocusedScheme = new Scheme(){ Normal = new Attribute(StandardColor.SlateGray,StandardColor.Beige)};
            public Scheme FocusedScheme = new Scheme(){ Normal = new Attribute(StandardColor.Green,StandardColor.Beige)};
            public Scheme CrossScheme = new Scheme(){ Normal = new Attribute(StandardColor.Blue,StandardColor.Beige)};

            public ClueTableRowPrompt(GridClueModel clue) {
              _clue = clue;
              Text = clue.Prompt;
              Width = Dim.Auto(DimAutoStyle.Text);
              Height = Dim.Absolute(1);
            }

            public void Update() {
              if (_clue.IsActiveClue()) {
                SetScheme(FocusedScheme);
              } else if (_clue.IsCrossClue()) {
                SetScheme(CrossScheme);
              } else {
                SetScheme(UnfocusedScheme);
              }
            }

          }

        }

    }

}
