namespace CodeChallenges;

public class PlayGame
{
  private readonly long playerA;
  private readonly long playerB;

  public PlayGame(long numberA, long numberB)
  {
    playerA = numberA;
    playerB = numberB;
  }

  public int Play()
  {
    var resultA = ReduceNumber(playerA);
    var resultB = ReduceNumber(playerB);

    return resultA.Where(resultB.Contains).Count();
  }

  private List<long> ReduceNumber(long num)
  {
    var results = new List<long>();
    if (num % 2 == 1)
    {
      results.Add(0);
      return results;
    }

    var doContinue = true;
    while (doContinue)
    {
      var res = num / 2;
      results.Add(res);
      num -= res;

      if (num % 2 == 1)
      {
        doContinue = false;
      }
    }

    return results;
  }
}
