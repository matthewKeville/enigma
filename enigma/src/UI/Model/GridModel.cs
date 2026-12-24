using Entity;
using Enums;
using Logging;
using Serilog;
using Utils;
using static Enums.Directions;
using static UI.Model.IGridModel;

namespace UI.Model
{


    public class GridCharModel
    {

        public int X;
        public int Y;
        public char? UserChar;
        public char AnswerChar;
        public String KnownChars = "";
        public bool IsBlock;

        public GridCharModel? Up;
        public GridCharModel? Down;
        public GridCharModel? Left;
        public GridCharModel? Right;

        public WrapRef<GridCharModel> ActiveGridCharModelRef;

        private readonly GridClueModel? _acrossClue;
        private readonly GridClueModel? _downClue;

        private static ILogger _logger = Logger.For<GridCharModel>();

        public GridCharModel(GridChar gridChar,WrapRef<GridCharModel> activeGridCharModelRef,GridClueModel? acrossClue,GridClueModel? downClue)
        {
            X = gridChar.X;
            Y = gridChar.Y;
            UserChar = gridChar.UserChar;
            AnswerChar = gridChar.AnswerChar;
            IsBlock = gridChar.IsBlock;
            KnownChars = gridChar.KnownChars;
            ActiveGridCharModelRef = activeGridCharModelRef;
            _acrossClue = acrossClue;
            _downClue = downClue;
        }

        public GridCharStatus Status() {
          if (UserChar == null || UserChar == ' ') {
            return GridCharStatus.UNKNOWN;
          } 
          if ( !KnownChars.Contains(UserChar.Value) ) {
            return GridCharStatus.UNKNOWN;
          }
          if ( UserChar != AnswerChar ) {
            return GridCharStatus.INCORRECT;
          }
          return GridCharStatus.CORRECT;
        }

        public void Check() {
          if ( UserChar == null || UserChar == ' ') {
            return;
          }
          if ( KnownChars.Contains(UserChar.Value)) {
            return;
          }
          KnownChars+=UserChar;
        }

        public override bool Equals(Object? obj)
        {
            if (obj is null)
            {
                return false;
            }
            if (obj is not GridCharModel)
            {
                return false;
            }
            GridCharModel other = (GridCharModel)obj;
            return other.X == X && other.Y == Y;
        }

        public void Dump()
        {
            _logger.Debug($"gcm : {X},{Y},{UserChar},{IsBlock}, {Up is null}, {Down is null}, {Right is null}, {Left is null}");
        }

        public Boolean HasUp() { return Up != null; }
        public Boolean HasLeft() { return Left != null; }
        public Boolean HasRight() { return Right != null; }
        public Boolean HasDown() { return Down != null; }
        public Boolean HasClue(Direction direction) {
          return direction == Direction.Across ? _acrossClue != null : _downClue != null;
        }
        public GridClueModel? GetClue(Direction direction) {
          return direction == Direction.Across ? _acrossClue : _downClue;
        }

    }

    public class GridClueModel
    {
        public int X;
        public int Y;
        public int I;
        public Direction Direction;
        public int Size;
        public String Prompt;
        public String Answer;
        public GridClueModel Next;
        public GridClueModel Prev;
        public List<GridCharModel> GridCharModels;

        private readonly GridClueModelResolver _resolveActiveClue;
        private readonly GridClueModelResolver _resolveCrossClue;

        public GridClueModel(Clue clue,GridClueModelResolver activeClueResolver, GridClueModelResolver crossClueResolver)
        {
            this.X = clue.X;
            this.Y = clue.Y;
            this.I = clue.I;
            this.Direction = clue.Direction;
            this.Prompt = clue.Prompt;
            this.Answer = clue.Answer;
            this.Size = clue.Answer.Count();
            this._resolveActiveClue = activeClueResolver;
            this._resolveCrossClue = crossClueResolver;
        }

        public Boolean HasNext() {
          return Next != null;
        }

        public Boolean HasPrevious() {
          return Prev != null;
        }

        public Boolean IsActiveClue() {
          return this != _resolveActiveClue();
        }

        public Boolean IsCrossClue() {
          return this != _resolveCrossClue();
        }

        public override string ToString()
        {
            return $"X:{X} Y:{Y} I:{I} S:{Size} D:{Direction}"
              +    $"{Prompt}"
              +    $"NC.X,NC.Y,NC.I {Next?.X??-1},{Next?.Y??-1},{Next?.I??-1}"
              +    $"PC.X,PC.Y,PC.I {Prev?.X??-1},{Prev?.Y??-1},{Prev?.I??-1}";
            
        }

    }

    //CrosswordModel
    public class GridModel : IGridModel
    {

        public List<GridClueModel> GridClueModels;
        public List<GridCharModel> GridCharModels;
        public Direction ActiveDirection;
        public WrapRef<GridCharModel> ActiveGridCharModelRef;
        public int crosswordId;
        public int ColumnCount = 0;
        public int RowCount = 0;
        public int WordCheckCount;
        private static ILogger _logger = Logger.For<GridModel>();

        public GridClueModelResolver ResolveActiveClue;
        public GridClueModelResolver ResolveCrossClue;


        public GridModel(List<GridChar> gridChars, List<Clue> clues, int rowCount, int columnCount)
        {

            ColumnCount = columnCount;
            RowCount = rowCount;
            ActiveGridCharModelRef = new WrapRef<GridCharModel>() { Value = null };

            ////////////////////////////////////////////////////////////////////////////////
            // Delegates

            ResolveActiveClue = () => ActiveGridCharModelRef?.Value.GetClue(ActiveDirection) ?? null;
            ResolveCrossClue = () => ActiveGridCharModelRef?.Value.GetClue(ActiveDirection == Direction.Across ? Direction.Down : Direction.Across) ?? null;

            ////////////////////////////////////////////////////////////////////////////////
            //Build Clue Models
            
            GridClueModels = new();
            foreach (Clue clue in clues)
            {
                GridClueModels.Add(new GridClueModel(clue,ResolveActiveClue,ResolveCrossClue));
            }

            ////////////////////////////////////////////////////////////////////////////////
            //Link Across Clue Models (Next/Prev)
            
            var AcrossGridClueModels = GridClueModels.Where( gcm => gcm.Direction == Direction.Across ).ToList();
            if (AcrossGridClueModels.Count == 2) {
              AcrossGridClueModels[0].Next = AcrossGridClueModels[1];
              AcrossGridClueModels[1].Prev = AcrossGridClueModels[0];
            } else if ( AcrossGridClueModels.Count > 2) {
              AcrossGridClueModels[0].Next = AcrossGridClueModels[1];
              for ( int i = 1; i < AcrossGridClueModels.Count - 1; i++ ) {
               var gcm = AcrossGridClueModels[i];  
               gcm.Prev = AcrossGridClueModels[i-1];
               gcm.Next = AcrossGridClueModels[i+1];
              }
              AcrossGridClueModels[^1].Prev = AcrossGridClueModels[^2];
            }

            ////////////////////////////////////////////////////////////////////////////////
            //Link Down Clue Models (Next/Prev)

            var DownGridClueModels = GridClueModels.Where( gcm => gcm.Direction == Direction.Down ).ToList();
            if (DownGridClueModels.Count == 2) {
              DownGridClueModels[0].Next = DownGridClueModels[1];
              DownGridClueModels[1].Prev = DownGridClueModels[0];
            } else if ( DownGridClueModels.Count > 2) {
              DownGridClueModels[0].Next = DownGridClueModels[1];
              for ( int i = 1; i < DownGridClueModels.Count - 1; i++ ) {
               var gcm = DownGridClueModels[i];  
               gcm.Prev = DownGridClueModels[i-1];
               gcm.Next = DownGridClueModels[i+1];
              }
              DownGridClueModels[^1].Prev = DownGridClueModels[^2];
            }


            ////////////////////////////////////////////////////////////////////////////////
            //Build GridCharModels

            GridCharModels = new();
            foreach (GridChar gc in gridChars)
            {
                //Link GridCharModels (AcrossClue,DownClue)
                (var acrossClue, var downClue) = calculateGridCharModelClueParticipation(gc,GridClueModels);
                var gcm = new GridCharModel(gc,ActiveGridCharModelRef,acrossClue,downClue);
                GridCharModels.Add(gcm);
            }

            ////////////////////////////////////////////////////////////////////////////////
            //Cross Link GridCharModels to GridClueModels

            foreach (GridCharModel gcm in GridCharModels)
            {
              //Link GridCharModels (Left/Right/Up/Down)
              gcm.Up = GridCharModels.FirstOrDefault(m => m?.X == gcm.X && m?.Y == gcm.Y - 1, null);
              gcm.Down = GridCharModels.FirstOrDefault(m => m?.X == gcm.X && m?.Y == gcm.Y + 1, null);
              gcm.Left = GridCharModels.FirstOrDefault(m => m?.X == gcm.X - 1 && m?.Y == gcm.Y, null);
              gcm.Right = GridCharModels.FirstOrDefault(m => m?.X == gcm.X + 1 && m?.Y == gcm.Y, null);
            }

            ////////////////////////////////////////////////////////////////////////////////
            //Cross Link GridClueModels to GridCharModels

            foreach (GridClueModel gcm in GridClueModels) {
              gcm.GridCharModels = calculateGridClueModelGridCharModels(gcm,GridCharModels);
            }


            ////////////////////////////////////////////////////////////////////////////////
            // Initial State Setup

            ActiveGridCharModelRef.Value =  GridCharModels.Where( gcm => !gcm.IsBlock).First();
            var agcm = ActiveGridCharModelRef.Value;
            if (agcm == null || (!agcm.HasClue(Direction.Across) && !agcm.HasClue(Direction.Down))) {
              throw new Exception("GridModel Error, Unable to locate starting clue");
            }
            ActiveDirection = agcm.HasClue(Direction.Across) ? Direction.Across : Direction.Down;

        }

        ////////////////////////////////////////////////////////////////////////////////
        // Interface IMPL
        ////////////////////////////////////////////////////////////////////////////////

        public GridCharModel GetActiveChar() {
          return ActiveGridCharModelRef.Value;
        }
        public Direction GetDirection() {
          return ActiveDirection;
        }
        public GridClueModel GetActiveClue() {
          return ResolveActiveClue();
        }
        public GridClueModel GetCrossClue() {
          return ResolveCrossClue();
        }

        //return if Move was Successful
        public bool Move(GridMove gridMove) {

          GridCharModel updatedGridCharModel = null;

          // can we move?

          switch (gridMove) { 

            case GridMove.UP:
              if (!ActiveGridCharModelRef.Value.Up?.IsBlock ?? false) {
                  updatedGridCharModel = ActiveGridCharModelRef.Value.Up!;
              }
              break;
            case GridMove.DOWN:
              if (!ActiveGridCharModelRef.Value.Down?.IsBlock ?? false) {
                  updatedGridCharModel = ActiveGridCharModelRef.Value.Down!;
              }
              break;
            case GridMove.LEFT:
              if (!ActiveGridCharModelRef.Value.Left?.IsBlock ?? false) {
                  updatedGridCharModel  = ActiveGridCharModelRef.Value.Left!;
              }
              break;
            case GridMove.RIGHT:
              if (!ActiveGridCharModelRef.Value.Right?.IsBlock ?? false)
              {
                  updatedGridCharModel  = ActiveGridCharModelRef.Value.Right!;
              }
              break;
            default:
              throw new Exception("Impossible");
          }

          if (updatedGridCharModel == null) {
            return false;
          }

          // did moving force orientation change?
          if (!updatedGridCharModel.HasClue(ActiveDirection)) {
            ActiveDirection = Directions.Swap(ActiveDirection);
          }
          ActiveGridCharModelRef.Value = updatedGridCharModel;
          return true;


        }

        public void MoveNextClue()
        {
            MoveClue(true);
        }

        public void MovePrevClue()
        {
            MoveClue(false);
        }


        public void SwapActiveDirection()
        {
          if (ActiveGridCharModelRef.Value.HasClue(Directions.Swap(ActiveDirection))) {
            ActiveDirection = Directions.Swap(ActiveDirection);
          }
        }

        public bool IsComplete()
        {
            foreach (GridCharModel gcm  in GridCharModels)
            {
              if ( gcm.UserChar != gcm.AnswerChar) {
                return false;
              }
            }
            return true;
        }

        // public void CheckChar() {
        //   ActiveGridCharModelRef.Value.Check();
        // }
        //
        // public void CheckWord() {
        //   List<GridCharModel> gcms = getWordChars(ActiveGridCharModelRef.Value,ActiveDirection);
        //   gcms.ForEach( gcm => {
        //     gcm.Check();
        //   });
        // }
        //
        // public void CheckPuzzle() {
        //   GridCharModels.ForEach( gcm => {
        //     gcm.Check();
        //   });
        // }

        //Return the list of GridCharModels that represent the "word" answer to
        //the clue in order.
        // private List<GridCharModel> getWordChars(GridCharModel gcm, Direction direction)
        // {
        //
        //     var wordChars = new List<GridCharModel> { };
        //
        //     if (direction == Direction.Across)
        //     {
        //
        //         var cur = gcm;
        //         while (cur.Left != null && !cur.Left.IsBlock)
        //         {
        //             cur = cur.Left;
        //             wordChars.Insert(0, cur);
        //         }
        //
        //         wordChars.Add(gcm);
        //         cur = gcm;
        //
        //         while (cur.Right != null && !cur.Right.IsBlock)
        //         {
        //             cur = cur.Right;
        //             wordChars.Add(cur!);
        //         }
        //
        //     }
        //     else
        //     {
        //
        //         var cur = gcm;
        //         while (cur.Up != null && !cur.Up.IsBlock)
        //         {
        //             cur = cur.Up;
        //             wordChars.Insert(0, cur);
        //         }
        //
        //         wordChars.Add(gcm);
        //         cur = gcm;
        //
        //         while (cur.Down != null && !cur.Down.IsBlock)
        //         {
        //             cur = cur.Down;
        //             wordChars.Add(cur!);
        //         }
        //
        //     }
        //
        //     return wordChars;
        //
        // }

        //Move the ActiveGridCharModelRef.Value to the starting character of the next clue
        //prev = true, will move to the previous clue
        // private void MoveClue(bool prev)
        // {
        //
        //     (GridClueModel? acrossClue, GridClueModel? downClue) = GetActiveClues();
        //     GridClueModel? clue = ActiveDirection == Direction.Across ? acrossClue : downClue;
        //
        //     if (clue == null)
        //     {
        //         _logger.Error("no clue found");
        //         return;
        //     }
        //
        //     // a bit hacky here...
        //     GridClueModel? targetClue = GridClueModels
        //       .Where(cm => cm.Direction == ActiveDirection)
        //       .Where(cm => prev ? cm.I < clue.I : cm.I > clue.I)
        //       .OrderBy(cm => cm.I * (prev ? -1 : 1))
        //       .FirstOrDefault();
        //
        //     if (targetClue != null)
        //     {
        //         _logger.Debug($"clue found {targetClue.X},{targetClue.Y}");
        //         GridCharModel targetCharModel = GridCharModels
        //           .Where(gcm => gcm.X == targetClue.X && gcm.Y == targetClue.Y)
        //           .First();
        //         ActiveGridCharModelRef.Value = targetCharModel;
        //     }
        //     else
        //     {
        //         _logger.Error("clue not found");
        //     }
        // }

        // //Move the ActiveGridCharModelRef.Value to the start or end of the current clue
        // private void MoveInClue(bool end)
        // {
        //     List<GridCharModel> wordChars = getWordChars(ActiveGridCharModelRef.Value, ActiveDirection);
        //     ActiveGridCharModelRef.Value = end ? wordChars.Last() : wordChars.First();
        // }
        
        /** Make sure ActiveGridCharModelRef, ActiveGridClueCharModel, CrossGridClueModelRef are consistent,
         * throw error if false
        */
        // private void  EnsureConsistentState() {
        //   if (  ActiveGridClueModelRef.Value.Direction == Direction.Across ) {
        //     if ( !ActiveGridCharModelRef.Value.IsInAcrossClue() ) {
        //       throw new Exception("GridModel state is inconsist : ActiveGridChar in current Orientation does not map to a Across Clue Model");
        //     }
        //     if (ActiveGridCharModelRef.Value.AcrossClue != ActiveGridClueModelRef.Value) {
        //       throw new Exception("GridModel state is inconsist : ActiveGridChar's AcrossClue is not ActiveGridClueModelRef");
        //     }
        //   } else {
        //     if ( !ActiveGridCharModelRef.Value.IsInDownClue() ) {
        //       throw new Exception("GridModel state is inconsist : ActiveGridChar in current Orientation does not map to a Down Clue Model");
        //     }
        //     if (ActiveGridCharModelRef.Value.DownClue != ActiveGridClueModelRef.Value) {
        //       throw new Exception("GridModel state is inconsist : ActiveGridChar's DownClue is not ActiveGridClueModelRef");
        //     }
        //   }
        // }

        private (GridClueModel? Across,GridClueModel? Down) calculateGridCharModelClueParticipation(GridChar gridChar,List<GridClueModel> gridClueModels) {

          var chm = gridChar;

          GridClueModel acrossClueModel = null;
          foreach (GridClueModel clm in gridClueModels.Where( clm => clm.Direction == Direction.Across).ToList()) {
            if ( chm.Y != clm.Y ) {
              continue;
            }
            int xf = clm.X + clm.Answer.Length - 1;
            if ( clm.X <= chm.X && chm.X <= xf ) {
              if (acrossClueModel != null) {
                throw new Exception("GridModel Error, GridClueModel Participates in Multiple Across Clues");
              }
              acrossClueModel = clm;
            }
          }

          GridClueModel downClueModel = null;
          foreach (GridClueModel clm in gridClueModels.Where( clm => clm.Direction == Direction.Down).ToList()) {
            if ( chm.X != clm.X ) {
              continue;
            }
            int yf = clm.Y + clm.Answer.Length - 1;
            if ( clm.Y <= chm.Y && chm.Y <= yf ) {
              if (downClueModel != null) {
                throw new Exception("GridModel Error, GridClueModel Participates in Multiple Down Clues");
              }
              downClueModel = clm;
            }
          }

          return (acrossClueModel,downClueModel);

        }

        private List<GridCharModel> calculateGridClueModelGridCharModels(GridClueModel gridClueModel,List<GridCharModel> gridCharModels) {
          if ( gridClueModel.Direction == Direction.Across ) {
            int xo = gridClueModel.X;
            int xf = gridClueModel.X + gridClueModel.Answer.Length - 1;
            return gridCharModels.Where( chm => xo <= chm.X && chm.X <= xf ).OrderBy( chm => chm.X ).ToList();
          } else {
            int yo = gridClueModel.Y;
            int yf = gridClueModel.Y + gridClueModel.Answer.Length - 1;
            return gridCharModels.Where( chm => yo <= chm.Y && chm.Y <= yf ).OrderBy( chm => chm.Y ).ToList();
          }
        }

        private void MoveClue(bool next) {

          var newClue = (next ? ResolveActiveClue()?.Next : ResolveActiveClue()?.Prev) ?? null;
          if ( newClue == null ) return;
          ActiveGridCharModelRef.Value = newClue.Next.GridCharModels
            .OrderBy( gcm => ActiveDirection == Direction.Across ?  gcm.X : gcm.Y )
            .First();

      }


    }
}
