using Terminal.Gui.Drawing;

namespace Settings.Theme {

  public class Theme {

    //testing true color
   
    public static Color TruePurple = new(0xA0, 0x50, 0xFF);
    
    public static Color TrueOrange = new(0xFF, 0x99, 0x00);


    ////////////////////////////////////////////////////////////
    //Clues
    ////////////////////////////////////////////////////////////

    public Color CluesBackgroundBG = Color.White;
    public Color CluesTableBackgroundBG = Color.White;

    public Color CluesHeaderFG = Color.Black;
    public Color CluesHeaderBG = Color.White;

    public Color FocusedClueFG = Color.Black;
    public Color FocusedClueBG = Color.White;

    public Color CrossClueFG = Color.Black;
    public Color CrossClueBG = Color.White;

    public Color InactiveClueFG = Color.Gray;
    public Color InactiveClueBG = Color.White;

    ////////////////////////////////////////////////////////////
    //Grid
    ////////////////////////////////////////////////////////////

    public Color GridBackgroundBG = Color.Cyan;

    //Unfocused  Cell Styling

    public Color CellFG = Color.Black;
    public Color CellBG = Color.White;
    public Color CellFGEmpty = Color.Gray;
    public Color CellBGEmpty = Color.White;
    public Color CellCorrectHighlightFG = Color.Green;
    public Color CellCorrectHighlightBG = Color.White;
    public Color CellIncorrectHighlightFG = Color.Red;
    public Color CellIncorrectHighlightBG = Color.White;
    public char CellEmptyChar = '·';

    public Color BlockFG = Color.Blue;
    public Color BlockBG = Color.Blue;
    public char BlockChar = ' ';

    //Cursor Cell Styling

    public Color CursorHighlightFG = Color.White;
    public Color CursorHighlightBG = Color.Black;

    public Color CursorEmptyHighlightFG = Color.White;
    public Color CursorEmptyHighlightBG = Color.Black;
    public char CursorEmptyHighlightChar = '·';

    public Color CursorCorrectHighlightFG = Color.White;
    public Color CursorCorrectHighlightBG = Color.Green;
    public Color CursorInorrectHighlightFG = Color.White;
    public Color CursorInorrectHighlightBG = Color.Red;


    //Active Cell Styling

    public Color ActiveHighlightFG = Color.Gray;
    public Color ActiveHighlightBG = Color.White;
 
    public Color ActiveEmptyHighlightFG = Color.Black;
    public Color ActiveEmptyHighlightBG = Color.White;
    public char ActiveEmptyHighlightAcrossChar = '·';
    public char ActiveEmptyHighlightDownChar = '·';

    public Color ActiveCorrectHighlightFG = Color.Green;
    public Color ActiveCorrectHighlightBG = Color.White;
    public Color ActiveInorrectHighlightFG = Color.Red;
    public Color ActiveInorrectHighlightBG = Color.White;
 
    //Cross Cell Styling

    public Color CrossHighlightFG = Color.Black;
    public Color CrossHighlightBG = Color.White;

    public Color CrossEmptyHighlightFG = Color.Gray;
    public Color CrossEmptyHighlightBG = Color.White;
    public char CrossEmptyHighlightAcrossChar = '·';
    public char CrossEmptyHighlightDownChar = '·';

    public Color CrossCorrectHighlightFG = Color.Green;
    public Color CrossCorrectHighlightBG = Color.White;
    public Color CrossIncorrectHighlightFG = Color.Red;
    public Color CrossIncorrectHighlightBG = Color.White;

  }
}
