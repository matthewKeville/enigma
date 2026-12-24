namespace Services.CrosswordInstaller {

    using Entity;
    using Enums;
    using Logging;
    using Serilog;
    using Services.CrosswordService;
    using System.IO;
    using System.Text.Json;
    using static Enums.Directions;

    public class CrosswordInstallerService {

    private DatabaseContext _dbCtx;
    private CrosswordService crosswordService;
    private static ILogger _logger = Logger.For<CrosswordInstallerService>();

    public CrosswordInstallerService(DatabaseContext dbCtx, CrosswordService crosswordService) {
      this._dbCtx = dbCtx;
      this.crosswordService = crosswordService;
    }

    public class ClueJson { 
      public int X { get; set; }
      public int Y { get; set; }
      public int I { get; set; }
      public string D { get; set; }
      public string Prompt { get; set; }
      public string Answer { get; set; }
      public override string ToString() { 
        return $"{X},{Y},{I},{D},{Prompt},{Answer}";
      }
    }

    public class CrosswordJson {
      public int Columns { get; set; }
      public int Rows { get; set; }
      public List<ClueJson> Clues { get; set; }
      public string Title { get; set; }
      public string Author { get; set; }
      public override string ToString() { 
        string result = $"{Columns},{Rows},{Title},{Author}";
        return (result + string.Join(", ",Clues));

      }
    }

    public void InstallFromJsonFile(string path) {

      _logger.Information("installing crossword");
      string jsonText = File.ReadAllText(path);
      var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
      CrosswordJson? crosswordJsonOpt = JsonSerializer.Deserialize<CrosswordJson>(jsonText,options);
      if ( crosswordJsonOpt == null ) {
        throw new Exception("couldn't serialize");
      }
      CrosswordJson crosswordJson = (CrosswordJson) crosswordJsonOpt;


      ///

      List<Clue> clues = new List<Clue>();


      List<GridChar> chars = Enumerable
        .Range(0,crosswordJson.Rows*crosswordJson.Columns)
        .Select( i => new GridChar () 
            { 
              IsBlock = true,
              X = i % crosswordJson.Columns,
              Y = i / crosswordJson.Columns,
            }
        )
        .ToList();

      foreach (  ClueJson jclue in crosswordJson.Clues ) {

        //Clue transformation

        Clue clue = 
          new Clue() {
            I = jclue.I,
            X = jclue.X,
            Y = jclue.Y,
            Direction = jclue.D == "across" ? Direction.Across : Direction.Down,
            Prompt = jclue.Prompt,
            Answer = jclue.Answer
          };

        clues.Add(clue);

        //GridChar transformation

        if (clue.Direction == Direction.Across) {

          int step = 0;
          foreach ( char c in clue.Answer ) {

            int flatIndex= (clue.Y * crosswordJson.Columns) + (clue.X) + step;
            GridChar refChar = chars[flatIndex];

            refChar.IsBlock = false;
            refChar.X = clue.X + step;
            refChar.Y = clue.Y;
            refChar.AnswerChar = c;

            step++;

          } 

        } else {

          int step = 0;
          foreach ( char c in clue.Answer ) {

            int flatIndex = ((clue.Y + step) * crosswordJson.Columns) + clue.X;
            GridChar refChar = chars[flatIndex];

            refChar.IsBlock = false;
            refChar.X = clue.X;
            refChar.Y = clue.Y + step;
            refChar.AnswerChar = c;
            refChar.UserChar = ' ';

            step++;

          } 

        }

      }


      Crossword crossword = new Crossword() {
        Type = "Testing",
        Title = crosswordJson.Title,
        //Published = fetch.ReleaseDate,
        Rows = crosswordJson.Rows,
        Columns = crosswordJson.Columns,
        GridChars = chars,
        Clues = clues
      };

      crosswordService.AddCrossword(crossword);

    }

  }
}
