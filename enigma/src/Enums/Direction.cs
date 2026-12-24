namespace Enums {
  public static class Directions {
    public enum Direction {
      Across,
      Down
    }
    public static Direction Swap(Direction direction) {
      return direction == Direction.Across ? Direction.Down : Direction.Across;
    }
  }
}
