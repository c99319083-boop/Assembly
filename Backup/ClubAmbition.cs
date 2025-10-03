// Decompiled with JetBrains decompiler
// Type: ClubAmbition
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ClubAmbition
{
  private const double LeaguePercentOfTopClubs = 0.4;
  private const double LeaguePercentOfMidToTopClubs = 0.6;
  private const double LeaguePercentOfLowToTopClubs = 0.8;
  private const int NumLeagueTitleChallengers = 3;

  public static string GetExpectedLeagueObjective(int numClubs, int expectedLeaguePos)
  {
    int num1 = (int) Math.Ceiling(0.4 * (double) numClubs);
    int num2 = (int) Math.Ceiling(0.6 * (double) numClubs);
    int num3 = (int) Math.Ceiling(0.8 * (double) numClubs);
    if (expectedLeaguePos <= 3)
      return Translation.GetText("objective-title-challenge");
    if (expectedLeaguePos <= num1)
      return Translation.GetText("objective-top-half");
    return expectedLeaguePos <= num2 || expectedLeaguePos <= num3 ? Translation.GetText("objective-mid-table") : Translation.GetText("objective-avoid-relegation");
  }

  public static SeasonObjective GetExpectedLeagueObjective(short clubID)
  {
    int expectedLeaguePosition = ClubAmbition.GetExpectedLeaguePosition(clubID);
    int count = Game.clubData(clubID).ActiveChosenLeague().PredictedStandings.Count;
    int num1 = (int) Math.Ceiling(0.4 * (double) count);
    int num2 = (int) Math.Ceiling(0.6 * (double) count);
    int num3 = (int) Math.Ceiling(0.8 * (double) count);
    if (expectedLeaguePosition <= 3)
      return SeasonObjective.ChallengeForTitle;
    if (expectedLeaguePosition <= num1)
      return SeasonObjective.Playoffs;
    if (expectedLeaguePosition <= num2)
      return SeasonObjective.TopHalfTable;
    return expectedLeaguePosition <= num3 ? SeasonObjective.MidTable : SeasonObjective.BattleRelegation;
  }

  public static int GetExpectedLeaguePosition(short clubId)
  {
    ChosenLeague leagueFromSeason = LeagueList.GetLeagueFromSeason(Club.GetLeagueDataId(clubId));
    int index1 = -1;
    for (int index2 = leagueFromSeason.PredictedStandings.Count - 1; index2 >= 0; --index2)
    {
      if ((int) leagueFromSeason.PredictedStandings[index2].ClubId == (int) clubId)
        index1 = index2;
      if (index1 > -1 && (int) leagueFromSeason.PredictedStandings[index1].Rating < (int) leagueFromSeason.PredictedStandings[index2].Rating)
      {
        index1 = index2 + 1;
        break;
      }
    }
    return index1 + 1;
  }
}
