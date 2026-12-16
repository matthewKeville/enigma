namespace Services.CommandServices {

public static class HelpCommandService {
 
  /*
   *  Not loving this implementation. Perhaps I can do a similar thing
   *  to the NYT fetcher, where this uses reflection to look at
   *  a CommadMethod abstraction and hook into a decorator for the exposed
   *  functions. This way the info is scoped into the command.
   */
  public static void Help() {

    Console.WriteLine("Available Commands");
    Console.WriteLine();
    Console.WriteLine("help".PadRight(40) + "display this menu");
    Console.WriteLine("list".PadRight(40) + "list installed crosswords");
    Console.WriteLine("start".PadRight(40) + "start the interactive crossword player");

  }

}

} 

