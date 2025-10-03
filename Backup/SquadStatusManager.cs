// Decompiled with JetBrains decompiler
// Type: SquadStatusManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class SquadStatusManager
{
  private ClubSquadStatusManager clubStatusManager = new ClubSquadStatusManager((IClubSquadStatusManagerConfig) new AverageClubSquadStatusConfig());

  public ePlayerSquadStatus GetProjectedSquadStatusForNewPlayer(
    PlayerSquad squad,
    PlayerData transferPlayerData)
  {
    return this.clubStatusManager.GetProjectedSquadStatusForNewPlayer(squad, transferPlayerData);
  }

  public void InitSquadStatusesForUserClub(PlayerSquad squad)
  {
    foreach (KeyValuePair<int, ePlayerSquadStatus> playerSquadStatu in this.clubStatusManager.CalculatePlayerSquadStatuses(squad).PlayerSquadStatus)
      Game.playerData(playerSquadStatu.Key).SquadStatus = playerSquadStatu.Value != ePlayerSquadStatus.NotNeeded ? playerSquadStatu.Value : ePlayerSquadStatus.Backup;
  }

  public void SetSquadStatusesForAIClubPlayers(PlayerSquad squad)
  {
    foreach (KeyValuePair<int, ePlayerSquadStatus> playerSquadStatu in this.clubStatusManager.CalculatePlayerSquadStatuses(squad).PlayerSquadStatus)
      Game.playerData(playerSquadStatu.Key).SquadStatus = playerSquadStatu.Value;
  }

  public void SetExpectedSquadStatusesForManagedClub(PlayerSquad squad)
  {
    foreach (KeyValuePair<int, ePlayerSquadStatus> playerSquadStatu in this.clubStatusManager.CalculatePlayerSquadStatuses(squad).PlayerSquadStatus)
    {
      PlayerData playerData = Game.playerData(playerSquadStatu.Key);
      if (!playerData.IsTransferBanned)
        playerData.StatusInfo.ExpectedSquadStatus = playerSquadStatu.Value;
    }
  }
}
