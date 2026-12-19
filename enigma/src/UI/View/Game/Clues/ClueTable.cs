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

    public class ClueTable : FrameView
    {
        public class ClueTableRow : View {

          private GridClueModel _clue;
          private static ILogger _logger = Logger.For<ClueTableRow>();
          private ClueTableRowPrompt _promptLabel;
          private Label _indexLabel;
          private EventBus _eventBus;

          public ClueTableRow(GridClueModel clue,EventBus eventBus) {
            _eventBus = eventBus;
            Height = 1;
            Width = Dim.Fill();
            _clue = clue;
            _promptLabel = new ClueTableRowPrompt(clue) { X = 3, Y = 0 };
            string labelText = clue.Direction == Direction.Across ? $"{clue.X}" : $"{clue.Y}";
            _indexLabel = new Label () { X = 0, Y = 0, Text = labelText, Width = Dim.Auto(DimAutoStyle.Text), Height = Dim.Auto(DimAutoStyle.Text) };
            Add(_indexLabel);
            Add(_promptLabel);
            _eventBus.Register(this, (args) =>
            {
              // if ( args is FocusClueChangeEventArgs) {
              // }
            });
          }
    
          public class ClueTableRowPrompt : Label {

            private GridClueModel _clue;
            private EventBus _eventBus;
            public Scheme UnfocusedScheme = new Scheme(){ Normal = new Attribute(StandardColor.SlateGray,StandardColor.Beige)};
            public Scheme FocusedScheme = new Scheme(){ Normal = new Attribute(StandardColor.Black,StandardColor.Beige)};
            public Scheme CrossScheme = new Scheme(){ Normal = new Attribute(StandardColor.SlateGray,StandardColor.Beige)};

            public ClueTableRowPrompt(GridClueModel clue) {
              _clue = clue;
              Text = clue.Prompt;
              Width = Dim.Auto(DimAutoStyle.Text);
              Height = Dim.Auto(DimAutoStyle.Text);
            }

            public void UpdateViewStyle() {
              //if _clue.
            }

          }

        }

        private readonly IList<GridClueModel> _clues;
        private readonly IList<ClueTableRow> _clueTableRows;
        private static ILogger _logger = Logger.For<ClueTable>();
        private EventBus _eventBus;
        private Scheme _baseSheme = new Scheme(){ Normal = new Attribute(StandardColor.Gray,StandardColor.Beige)};

        public ClueTable(IList<GridClueModel> clues, int contextRows, int offsetRadius,Direction direction,EventBus eventBus) {

          SetScheme(_baseSheme);

          //goal is for this to be resizable, height and width
          //minimum height = 5 1 padding, clue a, space, clue b padding, want to ensure odd heights only
          //minimum width  = 3 idk not that important

          _eventBus = eventBus;
          _clues = clues.Where( x => x.Direction == direction).OrderBy( x => x.I).ToList();
          _clueTableRows = _clues.Select( x => new ClueTableRow(x,_eventBus)).ToList();
          for ( int i = 0; i < _clueTableRows.Count(); i++ ) {
            var row = _clueTableRows[i];
            row.X = 1;
            row.Y = 2*i + 1;
            Add(row);
          }
          Add(new View { X = 1, Y = _clueTableRows.Count()*2 + 1, Height = 1, Width = 1}); //bottom Spacer/Margin
          Title = "Clues View";
          _logger.Information("Clue Table View Constructed");
          _logger.Information($"{Width},{Height},{X},{Y}");

        }

    }

}
