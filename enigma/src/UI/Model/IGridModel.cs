using Enums;
using static Enums.Directions;

namespace UI.Model
{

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

    public interface IGridModel {


        public delegate GridClueModel? GridClueModelResolver();

        public abstract GridCharModel GetActiveChar();
        public abstract GridClueModel GetActiveClue();
        public abstract GridClueModel GetCrossClue();
        public abstract Direction GetDirection();

        //return if Move was Successful
        public abstract bool Move(GridMove gridMove);
        //public void JumpClue(int i);
        public abstract void MoveNextClue();
        public abstract void MovePrevClue();
        public abstract void SwapActiveDirection();
        // public void MoveClueEnd()
        // public void MoveClueStart()
        // public void FindChar(char c)
        // public void FindReverseChar(char c)
        // public void InsertChar(char c)
        // public void ReplaceChar(char c)
        // public void DeleteChar(bool moveBackChar)
        // public void DeleteWord()
        // public void DeleteInnerWord()
        public abstract bool IsComplete();
        // public void CheckChar() {
        // public void CheckWord() {
        // public void CheckPuzzle() {

    }
}
