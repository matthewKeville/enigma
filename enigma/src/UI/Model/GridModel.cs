using Entity;
using Enums;
using Logging;
using Serilog;
using Utils;

namespace UI.Model
{

    //ActiveClue
    //CrossClue
    //ActiveGridChar

    public enum GridCharStatus {
      UNKNOWN,
      INCORRECT,
      CORRECT
    }

    public enum GridMove {
      UP,
      DOWN,
      LEFT,
      RIGHT
    }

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
        public GridClueModel? AcrossClue;
        public GridClueModel? DownClue;
        public WrapRef<GridCharModel> ActiveGridCharModelRef;

        private static ILogger _logger = Logger.For<GridCharModel>();

        public GridCharModel(GridChar gridChar,WrapRef<GridCharModel> activeGridCharModelRef)
        {
            X = gridChar.X;
            Y = gridChar.Y;
            UserChar = gridChar.UserChar;
            AnswerChar = gridChar.AnswerChar;
            IsBlock = gridChar.IsBlock;
            KnownChars = gridChar.KnownChars;
            ActiveGridCharModelRef = activeGridCharModelRef;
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
        public Boolean IsInAcrossClue() { return AcrossClue != null; }
        public Boolean IsInDownClue() { return DownClue != null; }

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
        public WrapRef<GridClueModel> ActiveClueModelRef; //Puzzle Active Clue
        public WrapRef<GridClueModel> CrossClueModelRef;  //Puzzle Cross Clue
        public List<GridCharModel> GridCharModels;

        public GridClueModel(Clue clue,WrapRef<GridClueModel> activeClueModelRef,WrapRef<GridClueModel> crossClueModelRef)
        {
            this.X = clue.X;
            this.Y = clue.Y;
            this.I = clue.I;
            this.Direction = clue.Direction;
            this.Prompt = clue.Prompt;
            this.Answer = clue.Answer;
            this.Size = clue.Answer.Count();
            this.ActiveClueModelRef = activeClueModelRef;
            this.CrossClueModelRef = crossClueModelRef;
        }

        public Boolean HasNext() {
          return Next != null;
        }

        public Boolean HasPrevious() {
          return Prev != null;
        }

        public Boolean IsActiveClue() {
          return ActiveClueModelRef.Value == this;
        }

        public Boolean IsCrossClue() {
          return CrossClueModelRef.Value == this;
        }

        public override string ToString()
        {
            return $"X:{X} Y:{Y} I:{I} S:{Size} D:{Direction}"
              +    $"{Prompt}"
              +    $"ACMR.I {ActiveClueModelRef.Value.I} "
              +    $"CCMR.I {CrossClueModelRef.Value.I} "
              +    $"NC.X,NC.Y,NC.I {Next?.X??-1},{Next?.Y??-1},{Next?.I??-1}"
              +    $"PC.X,PC.Y,PC.I {Prev?.X??-1},{Prev?.Y??-1},{Prev?.I??-1}";
            
        }

    }

    //CrosswordModel
    public class GridModel
    {

        public List<GridClueModel> GridClueModels;
        public List<GridCharModel> GridCharModels;

        public Direction ActiveDirection = Direction.Across;
        public WrapRef<GridCharModel> ActiveGridCharModelRef;
        public WrapRef<GridClueModel> ActiveGridClueModelRef;
        public WrapRef<GridClueModel> CrossGridClueModelRef;


        public int crosswordId;
        public int ColumnCount = 0;
        public int RowCount = 0;

        public int WordCheckCount;

        private static ILogger _logger = Logger.For<GridModel>();

        private (GridClueModel? Across,GridClueModel? Down) calculateGridCharModelClueParticipation(GridCharModel gridCharModel,List<GridClueModel> gridClueModels) {

          var chm = gridCharModel;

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

        public GridModel(List<GridChar> gridChars, List<Clue> clues, int rowCount, int columnCount)
        {
            ColumnCount = columnCount;
            RowCount = rowCount;

            ActiveGridCharModelRef = new WrapRef<GridCharModel>() { Value = null };
            ActiveGridClueModelRef = new WrapRef<GridClueModel>() { Value = null };
            CrossGridClueModelRef = new WrapRef<GridClueModel>() { Value = null };

            //Build Clue Models
            GridClueModels = new();
            foreach (Clue clue in clues)
            {
                GridClueModels.Add(new GridClueModel(clue,ActiveGridClueModelRef,CrossGridClueModelRef));
            }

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


            //Build GridCharModels
            GridCharModels = new();
            foreach (GridChar gc in gridChars)
            {
                var gcm = new GridCharModel(gc,ActiveGridCharModelRef);
                GridCharModels.Add(gcm);
            }

            //Cross Link GridCharModels to GridClueModels
            foreach (GridCharModel gcm in GridCharModels)
            {
              //Link GridCharModels (Left/Right/Up/Down)
              gcm.Up = GridCharModels.FirstOrDefault(m => m?.X == gcm.X && m?.Y == gcm.Y - 1, null);
              gcm.Down = GridCharModels.FirstOrDefault(m => m?.X == gcm.X && m?.Y == gcm.Y + 1, null);
              gcm.Left = GridCharModels.FirstOrDefault(m => m?.X == gcm.X - 1 && m?.Y == gcm.Y, null);
              gcm.Right = GridCharModels.FirstOrDefault(m => m?.X == gcm.X + 1 && m?.Y == gcm.Y, null);
              //Link GridCharModels (AcrossClue,DownClue)
              (gcm.AcrossClue, gcm.DownClue) = calculateGridCharModelClueParticipation(gcm,GridClueModels);
            }

            //Cross Link GridClueModels to GridCharModels
            foreach (GridClueModel gcm in GridClueModels) {
              gcm.GridCharModels = calculateGridClueModelGridCharModels(gcm,GridCharModels);
            }


            ActiveGridCharModelRef.Value =  GridCharModels.Where( gcm => !gcm.IsBlock).First();
            var agcm = ActiveGridCharModelRef.Value;
            if (agcm == null || (!agcm.IsInAcrossClue() && !agcm.IsInDownClue())) {
              throw new Exception("GridModel Error, Unable to locate starting clue");
            }

            if (agcm.IsInAcrossClue()) {
              ActiveDirection = Direction.Across;
              ActiveGridClueModelRef.Value = agcm.AcrossClue!;
              CrossGridClueModelRef.Value = agcm.DownClue!;
            } else {
              ActiveDirection = Direction.Down;
              ActiveGridClueModelRef.Value = agcm.DownClue!;
              CrossGridClueModelRef.Value = agcm.AcrossClue!;
            }

        }


        // public List<GridCharModel> ActiveWordChars()
        // {
        //     return getWordChars(ActiveGridCharRef.Value, ActiveDirection);
        // }
        //
        // public List<GridCharModel> CrossWordChars()
        // {
        //     Direction cross = ActiveDirection == Direction.Across ? Direction.Down : Direction.Across;
        //     return getWordChars(ActiveGridCharRef.Value, cross);
        // }

        /**
        private void ComputeActiveOrientationChanges(Direction nextDirection,GridCharModel nextActiveGridCharModel, GridClueModel nextActiveGridClueModel) {
          Boolean OrientationChange = ActiveDirection == nextDirection;
          Boolean ActiveGridCharModelChange = ActiveGridCharModelRef.Value == nextActiveGridCharModel;
          Boolean ActiveGridClueModelChange = ActiveGridClueModelRef.Value == nextActiveGridClueModel;
          if (OrientationChange){
            //Broadcast
          }
          if (ActiveGridCharModelChange) {
            //Broadcast
          }
          if( ActiveGridClueModelChange) {
            //Broadcast
          }
        }
        */

        //return if Move was Successful
        public bool Move(GridMove gridMove) {
          switch (gridMove) {
            case GridMove.UP:
              if (!ActiveGridCharModelRef.Value.Up?.IsBlock ?? false)
              {
                  ActiveGridCharModelRef.Value = ActiveGridCharModelRef.Value.Up!;
                  return true;
              }
              return false;
            case GridMove.DOWN:
              if (!ActiveGridCharModelRef.Value.Down?.IsBlock ?? false)
              {
                  ActiveGridCharModelRef.Value = ActiveGridCharModelRef.Value.Down!;
                  return true;
              }
              return false;
            case GridMove.LEFT:
              if (!ActiveGridCharModelRef.Value.Left?.IsBlock ?? false)
              {
                  ActiveGridCharModelRef.Value = ActiveGridCharModelRef.Value.Left!;
                  return true;
              }
              return false;
            case GridMove.RIGHT:
              if (!ActiveGridCharModelRef.Value.Right?.IsBlock ?? false)
              {
                  ActiveGridCharModelRef.Value = ActiveGridCharModelRef.Value.Right!;
                  return true;
              }
              return false;
            default:
              throw new Exception("Impossible");
          }
        }

        // //Jump To Clue Ordinal
        // public void JumpClue(int i)
        // {
        //     GridClueModel? clueModel = GridClueModels
        //       .Where(gcm => gcm.Direction == ActiveDirection)
        //       .Where(gcm => gcm.I == i)
        //       .FirstOrDefault();
        //     if (clueModel is null)
        //     {
        //         _logger.Error($"no clue found for ordinal {i}");
        //         return;
        //     }
        //
        //     GridCharModel? clueStartCharModel = GridCharModels
        //       .Find(gcm => gcm.X == clueModel.X && gcm.Y == clueModel.Y);
        //     if (clueStartCharModel is null)
        //     {
        //         _logger.Error($"coudln't find start GridCharModel for clue {i}");
        //         return;
        //     }
        //     ActiveGridCharModelRef.Value = clueStartCharModel;
        //
        // }

        public void MoveNextClue()
        {
            MoveClue(true);
        }

        public void MovePrevClue()
        {
            MoveClue(false);
        }

        private void MoveClue(bool next) {

          if (next && ActiveGridClueModelRef.Value.HasNext()) {
            ActiveGridClueModelRef.Value = ActiveGridClueModelRef.Value.Next;
            ActiveGridCharModelRef.Value = ActiveGridClueModelRef.Value.GridCharModels.First();
          }

          if (!next && ActiveGridClueModelRef.Value.HasPrevious()) {
            ActiveGridClueModelRef.Value = ActiveGridClueModelRef.Value.Prev;
            ActiveGridCharModelRef.Value = ActiveGridClueModelRef.Value.GridCharModels.First();
          }
          _logger.Information($"{ActiveGridClueModelRef.Value}");

        }

        // public void MoveClueEnd()
        // {
        //     MoveInClue(true);
        // }
        //
        // public void MoveClueStart()
        // {
        //     MoveInClue(false);
        // }
        //
        // //Move to the next character c in the current word,
        // //if it exists
        // public void FindChar(char c)
        // {
        //     var wordChars = getWordChars(ActiveGridCharModelRef.Value, ActiveDirection);
        //     int index = wordChars.IndexOf(ActiveGridCharModelRef.Value) + 1;
        //     while (index < wordChars.Count)
        //     {
        //         GridCharModel gcm = wordChars[index];
        //         if (gcm.UserChar == c)
        //         {
        //             ActiveGridCharModelRef.Value = gcm;
        //             return;
        //         }
        //         index++;
        //     }
        // }
        // //Move to the prev character c in the current word,
        // //if it exists
        // public void FindReverseChar(char c)
        // {
        //     var wordChars = getWordChars(ActiveGridCharModelRef.Value, ActiveDirection);
        //     wordChars.ForEach(wc => wc.Dump());
        //     int index = wordChars.IndexOf(ActiveGridCharModelRef.Value) - 1;
        //     while (index >= 0)
        //     {
        //         GridCharModel gcm = wordChars[index];
        //         if (gcm.UserChar == c)
        //         {
        //             ActiveGridCharModelRef.Value = gcm;
        //             return;
        //         }
        //         index--;
        //     }
        // }
        //
        // public void SwapActiveDirection()
        // {
        //     if (ActiveDirection == Direction.Across)
        //     {
        //         ActiveDirection = Direction.Down;
        //     }
        //     else
        //     {
        //         ActiveDirection = Direction.Across;
        //     }
        // }
        //
        // public void InsertChar(char c)
        // {
        //     ActiveGridCharModelRef.Value.UserChar = c;
        //     if (ActiveDirection == Direction.Across)
        //     {
        //         if (!(ActiveGridCharModelRef.Value.Right?.IsBlock ?? true))
        //         {
        //             ActiveGridCharModelRef.Value = ActiveGridCharModelRef.Value.Right;
        //         }
        //     }
        //     else
        //     {
        //         if (!(ActiveGridCharModelRef.Value.Down?.IsBlock ?? true))
        //         {
        //             ActiveGridCharModelRef.Value = ActiveGridCharModelRef.Value.Down;
        //         }
        //     }
        // }
        //
        // public void ReplaceChar(char c)
        // {
        //     ActiveGridCharModelRef.Value.UserChar = c;
        // }
        //
        // public void DeleteChar(bool moveBackChar)
        // {
        //     ActiveGridCharModelRef.Value.UserChar = ' ';
        //     if (moveBackChar)
        //     {
        //         if (ActiveDirection == Direction.Across)
        //         {
        //             if (!ActiveGridCharModelRef.Value.Left?.IsBlock ?? false)
        //             {
        //                 ActiveGridCharModelRef.Value = ActiveGridCharModelRef.Value.Left!;
        //             }
        //         }
        //         else
        //         {
        //             if (!ActiveGridCharModelRef.Value.Up?.IsBlock ?? false)
        //             {
        //                 ActiveGridCharModelRef.Value = ActiveGridCharModelRef.Value.Up!;
        //             }
        //         }
        //     }
        // }
        //
        // // Delete the characters from the current ActiveGridCharModelRef.Value to
        // // the end of the current clue
        // public void DeleteWord()
        // {
        //     var wordChars = getWordChars(ActiveGridCharModelRef.Value, ActiveDirection);
        //     var selectIndex = wordChars.IndexOf(ActiveGridCharModelRef.Value);
        //     while (selectIndex < wordChars.Count())
        //     {
        //         wordChars[selectIndex].UserChar = ' ';
        //         selectIndex++;
        //     }
        // }
        //
        // // Delete all the characters from the current clue,
        // // and move the selection to the beginning word character
        // public void DeleteInnerWord()
        // {
        //     var wordChars = getWordChars(ActiveGridCharModelRef.Value, ActiveDirection);
        //     var index = 0;
        //     while (index < wordChars.Count())
        //     {
        //         wordChars[index].UserChar = ' ';
        //         index++;
        //     }
        //     ActiveGridCharModelRef.Value = wordChars.First();
        // }
        //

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

    }
}
