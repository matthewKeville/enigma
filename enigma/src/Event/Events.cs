using UI.Model;

namespace Event {

  using Serilog;

  public static class Events {

    public class CrosswordLoadedEventArgs : EventArgs {
      public AppModel AppModel;

      public CrosswordLoadedEventArgs(AppModel appModel) {
         AppModel = appModel;
         Log.Information($"Crossword {appModel.GameModel.CrosswordId} loaded");
      }
    }

    public class FocusClueChangeEventArgs : EventArgs {
      public FocusClueChangeEventArgs() {
         Log.Information($"Focus Clue Changed");
      }
    }

    public class OrientationChangeEventArgs : EventArgs {
      public OrientationChangeEventArgs() {
         Log.Information($"Orientation Changed");
      }
    }

    public class ClueViewChangeEventArgs : EventArgs {
      public ClueViewChangeEventArgs() {
         Log.Information($"Clue View Changed");
      }
    }

    public class CheckChangeEventArgs : EventArgs {
      public CheckChangeEventArgs() {
         Log.Information($"Check Changed");
      }
    }
  
  }

  // not really an event, should be another command abstraction, but here for now

  public class RequestEndCrossword : EventArgs {
    public RequestEndCrossword() {
       Log.Information($"Crossword End Requested");
    }
  }

}
