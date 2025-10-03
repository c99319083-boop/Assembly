// Decompiled with JetBrains decompiler
// Type: LeaguePlaymaker
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class LeaguePlaymaker
{
  internal static void Calculate(ChosenLeague _chosenLeague)
  {
    int num1 = 0;
    int num2 = -1;
    foreach (PlayerData playerData in Game.instance.g_PlayerData.Values)
    {
      if (!playerData.IsGoalKeeper && !playerData.IsRetired)
      {
        StatContainer statContainer = playerData.CareerStats.CurrentLeagueStats(_chosenLeague.LeagueDataID);
        if (statContainer != null && statContainer.GetStat(StatType.Assist) > num1)
        {
          num1 = statContainer.GetStat(StatType.Assist);
          num2 = playerData.Id;
        }
      }
    }
    if (num2 == -1)
      return;
    Game.playerData(num2).AddAward(AwardType.LeaguePlaymaker, eCompetitionType.League, (CompetitionID) _chosenLeague.LeagueDataID);
    if (!_chosenLeague.IsUserLeague)
      return;
    MessageManager.LeaguePlaymaker(_chosenLeague.LeagueDataID, num2);
  }
}
