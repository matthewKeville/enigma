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

    public class CluesSingleView : FrameView
    {

        private readonly AppModel _appModel;
        private static ILogger _logger = Logger.For<CluesSingleView>();
        private EventBus _eventBus;
        private ClueTable AcrossClueTable;
        private ClueTable DownClueTable;

        public CluesSingleView(AppModel appModel, EventBus eventBus) {

          Width = Dim.Fill();
          Height = Dim.Fill();

          _appModel = appModel;
          _eventBus = eventBus;

          AcrossClueTable = new ClueTable(appModel,Direction.Across,eventBus) { Width = Dim.Percent(100), Height = Dim.Percent(100) , Title = "Across" };
          DownClueTable = new ClueTable(appModel,Direction.Down,eventBus) { Width = Dim.Percent(100), Height = Dim.Percent(100), Visible = false , Title = "Down" };
          Add(AcrossClueTable);
          Add(DownClueTable);

          _eventBus.Register(this, (args) => {
            if ( args is ActiveDirectionChanged ) {
              AcrossClueTable.Visible = !AcrossClueTable.Visible;
              DownClueTable.Visible = !DownClueTable.Visible;
            }
          });


        }

    }
}
