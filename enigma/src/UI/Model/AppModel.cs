namespace UI.Model
{

    using Entity;
    using Event;
    using UI.KeyMaping;
    using UI.KeyMapping;
    using Microsoft.EntityFrameworkCore;
    using Serilog;
    using Logging;
    using static Event.Events;

    public class AppModel
    {

        private static ILogger _logger = Logger.For<AppModel>();
        private DatabaseContext _dbContext;
        private EventBus _eventBus;
        public GameModel? GameModel { get; private set; }
        public bool IsInsertMode { get; private set; } = false;


        public AppModel(EventBus eventBus,KeyMaps keyMaps, DatabaseContext dbContext)
        {

            _dbContext = dbContext;
            _eventBus = eventBus;
        }

        public void LoadCrossword(int CrosswordId) {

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

          GameModel = new GameModel(crosswordId,gridModel,crossword.Elapsed,
              crossword.CharacterCheckCount,
              crossword.WordCheckCount,
              crossword.PuzzleCheckCount,
              crossword.Title
              );

          _eventBus.PostEvent(new CrosswordLoadedEventArgs(this));

        }

        public void SavePuzzle(bool complete) {

          if ( GameModel is null ) {
            _logger.Fatal("critical error saving game, game model missing");
            Environment.Exit(1);
          }

          GameModel.GridModel.GridCharModels.ForEach( gcm => {
            GridChar gc = _dbContext.GridChars.First( 
                gc => gc.CrosswordId == GameModel.CrosswordId &&
                gc.X == gcm.X &&
                gc.Y == gcm.Y);
            gc.UserChar = gcm.UserChar;
            gc.KnownChars = gcm.KnownChars;
          });

          Crossword crossword = _dbContext.Crosswords.First( c => c.Id == GameModel.CrosswordId );
          crossword.Elapsed += DateTime.UtcNow - GameModel.SessionStartTime;

          crossword.CharacterCheckCount = GameModel.CharacterCheckCount;
          crossword.WordCheckCount = GameModel.WordCheckCount;
          crossword.PuzzleCheckCount = GameModel.PuzzleCheckCount;

          if ( complete ) {
            crossword.FinishDate = DateTime.UtcNow;
          }

          _dbContext.SaveChanges();

        }

        public void PuzzleFinished() {
          SavePuzzle(true);
          //Should switch AppModel State to Puzzle Complete, show puzzle summary
          //and or puzzle comlete screen, this should broadcast event to UI.
        }


        public void ProcessUICommand(UICommand command)
        {

          if ( GameModel is null ) {
            return;
          }

          var activeOrientationStart = GameModel.GridModel.Orientation;
          var activeCluesStart = GameModel.GridModel.GetActiveClues();
          var orientationStart = GameModel.GridModel.Orientation;

          switch ( command.Type ) {

            //////////////////////////////////////////
            //Normal
            //////////////////////////////////////////
            ///
            case UICommandType.SHOW_KEYBINDS:
              //migration, pass
              break;
            case UICommandType.TOGGLE_CLUES_VIEW:
              _eventBus.PostEvent(new ClueViewChangeEventArgs());
              break;
            case UICommandType.SWAP_ORIENTATION:
              GameModel.GridModel.SwapOrientation();
              break;
            case UICommandType.MOVE_UP:
              GameModel.GridModel.MoveUp();
              break;
            case UICommandType.MOVE_DOWN:
              GameModel.GridModel.MoveDown();
              break;
            case UICommandType.MOVE_LEFT:
              GameModel.GridModel.MoveLeft();
              break;
            case UICommandType.MOVE_RIGHT:
              GameModel.GridModel.MoveRight();
              break;
            case UICommandType.MOVE_NEXT_CLUE:
              GameModel.GridModel.MoveNextClue();
              break;
            case UICommandType.MOVE_PREV_CLUE:
              GameModel.GridModel.MovePrevClue();
              break;
            case UICommandType.MOVE_CLUE_END:
              GameModel.GridModel.MoveClueEnd();
              break;
            case UICommandType.MOVE_CLUE_START:
              GameModel.GridModel.MoveClueStart();
              break;
            case UICommandType.MOVE_CLUE:
              MoveClueArgs moveClueArgs = (MoveClueArgs) command.Args!;
              GameModel.GridModel.MoveClue(moveClueArgs.I);
              break;
            case UICommandType.FIND_CHAR:
              FindCharArgs findCharArgs = (FindCharArgs) command.Args!;
              GameModel.GridModel.FindChar(findCharArgs.C);
              break;
            case UICommandType.FIND_REV_CHAR:
              FindCharArgs findRevCharArgs = (FindCharArgs) command.Args!;
              GameModel.GridModel.FindReverseChar(findRevCharArgs.C);
              break;
            case UICommandType.REPLACE_CHAR:
              ReplaceCharArgs replaceCharArgs = (ReplaceCharArgs) command.Args!;
              GameModel.GridModel.ReplaceChar(replaceCharArgs.C);
              break;
            case UICommandType.DELETE_CHAR:
              GameModel.GridModel.DeleteChar(false);
              break;
            case UICommandType.DELETE_WORD:
              GameModel.GridModel.DeleteWord();
              break;
            case UICommandType.DELETE_INNER_WORD:
              GameModel.GridModel.DeleteInnerWord();
              break;
            case UICommandType.CHANGE_WORD:
              GameModel.GridModel.DeleteWord();
              IsInsertMode = true;
              break;
            case UICommandType.CHANGE_INNER_WORD:
              GameModel.GridModel.DeleteInnerWord();
              IsInsertMode = true;
              break;

            case UICommandType.CHECK_CHAR:
              GameModel.GridModel.CheckChar();
              GameModel.CharacterCheckCount++;
              _eventBus.PostEvent(new CheckChangeEventArgs());
              break;
            case UICommandType.CHECK_WORD:
              GameModel.GridModel.CheckWord();
              GameModel.WordCheckCount++;
              _eventBus.PostEvent(new CheckChangeEventArgs());
              break;
            case UICommandType.CHECK_PUZZLE:
              GameModel.GridModel.CheckPuzzle();
              GameModel.PuzzleCheckCount++;
              _eventBus.PostEvent(new CheckChangeEventArgs());
              break;

            case UICommandType.ENTER_INSERT_MODE:
              IsInsertMode = true;
              break;

            case UICommandType.EXIT_PUZZLE:
              SavePuzzle(false);
              _eventBus.PostEvent(new RequestEndCrossword());
              return;

            //////////////////////////////////////////
            //Insert
            //////////////////////////////////////////

            case UICommandType.INSERT_CHAR:
              InsertCharArgs insertCharArgs = (InsertCharArgs) command.Args!;
              GameModel.GridModel.InsertChar(insertCharArgs.C);
              break;
            case UICommandType.DELETE_CHAR_INS:
              GameModel.GridModel.DeleteChar(true);
              break;
            case UICommandType.ENTER_NORMAL_MODE:
              IsInsertMode = false;
              break;

            default:
              break;

          }

          var activeCluesEnd = GameModel.GridModel.GetActiveClues();

          if (activeCluesStart != activeCluesEnd ) { 
            _eventBus.PostEvent(new FocusClueChangeEventArgs());
          }

          if ( activeOrientationStart != GameModel.GridModel.Orientation ) {
            _eventBus.PostEvent(new OrientationChangeEventArgs());
          }

          if ( GameModel.GridModel.IsComplete() ) {
            PuzzleFinished();
          }

        }
  }

}
