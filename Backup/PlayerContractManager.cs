// Decompiled with JetBrains decompiler
// Type: PlayerContractManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
internal class PlayerContractManager
{
  private List<PlayerData> clubPlayers = new List<PlayerData>(150);

  internal void ExpireContracts()
  {
    foreach (Club club in Game.instance.g_ClubData.Values)
      this.ExpireClubContracts(club);
  }

  private void ExpireClubContracts(Club club)
  {
    bool isUserManaged = club.IsUserManaged;
    int num = 0;
    this.clubPlayers.Clear();
    this.clubPlayers.AddRange<PlayerData>((ReadOnlyList<PlayerData>) club.squad.Players);
    foreach (PlayerData clubPlayer in this.clubPlayers)
    {
      if (clubPlayer.IsContractExpired)
      {
        if (!isUserManaged && !club.squad.CheckCanSparePlayer(clubPlayer))
        {
          clubPlayer.Contract.GenerateNewForUnmanagedClub(club, clubPlayer);
        }
        else
        {
          TransfersController.instance.TransferBidManager.RemoveUnprocessedTransferBids(clubPlayer.Id);
          TransferPlayer transferPlayer = new TransferPlayer();
          transferPlayer.Type = eType.FreeAgent;
          transferPlayer.PlayerId = clubPlayer.Id;
          transferPlayer.ClubBidFromId = (short) -1;
          transferPlayer.ClubBidToId = clubPlayer.ClubId;
          transferPlayer.DisableRefreshClubSquadStatus();
          if (!transferPlayer.CompleteDeal())
            DebugSM.Fail($"Player::ProcessFreeAgents() - Tried to make {clubPlayer.ShortName} ({clubPlayer.Id.ToString()}) a free agent but something went wrong");
          ++num;
        }
      }
    }
    if (num <= 0)
      return;
    club.RefreshAfterSquadChange();
  }
}
