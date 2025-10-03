// Decompiled with JetBrains decompiler
// Type: InterestedUnmanagedClubsForPlayer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class InterestedUnmanagedClubsForPlayer
{
  private const int MaxInterestedClubs = 6;
  private const byte BigTransferMinPlayerScoreForClub = 45;

  internal List<Club> ClubsInterested { get; } = new List<Club>();

  internal PlayerData PlayerData { get; set; }

  private int Age { get; set; }

  private int CurrentValue { get; set; }

  private int PotentialRating { get; set; }

  private Club PotentialClub { get; set; }

  private DateTime oneWeekAgo { get; set; }

  private void Initialise(PlayerData playerData)
  {
    this.PlayerData = playerData;
    this.oneWeekAgo = Game.instance.CurrentDate.AddSeconds(604800.0);
    this.ClubsInterested.Clear();
    this.Age = this.PlayerData.Age;
    this.CurrentValue = this.PlayerData.Value;
    if (this.PlayerData.IsTransferBanned)
      return;
    this.PotentialRating = (int) this.PlayerData.SupposedPotential;
  }

  internal void Process(
    PlayerData playerData,
    bool runConcernChecks = false,
    List<short> partnerClubs = null,
    bool isAuction = false)
  {
    this.Initialise(playerData);
    Club club;
    Game.instance.g_ClubData.TryGetValue((int) this.PlayerData.ClubId, out club);
    if (partnerClubs == null && club != null)
      partnerClubs = this.CalcPartnerClubs(playerData);
    if (partnerClubs == null)
      return;
    bool flag = !TransfersController.instance.CanMakeBidOrLoanBidForPlayer(this.PlayerData.Id);
    short currentManagedClubId = Game.instance.CurrentManagedClubId;
    foreach (short partnerClub in partnerClubs)
    {
      this.PotentialClub = Game.clubData(partnerClub);
      if ((int) partnerClub != (int) this.PlayerData.ClubId && TransfersController.instance.ActiveClubList[(int) partnerClub] && (int) partnerClub != (int) currentManagedClubId && this.PotentialClub.transferTier != (byte) 0 && (isAuction || !this.PotentialClub.RandomChanceToOnlySignPlayersOfSameCountry() || this.PlayerData.IsFromOrInSameCountryAs(this.PotentialClub)) && (!flag || TransfersController.instance.CanMakeBidOrLoanBidForPlayer(this.PlayerData.Id, partnerClub)) && (isAuction || club == null || club.WillSellPlayer(this.PlayerData)))
      {
        PlayerTransferSuitability transferSuitability = this.PotentialClub.TransferAI.IsPlayerSuitable(this.PlayerData, this.PotentialClub.ConsiderSigningWonderKid);
        if ((isAuction || transferSuitability == PlayerTransferSuitability.Success) && (isAuction || this.PotentialClub.TransferAI.IsPlayerCostEffective(this.PlayerData, this.PotentialClub.TransferBudget)) && (!runConcernChecks || !this.PlayerData.RunConcernChecks(this.PotentialClub.ID)))
          this.ClubsInterested.Add(this.PotentialClub);
      }
    }
    if (!isAuction)
      this.ClubsInterested.Shuffle<Club>();
    if (this.ClubsInterested.Count > 6)
      this.ClubsInterested.RemoveRange(6, this.ClubsInterested.Count - 6);
    this.ClubsInterested.RemoveDuplicates<Club>();
  }

  internal List<short> CalcPartnerClubs(PlayerData playerData)
  {
    Club clubData = playerData.ClubData;
    List<short> clubIdList = clubData.Association.GetClubIdList();
    if ((playerData.WillMoveOverseas || playerData.IsSuitableBigPlayer) && clubIdList != null)
      clubIdList.AddRange((IEnumerable<short>) Game.instance.g_ClubData.AllClubsTransferTier(Math.Max(7, (int) clubData.transferTier)));
    return clubIdList;
  }

  internal bool TryTransferBigPlayer(out short clubId)
  {
    foreach (Club club in this.ClubsInterested)
    {
      if (club.transferTier <= (byte) 3 && (this.PlayerData.ClubId == (short) 0 || (int) this.PlayerData.ClubData.transferTier > (int) club.transferTier || !this.PlayerData.WillOnlyConsiderTransferToBiggerClub) && this.PlayerData.RatingForClub(club.ID) >= 45 && club.WillBuyPlayers(this.oneWeekAgo) && !this.PlayerData.IsFreeAgent && !club.AreBitterRivals(this.PlayerData.ClubId) && TransfersController.instance.TransferBidManager.PlaceTransferBid(club.ID, this.PlayerData, (float) this.PlayerData.RequiredTransferBidAmount()))
      {
        club.LastTransferInDate = Game.instance.CurrentDate;
        this.AddToLog(this.PlayerData.RequiredTransferBidAmount(), club.ID);
        clubId = club.ID;
        return true;
      }
    }
    clubId = (short) -1;
    return false;
  }

  private void AddToLog(int fee, short clubId)
  {
  }
}
