// Decompiled with JetBrains decompiler
// Type: BigPlayers
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class BigPlayers
{
  public PlayerIdList PlayersList { get; set; } = new PlayerIdList();

  public int PlayersYear { get; set; }

  private List<short> BigClubs { get; set; } = new List<short>();

  private InterestedUnmanagedClubsForPlayer InterestedUnmanagedClubs { get; set; } = new InterestedUnmanagedClubsForPlayer();

  public void SetupBigPlayers()
  {
    int year = Game.instance.CurrentDate.Year;
    if (year <= this.PlayersYear)
      return;
    this.PlayersYear = year;
    this.PlayersList.Clear();
    foreach (PlayerData playerData in Game.instance.g_PlayerData.Values)
    {
      if (playerData.IsSuitableBigPlayer)
        this.PlayersList.Add(playerData.Id);
    }
  }

  internal void RemovePlayer(int playerId) => this.PlayersList.Remove(playerId);

  internal void TryProcess(CountryAssociationID assocId, List<short> potentialClubs)
  {
    if (!Game.instance.g_association[assocId].IsBigPlayerBidPeriod)
      return;
    this.Process(potentialClubs);
  }

  private void Process(List<short> potentialClubs)
  {
    this.SetupBigClubs(potentialClubs);
    this.PlayersList.Shuffle();
    int num = 0;
    foreach (int playerId in this.PlayersList.List)
    {
      PlayerData playerData = Game.playerData(playerId);
      if (playerData.IsEligibleForTransferBids)
      {
        this.InterestedUnmanagedClubs.Process(playerData, partnerClubs: this.BigClubs);
        short clubId;
        if (this.InterestedUnmanagedClubs.TryTransferBigPlayer(out clubId))
        {
          this.BigClubs.Remove(clubId);
          if (num++ > 4)
            break;
        }
      }
    }
  }

  private void SetupBigClubs(List<short> potentialClubs)
  {
    this.BigClubs.Clear();
    DateTime dateTime = Game.instance.CurrentDate.AddDays(-7.0);
    foreach (short potentialClub in potentialClubs)
    {
      Club club = Game.instance.g_ClubData[(int) potentialClub];
      if (club.transferTier < (byte) 4 && !TransfersController.instance.TransferBidManager.ClubHasSentBidInProgress(potentialClub) && !(club.LastTransferInDate > dateTime))
        this.BigClubs.Add(potentialClub);
    }
  }
}
