// Decompiled with JetBrains decompiler
// Type: AuctionBid
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class AuctionBid : TransferBid
{
  private const double TransfersLowDesirability = 0.89999997615814209;
  private const double TransfersHighDesirability = 1.2000000476837158;

  internal int MaximumOffer { get; set; }

  internal float AppealToPlayer { get; set; }

  internal int Desirability { get; set; }

  private TopPlayers topPlayers { get; set; }

  public bool IsBidWithdrawn
  {
    get => (int) Game.instance.Random.GetRandByteLessThan(100) <= this.BidWithdrawalChance;
  }

  public AuctionBid(PlayerData playerData, short clubId, int offer = 0)
  {
    this.PlayerId = playerData.Id;
    this.ClubBidFromId = clubId;
    this.Type = eType.Transfer;
    this.Date = Game.instance.CurrentDate;
    this.ClubBidToId = playerData.ClubId;
    if (offer == 0)
      this.CreateMaximumAndInitialOffers();
    else
      this.Amount = offer;
  }

  public AuctionBid(TransferBid bid)
  {
    this.Copy((TransferBase) bid);
    this.CreateMaximumAndInitialOffers();
    this.Amount = bid.Amount;
    this.Processed = eBidStatus.Unprocessed;
  }

  private void CreateMaximumAndInitialOffers()
  {
    if (this.ClubBidFromData.IsUserManaged)
      return;
    int originalValue = (int) ((double) this.playerData.RequiredTransferBidAmount() * 0.85000002384185791);
    UnlockedManagerTraitData trait;
    if (this.playerData.IsOwnedByManagedClub && ManagerTraitsController.Instance.TryGetTrait(TraitId.SupplyAndDemand, out trait))
      originalValue = (int) Math.Max(0.0f, Helpers.ApplyPercentageModifier((float) originalValue, trait.CurrentLevelData.AffectAmount));
    int num = (int) ((double) originalValue * 0.30000001192092896);
    this.MaximumOffer = originalValue + Game.instance.Random.GetRand() % num;
    this.DetermineDesirability();
    this.Amount = TransfersController.instance.RoundedBidAmount((float) this.MaximumOffer * 0.75f);
  }

  private void DetermineDesirability()
  {
    this.topPlayers = new TopPlayers(this.ClubBidFromData.squad);
    this.Desirability = this.topPlayers.RatingGrowth(this.playerData);
    if (TeamPlayerStrengths.IsGoodReplacement(this.playerData, this.ClubBidFromId))
      this.Desirability = 5;
    int desirability = this.Desirability;
    this.MaximumOffer = desirability <= 1 ? (int) ((double) this.MaximumOffer * 0.89999997615814209) : (desirability >= 5 ? (int) ((double) this.MaximumOffer * 1.2000000476837158) : this.MaximumOffer);
  }

  private int BidWithdrawalChance
  {
    get
    {
      int maxRounds = TransfersController.instance.PlayerAuction.MaxRounds;
      int withdrawalChance;
      switch (TransfersController.instance.PlayerAuction.BidRoundsCompleted)
      {
        case 1:
          int num1;
          switch (maxRounds)
          {
            case 3:
              num1 = 6;
              break;
            case 4:
              num1 = 3;
              break;
            case 5:
              num1 = 2;
              break;
            default:
              num1 = 0;
              break;
          }
          withdrawalChance = num1;
          break;
        case 2:
          int num2;
          switch (maxRounds)
          {
            case 3:
              num2 = 36;
              break;
            case 4:
              num2 = 18;
              break;
            case 5:
              num2 = 10;
              break;
            default:
              num2 = 0;
              break;
          }
          withdrawalChance = num2;
          break;
        case 3:
          int num3;
          switch (maxRounds)
          {
            case 4:
              num3 = 49;
              break;
            case 5:
              num3 = 28;
              break;
            default:
              num3 = 0;
              break;
          }
          withdrawalChance = num3;
          break;
        case 4:
          withdrawalChance = maxRounds != 5 ? 0 : 57;
          break;
        default:
          withdrawalChance = 100;
          break;
      }
      return withdrawalChance;
    }
  }

  public void TryRaiseOffer(int currentBest, bool isLastRound)
  {
    if (!this.IsManagedClubBidFrom && !this.IsCancelled)
    {
      UnlockedManagerTraitData trait;
      if (ManagerTraitsController.Instance.TryGetTrait(TraitId.BiddingWar, out trait) && (double) Game.instance.Random.GetRand(100) <= (double) trait.CurrentLevelData.AffectAmount)
      {
        this.Cancel();
        return;
      }
      int amount = this.Amount;
      if (this.Amount < currentBest)
      {
        int num = TransfersController.instance.RoundedBidSteps((float) currentBest, 1 + Game.instance.Random.GetRand(3));
        int rand = Game.instance.Random.GetRand(TransfersController.instance.RoundedBidStepSize((float) currentBest));
        this.Amount = TransfersController.instance.RoundedBidAmount((float) (currentBest + num + rand));
      }
      int rand1 = Game.instance.Random.GetRand(4);
      if (isLastRound && this.Amount < this.MaximumOffer && rand1 > 2)
        this.Amount = TransfersController.instance.RoundedBidAmount((float) this.MaximumOffer);
      int rand2 = Game.instance.Random.GetRand(15);
      if (this.Amount == 0 || this.Amount > this.MaximumOffer || rand2 < 2)
      {
        if (amount == currentBest)
          this.Amount = amount;
        else
          this.Cancel();
      }
    }
    if (this.ClubBidFromData.CanAffordToBuyPlayer(this.playerData))
      return;
    this.Cancel();
  }

  public void ResetForRoundIfActive()
  {
    if (this.Processed != eBidStatus.UserRejected)
      return;
    this.Processed = eBidStatus.Unprocessed;
  }

  public void RejectAuctionBid(eBidStatus rejectionType) => this.RejectTransferBid(rejectionType);
}
