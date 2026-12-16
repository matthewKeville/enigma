using Terminal.Gui;

namespace Settings.Theme {

  public class Theme {

    //testing true color
   
    public static Color TruePurple = new(0xA0, 0x50, 0xFF);
    
    public static Color TrueOrange = new(0xFF, 0x99, 0x00);

    //16 Color

    public static ColorScheme GlobalColorScheme = new ColorScheme(
        new Terminal.Gui.Attribute(Color.White,Color.Green),
        new Terminal.Gui.Attribute(Color.White,Color.Green),
        new Terminal.Gui.Attribute(Color.White,Color.Green),
        new Terminal.Gui.Attribute(Color.White,Color.Green),
        new Terminal.Gui.Attribute(Color.White,Color.Green)
    );

    ////////////////////////////////////////////////////////////
    //Clues
    ////////////////////////////////////////////////////////////

    public Color CluesBackgroundBG = ColorName.White;
    public Color CluesTableBackgroundBG = ColorName.White;

    public Color CluesHeaderFG = ColorName.Black;
    public Color CluesHeaderBG = ColorName.White;

    public Color FocusedClueFG = ColorName.Black;
    public Color FocusedClueBG = ColorName.White;

    public Color CrossClueFG = ColorName.Black;
    public Color CrossClueBG = ColorName.White;

    public Color InactiveClueFG = ColorName.Gray;
    public Color InactiveClueBG = ColorName.White;

    ////////////////////////////////////////////////////////////
    //Grid
    ////////////////////////////////////////////////////////////

    public Color GridBackgroundBG = Color.Cyan;

    //Unfocused  Cell Styling

    public Color CellFG = ColorName.Black;
    public Color CellBG = ColorName.White;
    public Color CellFGEmpty = ColorName.Gray;
    public Color CellBGEmpty = ColorName.White;
    public Color CellCorrectHighlightFG = ColorName.Green;
    public Color CellCorrectHighlightBG = ColorName.White;
    public Color CellIncorrectHighlightFG = ColorName.Red;
    public Color CellIncorrectHighlightBG = ColorName.White;
    public char CellEmptyChar = '·';

    public Color BlockFG = ColorName.Blue;
    public Color BlockBG = ColorName.Blue;
    public char BlockChar = ' ';

    //Cursor Cell Styling

    public Color CursorHighlightFG = ColorName.White;
    public Color CursorHighlightBG = ColorName.Black;

    public Color CursorEmptyHighlightFG = ColorName.White;
    public Color CursorEmptyHighlightBG = ColorName.Black;
    public char CursorEmptyHighlightChar = '·';

    public Color CursorCorrectHighlightFG = ColorName.White;
    public Color CursorCorrectHighlightBG = ColorName.Green;
    public Color CursorInorrectHighlightFG = ColorName.White;
    public Color CursorInorrectHighlightBG = ColorName.Red;


    //Active Cell Styling

    public Color ActiveHighlightFG = ColorName.Gray;
    public Color ActiveHighlightBG = ColorName.White;
 
    public Color ActiveEmptyHighlightFG = ColorName.Black;
    public Color ActiveEmptyHighlightBG = ColorName.White;
    public char ActiveEmptyHighlightAcrossChar = '·';
    public char ActiveEmptyHighlightDownChar = '·';

    public Color ActiveCorrectHighlightFG = ColorName.Green;
    public Color ActiveCorrectHighlightBG = ColorName.White;
    public Color ActiveInorrectHighlightFG = ColorName.Red;
    public Color ActiveInorrectHighlightBG = ColorName.White;
 
    //Cross Cell Styling

    public Color CrossHighlightFG = ColorName.Black;
    public Color CrossHighlightBG = ColorName.White;

    public Color CrossEmptyHighlightFG = ColorName.Gray;
    public Color CrossEmptyHighlightBG = ColorName.White;
    public char CrossEmptyHighlightAcrossChar = '·';
    public char CrossEmptyHighlightDownChar = '·';

    public Color CrossCorrectHighlightFG = ColorName.Green;
    public Color CrossCorrectHighlightBG = ColorName.White;
    public Color CrossIncorrectHighlightFG = ColorName.Red;
    public Color CrossIncorrectHighlightBG = ColorName.White;

  }
}
