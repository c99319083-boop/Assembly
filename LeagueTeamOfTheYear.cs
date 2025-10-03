// Decompiled with JetBrains decompiler
// Type: LeagueTeamOfTheYear
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class LeagueTeamOfTheYear
{
  internal static void Calculate(ChosenLeague chosenLeague)
  {
    BestTeam bestTeam = new BestTeam();
    bestTeam.Create(whichStats.eLeagueSeason, chosenLeague.BuildAllPlayersList(), (int) (0.66 * (double) chosenLeague.GamesPlayed));
    BestTeamDictionary bestTeamDict = bestTeam.BestTeamDict;
    if (bestTeamDict == null)
      return;
    chosenLeague.AddTeamOfTheYear(bestTeamDict);
    int ownPlayerCount = 0;
    foreach (KeyValuePair<int, PlayerForBestTeamList> keyValuePair in bestTeamDict.List)
    {
      foreach (PlayerForBestTeam playerForBestTeam in keyValuePair.Value.List)
      {
        PlayerData playerData = Game.playerData(playerForBestTeam.playerId);
        playerData.AddAward(AwardType.LeagueTeamYear, eCompetitionType.League, (CompetitionID) chosenLeague.LeagueDataID);
        if ((int) playerData.ClubId == (int) Game.GetCurrentUserClubID())
          ++ownPlayerCount;
      }
    }
    int playerId = bestTeam.BestGoalkeepers.PlayerIdList[0];
    Game.playerData(playerId).AddAward(AwardType.LeagueGoldenGlove, eCompetitionType.League, (CompetitionID) chosenLeague.LeagueDataID);
    List<int> playerIdList1 = bestTeam.BestPlayers.PlayerIdList;
    Game.playerData(playerIdList1[0]).AddAward(AwardType.LeaguePlayerYear, eCompetitionType.League, (CompetitionID) chosenLeague.LeagueDataID);
    List<int> playerIdList2 = bestTeam.BestU23Players.PlayerIdList;
    if (playerIdList2.Count > 2)
      Game.playerData(playerIdList2[0]).AddAward(AwardType.LeagueYoungPlayerYear, eCompetitionType.League, (CompetitionID) chosenLeague.LeagueDataID);
    if (chosenLeague.IsUserLeague)
    {
      MessageManager.LeagueGoldenGlove(chosenLeague.LeagueDataID, playerId);
      MessageManager.LeagueTeamYear(chosenLeague.LeagueDataID, ownPlayerCount);
      MessageManager.LeaguePlayerYear(chosenLeague.LeagueDataID, playerIdList1);
      if (playerIdList2.Count > 2)
        MessageManager.LeagueYoungPlayerYear(chosenLeague.LeagueDataID, playerIdList2);
    }
    int count = playerIdList2.Count;
  }
}
