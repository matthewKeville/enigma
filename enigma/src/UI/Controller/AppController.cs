namespace UI.Controller
{

    using Entity;
    using Event;
    using UI.KeyMapping;
    using Microsoft.EntityFrameworkCore;
    using Serilog;
    using Logging;
    using static Event.GridModelEvents;
    using static Event.ApplicationEvents;
    using UI.Model;
    using Terminal.Gui.Input;

    public class AppController
    {

        private static ILogger _logger = Logger.For<AppModel>();
        private DatabaseContext _dbContext;
        private EventBus _eventBus;
        private AppModel _appModel;
        private KeySequenceInterpreter _insertKeySequenceInterpreter;
        private KeySequenceInterpreter _normalKeySequenceInterpreter;

        public AppController(EventBus eventBus,KeyMaps keyMaps, DatabaseContext dbContext,AppModel appModel)
        {
            _appModel = appModel;
            _dbContext = dbContext;
            _eventBus = eventBus;
            _normalKeySequenceInterpreter = new KeySequenceInterpreter(
                keyMaps.NormalKeyMaps.SelectMany( km => km.Bindings ).ToList());
            _insertKeySequenceInterpreter = new KeySequenceInterpreter(
                keyMaps.InsertKeyMaps.SelectMany( km => km.Bindings ).ToList());
        }


        //load app model
        public void Load(int CrosswordId) {

          Crossword crossword = _dbContext.Crosswords
            .Include( x => x.GridChars )
            .Include( x => x.Clues )
            .First( x => x.Id == CrosswordId );
          crossword.StartDate ??= DateTime.UtcNow;

          int crosswordId = CrosswordId;
          GridModel gridModel = new GridModel(
                crossword.GridChars,
                crossword.Clues,
                crossword.Rows,
                crossword.Columns
          );

          _appModel.GameModel = new GameModel(crosswordId,gridModel,crossword.Elapsed,
              crossword.CharacterCheckCount,
              crossword.WordCheckCount,
              crossword.PuzzleCheckCount,
              crossword.Title
              );


          _eventBus.PostEvent(new CrosswordLoaded(_appModel));

        }

        public void SavePuzzle(bool complete) {

          if ( _appModel.GameModel is null ) {
            _logger.Fatal("critical error saving game, game model missing");
            Environment.Exit(1);
          }

          //should have more explict mapping, like AutoMapper between Domain Model (Entity)
          //and App Model
          _appModel.GameModel.GridModel.GridCharModels.ForEach( gcm => {
            GridChar gc = _dbContext.GridChars.First( 
                gc => gc.CrosswordId == _appModel.GameModel.CrosswordId &&
                gc.X == gcm.X &&
                gc.Y == gcm.Y);
            gc.UserChar = gcm.UserChar;
            gc.KnownChars = gcm.KnownChars;
          });

          Crossword crossword = _dbContext.Crosswords.First( c => c.Id == _appModel.GameModel.CrosswordId );
          crossword.Elapsed += DateTime.UtcNow - _appModel.GameModel.SessionStartTime;
          crossword.CharacterCheckCount = _appModel.GameModel.CharacterCheckCount;
          crossword.WordCheckCount = _appModel.GameModel.WordCheckCount;
          crossword.PuzzleCheckCount = _appModel.GameModel.PuzzleCheckCount;

          if ( complete ) {
            crossword.FinishDate = DateTime.UtcNow;
          }

          _dbContext.SaveChanges();

        }

        public void CrosswordComplete() {
          SavePuzzle(true);
        }

        public bool OnKeyDown(Key key)
        {

            ( _, UICommand? command) = _appModel.IsInsertMode ?
              _insertKeySequenceInterpreter.ProcessKey(key) :
              _normalKeySequenceInterpreter.ProcessKey(key);

            if (command != null) {
              _logger.Information(command.ToString());
              ProcessUICommand(command);
            }

            return true;

        }


        public void ProcessUICommand(UICommand command)
        {

          if ( _appModel.GameModel is null ) {
            return;
          }

          var activeDirectionStart = _appModel.GameModel.GridModel.ActiveDirection;
          var activeGridCharModelStart = _appModel.GameModel.GridModel.ActiveGridCharModelRef.Value;
          var activeGridClueModelStart = _appModel.GameModel.GridModel.ActiveGridClueModelRef.Value.CrossClueModelRef.Value;
          var crossGridClueModelStart = _appModel.GameModel.GridModel.ActiveGridClueModelRef.Value.CrossClueModelRef.Value;

          switch ( command.Type ) {

            //////////////////////////////////////////
            //Normal
            //////////////////////////////////////////

            // case UICommandType.TOGGLE_CLUES_VIEW:
            //   _eventBus.PostEvent(new CluesViewChangeEventArgs());
            //   break;

            /**
            case UICommandType.SHOW_KEYBINDS:
              //migration, pass
              break;


            */
            case UICommandType.SWAP_ORIENTATION:
              _appModel.GameModel.GridModel.SwapActiveDirection();
              break;


            case UICommandType.MOVE_UP:
              _appModel.GameModel.GridModel.Move(GridMove.UP);
              break;
            case UICommandType.MOVE_DOWN:
              _appModel.GameModel.GridModel.Move(GridMove.DOWN);
              break;
            case UICommandType.MOVE_LEFT:
              _appModel.GameModel.GridModel.Move(GridMove.LEFT);
              break;
            case UICommandType.MOVE_RIGHT:
              _appModel.GameModel.GridModel.Move(GridMove.RIGHT);
              break;
            case UICommandType.MOVE_NEXT_CLUE:
              _appModel.GameModel.GridModel.MoveNextClue();
              break;
            case UICommandType.MOVE_PREV_CLUE:
              _appModel.GameModel.GridModel.MovePrevClue();
              break;

            /**
            case UICommandType.MOVE_CLUE_END:
              _appModel.GameModel.GridModel.MoveClueEnd();
              break;
            case UICommandType.MOVE_CLUE_START:
              _appModel.GameModel.GridModel.MoveClueStart();
              break;
            case UICommandType.MOVE_CLUE:
              MoveClueArgs moveClueArgs = (MoveClueArgs) command.Args!;
              _appModel.GameModel.GridModel.MoveClue(moveClueArgs.I);
              break;
            case UICommandType.FIND_CHAR:
              FindCharArgs findCharArgs = (FindCharArgs) command.Args!;
              _appModel.GameModel.GridModel.FindChar(findCharArgs.C);
              break;
            case UICommandType.FIND_REV_CHAR:
              FindCharArgs findRevCharArgs = (FindCharArgs) command.Args!;
              _appModel.GameModel.GridModel.FindReverseChar(findRevCharArgs.C);
              break;
            case UICommandType.REPLACE_CHAR:
              ReplaceCharArgs replaceCharArgs = (ReplaceCharArgs) command.Args!;
              _appModel.GameModel.GridModel.ReplaceChar(replaceCharArgs.C);
              break;
            case UICommandType.DELETE_CHAR:
              _appModel.GameModel.GridModel.DeleteChar(false);
              break;
            case UICommandType.DELETE_WORD:
              _appModel.GameModel.GridModel.DeleteWord();
              break;
            case UICommandType.DELETE_INNER_WORD:
              _appModel.GameModel.GridModel.DeleteInnerWord();
              break;
            case UICommandType.CHANGE_WORD:
              _appModel.GameModel.GridModel.DeleteWord();
              IsInsertMode = true;
              break;
            case UICommandType.CHANGE_INNER_WORD:
              _appModel.GameModel.GridModel.DeleteInnerWord();
              IsInsertMode = true;
              break;

            case UICommandType.CHECK_CHAR:
              _appModel.GameModel.GridModel.CheckChar();
              _appModel.GameModel.CharacterCheckCount++;
              break;
            case UICommandType.CHECK_WORD:
              _appModel.GameModel.GridModel.CheckWord();
              _appModel.GameModel.WordCheckCount++;
              break;
            case UICommandType.CHECK_PUZZLE:
              _appModel.GameModel.GridModel.CheckPuzzle();
              _appModel.GameModel.PuzzleCheckCount++;
              break;
            */

            case UICommandType.ENTER_INSERT_MODE:
              _appModel.IsInsertMode = true;
              break;

            case UICommandType.EXIT_PUZZLE:
              SavePuzzle(false);
              _eventBus.PostEvent(new RequestedEnd());
              return;

            //////////////////////////////////////////
            //Insert
            //////////////////////////////////////////

            // case UICommandType.INSERT_CHAR:
            //   InsertCharArgs insertCharArgs = (InsertCharArgs) command.Args!;
            //   _appModel.GameModel.GridModel.InsertChar(insertCharArgs.C);
            //   break;
            // case UICommandType.DELETE_CHAR_INS:
            //   _appModel.GameModel.GridModel.DeleteChar(true);
            //   break;

            case UICommandType.ENTER_NORMAL_MODE:
              _appModel.IsInsertMode = false;
              break;

            default:
              break;

          }

          if (activeDirectionStart  != _appModel.GameModel.GridModel.ActiveGridClueModelRef.Value.Direction) {
            _eventBus.PostEvent(new ActiveDirectionChanged());
          }
          if (activeGridClueModelStart != _appModel.GameModel.GridModel.ActiveGridClueModelRef.Value ) { 
            _eventBus.PostEvent(new ActiveGridClueModelChanged());
          }
          if (crossGridClueModelStart != _appModel.GameModel.GridModel.ActiveGridClueModelRef.Value.CrossClueModelRef.Value ) { 
            _eventBus.PostEvent(new CrossGridClueModelChanged());
          }
          if (activeGridCharModelStart != _appModel.GameModel.GridModel.ActiveGridCharModelRef.Value) {
            _eventBus.PostEvent(new ActiveGridCharModelChanged());
          }

          //TODO check change
          // if ( false ) {
          //   _eventBus.PostEvent(new CheckChangeEventArgs());
          // }
          //
          
          if ( _appModel.GameModel.GridModel.IsComplete() ) {
            CrosswordComplete();
          }

        }
    }
}
