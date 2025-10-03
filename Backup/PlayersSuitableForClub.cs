// Decompiled with JetBrains decompiler
// Type: PlayersSuitableForClub
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
internal class PlayersSuitableForClub
{
  private const byte ManagedClubPlayerBidBufferDaysMinimum = 21;
  private const byte ManagedClubPlayerBidBufferDaysMaximum = 35;

  private Club ClubToData { get; set; }

  internal CandidateList SuitablePlayerIds { get; set; } = new CandidateList();

  private int GameYear { get; set; }

  private CandidateList CandidateList { get; set; } = new CandidateList();

  private int SearchWiderForPosition { get; set; }

  internal void CreateTransferTargetListForClub(Club clubMakingBidData, List<short> clubBidToList)
  {
    Game.instance.CurrentDate.AddDays(-7.0);
    this.ClubToData = clubMakingBidData;
    this.SearchWiderForPosition = clubMakingBidData.ConsecutiveWeeksRequiringTransfer > 0 ? (int) clubMakingBidData.TransferAI.TransferSearchPosition : 0;
    this.SuitablePlayerIds.Clear();
    foreach (int clubBidTo in clubBidToList)
    {
      Club clubBidToData = Game.clubData((short) clubBidTo);
      if (clubBidTo != (int) clubMakingBidData.ID && clubMakingBidData.League.IsLeagueValidTransferPartner(clubBidToData.LeagueID))
      {
        this.BuildClubCandidateList(clubBidToData);
        this.ProcessClubCandidateList();
      }
    }
    this.SuitablePlayerIds.Sort();
  }

  internal void BuildClubCandidateList(Club clubBidToData)
  {
    this.CandidateList.Clear();
    foreach (int transfer in clubBidToData.TransferList)
      this.CandidateList.Add(Game.playerData(transfer));
    foreach (int playerId in clubBidToData.MostSoughtAfterPlayers.List)
      this.CandidateList.Add(Game.playerData(playerId));
    if (this.SearchWiderForPosition == 0)
      return;
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) clubBidToData.squad.Players)
    {
      if (!player.IsOnLoan && (player.Position & this.SearchWiderForPosition) > 0)
        this.CandidateList.Add(player);
    }
  }

  private void ProcessClubCandidateList()
  {
    this.GameYear = Game.instance.CurrentDate.Year;
    bool playersOfSameCountry = this.ClubToData.RandomChanceToOnlySignPlayersOfSameCountry();
    for (int i = this.CandidateList.Count - 1; i >= 0; --i)
    {
      PlayerData candidate = this.CandidateList[i];
      if (!candidate.IsFreeAgent && (int) this.ClubToData.ID != (int) candidate.ClubId && !candidate.IsTransferBanned && !candidate.IsRetiring && (!playersOfSameCountry || candidate.IsFromOrInSameCountryAs(this.ClubToData)) && !TransfersController.instance.HasPlayerTransfersInProgress(candidate.Id) && !this.ClubToData.AreBitterRivals(candidate.ClubId) && this.ShouldBidForUserPlayer(candidate) && RGYBCodeHelpers.IsPlayerCompatibleWithClubChance(this.ClubToData.RGYBCode, candidate.RGYBCode) && TransfersController.instance.TransferBidManager.GetTransferBid(this.ClubToData.ID, candidate.Id) == null && this.ClubToData.TransferAI.IsPlayerSuitable(candidate, this.ClubToData.ConsiderSigningWonderKid) == PlayerTransferSuitability.Success && this.ClubToData.TransferBudget >= candidate.Value && candidate.ClubData.WillSellPlayer(candidate) && this.ClubToData.TransferAI.IsPlayerCostEffective(candidate, this.ClubToData.TransferBudget) && this.IsPlayerSuitableForClub(candidate, this.ClubToData))
        this.SuitablePlayerIds.Add(candidate);
    }
  }

  private bool IsPlayerSuitableForClub(PlayerData player, Club biddingClub)
  {
    if (player.ClubId == (short) -1)
      return true;
    if (player.Age > 32 /*0x20*/)
    {
      int associationId1 = (int) biddingClub.AssociationId;
      CountryAssociationID? associationId2 = player.ClubData?.AssociationId;
      int valueOrDefault = (int) associationId2.GetValueOrDefault();
      if (!(associationId1 == valueOrDefault & associationId2.HasValue))
      {
        Club clubData1 = player.ClubData;
        if ((clubData1 != null ? (clubData1.AssociationId == CountryAssociationID.USA ? 1 : 0) : 0) == 0)
        {
          Club clubData2 = player.ClubData;
          if ((clubData2 != null ? (clubData2.AssociationId == CountryAssociationID.SaudiArabia ? 1 : 0) : 0) == 0)
            goto label_7;
        }
        return false;
      }
    }
label_7:
    return player.IsAIClubGoodEnoughForTransfer(biddingClub);
  }

  private bool ShouldBidForUserPlayer(PlayerData playerData)
  {
    return (int) playerData.ClubId != (int) Game.instance.CurrentManagedClubId || !(playerData.LastBidDate >= Game.instance.CurrentDate.AddSeconds((double) -(86400 * Game.instance.Random.GetRand(21, 35))));
  }
}
