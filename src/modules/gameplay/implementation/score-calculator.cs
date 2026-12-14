namespace gameplay.implementation;

internal static class ScoreCalculator
{
    public const int DrawerPointsPerCorrectGuess = 25;

    public static int CalculateGuesserPoints(int correctOrderIndex)
        => Math.Max(20, 100 - Math.Max(0, correctOrderIndex) * 20);
}
