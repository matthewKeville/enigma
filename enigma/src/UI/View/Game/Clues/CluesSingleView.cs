// namespace UI.View.Game
// {
//
//     using System.Data;
//     using Enums;
//     using Event;
//     using Terminal.Gui;
//     using Terminal.Gui.ViewBase;
//     using Terminal.Gui.Views;
//     using Settings.Theme;
//     using System.Drawing;
//     using UI.Model;
//     using static Event.Events;
//
//     public class CluesSingleView : View
//     {
//         private DatabaseContext _dbContext;
//         private EventBus _eventBus;
//         private Theme _theme;
//         private Label _tableLabel;
//
//         //private TableView _activeTableView;
//         //private TableView _inactiveTableView;
//
//         private AppModel _appModel;
//         private GameModel _gameModel;
//
//         public CluesSingleView(AppModel appModel, EventBus eventBus,Theme theme)
//         {
//             _appModel = appModel;
//             _gameModel = appModel.GameModel;
//             _eventBus = eventBus;
//             _eventBus.Register(this, (args) =>
//             {
//
//                 if (args is FocusClueChangeEventArgs)
//                 {
//                     //OnFocusClueChange();
//                 }
//                 if (args is OrientationChangeEventArgs)
//                 {
//                     //OnOrientationChange();
//                 }
//
//             });
//             _theme = theme;
//
//
//             _tableLabel = new() { X = 1, Y = 1, Width = Dim.Fill(), Text = "Across" };
//             //_activeTableView = _acrossTableView;
//
//             Add(_tableLabel);
//         }
//
//         // private void MigrationUpdateTableContent()
//         // {
//         //
//         //     if (_gameModel == null) {
//         //       return;
//         //     }
//         //
//         //     //IEnumerable<Word> words = _dbContext.Words.Where(w => w.CrosswordId == _crosswordId);
//         //     List<GridClueModel> clues = _gameModel.GridModel.GridClueModels;
//         //
//         //     String clueTrailString = "...";
//         //     int clueCutoff = size.Width
//         //       - (_acrossTableView.MinCellWidth + 3);/* guess on future TableView 2nd column size */
//         //     clueCutoff = Math.Max(0,clueCutoff);
//         //
//         //
//         //     var adt = new DataTable();
//         //     adt.Columns.Add("ordinal");
//         //     adt.Columns.Add("clue");
//         //
//         //     List<GridClueModel> across = clues.Where(w => w.Direction == Direction.Across).ToList();
//         //     across.ForEach( across =>
//         //     {
//         //         String clueText = clueCutoff < across.Prompt.Count() 
//         //           ? across.Prompt.Substring(0,Math.Max(0,clueCutoff-clueTrailString.Count())) + clueTrailString
//         //           : across.Prompt;
//         //
//         //         adt.Rows.Add(new object[] { across.I, clueText });
//         //     });
//         //
//         //
//         //     var ddt = new DataTable();
//         //     ddt.Columns.Add("ordinal");
//         //     ddt.Columns.Add("clue");
//         //
//         //     List<GridClueModel> down = clues.Where(w => w.Direction == Direction.Down).ToList();
//         //     down.ForEach(down =>
//         //     {
//         //         String clueText = clueCutoff < down.Prompt.Count() 
//         //           ? down.Prompt.Substring(0,Math.Max(0,clueCutoff-clueTrailString.Count())) + clueTrailString
//         //           : down.Prompt;
//         //
//         //         ddt.Rows.Add(new object[] { down.I, clueText  });
//         //     });
//         //
//         //     _acrossTableView.Table = new DataTableSource(adt);
//         //     _downTableView.Table = new DataTableSource(ddt);
//         //
//         // }
//
//         public void UpdateSelectedRows()
//         {
//         }
//
//         private void OnFocusClueChange() {
//             UpdateSelectedRows();
//         }
//
//         private void OnOrientationChange()
//         {
//         }
//
//     }
//
// }
