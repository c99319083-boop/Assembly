// Decompiled with JetBrains decompiler
// Type: LeagueTeamOfTheMonth
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class LeagueTeamOfTheMonth
{
  internal static void Calculate(ChosenLeague chosenLeague)
  {
    if (chosenLeague.GamesPlayed < (byte) 3)
      return;
    BestTeam bestTeam = new BestTeam();
    bestTeam.Create(whichStats.eLeagueMonth, chosenLeague.BuildAllPlayersList(), 3);
    BestTeamDictionary bestTeamDict = bestTeam.BestTeamDict;
    int? count = bestTeamDict?.Count;
    if (!count.HasValue || count.GetValueOrDefault() != 11)
      return;
    int month = Game.instance.CurrentDate.Month - 1;
    if (month == 0)
      month = 12;
    chosenLeague.AddTeamOfTheMonth(month, bestTeamDict);
    chosenLeague.AddPlayerOfTheMonth(month, bestTeam.BestPlayers.PlayerIdList, bestTeam.BestPlayers.AveragePerformanceList[0]);
  }
}
