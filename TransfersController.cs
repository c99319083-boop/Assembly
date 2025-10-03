// Decompiled with JetBrains decompiler
// Type: TransfersController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

#nullable disable
public class TransfersController
{
  private const byte MaximumClubsInterestedInPlayer = 5;
  public const byte ClubNumTopPlayers = 5;

  public static TransfersController instance { get; set; }

  public bool BypassAgentFee => CustomerDataController.Instance.IsUltimateEditionUser;

  public TransferWindowHandler TransferWindowHandler { get; } = new TransferWindowHandler();

  public TransferTierList TransferTierList { get; } = new TransferTierList();

  public TransferBidManager TransferBidManager { get; } = new TransferBidManager();

  internal PlayersSuitableForClub PlayersSuitableForClub { get; } = new PlayersSuitableForClub();

  public LoanManager LoanManager { get; } = new LoanManager();

  private DateTime LastDateTransfersProcessed { get; set; } = DateTime.MinValue;

  public Dictionary<int, ListInt> PlayerDataClubsInterested { get; } = new Dictionary<int, ListInt>();

  public PendingTransferList PendingTransferList { get; } = new PendingTransferList();

  public BigPlayers BigPlayers { get; } = new BigPlayers();

  private DateTime OneWeekAgo { get; set; }

  public TransferHistoryManager HistoryManager { get; } = new TransferHistoryManager();

  public TransferListManager TransferListManager { get; } = new TransferListManager();

  internal RefusedBidList RefusedBidHistoryList { get; set; } = new RefusedBidList();

  internal PlayerAuction PlayerAuction { get; } = new PlayerAuction();

  internal PlayerIdList FreeAgents => this.FreeAgentManager.AvailablePlayersList;

  internal List<int> PlayerIdsLoanedOutByClub(int clubId)
  {
    return this.LoanManager.ReturnManager.PlayerIdsLoanedOutByClub(clubId);
  }

  internal List<PlayerData> PlayersLoanedOutByClub(int clubId)
  {
    return this.LoanManager.ReturnManager.PlayersLoanedOutByClub(clubId);
  }

  internal bool IsFreeAgent(int playerId) => this.FreeAgentManager.IsFreeAgent(playerId);

  public static TransfersController GetInstance()
  {
    if (TransfersController.instance == null)
      TransfersController.instance = new TransfersController();
    return TransfersController.instance;
  }

  internal void PostLoad()
  {
    this.TransferTierList.Initialise();
    this.Initialise(Game.instance.CurrentDate);
  }

  public void RemoveFromTransferAvailabilityLists(int playerId)
  {
    this.TransferListManager.RemovePlayerFromTransferList(playerId);
    this.LoanManager.RemovePlayerFromLoanList(playerId);
    this.BigPlayers.RemovePlayer(playerId);
  }

  public bool IsEligibleForTransferBids(int playerId)
  {
    return this.TransferBidManager.UnprocessedBidCountForPlayer(playerId) == 0 && !this.HasPlayerTransfersInProgress(playerId);
  }

  public void SendMessages()
  {
    this.TransferWindowHandler.SendTransferWindowInfoMessages();
    Game.instance.CurrentManagedClub.SendPlayerRetirementWarningMessages();
  }

  public void Initialise(DateTime currentDate)
  {
    this.LastDateTransfersProcessed = currentDate;
    this.TransferWindowHandler.Initialise();
    this.SetupActiveClubList();
  }

  private void SetupActiveClubList()
  {
    foreach (LeagueData leagueData in Game.instance.g_LeagueData.Values)
    {
      foreach (ClubStaticData club in leagueData.Clubs)
        this.ActiveClubList[(int) club.ID] = true;
    }
  }

  private void InitProfileLists(bool createOriginalProfile = false)
  {
    ClubList.InitProfileLists(createOriginalProfile);
    this.BigPlayers.SetupBigPlayers();
    this.RebuildMostSoughtAfterPlayers();
  }

  internal void PlayerRetired(int playerId)
  {
    this.TransferBidManager.RemoveAllBidsForPlayer(playerId);
    this.RemoveFromTransferAvailabilityLists(playerId);
    this.FreeAgentManager.Remove(playerId);
  }

  public async Task<bool> Process()
  {
    if (this.LastDateTransfersProcessed == DateTime.MinValue)
      this.Initialise(Game.instance.CurrentDate);
    Association association = Game.instance.CurrentManagedClub.Association;
    if (association.IsFirstDayOfTransferWindow || this.BigPlayers.PlayersYear == 0)
    {
      this.RefusedBidHistoryList.BidsList.Clear();
      this.InitProfileLists(this.BigPlayers.PlayersYear == 0);
      this.ResetTransferCounts();
      if (association.IsPreSeasonWindow)
        this.LoanManager.NewSeason();
    }
    int messageCountBeforeTransfers = Game.instance.CurrentManagedClub.messages.Count;
    this.TransferBidManager.BidsForManagedPlayersThisTurn = (short) 0;
    int savedSeed = Game.instance.Random.GetSeed();
    Game.instance.Random.SetSeed((int) Game.instance.CurrentDate.ToFileTimeUtc() + Game.instance.Seed);
    bool isLastDay = Game.CurrentUserClubAssociation.IsLastDayOfTransferWindow;
    if (isLastDay)
      LeagueList.RecalcFanbaseSize();
    await this.ProcessAll(eLastDayPhase.Morning, isLastDay);
    if (isLastDay)
    {
      await this.ProcessAll(eLastDayPhase.Afternoon);
      await this.ProcessAll(eLastDayPhase.Late);
      await this.ProcessAll(eLastDayPhase.Late);
    }
    Game.instance.Random.SetSeed(savedSeed);
    return messageCountBeforeTransfers != Game.instance.CurrentManagedClub.messages.Count;
  }

  private void ResetTransferCounts()
  {
    foreach (LeagueData leagueData in Game.instance.g_LeagueData.Values)
    {
      foreach (Club club in leagueData.Clubs)
      {
        club.NumPlayersBought = 0;
        club.NumBigPlayersSold = 0;
        club.ConsecutiveWeeksRequiringTransfer = 0;
      }
    }
  }

  internal int RoundedBidAmount(float bidAmount)
  {
    bidAmount = (double) bidAmount > 1000000.0 ? ((double) bidAmount > 5000000.0 ? (float) MonetaryHelpers.toNearest((double) bidAmount, 1000000.0) : (float) MonetaryHelpers.toNearest((double) bidAmount, 100000.0)) : (float) MonetaryHelpers.toNearest((double) bidAmount, 10000.0);
    return (int) Math.Max(bidAmount, 1000f);
  }

  internal int RoundedBidSteps(float bidAmount, int howMany = 1)
  {
    if ((double) bidAmount <= 100000.0)
      return 1000 * howMany;
    if ((double) bidAmount <= 1000000.0)
      return 10000 * howMany;
    return (double) bidAmount <= 5000000.0 ? 100000 * howMany : 1000000 * howMany;
  }

  internal int RoundedBidStepSize(float bidAmount)
  {
    if ((double) bidAmount <= 100000.0)
      return 1000;
    if ((double) bidAmount <= 1000000.0)
      return 10000;
    return (double) bidAmount <= 5000000.0 ? 100000 : 1000000;
  }

  private void DeleteExpiredBids()
  {
    this.TransferBidManager.DeleteExpiredBids();
    this.LoanManager.DeleteExpiredBids();
  }

  internal void RemoveClubFromPlayerInterestedList(int playerId, int clubId)
  {
    if (!this.PlayerDataClubsInterested.ContainsKey(playerId))
      return;
    for (int index = 0; index < this.PlayerDataClubsInterested[playerId].Count(); ++index)
    {
      if (this.PlayerDataClubsInterested[playerId][index] == clubId)
      {
        this.PlayerDataClubsInterested[playerId].RemoveAt(index);
        break;
      }
    }
  }

  public void CreatePendingTransfer(TransferBid transfer, bool sendMessage = false)
  {
    if (transfer.IsManagedClubBidFrom)
    {
      if (Game.instance.CurrentManagedClub.Balance - (double) (transfer.Amount + transfer.ContractInfo.SigningFee) < 0.0)
      {
        TransferTrackingManager.TransferFailedLackOfFunds(transfer);
        return;
      }
      TransferTrackingManager.IncomingPendingTransferCreated((TransferBase) transfer);
    }
    if (transfer.IsManagedClubBidTo | sendMessage)
      TransferTrackingManager.OutgoingPendingTransferCreated((TransferBase) transfer);
    this.CreatePendingTransfer((TransferBase) transfer, transfer.ContractInfo);
  }

  internal void CreatePendingTransfer(TransferBase transfer, ContractInfo contract = null)
  {
    this.PendingTransferList.Add(transfer, contract);
  }

  public List<short> PartnerClubs(short clubId, int minAverageRating)
  {
    List<short> shortList = new List<short>();
    eLeagueDataId leagueId = Game.clubData(clubId).LeagueID;
    foreach (CountryAssociationID chosenCountry in Game.instance.ChosenCountries)
    {
      Association association = Game.instance.g_association[chosenCountry];
      if (this.WillBuyFromAssociation(Game.CurrentUserClubAssociationID, chosenCountry) && !association.IsOutsideOfTransferWindow)
      {
        foreach (ChosenLeague allLeague in association.GetAllLeagues())
          shortList.AddRange((IEnumerable<short>) allLeague.AddValidTransferPartnerClubs(minAverageRating, leagueId, clubId));
      }
    }
    return shortList;
  }

  public void RebuildMostSoughtAfterPlayers()
  {
    int seed = Game.instance.Random.GetSeed();
    Game.instance.Random.SetSeed(Game.instance.Seed + Game.instance.CurrentDate.Year);
    List<short> continentalClubs = Continents.UnplayableTopDivisionsClubList();
    foreach (LeagueData leagueData in Game.instance.g_LeagueData.Values)
    {
      foreach (short clubId in leagueData.ClubIdList)
        Game.clubData(clubId).RebuildSoughtAfterPlayerList(continentalClubs);
    }
    Game.instance.Random.SetSeed(seed);
  }

  public bool PlayerOnBlackList(int playerId)
  {
    return this.TransferBidManager.TransferBlackList.Contains(playerId);
  }

  public void AddPlayerToBlackList(int playerId)
  {
    if (this.TransferBidManager.TransferBlackList.Contains(playerId))
      return;
    this.TransferBidManager.TransferBlackList.Add(playerId);
  }

  public bool WillBuyFromAssociation(
    CountryAssociationID assocId,
    CountryAssociationID partnerAssocId)
  {
    return assocId == partnerAssocId || Game.instance.g_CountryData[(int) assocId].WillBuyFromAssociation(partnerAssocId);
  }

  public PendingTransfer GetPendingTransfer(int playerId)
  {
    return this.PendingTransferList.PendingTransfer(playerId);
  }

  public void AddClubToPlayerInterestedList(int playerId, int clubId)
  {
    if (!this.PlayerDataClubsInterested.ContainsKey(playerId))
      this.PlayerDataClubsInterested.Add(playerId, new ListInt());
    bool flag1 = false;
    for (int index = 0; index < 5; ++index)
    {
      if (this.PlayerDataClubsInterested[playerId].Contains(clubId) && this.PlayerDataClubsInterested[playerId][index] == clubId)
      {
        flag1 = true;
        break;
      }
    }
    if (flag1)
      return;
    bool flag2 = false;
    if (this.PlayerDataClubsInterested[playerId].Count() - 1 <= 5)
    {
      this.PlayerDataClubsInterested[playerId].Add(clubId);
      flag2 = true;
    }
    if (flag2)
      return;
    this.PlayerDataClubsInterested[playerId][Game.instance.Random.GetRand(4)] = clubId;
  }

  public bool ManagedClubCanReceiveBid
  {
    get
    {
      return this.TransferBidManager.BidsForManagedPlayersThisTurn < (short) 6 && Game.instance.CurrentManagedClubId != (short) -1 && Game.CurrentUserClubData.NumPlayers > 24;
    }
  }

  public bool ClubSquadCapReached(short clubId)
  {
    return Game.clubData(clubId).NumPlayers + this.TransferBidManager.UnprocessedBidCountFromClub(clubId) > 100;
  }

  internal void CreateLoanToBuyTransfer(TransferBase transferBase)
  {
    new TransferBid().CreateLoanToBuyTransfer(transferBase);
  }

  internal bool HasPlayerTransfersInProgress(int playerId)
  {
    return Game.playerData(playerId).PendingTransferExists || this.TransferBidManager.PlayerHasTransferBid(playerId) || this.LoanManager.AnyBidsForPlayer(playerId);
  }

  public TransferBid ConfirmContractOffer(Negotiation negotiation)
  {
    short currentUserClubId = Game.GetCurrentUserClubID();
    TransferBid bid = this.TransferBidManager.UnprocessedBid(negotiation.PlayerID, currentUserClubId);
    if (bid == null)
    {
      TransferBid transferBid = new TransferBid();
      transferBid.Type = eType.NewContract;
      transferBid.ClubBidFromId = currentUserClubId;
      transferBid.PlayerId = negotiation.PlayerID;
      transferBid.Date = Game.instance.CurrentDate;
      transferBid.Amount = 0;
      transferBid.NewState = eBidStatus.Accepted;
      bid = transferBid;
      bid.SetContractNegotiationType();
      this.TransferBidManager.AddBid(bid);
      TransferTrackingManager.Add(bid, "Bid Added 5");
    }
    if (bid.ContractInfo == null)
      bid.ContractInfo = new ContractInfo();
    bid.ContractInfo.AddNegotiation(negotiation);
    bid.NewState = eBidStatus.Accepted;
    TransferTrackingManager.TransferContractReceived(bid);
    return bid;
  }

  internal void ReleasePlayer(Transfer transfer, bool addHistory = true)
  {
    transfer.playerData.PreviousClubs.Add(transfer.ClubBidToId);
    if (addHistory)
      this.HistoryManager.AddTransferHistory(transfer);
    this.FreeAgentManager.Add(transfer.playerData, transfer.ClubBidToId);
    this.RemoveFromTransferAvailabilityLists(transfer.PlayerId);
  }

  public void TakeJobOffer(short managedClubId)
  {
    this.ResetTransferStatus(Game.instance.g_ClubData[(int) managedClubId].squad);
    this.ResetTransferStatus(Game.instance.g_ClubData[(int) Game.instance.CurrentManagedClubId].squad);
  }

  public void ResetTransferStatus(PlayerSquad players)
  {
    for (int key = 0; key < players.Count; ++key)
    {
      this.TransferBidManager.RemoveUnprocessedTransferBids(players[key].Id);
      this.TransferListManager.RemovePlayerFromTransferList(players[key].Id);
    }
  }

  internal void BidForManagedPlayer() => ++this.TransferBidManager.BidsForManagedPlayersThisTurn;

  public bool CanMakeBidOrLoanBidForPlayer(int id, short clubIdFrom = -1)
  {
    return this.PendingTransferList.PendingTransfer(id) == null && this.TransferBidManager.UnprocessedBid(id, clubIdFrom) == null && !this.LoanManager.AnyBidsForPlayer(id);
  }

  public void BoughtPlayerWithGold(PlayerData playerData, string goldProductName)
  {
    short clubId = playerData.ClubId;
    PlayerContract playerContract = new PlayerContract(playerData, Game.CurrentUserClubData);
    playerContract.SetExpiryDate(PlayerContract.MaximumOfferLength(playerData.Age));
    TransferBase transferBase = new TransferBase();
    transferBase.Type = eType.Transfer;
    transferBase.PlayerId = playerData.Id;
    transferBase.ClubBidFromId = Game.GetCurrentUserClubID();
    transferBase.ClubBidToId = clubId;
    ContractInfo contractInfoInfo = new ContractInfo();
    contractInfoInfo.Wage = playerContract.Wage;
    contractInfoInfo.ExpiryDate = playerContract.ExpiryDate;
    contractInfoInfo.SquadStatus = PlayerSquad.SquadStatusManager.GetProjectedSquadStatusForNewPlayer(playerData.ClubData.squad, playerData);
    TransferPlayer transferPlayer = new TransferPlayer(transferBase, contractInfoInfo);
    if (transferPlayer.ClubBidToId != (short) -1)
    {
      transferPlayer.Amount = playerData.Value;
      transferPlayer.ClubBidFromData.SoldPlayer(transferPlayer);
    }
    playerData.RGYBCode = Game.CurrentUserClubData.RGYBCode;
    transferPlayer.CompleteDeal(goldProductName);
    playerData.StatusInfo.IsInstantPurchase = true;
    this.TransferBidManager.RemoveBidFromClub(Game.GetCurrentUserClubID(), playerData.Id);
    this.TransferBidManager.RejectAllBidsForPlayer(playerData.Id, eBidStatus.ClubRejectedHadBetterOffer);
    this.PendingTransferList.RemovePendingTransfer(playerData);
    playerData.RemoveFromShortList();
  }

  public void PlayerReturnFromLoan(PlayerData playerData, short clubId)
  {
    if (Game.clubData(clubId).IsUserManaged)
      this.RemoveFromTransferAvailabilityLists(playerData.Id);
    this.PendingTransferList.AddToRefreshList(clubId);
    this.RemoveClubFromPlayerInterestedList(playerData.Id, (int) clubId);
  }

  public bool[] ActiveClubList { get; } = new bool[2100];

  private global::PartnerClubs SellingClubs { get; } = new global::PartnerClubs();

  internal FreeAgentManager FreeAgentManager { get; } = new FreeAgentManager();

  public async Task ProcessAll(eLastDayPhase lastDayPhase = eLastDayPhase.None, bool isLastDay = true)
  {
    this.TransferWindowHandler.InitialisePreProcessingTransfers();
    this.LastDateTransfersProcessed = Game.instance.CurrentDate;
    this.TransferBidManager.Reset();
    this.ProcessAssociatedItems(isLastDay);
    if (lastDayPhase != eLastDayPhase.Late)
    {
      this.TransferListManager.ProcessManagedClubTransferListedPlayers();
      this.OneWeekAgo = Game.instance.CurrentDate.AddSeconds(-604800.0);
      bool managedClubInsideTransferWindow = true;
      CountryAssociationID managedClubAssocId = Game.CurrentUserClubAssociationID;
      if (lastDayPhase == eLastDayPhase.Morning)
      {
        UI.GetInstance().loadingScreen.DisplayProgress(Translation.GetText("processing-deadlineday"));
        List<CountryAssociationID> shuffledAssocs = this.TransferWindowHandler.CreateShuffledAssociationList();
        for (int i = 0; i < shuffledAssocs.Count; ++i)
        {
          CountryAssociationID assocId = shuffledAssocs[i];
          Association association = Game.instance.g_association[assocId];
          await this.LoopProgress(association.Name, (float) i / (float) shuffledAssocs.Count);
          if (association.IsTransferWindowOpen)
          {
            foreach (LeagueData league in association.LeaguesInAssociation)
              this.LeagueProcessTransfers(league, isLastDay);
          }
          else if (assocId == managedClubAssocId)
            managedClubInsideTransferWindow = false;
          association = (Association) null;
        }
        LoadingProgress.Report(99f);
        shuffledAssocs = (List<CountryAssociationID>) null;
      }
      this.TransferWindowHandler.CheckIfWindowChangingSoon(managedClubInsideTransferWindow);
    }
    this.DeleteExpiredBids();
  }

  private async Task LoopProgress(string associationName, float progressRatio)
  {
    LoadingProgress.Report(progressRatio * 99f, Translation.SingularReplace("processing-transfers", associationName));
    await UniTask.DelayFrame(1);
  }

  private void ProcessAssociatedItems(bool isLastDay)
  {
    this.PendingTransferList.Process();
    this.TransferBidManager.Process(isLastDay);
    this.LoanManager.Process(isLastDay);
  }

  private void LeagueProcessTransfers(LeagueData league, bool isLastDay)
  {
    bool isFirstDay = Game.instance.IsFirstDay;
    this.SellingClubs.BuildList(league);
    if (league.IsTopDivision)
      this.BigPlayers.TryProcess(league.AssociationID, league.ClubIdList);
    this.SellingClubs.InsertManagedClubId();
    league.Association.BuildBuyingClubList(this.OneWeekAgo, league.Id);
    foreach (Club clubBuying in league.Association.ClubBuyingList)
    {
      if (this.ActiveClubList[(int) clubBuying.ID])
      {
        if (clubBuying.NumPlayers <= 22)
          this.FreeAgentManager.GivePlayersToSmallSquads(clubBuying);
        bool flag = false;
        if (!isLastDay)
        {
          flag = (DayOfWeek) ((int) clubBuying.ID % 7) == Game.instance.CurrentDate.DayOfWeek;
        }
        else
        {
          int num = (int) clubBuying.ID + Game.instance.CurrentDate.Year;
          switch (Game.instance.CurrentDate.Hour)
          {
            case 9:
              flag = num % 7 == 0;
              break;
            case 12:
              flag = num % 7 == 1;
              break;
            case 20:
              flag = num % 7 == 2;
              break;
            case 23:
              flag = num % 7 == 3;
              break;
          }
        }
        if (flag && !isFirstDay)
        {
          this.SellingClubs.BuildList(clubBuying.League);
          this.FindAndBidForSuitablePlayer(clubBuying);
          this.LoanManager.MakeLoanBidsForClub(clubBuying);
          clubBuying.ReviewTransferRequirements();
        }
      }
    }
  }

  internal int TryBuyAPlayer(Club biddingClubData, PlayerPosition playerPosition)
  {
    this.SellingClubs.BuildList(biddingClubData.League);
    return this.FindAndBidForSuitablePlayer(biddingClubData, playerPosition);
  }

  private int FindAndBidForSuitablePlayer(Club biddingClubData, PlayerPosition playerPosition = PlayerPosition.Any)
  {
    int forSuitablePlayer = this.FreeAgentManager.TrySignPlayer(biddingClubData, playerPosition);
    if (forSuitablePlayer == -1)
    {
      this.PlayersSuitableForClub.CreateTransferTargetListForClub(biddingClubData, this.SellingClubs.ClubIdList);
      for (int i = 0; i < this.PlayersSuitableForClub.SuitablePlayerIds.Count; ++i)
      {
        PlayerData suitablePlayerId = this.PlayersSuitableForClub.SuitablePlayerIds[i];
        if ((playerPosition & (PlayerPosition) suitablePlayerId.Position) != PlayerPosition.None && this.ConsiderMakingBidForPlayer(suitablePlayerId, biddingClubData))
        {
          forSuitablePlayer = suitablePlayerId.Id;
          break;
        }
      }
    }
    return forSuitablePlayer;
  }

  private bool ConsiderMakingBidForPlayer(PlayerData playerData, Club biddingClubData)
  {
    if (biddingClubData.CanBidForPlayer(playerData) && !playerData.HasPlayedForClub(biddingClubData.ID))
    {
      TransferPlayer forPlayerFromClub = this.CreateTransferBidForPlayerFromClub(playerData, biddingClubData);
      if ((int) playerData.ClubId == (int) Game.instance.CurrentManagedClubId)
        return this.ConsiderMakingBidForManagedClubPlayer(forPlayerFromClub);
      if (this.RefusedBidHistoryList.ShouldAllowBid(playerData.Id, (float) forPlayerFromClub.Amount))
      {
        if (playerData.CacheRating >= (byte) 90 || playerData.IsOnShortList)
          return this.TransferBidManager.PlaceTransferBid(forPlayerFromClub);
        if (forPlayerFromClub.CompletePossibleUndisclosedDeal())
        {
          bool? willSellPlayers = forPlayerFromClub.ClubBidToData?.WillSellPlayers;
          if (willSellPlayers.HasValue && !willSellPlayers.GetValueOrDefault())
            this.SellingClubs.RemoveClub(forPlayerFromClub.ClubBidToId);
          return true;
        }
      }
    }
    return false;
  }

  private bool ConsiderMakingBidForManagedClubPlayer(TransferPlayer transferPlayer)
  {
    if (!this.ManagedClubCanReceiveBid)
      return false;
    this.TransferBidManager.PlaceTransferBid(transferPlayer);
    return true;
  }

  public TransferPlayer CreateTransferBidForPlayerFromClub(
    PlayerData playerData,
    Club biddingClubData)
  {
    eType eType = eType.Transfer;
    if (playerData.Status == ePlayerStatus.RESPAWNED)
      eType = eType.Respawn;
    if (this.FreeAgentManager.IsFreeAgent(playerData.Id))
      eType = eType.FreeAgent;
    PlayerContract playerContract = new PlayerContract();
    playerContract.Generate(playerData, biddingClubData);
    ContractInfo contractInfoInfo = new ContractInfo();
    contractInfoInfo.Wage = playerContract.Wage;
    contractInfoInfo.ExpiryDate = playerContract.ExpiryDate;
    return new TransferPlayer(new TransferBase()
    {
      Type = eType,
      PlayerId = playerData.Id,
      ClubBidFromId = biddingClubData.ID,
      ClubBidToId = playerData.ClubId,
      Amount = this.RoundedBidAmount((float) playerData.RequiredTransferBidAmount())
    }, contractInfoInfo);
  }

  public async Task<bool> ProcessLastDayOfTransferWindow()
  {
    if (!Game.CurrentUserClubAssociation.IsLastDayOfTransferWindow || Game.instance.Matchday.FlowPosition != FlowPosition.Off)
      return false;
    int num = await this.Process() ? 1 : 0;
    return true;
  }
}
