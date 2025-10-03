// Decompiled with JetBrains decompiler
// Type: Club
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Assets.Character;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using UnityEngine;

#nullable disable
[DebuggerDisplay("{Name} ({ID})")]
public class Club : ClubStaticData
{
  public const short NoClub = -1;
  private const int MinimumTakeOverPrice = 30;
  private const byte MinNumGoalkeepers = 2;
  private const byte MinNumDefenders = 5;
  private const byte MinNumMidfielders = 5;
  private const byte MinNumForwards = 4;
  public int NumPlayersBought;
  public int NumBigPlayersSold;
  public int ConsecutiveWeeksRequiringTransfer;
  public const int TopClubAverageRating = 93;
  internal ClubTransferAI TransferAI = new ClubTransferAI();

  public eLeagueDataId LeagueID { get; set; } = eLeagueDataId.NoLeague;

  public RGYBCode RGYBCode { get; set; }

  public int ManagerId { get; set; } = -1;

  public int TransferBudget { get; set; }

  public ClubArchetype Archetype { get; set; } = ClubArchetype.Generic;

  public byte Reputation { get; set; }

  public int CurrentFanbase { get; set; }

  public bool RichOwners { get; set; }

  public byte TeamFormation { get; set; }

  public byte TacklingStyle { get; set; }

  public byte Mentality { get; set; }

  public byte PassingStyleID { get; set; }

  public byte AttackingStyle { get; set; }

  public byte TempoId { get; set; }

  public byte PressingId { get; set; }

  public short Captain { get; set; }

  public byte CoEfficient { get; set; }

  public PlayerSquad squad { get; set; } = new PlayerSquad();

  public List<byte> AvailableSquadNo { get; set; }

  public List<short> Rivals { get; set; }

  public List<short> BitterRivals { get; set; }

  public LeagueConference Conference { get; set; }

  public DateTime LastTransferOutDate { get; set; }

  public DateTime LastTransferInDate { get; set; }

  public DateTime LastLoanOutDate { get; set; }

  public DateTime LastLoanInDate { get; set; }

  public PlayerIdList MostSoughtAfterPlayers { get; set; } = new PlayerIdList();

  public List<int> TransferList { get; set; } = new List<int>();

  public TransferProfile profile { get; } = new TransferProfile();

  internal short BaseTier { get; set; }

  public TransferTier TransferTier
  {
    get => TransfersController.instance.TransferTierList.list[(int) this.transferTier];
  }

  public SquadReportData SquadReportData => new SquadReportData(this);

  public FormString FormString { get; set; } = new FormString();

  public LeagueData League => LeagueData.GetLeagueData(this.LeagueID);

  public ChosenLeague ChosenLeague => LeagueList.FindCurrentLeague(this.LeagueID);

  public int RecordTransferInFee { get; set; }

  public byte transferTier
  {
    get => (byte) this.BaseTier;
    set
    {
      TransfersController instance = TransfersController.instance;
      this.BaseTier = (short) value;
    }
  }

  public Club()
  {
    this.Rivals = new List<short>();
    this.BitterRivals = new List<short>();
    this.AvailableSquadNo = new List<byte>();
    this.RichOwners = false;
  }

  public Club(BinaryReader reader)
  {
    this.ID = reader.ReadInt16();
    this.WikiId = reader.ReadInt16();
    this.CountryDataId = (CountryAssociationID) reader.ReadInt32();
    this.Name = "";
    this.StadiumDataId = reader.ReadInt16();
    this.YearFounded = reader.ReadInt16();
    this.HomeColour1 = reader.ReadString();
    this.HomeColour2 = reader.ReadString();
    this.AwayColour1 = reader.ReadString();
    this.AwayColour2 = reader.ReadString();
    this.KitID = reader.ReadInt16();
    this.AwayKitID = reader.ReadInt16();
    this.Reputation = reader.ReadByte();
    this.Conference = (LeagueConference) reader.ReadInt32();
    this.OrigFanbase = reader.ReadInt32();
    this.CurrentFanbase = this.OrigFanbase;
    this.TeamFormation = reader.ReadByte();
    this.TacklingStyle = reader.ReadByte();
    this.Mentality = reader.ReadByte();
    this.PassingStyleID = reader.ReadByte();
    this.AttackingStyle = reader.ReadByte();
    this.TempoId = reader.ReadByte();
    this.PressingId = reader.ReadByte();
    this.Captain = reader.ReadInt16();
    this.CoEfficient = reader.ReadByte();
    this.OrigAverageRating = reader.ReadByte();
    this.Rivals = new List<short>();
    this.BitterRivals = new List<short>();
    this.RichOwners = false;
    if (FormationData.invalidFormationIds.Contains(this.TeamFormation))
      this.AssignValidFormationID();
    this.AvailableSquadNo = new List<byte>();
    for (byte index = 1; index < (byte) 100; ++index)
      this.AvailableSquadNo.Add(index);
    if (!ClubIDData.IsBundesligaTeam((int) this.WikiId))
      return;
    this.HomeColour1 = ColorUtility.ToHtmlStringRGB(FixtureKitHelper.GetHomePrimaryColour(Helpers.HexToColour(this.HomeColour1), this.WikiId));
    this.HomeColour2 = ColorUtility.ToHtmlStringRGB(FixtureKitHelper.GetHomeSecondaryColour(Helpers.HexToColour(this.HomeColour2), this.WikiId));
    this.AwayColour1 = ColorUtility.ToHtmlStringRGB(Helpers.HexToColour(this.AwayColour1));
    this.AwayColour2 = ColorUtility.ToHtmlStringRGB(Helpers.HexToColour(this.AwayColour2));
  }

  internal bool IsUserManaged => (int) this.ID == (int) Game.GetCurrentUserClubID();

  public void Init(bool initUserClub = false)
  {
    this.squad.BestLineup.CalculateBestLineup(this);
    if (initUserClub)
      PlayerSquad.SquadStatusManager.InitSquadStatusesForUserClub(this.squad);
    else
      PlayerSquad.SquadStatusManager.SetSquadStatusesForAIClubPlayers(this.squad);
    this.PopulateTransferList();
  }

  public void RefreshAfterSquadChange()
  {
    this.squad.BestLineup.CalculateBestLineup(this);
    if (this.IsUserManaged)
    {
      PlayerSquad.SquadStatusManager.SetExpectedSquadStatusesForManagedClub(this.squad);
    }
    else
    {
      PlayerSquad.SquadStatusManager.SetSquadStatusesForAIClubPlayers(this.squad);
      this.PopulateTransferList();
    }
    this.TransferAI.Refresh();
    PlayerConcernsScheduler.Instance.AddToPriorityQueue(ConcernType.SquadStatus, this.ID);
  }

  public void FirstSeason() => this.TransferBudget = (int) (this.squad.Top25Value / 10L);

  public void NewSeason()
  {
    this.TransferBudget += (int) (this.squad.Top25Value / 20L);
    this.TransferAI.TryRaiseTargetRatings();
  }

  internal eBidStatus ConsiderLoanBid(PlayerData playerData, short clubToId)
  {
    eBidStatus eBidStatus = eBidStatus.LoanBidAccepted;
    if (TransfersController.instance.PlayerOnBlackList(playerData.Id))
      eBidStatus = eBidStatus.LoanBidRejectedPlayerBlacklisted;
    else if (this.AreBitterRivals(clubToId))
      eBidStatus = eBidStatus.LoanBidRejectedBitterRivals;
    return eBidStatus;
  }

  public void ProcessUnmanagedClubContracts(PlayerContractHelper helper)
  {
    if (this.IsUserManaged)
      return;
    byte averageRating = this.AverageRating;
    helper.SetupClub(PlayerData.GetTeamRatingMultiplier((int) averageRating), (int) averageRating);
    for (int index = 0; index < this.squad.Count; ++index)
    {
      PlayerData player = this.squad.Players[index];
      if (player.LoanParentClubId == (short) -1)
        player.TryGiveUnmanagedClubPlayerNewContract(helper);
    }
  }

  internal void UpdateAfterTransfers() => this.PopulateTransferList();

  public bool IsClubPlayable => Game.instance.g_LeagueData.ContainsKey(this.LeagueID);

  public bool IsActive => Game.instance.g_season.Leagues.Contains(this.ChosenLeague);

  internal bool IsClubForTopRespawns
  {
    get
    {
      return this.League.IsTopDivision && (this.Archetype == ClubArchetype.Legends || this.Archetype == ClubArchetype.SleepingGiants || this.Archetype == ClubArchetype.DomesticSuperpower || this.Archetype == ClubArchetype.NewMoney || this.Archetype == ClubArchetype.BrandBuilders || this.Archetype == ClubArchetype.HasBeens || this.Archetype == ClubArchetype.Developers || this.League.IsTopDivision && this.League.IsTopClub(this));
    }
  }

  internal void SignedPlayer(TransferPlayer transferPlayer)
  {
    transferPlayer.playerData.Contract.CreateNew(transferPlayer.ContractInfo);
    if (transferPlayer.Amount > 0)
    {
      this.squad.SquadActivity.Expend += (long) transferPlayer.Amount;
      this.TransferBudget -= transferPlayer.Amount;
    }
    if (transferPlayer.Type != eType.Respawn)
      ++this.NumPlayersBought;
    if (transferPlayer.Type != eType.Transfer || transferPlayer.Amount <= this.RecordTransferInFee)
      return;
    transferPlayer.MarkAsRecordTransferFee();
    this.RecordTransferInFee = transferPlayer.Amount;
  }

  internal void SoldPlayer(TransferPlayer transferPlayer)
  {
    if (transferPlayer.Amount <= 0)
      return;
    if (PlayerSquadStatus.Compare(transferPlayer.PreviousSquadStatus, ePlayerSquadStatus.HotProspect) >= 0)
      ++this.NumBigPlayersSold;
    this.squad.SquadActivity.Income += (long) transferPlayer.Amount;
    this.TransferBudget += transferPlayer.Amount;
  }

  internal void PlayerJoinedClub(PlayerData playerData, eSquadAction action)
  {
  }

  internal void PlayerLeftClub(PlayerData playerData, eType type)
  {
    TransfersController.instance.LoanManager.RemovePlayerFromLoanList(playerData.Id);
    this.SetSquadNoAvailability(playerData.SquadNo, true);
    if (type == eType.Retired)
      return;
    this.EnsureSquadAdequatePosition(playerData.FavouredPosition());
  }

  internal void PlayerLeaveFromLoan(PlayerData playerData)
  {
    this.RemovePlayer(playerData, eSquadAction.LoanComplete);
    this.PlayerLeftClub(playerData, eType.LoanReturn);
    ManagedClub currentManagedClub = Game.instance.CurrentManagedClub;
    if ((int) this.ID == (int) currentManagedClub.ClubID)
    {
      TransfersController.instance.LoanManager.AddToLoanList(playerData);
      currentManagedClub.RemovePlayer(playerData);
    }
    else
      TransfersController.instance.PendingTransferList.AddToRefreshList(this.ID);
    this.RefreshAfterSquadChange();
  }

  internal void PlayerReturnFromLoan(PlayerData playerData)
  {
    ManagedClub currentManagedClub = Game.instance.CurrentManagedClub;
    if ((int) this.ID == (int) currentManagedClub.ClubID)
    {
      currentManagedClub.AddPlayer(playerData, false);
      Game.CurrentUserClub.SwapDepartingPlayerFromLineup(playerData);
      Game.instance.g_trainingManager.RemoveLoanReport(playerData.Id);
    }
    this.squad.PlayerReturnFromLoan(playerData);
    this.PlayerJoinedClub(playerData, eSquadAction.LoanComplete);
    TransfersController.instance.PlayerReturnFromLoan(playerData, this.ID);
    this.RefreshAfterSquadChange();
  }

  public void RemovePlayerFromClubTransferList(int playerId)
  {
    for (int index = 0; index < this.TransferList.Count; ++index)
    {
      if (this.TransferList[index] == playerId)
      {
        this.TransferList.RemoveAt(index);
        break;
      }
    }
    if (!this.IsUserManaged)
      return;
    TransfersController.instance.TransferListManager.RemovePlayerFromTransferList(playerId);
  }

  public void RetirePlayer(PlayerData playerData)
  {
    this.RemovePlayerFromClubTransferList(playerData.Id);
    if (this.IsUserManaged)
    {
      MessageManager.PlayerRetired(playerData.Id, this.ID);
      this.squad.PlayerRetiredFromUserClub(playerData);
      Game.instance.CurrentManagedClub.SwapDepartingPlayerFromLineup(playerData);
    }
    this.squad.RemovePlayer(playerData, eSquadAction.Retired);
    this.SetSquadNoAvailability(playerData.SquadNo, true);
    this.MostSoughtAfterPlayers.Remove(playerData.Id);
  }

  private void AssignValidFormationID()
  {
    switch (this.TeamFormation)
    {
      case 5:
        this.TeamFormation = (byte) 1;
        break;
      case 7:
        this.TeamFormation = (byte) 17;
        break;
      case 18:
        this.TeamFormation = (byte) 17;
        break;
      case 21:
        this.TeamFormation = (byte) 23;
        break;
      case 25:
        this.TeamFormation = (byte) 6;
        break;
      default:
        this.TeamFormation = (byte) 0;
        break;
    }
  }

  internal bool WillBuyPlayers(DateTime oneWeekAgo)
  {
    return this.squad.Count <= 22 || !TransfersController.instance.TransferBidManager.ClubHasSentBidInProgress(this.ID) && (this.TransferAI.NeedKeeper || !(this.LastTransferInDate > oneWeekAgo) && this.squad.Count <= 100 && this.NumPlayersBought < Math.Max(5, this.NumBigPlayersSold));
  }

  public void LoadNamePack(string nameString, string shortNameString, string fileUrlString)
  {
    this.Name = nameString;
    this.LogoFilename = fileUrlString;
    this.ShortName = shortNameString;
  }

  public double SquadValue => (double) this.squad.TotalValue;

  public int SquadSize => this.squad.Players.Count;

  public long AverageSquadValue => this.squad.AverageSquadValue;

  public int Wages
  {
    get
    {
      int wages = 0;
      for (int key = 0; key < this.squad.Count; ++key)
        wages += this.squad[key].Contract.Wage;
      return wages;
    }
  }

  public void SetUnassignedSquadNumbers()
  {
    for (int index = 0; index < this.squad.Players.Count; ++index)
    {
      PlayerData player = this.squad.Players[index];
      if (player.SquadNo == (byte) 0)
        player.SquadNo = player.SetSquadNo();
    }
  }

  public static void SetSquadNoAvailablity(short clubid, byte squadNo, bool available)
  {
    if (clubid == (short) -1)
      return;
    Game.clubData(clubid).SetSquadNoAvailability(squadNo, available);
  }

  public void SetSquadNoAvailability(byte squadNo, bool available)
  {
    if (squadNo == (byte) 0)
      return;
    if (available)
      this.AvailableSquadNo.Add(squadNo);
    else
      this.AvailableSquadNo.Remove(squadNo);
  }

  public List<int> PlayersWithoutSquadNumber
  {
    get
    {
      List<int> withoutSquadNumber = new List<int>();
      for (int key = 0; key < this.squad.Count; ++key)
      {
        PlayerData playerData = this.squad[key];
        if (playerData.SquadNo == (byte) 0)
          withoutSquadNumber.Add(playerData.Id);
      }
      return withoutSquadNumber;
    }
  }

  public int AverageWages
  {
    get
    {
      int num = 0;
      for (int key = 0; key < this.squad.Count; ++key)
        num += this.squad[key].Contract.Wage;
      return (int) Math.Round((Decimal) num / (Decimal) this.squad.Count);
    }
  }

  public int AverageAge
  {
    get
    {
      int num = 0;
      foreach (PlayerData player in (ReadOnlyList<PlayerData>) this.squad.Players)
        num += player.Age;
      return (int) Math.Round((Decimal) num / (Decimal) this.squad.Players.Count, 0, MidpointRounding.AwayFromZero);
    }
  }

  public int YouthPlayedMinutes(string seasonId)
  {
    int num = 0;
    DateTime seasonStartDate = Game.CurrentUserClubData.Association.GetSeasonStartDate(seasonId);
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) this.squad.Players)
    {
      if (player.AgeAtDate(seasonStartDate) <= (byte) 22)
        num += player.CareerStats.CurrentSeasonStats.GetStat(StatType.MinutesPlayed);
    }
    return num;
  }

  public int FanbaseSize
  {
    get
    {
      if ((int) Game.GetCurrentUserClubID() == (int) this.ID)
        this.RecalcFanbaseSize();
      return this.CurrentFanbase;
    }
  }

  public void RecalcFanbaseSize()
  {
    byte averageRating = this.AverageRating;
    byte averageRatingOrig = this.AverageRatingOrig;
    int ratingQuick = LeagueData.GetRatingQuick(this.LeagueID);
    byte origAverageRating = this.League.OrigAverageRating;
    int stadiumSize = Club.GetStadiumSize(this.ID);
    int sizeOrig = StadiumData.GetSizeOrig((int) this.StadiumDataId);
    this.CurrentFanbase = (int) (Math.Pow((double) averageRating / (double) averageRatingOrig, 4.0) * Math.Pow((double) ratingQuick / (double) origAverageRating, 4.0) * (double) this.OrigFanbase * Math.Pow((double) stadiumSize / (double) sizeOrig, 0.75));
  }

  public void RemovePlayer(PlayerData player, eSquadAction action)
  {
    this.squad.RemovePlayer(player, action);
    this.MostSoughtAfterPlayers.Remove(player.Id);
  }

  public Association Association => Game.instance.g_association[this.AssociationId];

  public CountryData Country => Game.instance.g_CountryData[(int) this.AssociationId];

  public bool IsPreSeasonWindowOpen => this.Association.IsPreSeasonWindow;

  public bool IsTransferWindowOpen => this.Association.IsTransferWindowOpen;

  public bool IsLastDayOfTransferWindow => this.Association.IsLastDayOfTransferWindow;

  public int PlayerWages => this.squad.TotalWages;

  public int FinanceRating => Economy.CalcStartBalance(this);

  public bool CheckMaxFirstTeam()
  {
    bool flag = true;
    int num = 0;
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) this.squad.Players)
    {
      if (player.IsFirstTeam)
        ++num;
    }
    if (num >= 25)
      flag = false;
    return flag;
  }

  public bool CheckMinFirstTeam()
  {
    bool flag = true;
    int num = 0;
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) this.squad.Players)
    {
      if (player.IsFirstTeam)
        ++num;
    }
    if (num <= 20)
      flag = false;
    return flag;
  }

  public int Attendance
  {
    get
    {
      return Math.Max(0, (int) Game.GetCurrentUserClubID() != (int) this.ID ? Economy.CalcClubAttendance(this) : Game.instance.CurrentManagedClub.Attendance);
    }
  }

  public bool WillSellPlayers => this.squad.Count > 22;

  public int NumPlayers => this.squad.Count;

  public static string GetLink(short id)
  {
    return id == (short) -1 ? Translation.GetText("free-agent") : Helpers.GetLinkText(Club.GetName(id), Helpers.LinkTextType.Club, (int) id);
  }

  public short CompareWithClub(Club compareClub)
  {
    if ((int) this.transferTier < (int) compareClub.transferTier)
      return 1;
    return (int) this.transferTier > (int) compareClub.transferTier ? (short) -1 : (short) 0;
  }

  public static string GetLogoFilename(short id)
  {
    return (UnityEngine.Object) Game.instance != (UnityEngine.Object) null ? Game.instance.g_ClubData[(int) id].LogoFilename : "";
  }

  public static string GetName(short id, bool appendClubID = false, bool nonPlayerRelated = false)
  {
    if (id == (short) -1)
      return !nonPlayerRelated ? Translation.GetText("free-agent") : Translation.GetText("tba");
    Club club = Game.clubData(id);
    return club != null ? club.GetName(appendClubID) : Translation.GetText("tba");
  }

  public string GetName(bool appendClubID = false)
  {
    string name = this.Name;
    if (appendClubID)
      name += $" ({this.ID})";
    return name;
  }

  public static string GetShortName(short ID)
  {
    Club club = Game.instance.g_ClubData[(int) ID];
    string str = !(club.ShortName != "") || !(club.ShortName != "TBC") ? club.Name : club.ShortName;
    return str.Substring(0, Math.Min(3, str.Length));
  }

  public static short GetClubWikiID(short ID) => Game.instance.g_ClubData[(int) ID].WikiId;

  public static int GetStadiumDataID(short ID)
  {
    return ID != (short) -1 ? (int) Game.instance.g_ClubData[(int) ID].StadiumDataId : 0;
  }

  public static int GetStadiumSize(short clubID)
  {
    int stadiumDataId = Club.GetStadiumDataID(clubID);
    if (stadiumDataId != 0)
    {
      if (Game.instance.g_StadiumData.ContainsKey(stadiumDataId))
        return Game.instance.managedClub == null || !Game.instance.g_ClubFacilities.ContainsKey((int) clubID) ? Game.instance.g_StadiumData[stadiumDataId].Size : Game.instance.g_StadiumData[stadiumDataId].Size + Game.instance.g_ClubFacilities[(int) clubID].AddedStadiumSeats;
      if (stadiumDataId == 15 || stadiumDataId == 651)
        return 40000;
    }
    return 0;
  }

  public short LeagueNumTeams => ChosenLeague.GetNumTeams(this.LeagueID);

  public static PlayerSquad GetPlayers(short clubid)
  {
    return Game.instance.g_ClubData[(int) clubid].squad;
  }

  public List<PlayerData> GetPlayersInclLoanedOut() => this.squad.AllPlayersData;

  internal int RatingInSquad(PlayerData playerData)
  {
    SortableClubPlayerList sortableListStatic = this.squad.GetPlayersAsSortableListStatic();
    sortableListStatic.Sort(new Comparison<PlayerData>(CustomSort.SortByRatingQuickOnlyDesc));
    return sortableListStatic.IndexOf(playerData.Id);
  }

  public static bool IsKeyGame(short clubid1, short clubid2)
  {
    bool flag = false;
    Club club = Game.clubData(clubid1);
    short leagueGamesPlayed = club.NumberOfLeagueGamesPlayed;
    int predictedLeaguePosition1 = club.PredictedLeaguePosition;
    int predictedLeaguePosition2 = Game.clubData(clubid2).PredictedLeaguePosition;
    if (leagueGamesPlayed > (short) 30)
    {
      if (predictedLeaguePosition1 - predictedLeaguePosition2 < 3 && predictedLeaguePosition1 - predictedLeaguePosition2 >= 0 || predictedLeaguePosition2 - predictedLeaguePosition1 < 3 && predictedLeaguePosition2 - predictedLeaguePosition1 >= 0)
        flag = true;
    }
    else if (leagueGamesPlayed > (short) 15 && (predictedLeaguePosition1 - predictedLeaguePosition2 < 5 && predictedLeaguePosition1 - predictedLeaguePosition2 >= 0 || predictedLeaguePosition2 - predictedLeaguePosition1 < 5 && predictedLeaguePosition2 - predictedLeaguePosition1 >= 0))
      flag = true;
    return flag;
  }

  public static bool AreRivals(short clubid1, short clubid2)
  {
    return Game.instance.g_ClubData[(int) clubid1].Rivals.IndexOf(clubid2) != -1 || Game.instance.g_ClubData[(int) clubid2].Rivals.IndexOf(clubid1) != -1;
  }

  public bool AreRivals(short clubId)
  {
    return this.Rivals.IndexOf(clubId) != -1 || Game.instance.g_ClubData[(int) clubId].Rivals.IndexOf(this.ID) != -1;
  }

  public bool AreBitterRivals(short clubId)
  {
    return this.BitterRivals.IndexOf(clubId) != -1 || Game.instance.g_ClubData[(int) clubId].BitterRivals.IndexOf(this.ID) != -1;
  }

  public static CountryAssociationID GetAssociationID(short clubID)
  {
    return clubID == (short) -1 ? CountryAssociationID.NoAssociation : Game.clubData(clubID).AssociationId;
  }

  public static Continent GetContinentID(short clubID)
  {
    return Game.instance.g_CountryData[(int) Game.instance.g_ClubData[(int) clubID].CountryDataId].ContinentId;
  }

  public byte Division
  {
    get
    {
      LeagueData leagueData;
      return Game.instance.g_LeagueData.TryGetValue(this.LeagueID, out leagueData) ? (byte) ((uint) leagueData.Division - 1U) : byte.MaxValue;
    }
  }

  public int PredictedLeaguePosition
  {
    get
    {
      ChosenLeague chosenLeague = this.ChosenLeague;
      return chosenLeague != null ? chosenLeague.GetPredictedLeaguePosition(this.ID) : 0;
    }
  }

  public List<short> GetListBitterLeagueRivals()
  {
    List<short> bitterLeagueRivals = new List<short>();
    if (this.ChosenLeague != null)
    {
      foreach (short bitterRival in this.BitterRivals)
      {
        if (this.ChosenLeague.ClubIdList.Contains(bitterRival))
          bitterLeagueRivals.Add(bitterRival);
      }
    }
    return bitterLeagueRivals;
  }

  public short NumberOfLeagueGamesPlayed
  {
    get
    {
      ChosenLeague chosenLeague = this.ChosenLeague;
      return chosenLeague != null ? chosenLeague.GamesPld(this.ID) : (short) -1;
    }
  }

  public static eLeagueDataId GetLeagueDataId(short clubID)
  {
    Club club;
    return Game.instance.g_ClubData.TryGetValue((int) clubID, out club) ? club.LeagueID : eLeagueDataId.NoLeague;
  }

  public ChosenLeague ActiveChosenLeague() => LeagueList.GetLeagueFromSeason(this.LeagueID);

  public int GetManagerId()
  {
    if ((int) Game.GetCurrentUserClubID() == (int) this.ID)
      return 0;
    foreach (ManagerData managerData in Game.instance.ManagerController.ManagerDataList.Values)
    {
      if ((int) managerData.ClubId == (int) this.ID)
        return managerData.Id;
    }
    return -1;
  }

  public short NumberOfGamesPlayedThisSeason
  {
    get
    {
      global::Schedule schedule = Game.instance.g_season.Schedule;
      short playedThisSeason = 0;
      foreach (FixtureSet fixtureSet in schedule.schedule.List)
      {
        if (fixtureSet.ContainsGameFor(this.ID))
          ++playedThisSeason;
      }
      return playedThisSeason;
    }
  }

  public int TakeoverPrice
  {
    get
    {
      int takeoverPrice = (int) (Math.Pow((double) this.AverageRating / 99.0, 5.0) * (Math.Pow((double) LeagueData.GetRating(this.LeagueID) / 99.0, 4.0) * 1000.0) * ((double) this.AverageRatingPrecise / (double) Game.CurrentUserClubData.AverageRatingPrecise)).Round(10);
      if (takeoverPrice < 30)
        takeoverPrice = 30;
      return takeoverPrice;
    }
  }

  public void CalculateTransferTier()
  {
    this.transferTier = TransfersController.GetInstance().TransferTierList.CalculateTier((int) this.squad.TotalValue);
  }

  public TransferTier TransferTierData
  {
    get => TransfersController.GetInstance().TransferTierList.Tier((int) this.transferTier);
  }

  public void PopulateTransferList()
  {
    this.TransferList.Clear();
    if (this.squad.Count <= 26)
      return;
    SortableClubPlayerList sortableListStatic = this.squad.GetPlayersAsSortableListStatic();
    for (int key = 0; key < sortableListStatic.Count; ++key)
    {
      PlayerData playerData = sortableListStatic[key];
      if (playerData.ShouldTransferList)
        this.TransferList.Add(playerData.Id);
    }
  }

  public byte RandomRespawnPotential => this.TransferTierData.RandomPotential;

  public int MinManagerRating => this.TransferTierData.ClubManagerTier.MinManagerRating;

  public int LeaguePosition => this.ChosenLeague.LeaguePositionOfClub(this.ID);

  public bool EnsureSquadAdequatePosition(int playerPos, bool addRespawn = true)
  {
    bool flag = false;
    if (this.squad.Players.Count < 18)
    {
      flag = true;
      if (addRespawn)
        this.MakeEmergencySigning(0, (PlayerPosition) playerPos);
    }
    int genericPositionMask = Player.GetGenericPositionMask(playerPos);
    int num1 = this.squad.CountPlayersByPos(genericPositionMask);
    int num2 = 0;
    if ((genericPositionMask & 1) != 0)
      num2 = 2;
    else if ((genericPositionMask & 14) != 0)
      num2 = 5;
    else if ((genericPositionMask & 8176) != 0)
      num2 = 5;
    else if ((genericPositionMask & 57344 /*0xE000*/) != 0)
      num2 = 4;
    int num3 = num2;
    if (num1 < num3)
    {
      flag = true;
      if (addRespawn)
        this.MakeEmergencySigning(1, (PlayerPosition) genericPositionMask);
    }
    return flag;
  }

  public void PostFixtureManagerCheck(byte goalsFor, byte goalsAgainst, short oppID)
  {
    if (this.ManagerId == -1 || !this.ShouldUpdateManager())
      return;
    if (this.NumberOfLeagueGamesPlayed == (short) 30)
      Game.instance.ManagerController.ManagerDataList[this.ManagerId].EndOfSeasonRumourCheck();
    this.UpdateManagerConfidence(goalsFor, goalsAgainst, oppID);
  }

  private bool ShouldUpdateManager()
  {
    float managerPatience = this.GetManagerPatience();
    return ManagerList.GetWeeksAtClub(this.ManagerId) > ManagerController.GetWeekSackingLimit(managerPatience);
  }

  private float GetManagerPatience()
  {
    return (float) (ManagerList.GetRating(this.ManagerId) * 10 / this.TransferTierData.ClubManagerTier.MinManagerRating);
  }

  private void UpdateManagerConfidence(byte goalsFor, byte goalsAgainst, short oppID)
  {
    ManagerData managerData = Game.instance.ManagerController.ManagerDataList[this.ManagerId];
    int num = (int) this.transferTier - (int) Game.instance.g_ClubData[(int) oppID].transferTier;
    if ((int) goalsFor > (int) goalsAgainst)
    {
      if (num > 0)
        managerData.AdjustConfidence(4);
      else
        managerData.AdjustConfidence(2);
    }
    else if ((int) goalsFor < (int) goalsAgainst)
    {
      if (num <= -1)
        managerData.AdjustConfidence(-4);
      else
        managerData.AdjustConfidence(-2);
    }
    else if (num > 1)
      managerData.AdjustConfidence(2);
    else if (num < 0)
      managerData.AdjustConfidence(-2);
    if (managerData.IsHoneymoonPeriod)
      return;
    this.CheckManagerConfidenceMessages(managerData);
    this.CheckManagerConfidence(managerData);
  }

  private void CheckManagerConfidenceMessages(ManagerData manager)
  {
    if (!manager.ShouldCreateMessage() || manager.HasBoardMessage)
      return;
    if (manager.BoardConfidence <= (byte) 40)
    {
      manager.HasBoardMessage = true;
      MessageManager.ManagerLowConfidence(manager.Id, this.ID);
    }
    else
    {
      if (manager.BoardConfidence < (byte) 80 /*0x50*/)
        return;
      manager.HasBoardMessage = true;
      MessageManager.ManagerHighConfidence(manager.Id, this.ID);
    }
  }

  private void CheckManagerConfidence(ManagerData manager)
  {
    if (manager.BoardConfidence <= (byte) 35)
    {
      this.ProcessUnderperformingManager(manager);
    }
    else
    {
      if (manager.Status != ManagerStatus.EmployedTrouble)
        return;
      manager.Status = ManagerStatus.EmployedSafe;
      manager.GamesInTrouble = 0;
      if (!manager.ShouldCreateMessage() || manager.HasMediaSpeculation)
        return;
      manager.HasMediaSpeculation = true;
      MessageManager.ManagerPassedReview(manager.Id, this.ID);
    }
  }

  private void ProcessUnderperformingManager(ManagerData manager)
  {
    if (manager.Status == ManagerStatus.EmployedTrouble)
    {
      if (!manager.ProcessUnderPerformingManager(this.ID) || manager.Id == 0)
        return;
      this.SackManager(manager);
    }
    else
      manager.WarnUnderPerforming(this.ID);
  }

  private void SackManager(ManagerData manager) => manager.Sacked();

  public void HireManager(ManagerData manager)
  {
    if (manager.ClubId != (short) -1)
      manager.Resign();
    Game.instance.ManagerController.HiringScheduler.RemoveClubLookingForManager(this.ID);
    this.ManagerId = manager.Id;
    manager.StartJob(this.ID);
    Game.instance.ManagerController.SetManagerEmployed(manager.Id);
    manager.CreateStartJobMessages(this.ID, this.MinManagerRating);
  }

  public void SquadHealthCheck(Fixture fixture = null, Club.EmergencySigningType emergencySigningType = Club.EmergencySigningType.Default)
  {
    int num1 = 0;
    int num2 = 0;
    int num3 = 0;
    CountryAssociationID assocID = CountryAssociationID.NoAssociation;
    eCompetitionType competitionType = eCompetitionType.None;
    CompetitionID competitionID = CompetitionID.None;
    if (fixture != (Fixture) null)
    {
      assocID = Club.GetAssociationID(fixture.HomeTeamID);
      competitionType = fixture.competitiontype;
      competitionID = fixture.CompetitionID;
    }
    if (emergencySigningType == Club.EmergencySigningType.Default)
      emergencySigningType = this.IsUserManaged ? Club.EmergencySigningType.Respawn : Club.EmergencySigningType.Signing;
    int num4 = 0;
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) this.squad.Players)
    {
      if (!player.IsInjured && !player.IsSuspended(assocID, competitionType, competitionID) && !player.IsAbsentFromSquad && !player.IsOnInternationalDuty)
      {
        ++num2;
        if (player.IsGoalKeeper)
          ++num1;
        else
          ++num3;
      }
      else
      {
        player.NotAvailableForMatch(assocID, competitionType, competitionID);
        ++num4;
      }
    }
    if (num1 == 0)
    {
      this.MakeEmergencySigning(2, PlayerPosition.GK, emergencySigningType);
      ++num2;
    }
    if (num2 < 20)
    {
      while (num2 < 20)
      {
        this.MakeEmergencySigning(3, type: emergencySigningType);
        ++num2;
        ++num3;
      }
    }
    for (; num3 < 22; ++num3)
    {
      this.MakeEmergencySigning(5, type: emergencySigningType);
      ++num2;
    }
  }

  public eBidStatus IsWillingToLoanPlayerToUserClub(PlayerData playerData)
  {
    if (!playerData.IsLoanCandidate)
      return eBidStatus.LoanBidRejected;
    short currentManagedClubId = Game.instance.CurrentManagedClubId;
    eBidStatus eBidStatus = this.ConsiderLoanBid(playerData, currentManagedClubId);
    return eBidStatus != eBidStatus.LoanBidAccepted ? eBidStatus : playerData.ConsiderLoanBid(currentManagedClubId);
  }

  public static ClubKitStyle GetKitStyle(short kitId)
  {
    short[] source1 = new short[43]
    {
      (short) 235,
      (short) 171,
      (short) 299,
      (short) 268,
      (short) 109,
      (short) 111,
      (short) 303,
      (short) 48 /*0x30*/,
      (short) 304,
      (short) 241,
      (short) 49,
      (short) 146,
      (short) 242,
      (short) 50,
      (short) 51,
      (short) 52,
      (short) 85,
      (short) 277,
      (short) 53,
      (short) 86,
      (short) 278,
      (short) 54,
      (short) 55,
      (short) 57,
      (short) 58,
      (short) 59,
      (short) 91,
      (short) 60,
      (short) 252,
      (short) 61,
      (short) 253,
      (short) 62,
      (short) 63 /*0x3F*/,
      (short) byte.MaxValue,
      (short) 64 /*0x40*/,
      (short) 320,
      (short) 259,
      (short) 357,
      (short) 358,
      (short) 72,
      (short) 168,
      (short) 296,
      (short) 330
    };
    short[] source2 = new short[25]
    {
      (short) 172,
      (short) 108,
      (short) 204,
      (short) 44,
      (short) 45,
      (short) 46,
      (short) 79,
      (short) 47,
      (short) 80 /*0x50*/,
      (short) 145,
      (short) 82,
      (short) 149,
      (short) 150,
      (short) 182,
      (short) 183,
      (short) 92,
      (short) 220,
      (short) 93,
      (short) 318,
      (short) 225,
      (short) 97,
      (short) 291,
      (short) 261,
      (short) 326,
      (short) 232
    };
    short[] source3 = new short[18]
    {
      (short) 238,
      (short) 14,
      (short) 16 /*0x10*/,
      (short) 177,
      (short) 17,
      (short) 273,
      (short) 305,
      (short) 18,
      (short) 19,
      (short) 308,
      (short) 20,
      (short) 276,
      (short) 247,
      (short) 87,
      (short) 317,
      (short) 356,
      (short) 69,
      (short) 70
    };
    short[] source4 = new short[18]
    {
      (short) 199,
      (short) 71,
      (short) 363,
      (short) 207,
      (short) 81,
      (short) 307,
      (short) 147,
      (short) 243,
      (short) 181,
      (short) 21,
      (short) 22,
      (short) 23,
      (short) 184,
      (short) 24,
      (short) 25,
      (short) 26,
      (short) 314,
      (short) 187
    };
    if (((IEnumerable<short>) source1).Contains<short>(kitId))
      return ClubKitStyle.Stripes;
    if (((IEnumerable<short>) source2).Contains<short>(kitId))
      return ClubKitStyle.Sleeves;
    if (((IEnumerable<short>) source3).Contains<short>(kitId))
      return ClubKitStyle.HalfHalf;
    return ((IEnumerable<short>) source4).Contains<short>(kitId) ? ClubKitStyle.Hoops : ClubKitStyle.Block;
  }

  public static Color GetHomePrimaryColour(short clubid)
  {
    return clubid != (short) -1 ? Helpers.HexToColour(Game.instance.g_ClubData[(int) clubid].HomeColour1) : new Color(102f, 102f, 102f);
  }

  internal void InitLeagueData(LeagueData leagueData)
  {
    this.AssociationId = leagueData.AssociationID;
    this.LeagueID = leagueData.Id;
  }

  internal int CalculateNewFanBase(int newStadiumSize)
  {
    return (int) (Math.Pow((double) this.AverageRating / (double) this.AverageRatingOrig, 4.0) * Math.Pow((double) LeagueData.GetRatingQuick(this.LeagueID) / (double) this.League.OrigAverageRating, 4.0) * (double) this.OrigFanbase * Math.Pow((double) newStadiumSize / (double) StadiumData.GetSizeOrig((int) this.StadiumDataId), 0.75));
  }

  public void DecidePlayersToAddToLoanList()
  {
    if (this.squad.Count <= 30 || !Game.instance.g_LeagueData.TryGetValue(this.LeagueID, out LeagueData _))
      return;
    int num = this.squad.CountPlayersBySquadStatus(ePlayerSquadStatus.Youngster) + this.squad.CountPlayersBySquadStatus(ePlayerSquadStatus.NotNeeded);
    if (num <= 5)
      return;
    int numPlayersToLoanList1 = Math.Min(6, num / 3);
    if (this.squad.Count - numPlayersToLoanList1 <= 30)
      return;
    PlayerIdList playerIdList1 = this.squad.PlayersOfSquadStatus(ePlayerSquadStatus.NotNeeded);
    playerIdList1.Shuffle();
    int numPlayersToLoanList2 = numPlayersToLoanList1 - this.AddPlayersToLoanList(numPlayersToLoanList1, playerIdList1.List, 80 /*0x50*/);
    if (numPlayersToLoanList2 <= 0)
      return;
    PlayerIdList playerIdList2 = this.squad.PlayersOfSquadStatus(ePlayerSquadStatus.Youngster);
    playerIdList2.Shuffle();
    this.AddPlayersToLoanList(numPlayersToLoanList2, playerIdList2.List);
  }

  private int AddPlayersToLoanList(int numPlayersToLoanList, List<int> list, int randomChance = 50)
  {
    int loanList = 0;
    foreach (int playerId in list)
    {
      PlayerData playerData = Game.playerData(playerId);
      if (playerData.IsLoanCandidate && (playerData.SquadStatus != ePlayerSquadStatus.NotNeeded || Game.instance.Random.GetRand(100) >= randomChance))
      {
        TransfersController.instance.LoanManager.AddToLoanList(playerData);
        if (loanList++ == numPlayersToLoanList)
          break;
      }
    }
    return loanList;
  }

  public void RebuildSoughtAfterPlayerList(List<short> continentalClubs)
  {
    SortableClubPlayerList sortableListStatic = this.squad.GetPlayersAsSortableListStatic();
    TopYoungster topYoungster = new TopYoungster();
    bool flag1 = false;
    bool flag2 = false;
    sortableListStatic.Sort(new Comparison<PlayerData>(CustomSort.SortByRatingQuickOnlyDesc));
    this.MostSoughtAfterPlayers.Clear();
    if (this.squad.IsSquadTooSmall || !Game.instance.ChosenCountries.Contains(this.AssociationId) && !continentalClubs.Contains(this.ID))
      return;
    for (int key = 0; key < sortableListStatic.Count; ++key)
    {
      PlayerData playerData = sortableListStatic[key];
      if (playerData.CanTransfer)
      {
        if ((playerData.PreferredPosition & Constants.DefensivePosMask) != 0)
        {
          if (!flag2)
            flag2 = this.ConsiderAddingToMostSoughtAfterPlayersList(playerData.Id);
        }
        else if (!flag1)
          flag1 = this.ConsiderAddingToMostSoughtAfterPlayersList(playerData.Id);
        topYoungster.ConsiderPlayer(playerData);
      }
    }
    if (topYoungster.Id == -1 || this.MostSoughtAfterPlayers.Contains(topYoungster.Id))
      return;
    this.ConsiderAddingToMostSoughtAfterPlayersList(topYoungster.Id);
    topYoungster.Clear();
  }

  private bool ConsiderAddingToMostSoughtAfterPlayersList(int playerId)
  {
    if (Game.instance.Random.GetRand() % 2 != 0)
      return false;
    this.MostSoughtAfterPlayers.Add(playerId);
    return true;
  }

  internal void WonDomesticCup(int cupId = 0)
  {
    this.TransferBudget += (int) (this.squad.Top25Value / 200L);
  }

  internal void WonLeague(int leagueId = 0)
  {
    this.TransferBudget += (int) (this.squad.Top25Value / 200L);
  }

  internal void Promoted(eLeagueDataId leagueToId)
  {
    this.LeagueID = leagueToId;
    if (this.BaseTier > (short) 1)
      --this.BaseTier;
    this.TransferBudget += (int) (this.squad.Top25Value / 100L);
    if (!this.IsUserManaged)
      return;
    Dictionary<string, string> parameters = new Dictionary<string, string>();
    parameters.Add("leagueName", FirebaseEventParam.GetLeagueNameParamValue());
    parameters.Add("saveID", FirebaseEventParam.GetsaveUIDParamValue());
    parameters.Add("clubCash", MonetaryHelpers.GetLongValueText(Game.instance.CurrentManagedClub.Balance));
    parameters.Add("userGold", CustomerDataController.Instance.GoldBalance.ToString());
    int num = CustomerDataController.Instance.BoostsBalance;
    parameters.Add("userBoosts", num.ToString());
    num = CustomerDataController.Instance.CashTokenBalance;
    parameters.Add("userCashTokens", num.ToString());
    AnalyticsController.LogEvent("promoted", parameters);
    EventManager.Instance.Trigger<OnUserClubPromotedEvent>(new OnUserClubPromotedEvent());
  }

  internal void Relegated(eLeagueDataId leagueToId)
  {
    this.LeagueID = leagueToId;
    if ((int) this.BaseTier < TransfersController.instance.TransferTierList.list.Count - 1)
      ++this.BaseTier;
    this.TransferBudget -= (int) (this.squad.Top25Value / 100L);
    if (!this.IsUserManaged)
      return;
    Dictionary<string, string> parameters = new Dictionary<string, string>();
    parameters.Add("leagueName", FirebaseEventParam.GetLeagueNameParamValue());
    parameters.Add("saveID", FirebaseEventParam.GetsaveUIDParamValue());
    parameters.Add("clubCash", MonetaryHelpers.GetLongValueText(Game.instance.CurrentManagedClub.Balance));
    int num = CustomerDataController.Instance.GoldBalance;
    parameters.Add("userGold", num.ToString());
    num = CustomerDataController.Instance.BoostsBalance;
    parameters.Add("userBoosts", num.ToString());
    parameters.Add("userCashTokens", CustomerDataController.Instance.CashTokenBalance.ToString());
    AnalyticsController.LogEvent("relegated", parameters);
  }

  internal void QualifiedForContinentalCup(int cupId = 0)
  {
    this.TransferBudget += (int) (this.squad.Top25Value / 100L);
  }

  internal void WonContinentalCup(string competitionName)
  {
    this.TransferBudget += (int) (this.squad.Top25Value / 100L);
  }

  internal void ContinentalCupRunnerUp(string competitionName)
  {
    this.TransferBudget += (int) (this.squad.Top25Value / 200L);
  }

  public List<FixtureScheduleInfo> Schedule
  {
    get
    {
      List<FixtureScheduleInfo> schedule1 = new List<FixtureScheduleInfo>();
      if (this.Association.GetTopDivision() == null)
        return schedule1;
      DateTime seasonStartDate = this.Association.GetSeasonStartDate(Game.instance.g_season.SeasonID);
      FixtureSetList schedule2 = Game.instance.g_season.Schedule.schedule;
      int num = schedule2.Count();
      for (int index = 0; index < num; ++index)
      {
        foreach (Fixture fixture in schedule2[index].Fixtures)
        {
          if (fixture.IsClubMode && fixture.IsForClub((int) this.ID) && schedule2[index].Date >= seasonStartDate)
          {
            bool flag = false;
            if (fixture.competitiontype == eCompetitionType.Cup && this.AssociationId != CountryAssociationID.USA)
            {
              foreach (Cup cup in Game.instance.g_season.Cups)
              {
                if ((CompetitionID) cup.CupDataID == fixture.CompetitionID)
                {
                  flag = cup.ShouldIgnoreFixture(fixture.HomeTeamID, fixture.AwayTeamID);
                  break;
                }
              }
            }
            if (!flag)
            {
              schedule1.Add(new FixtureScheduleInfo()
              {
                Date = schedule2[index].Date,
                Fixture = fixture,
                Played = fixture.IsPlayed
              });
              break;
            }
            break;
          }
        }
      }
      foreach (FixtureScheduleInfo fixtureScheduleInfo in schedule1)
        fixtureScheduleInfo.UpdateFromFixture(this.ID);
      return schedule1;
    }
  }

  public List<Fixture> GetClubFixturesBetween(DateTime dateStart, DateTime dateEnd)
  {
    List<Fixture> clubFixturesBetween = new List<Fixture>();
    foreach (FixtureSet fixtureSet in Game.instance.g_season.Schedule.schedule.List)
    {
      if (!(fixtureSet.Date < dateStart) && !(fixtureSet.Date > dateEnd))
      {
        foreach (Fixture fixture in fixtureSet.Fixtures)
        {
          if (fixture.IsClubMode && fixture.IsForSpecificTeam(this.ID))
            clubFixturesBetween.Add(fixture);
        }
      }
    }
    return clubFixturesBetween;
  }

  public int NumClubFixturesBetween(DateTime dateStart, DateTime dateEnd)
  {
    int num = 0;
    foreach (FixtureSet fixtureSet in Game.instance.g_season.Schedule.schedule.List)
    {
      if (!(fixtureSet.Date < dateStart) && !(fixtureSet.Date > dateEnd))
      {
        foreach (Fixture fixture in fixtureSet.Fixtures)
        {
          if (fixture.IsClubMode && fixture.IsForSpecificTeam(this.ID))
            ++num;
        }
      }
    }
    return num;
  }

  public List<FixtureScheduleInfo> GetLastNumberOfPlayedFixtures(int numFixtures)
  {
    List<FixtureScheduleInfo> list = this.Schedule.Where<FixtureScheduleInfo>((Func<FixtureScheduleInfo, bool>) (i => i.Fixture.isPlayed)).ToList<FixtureScheduleInfo>();
    return list.Count < numFixtures ? list : list.Skip<FixtureScheduleInfo>(Math.Max(0, list.Count<FixtureScheduleInfo>() - numFixtures)).ToList<FixtureScheduleInfo>();
  }

  public Fixture LastFixture
  {
    get
    {
      return this.Schedule.LastOrDefault<FixtureScheduleInfo>((Func<FixtureScheduleInfo, bool>) (x => x.Played && (int) x.HomeTeamID == (int) Game.GetCurrentUserClubID() || (int) x.AwayTeamID == (int) Game.GetCurrentUserClubID()))?.Fixture;
    }
  }

  public DateTime GetLastLeagueFixtureDate()
  {
    DateTime leagueFixtureDate = DateTime.MinValue;
    FixtureScheduleInfo fixtureScheduleInfo = this.Schedule.Last<FixtureScheduleInfo>((Func<FixtureScheduleInfo, bool>) (i => i.CompetitionType == eCompetitionType.League));
    if (fixtureScheduleInfo != null)
      leagueFixtureDate = fixtureScheduleInfo.Date;
    return leagueFixtureDate;
  }

  public DateTime GetFirstLeagueFixtureDate()
  {
    DateTime leagueFixtureDate = DateTime.MinValue;
    FixtureScheduleInfo fixtureScheduleInfo = (FixtureScheduleInfo) null;
    for (int index = 0; index < this.Schedule.Count; ++index)
    {
      if (this.Schedule[index].CompetitionType == eCompetitionType.League)
      {
        fixtureScheduleInfo = this.Schedule[index];
        break;
      }
    }
    if (fixtureScheduleInfo != null)
      leagueFixtureDate = fixtureScheduleInfo.Date;
    return leagueFixtureDate;
  }

  public List<FixtureScheduleInfo> GetPlayedFixturesSince(DateTime dateTime)
  {
    List<FixtureScheduleInfo> schedule = this.Schedule;
    List<FixtureScheduleInfo> playedFixturesSince = new List<FixtureScheduleInfo>(schedule.Count);
    for (int index = 0; index < schedule.Count; ++index)
    {
      if (schedule[index].Fixture.isPlayed && schedule[index].Date > dateTime)
        playedFixturesSince.Add(schedule[index]);
    }
    return playedFixturesSince;
  }

  public FixtureScheduleInfo LastMatchOfSeason
  {
    get
    {
      List<FixtureScheduleInfo> schedule = this.Schedule;
      if (schedule.Count <= 0)
        return (FixtureScheduleInfo) null;
      List<FixtureScheduleInfo> fixtureScheduleInfoList = schedule;
      return fixtureScheduleInfoList[fixtureScheduleInfoList.Count - 1];
    }
  }

  public bool DidWinLastMatch
  {
    get
    {
      List<FixtureScheduleInfo> ofPlayedFixtures = this.GetLastNumberOfPlayedFixtures(1);
      if (ofPlayedFixtures == null || ofPlayedFixtures.Count <= 0)
        return false;
      return (int) ofPlayedFixtures[0].Fixture.HomeTeamID == (int) this.ID ? (int) ofPlayedFixtures[0].Fixture.homeScore > (int) ofPlayedFixtures[0].Fixture.awayScore : (int) ofPlayedFixtures[0].Fixture.awayScore > (int) ofPlayedFixtures[0].Fixture.homeScore;
    }
  }

  public bool NextMatchAgainstRival
  {
    get
    {
      NextFixtureInfo nextFixtureForTeam = FixtureListHelpers.GetNextFixtureForTeam(this.WikiId);
      return nextFixtureForTeam != null && Club.AreRivals(Game.GetCurrentUserClubID(), nextFixtureForTeam.fixture.AwayTeamID);
    }
  }

  public void PostFixture(byte ourGoals, byte theirGoals)
  {
    this.FormString.AddResult((int) ourGoals, (int) theirGoals);
  }

  public byte AverageRatingOrig
  {
    get => this.OrigAverageRating <= (byte) 0 ? (byte) 30 : this.OrigAverageRating;
  }

  public byte AverageRating
  {
    get
    {
      float num1 = 0.0f;
      float a = 60f;
      if (this.squad.Players.Count > 0)
      {
        int count = this.squad.Players.Count;
        int num2 = Math.Min(count, 11);
        bool flag = Game.instance.managedClub != null && (int) this.ID == (int) Game.instance.CurrentManagedClubId;
        for (int index = 1; index <= num2; ++index)
        {
          if (flag)
            num1 += (float) this.squad.Players[count - index].GetRating();
          else
            num1 += (float) this.squad.Players[count - index].CacheRating;
        }
        a = num1 / (float) num2;
      }
      return (byte) Math.Round((double) a);
    }
  }

  public int AverageRatingForShop
  {
    get => (int) ShopHelpers.AverageTeamRatingForShopPricesOfClub(this.ID);
  }

  public int AverageRatingForShopYouth
  {
    get => (int) ShopHelpers.AverageTeamRatingForShopPricesYouth((int) this.ID);
  }

  public float AverageRatingPrecise
  {
    get
    {
      float num1 = 0.0f;
      float averageRatingPrecise = 60f;
      if (this.squad.Players.Count > 0)
      {
        int count = this.squad.Players.Count;
        int num2 = Math.Min(count, 11);
        for (int index = 1; index <= num2; ++index)
          num1 += (float) this.squad.Players[count - index].CacheRating;
        averageRatingPrecise = num1 / (float) num2;
      }
      return averageRatingPrecise;
    }
  }

  public float RatingNormalized
  {
    get => (float) Helpers.calculateClubStarRatingNumber(this.Top25AverageDisplayRating());
  }

  public int Top25AverageDisplayRating() => this.squad.Top25AverageDisplayRating;

  public int Top15AverageDisplayRating() => this.squad.Top15AverageDisplayRating;

  public bool AreSimilarRatedTeams(short clubid2)
  {
    return Math.Abs((int) this.AverageRating - (int) Game.clubData(clubid2).AverageRating) < 2;
  }

  internal bool CanBidForPlayer(PlayerData playerData)
  {
    return !playerData.IsRetiring && this.CanAffordToBuyPlayer(playerData) && !TransfersController.instance.TransferBidManager.HasUnprocessedBid(playerData.Id) && (!playerData.ClubData.IsUserManaged || TransfersController.instance.ManagedClubCanReceiveBid) && (playerData.IsFreeAgent || playerData.Contract.RemainingDays >= 180.0 || playerData.ClubData.AssociationId != this.AssociationId && playerData.Contract.RemainingDays >= 150.0) && !TransfersController.instance.TransferBidManager.ClubHasFailedBidForPlayer(playerData.Id, this.ID);
  }

  public bool CanAffordToBuyPlayer(PlayerData playerData)
  {
    return this.IsUserManaged || this.TransferBudget > playerData.Value;
  }

  public bool ConsiderSigningWonderKid => this.NumPlayersBought < 2;

  public bool WillSellPlayer(PlayerData player)
  {
    return this.NumBigPlayersSold < 3 && !TransfersController.instance.TransferBidManager.ClubHasReceivedBidInProgress(this.ID) && (player.Position != 1 || this.squad.NumKeepers > 2) && (this.NumBigPlayersSold < 2 || !player.InClubsPlans || player.IsTransferWanted);
  }

  public bool RandomChanceToOnlySignPlayersOfSameCountry()
  {
    Game.instance.Random.SetSeed((int) (Game.instance.CurrentDate.Ticks % (long) int.MaxValue) - (int) this.ID);
    return Game.instance.Random.GetRand() % 3 == 0;
  }

  public void ReviewTransferRequirements()
  {
    if (!this.TransferAI.RequiresTransferIn || this.LastTransferInDate > Game.instance.CurrentDate.AddDays(-7.0) || TransfersController.instance.TransferBidManager.ClubHasSentBidInProgress(this.ID))
    {
      this.ConsecutiveWeeksRequiringTransfer = 0;
    }
    else
    {
      ++this.ConsecutiveWeeksRequiringTransfer;
      if (this.ConsecutiveWeeksRequiringTransfer < 3)
        return;
      this.TransferAI.LowerTargetRatings();
      this.ConsecutiveWeeksRequiringTransfer = 0;
    }
  }

  private void MakeEmergencySigning(
    int reason,
    PlayerPosition position = PlayerPosition.AnyOutField,
    Club.EmergencySigningType type = Club.EmergencySigningType.Default)
  {
    bool flag;
    switch (type)
    {
      case Club.EmergencySigningType.Respawn:
        flag = true;
        break;
      case Club.EmergencySigningType.Signing:
        flag = false;
        break;
      default:
        flag = this.IsUserManaged;
        break;
    }
    if (flag)
      EmergencyPlayerSigning.GenerateRespawn(this, position);
    else
      EmergencyPlayerSigning.TrySignPlayer(this, position);
  }

  public enum EmergencySigningType
  {
    Default,
    Respawn,
    Signing,
  }
}
