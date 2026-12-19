using UI.Model;

namespace Event {

  using Serilog;

  public static class ApplicationEvents {

    public class ApplicationEvent : EventArgs {}

    public class CrosswordLoaded : ApplicationEvent {
      public AppModel AppModel;

      public CrosswordLoaded(AppModel appModel) {
         AppModel = appModel;
         Log.Information($"Crossword {appModel.GameModel.CrosswordId} Loaded");
      }
    }

    //Not really an event, fix this
    public class RequestedEnd : ApplicationEvent {
      public RequestedEnd() {
         Log.Information($"Crossword End Requested");
      }
    }

    // public class ClueViewChanged : ApplicationEvent {
    //   public ClueViewChanged() {
    //      Log.Information($"Clue View Changed");
    //   }
    // }
  
  }

  public static class GridModelEvents {

    public class GridModelEvent : EventArgs {}

    public class ActiveGridClueModelChanged : GridModelEvent {
      public ActiveGridClueModelChanged() {
         Log.Information($"Active GridClueModel Changed");
      }
    }

    public class CrossGridClueModelChanged : GridModelEvent {
      public CrossGridClueModelChanged() {
         Log.Information($"Cross GridClueModel Changed");
      }
    }

    public class ActiveGridCharModelChanged : GridModelEvent {
      public ActiveGridCharModelChanged() {
         Log.Information($"Active GridCharModel Changed");
      }
    }

    public class ActiveDirectionChanged : GridModelEvent {
      public ActiveDirectionChanged() {
         Log.Information($"Active Direction Changed");
      }
    }

    public class CheckChangeEventArgs : GridModelEvent {
      public CheckChangeEventArgs() {
         Log.Information($"Check Changed");
      }
    }

  }


}
