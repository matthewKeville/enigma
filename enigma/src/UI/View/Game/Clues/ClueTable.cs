namespace UI.View.Game
{
    using Logging;
    using Serilog;
    using Terminal.Gui.Drawing;
    using Terminal.Gui.Views;
    using UI.Model;

    public class ClueTable : FrameView
    {

        // Clue 1
        // ---  Context Boundary ---
        // Clue 2
        // Clue 3
        // Clue 4
        // Clue 5
        // ---  Offset Boundary ---
        // Clue 6
        // Clue 7
        // ---  Offset Boundary ---
        // Clue 8
        // Clue 9
        // Clue 10
        // Clue 11
        // ---  Context Boundary ---
        // Clue 12

        
        private int _contextRows = 10; //how many clues to show at a time
        public int ContextRows {
          get => _contextRows;
          set {
            EnsureInvariants(value,_offsetRadius);
            _contextRows = value;
          }
        }

        public int _offsetRadius = 4;   //the radius to trigger ContextRows refresh
        public int OffsetRadius {
          get => _offsetRadius;
          set {
            EnsureInvariants(_contextRows,value);
            _offsetRadius = value;
          }
        }

        private readonly IList<GridClueModel> _clues;
        private readonly IList<ClueTableRowLabel> _clueTableRowLabels;
        private IList<ClueTableRowLabel> _clueTableRowLabelsContext;
        private int _contextTop;
        private int _contextBottom;
        private static ILogger _logger = Logger.For<ClueTable>();

        /* 
         * Invariant 1 : ContextRows : ContextRows <= clues.Size() 
         * Invariant 2: OffsetRadius  : OffsetRadius < (ContextRows / 2)
         */
        public ClueTable(IList<GridClueModel> clues, int contextRows, int offsetRadius) {
          _clues = clues;
          _clueTableRowLabels = 
            _clues.Select( x => new ClueTableRowLabel(x))
                  .ToList();
          EnsureInvariants(contextRows,offsetRadius);
          _contextRows = contextRows;
          _offsetRadius = offsetRadius;
          _contextTop = 0;
          _contextBottom = contextRows-1;

          _clueTableRowLabelsContext = _clueTableRowLabels
            .Skip(_contextTop)
            .Take(_contextRows)
            .ToList();

          for ( int i = _contextTop; i <= _contextBottom; i++ ) {
            var crl = _clueTableRowLabels[i];
            crl.X = 0;
            crl.Y = i;
            crl.Width = 40;
            crl.Height = 1;
            crl.Visible = true;
            Add(crl);
            _logger.Information("Clue Table Row Added");
            _logger.Information($"{crl.Width},{crl.Height},{crl.X},{crl.Y}");
          }

          Title = "Clues View";
          SetScheme(new Scheme(){ Normal = new Attribute(StandardColor.DarkSlateGrey,StandardColor.Beige)});
          _logger.Information("Clue Table View Constructed");
          _logger.Information($"{Width},{Height},{X},{Y}");


        }

        private void EnsureInvariants(int contextRows, int offsetRadius) {
          //pre 1
          if ( contextRows > _clues.Count ) {
            throw new Exception("Change Me Later");
          }
          //pre 2
          if ( offsetRadius >= (ContextRows / 2) ) {
            throw new Exception("Change Me Later");
          }
        } 

        public class ClueTableRowLabel : Label {
          private static ILogger _logger = Logger.For<ClueTableRowLabel>();
          public bool IsActiveClue  {get;  set;} = false;
          public bool IsCrossClue   {get;  set;} = false;
          public GridClueModel Clue { get; init; }
          public ClueTableRowLabel(GridClueModel clue) {
            Clue  = clue;
            Text = clue.Prompt;
            Visible = false;
            _logger.Information("Clue Table Row Constructed");
            _logger.Information($"{Width},{Height},{X},{Y}");
          }
        }

    }

}
