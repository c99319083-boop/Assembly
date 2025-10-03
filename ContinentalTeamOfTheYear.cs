// Decompiled with JetBrains decompiler
// Type: ContinentalTeamOfTheYear
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class ContinentalTeamOfTheYear
{
  internal static void Calculate(Competition comp)
  {
    BestTeam bestTeam = new BestTeam();
    bestTeam.Create(whichStats.eContinentalSeason, comp.BuildAllPlayersList(), 8, comp.ID);
    BestTeamDictionary bestTeamDict = bestTeam.BestTeamDict;
    if (bestTeamDict == null)
      return;
    comp.AddTeamOfTheYear(bestTeamDict);
    int ownPlayerCount = 0;
    foreach (KeyValuePair<int, PlayerForBestTeamList> keyValuePair in bestTeamDict.List)
    {
      foreach (PlayerForBestTeam playerForBestTeam in keyValuePair.Value.List)
      {
        PlayerData playerData = Game.playerData(playerForBestTeam.playerId);
        playerData.AddAward(AwardType.ContiTeamYear, eCompetitionType.Continental, comp.ID);
        if ((int) playerData.ClubId == (int) Game.GetCurrentUserClubID())
          ++ownPlayerCount;
      }
    }
    MessageManager.ContiTeamYear(ownPlayerCount, comp.ID);
  }
}
