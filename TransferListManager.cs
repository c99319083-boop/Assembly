// Decompiled with JetBrains decompiler
// Type: TransferListManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class TransferListManager
{
  internal const int ManagedClubMaximumBidsPerRun = 6;
  private const int ManagedClubChanceBidsPerRun = 6;

  public PlayerIdList TransferList { get; } = new PlayerIdList();

  public bool AddToTransferList(int playerId) => this.TransferList.Add(playerId);

  public void RemovePlayerFromTransferList(int playerId) => this.TransferList.Remove(playerId);

  internal bool IsOnTransferOrLoanList(PlayerData playerData)
  {
    return this.IsOnTransferList(playerData) || TransfersController.instance.LoanManager.IsPlayerOnLoanList(playerData);
  }

  public bool IsOnTransferList(PlayerData playerData)
  {
    bool flag = this.TransferList.Contains(playerData.Id);
    if (!playerData.IsFreeAgent && (int) playerData.ClubId != (int) Game.GetCurrentUserClubID())
      flag = flag || playerData.ClubData.TransferList.Contains(playerData.Id);
    return flag;
  }

  public void ProcessManagedClubTransferListedPlayers()
  {
    if (TransfersController.instance.ManagedClubCanReceiveBid)
    {
      int max = 6;
      UnlockedManagerTraitData trait;
      if (ManagerTraitsController.Instance.TryGetTrait(TraitId.AttractiveDeals, out trait))
        max -= (int) trait.CurrentLevelData.AffectAmount;
      foreach (int playerId in this.TransferList.List)
      {
        PlayerData playerData = Game.playerData(playerId);
        if (Game.instance.Random.GetRand(0, max) == 0)
        {
          this.ConsiderBidForUserTransferListedPlayer(playerData);
          if (TransfersController.instance.TransferBidManager.BidsForManagedPlayersThisTurn >= (short) 6)
            break;
        }
      }
    }
    if (Game.instance.Random.GetRand(0, 6) == 0)
      this.MakeBidForUserClubNonListedPlayer();
    if (Game.instance.Random.GetRand(0, 6) != 0)
      return;
    TransfersController.instance.LoanManager.BidForUnmanagedClubListedPlayers();
  }

  private void ConsiderBidForUserTransferListedPlayer(PlayerData playerData)
  {
    if (playerData.IsInjured || TransfersController.instance.TransferBidManager.UnprocessedBidCountForPlayer(playerData.Id) != 0)
      return;
    short currentManagedClubId = Game.instance.CurrentManagedClubId;
    InterestedUnmanagedClubsForPlayer unmanagedClubsForPlayer = new InterestedUnmanagedClubsForPlayer();
    unmanagedClubsForPlayer.Process(playerData);
    if (unmanagedClubsForPlayer.ClubsInterested.Count == 0)
    {
      List<short> list = TransfersController.instance.PartnerClubs(currentManagedClubId, RatingBandingGroup.MinAverageRating(playerData));
      if (list.Count <= 0)
        return;
      list.Shuffle<short>();
      foreach (short fromClubId in list)
      {
        if (TransfersController.instance.TransferBidManager.TryBidForPlayer(playerData, fromClubId) && Game.instance.Random.GetRand(100) < 25)
          break;
      }
    }
    else
      TransfersController.instance.TransferBidManager.FindClubToBidForPlay(playerData, unmanagedClubsForPlayer.ClubsInterested, Game.instance.Random.GetRand(6));
  }

  private void MakeBidForUserClubNonListedPlayer()
  {
    PlayerSquad squad = Game.instance.g_ClubData[(int) Game.instance.CurrentManagedClubId].squad;
    PlayerData playerData = squad[Game.instance.Random.GetRand(squad.Count - 1)];
    if (!playerData.IsBidable)
      return;
    InterestedUnmanagedClubsForPlayer unmanagedClubsForPlayer = new InterestedUnmanagedClubsForPlayer();
    unmanagedClubsForPlayer.Process(playerData, true);
    if (unmanagedClubsForPlayer.ClubsInterested.Count <= 0)
      return;
    TransfersController.instance.TransferBidManager.FindClubToBidForPlay(playerData, unmanagedClubsForPlayer.ClubsInterested);
  }
}
