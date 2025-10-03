// Decompiled with JetBrains decompiler
// Type: PlayerSquad
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public class PlayerSquad
{
  public static Action<int, int, GameMode> OnPlayerAdded;
  public static Action<int, int, GameMode> OnPlayerRemoved;
  private const byte SquadRatingA = 91;
  private const byte SquadRatingB = 87;
  private const byte SquadRatingC = 82;
  private const byte SquadRatingD = 75;
  public GameMode SquadMode;
  public const byte MaxNumLoanedInPlayers = 5;
  public const byte MinSquadSize = 22;
  public const byte MaxSquadSize = 150;
  public const byte SquadCap = 100;
  private const int RequiredMinKeepers = 2;
  private const int RequiredMinDefenders = 6;
  private const int RequiredMinMidfielders = 7;
  private const int RequiredMinForwards = 4;
  public static SquadStatusManager SquadStatusManager = new SquadStatusManager();

  public short ClubId { get; set; }

  public Club Club => Game.clubData(this.ClubId);

  private List<PlayerData> players { get; set; } = new List<PlayerData>();

  public ReadOnlyPlayerList Players { get; set; }

  public SquadTopPlayers SquadTopPlayers { get; set; } = new SquadTopPlayers();

  internal SquadActivity SquadActivity { get; set; } = new SquadActivity();

  internal BestLineup BestLineup { get; set; } = new BestLineup();

  public int Over30Count { get; set; }

  public int Under23Count { get; set; }

  public List<PlayerData> LoanedOutPlayers
  {
    get => TransfersController.instance.PlayersLoanedOutByClub((int) this.ClubId);
  }

  public List<int> LoanedOutPlayerIds
  {
    get => TransfersController.instance.PlayerIdsLoanedOutByClub((int) this.ClubId);
  }

  public Dictionary<int, StatContainer> PlayerStats
  {
    get
    {
      Dictionary<int, StatContainer> playerStats = new Dictionary<int, StatContainer>();
      foreach (PlayerData player in this.players)
      {
        if (!playerStats.ContainsKey(player.Id))
        {
          StatContainer seasonStatsForClub = player.CareerStats.GetCurrentSeasonStatsForClub(this.ClubId);
          if (seasonStatsForClub.TotalAppearances > 0)
            playerStats.Add(player.Id, seasonStatsForClub);
        }
      }
      return playerStats;
    }
  }

  public PlayerSquad(GameMode mode = GameMode.Club)
  {
    this.SquadMode = mode;
    this.SquadTopPlayers.Init(this);
    this.Players = new ReadOnlyPlayerList(this.players);
  }

  public PlayerData GetPlayerById(int playerId)
  {
    PlayerData playerById = (PlayerData) null;
    foreach (PlayerData player in this.players)
    {
      if (player.Id == playerId)
      {
        playerById = player;
        break;
      }
    }
    return playerById;
  }

  public PlayerIdList PlayersOfSquadStatus(ePlayerSquadStatus squadStatus)
  {
    PlayerIdList playerIdList = new PlayerIdList();
    foreach (PlayerData player in this.players)
    {
      if (player.SquadStatus == squadStatus)
        playerIdList.Add(player.Id);
    }
    return playerIdList;
  }

  internal bool CanLoanInPlayers
  {
    get
    {
      return this.LoanedInPlayersCount + TransfersController.instance.LoanManager.GetNumberActiveLoanInBids((int) this.ClubId) < 5;
    }
  }

  private SortableClubPlayerList _sortableplayerlist { get; } = new SortableClubPlayerList();

  internal PlayerData BestPlayer(int index = 0) => this.players[this.players.Count - (index + 1)];

  public int RankInSquad(PlayerData playerData)
  {
    int num = this.IndexOfPlayer(playerData);
    return num > -1 ? this.players.Count - 1 - num : int.MaxValue;
  }

  public int RankInSquadForRating(int rating)
  {
    for (int index = this.Players.Count - 1; index >= 0; --index)
    {
      if (rating >= (int) this.Players[index].CacheRating)
        return this.Players.Count - index - 1;
    }
    return this.Players.Count;
  }

  public int Count => this.players.Count;

  public PlayerData this[int key] => this.players[key];

  public byte MatchdayRatings(int which) => this.players[which].CacheRating;

  public SortableClubPlayerList GetPlayersAsSortableListStatic()
  {
    this._sortableplayerlist.Clear();
    foreach (PlayerData player in this.players)
      this._sortableplayerlist.Add(player);
    return this._sortableplayerlist;
  }

  public List<PlayerData> AllPlayersData
  {
    get
    {
      List<PlayerData> allPlayersData = new List<PlayerData>();
      allPlayersData.AddRange((IEnumerable<PlayerData>) this.players);
      if (this.ClubId != (short) -1)
      {
        foreach (int loanedOutPlayerId in this.LoanedOutPlayerIds)
          allPlayersData.Add(Game.playerData(loanedOutPlayerId));
      }
      return allPlayersData;
    }
  }

  public List<PlayerData> FirstTeamByRating
  {
    get
    {
      List<PlayerData> firstTeamByRating1 = new List<PlayerData>();
      for (int index = 0; index < this.players.Count; ++index)
      {
        if (this.players[index].IsFirstTeam)
          firstTeamByRating1.Add(this.players[index]);
      }
      firstTeamByRating1.Sort((Comparison<PlayerData>) ((a, b) =>
      {
        int firstTeamByRating2 = a.FavouredPosition().CompareTo(b.FavouredPosition());
        if (firstTeamByRating2 == 0)
          firstTeamByRating2 = b.DisplayRating.CompareTo(a.DisplayRating);
        return firstTeamByRating2;
      }));
      return firstTeamByRating1;
    }
  }

  public void AddPlayer(PlayerData playerData, eSquadAction action)
  {
    if (this.IndexOfPlayer(playerData) != -1)
      return;
    this.players.Add(playerData);
    int num = this.SquadMode == GameMode.Club ? (int) this.ClubId : (int) playerData.CountryDataId;
    Action<int, int, GameMode> onPlayerAdded = PlayerSquad.OnPlayerAdded;
    if (onPlayerAdded != null)
      onPlayerAdded(playerData.Id, num, this.SquadMode);
    this.RefreshCounts();
    PlayerSquad.ClubPlayerSort.Sort(this);
  }

  internal void PlayerReturnFromLoan(PlayerData playerData)
  {
    this.AddPlayer(playerData, eSquadAction.LoanComplete);
  }

  public void RemovePlayer(PlayerData playerData, eSquadAction action)
  {
    int index = this.IndexOfPlayer(playerData);
    if (index <= -1)
      return;
    this.players.RemoveAt(index);
    int num = this.SquadMode == GameMode.Club ? (int) this.ClubId : (int) playerData.CountryDataId;
    Action<int, int, GameMode> onPlayerRemoved = PlayerSquad.OnPlayerRemoved;
    if (onPlayerRemoved != null)
      onPlayerRemoved(playerData.Id, num, this.SquadMode);
    this.RefreshCounts();
    PlayerSquad.ClubPlayerSort.Sort(this);
  }

  private int IndexOfPlayer(PlayerData playerData)
  {
    int num = -1;
    for (int index = 0; index < this.players.Count; ++index)
    {
      if (this.players[index].Id == playerData.Id)
      {
        num = index;
        break;
      }
    }
    return num;
  }

  public void RefreshCounts()
  {
    this.Over30Count = 0;
    this.Under23Count = 0;
    for (int index = 0; index < this.players.Count; ++index)
    {
      int age = this.players[index].Age;
      if (age > 30)
        ++this.Over30Count;
      else if (age < 23)
        ++this.Under23Count;
    }
  }

  internal void GeneratePlayerContracts(
    PlayerContractHelper playerContractHelper,
    int leagueStartYear)
  {
    for (int index = 0; index < this.players.Count; ++index)
    {
      playerContractHelper.PlayerData = this.players[index];
      playerContractHelper.PlayerData.Contract.GenerateInitial(playerContractHelper, leagueStartYear);
    }
  }

  public long TotalValue
  {
    get
    {
      long totalValue = 0;
      for (int index = 0; index < this.players.Count; ++index)
        totalValue += (long) this.players[index].Value;
      return totalValue;
    }
  }

  public long AverageSquadValue => this.Count > 0 ? this.TotalValue / (long) this.Count : 0L;

  public int AverageSquadAge
  {
    get
    {
      if (this.Count <= 0)
        return 0;
      int num = 0;
      foreach (PlayerData player in this.players)
        num += player.Age;
      return num / this.Count;
    }
  }

  public long Top25Value => this.SquadTopPlayers.TotalValue();

  public int Top25AverageRating => this.SquadTopPlayers.AverageRating();

  public int Top25AverageDisplayRating => this.SquadTopPlayers.AverageDisplayRating();

  public int Top25AverageAge => this.SquadTopPlayers.AverageAge();

  public int Top25PositionCount(PlayerPosition position)
  {
    return this.SquadTopPlayers.PositionCount(position);
  }

  public void GetTop25Players(List<PlayerData> list) => this.SquadTopPlayers.GetPlayers(list);

  public bool IsTop25Player(int playerId) => this.SquadTopPlayers.Contains(playerId);

  public long Top15Value => this.SquadTopPlayers.TotalValue(15);

  public int Top15AverageRating => this.SquadTopPlayers.AverageRating(15);

  public int Top15AverageDisplayRating => this.SquadTopPlayers.AverageDisplayRating(15);

  public int Top15AverageAge => this.SquadTopPlayers.AverageAge(15);

  public void GetTop15Players(List<PlayerData> list) => this.SquadTopPlayers.GetPlayers(list, 15);

  public int LoanedInPlayersCount
  {
    get
    {
      int loanedInPlayersCount = 0;
      for (int index = 0; index < this.players.Count; ++index)
      {
        if (this.players[index].IsOnLoan)
          ++loanedInPlayersCount;
      }
      return loanedInPlayersCount;
    }
  }

  public int U21LoanedOutCount
  {
    get
    {
      int u21LoanedOutCount = 0;
      List<PlayerData> loanedOutPlayers = this.LoanedOutPlayers;
      for (int index = 0; index < loanedOutPlayers.Count; ++index)
      {
        if (loanedOutPlayers[index].Age < 21)
          ++u21LoanedOutCount;
      }
      return u21LoanedOutCount;
    }
  }

  public int U21LoanedInCount
  {
    get
    {
      int u21LoanedInCount = 0;
      for (int index = 0; index < this.players.Count; ++index)
      {
        PlayerData player = this.players[index];
        if (player != null && player.IsOnLoan && player.Age < 21)
          ++u21LoanedInCount;
      }
      return u21LoanedInCount;
    }
  }

  public int Under23IncludeLoansCount
  {
    get
    {
      int includeLoansCount = 0;
      foreach (PersonData personData in this.AllPlayersData)
      {
        if (personData.Age < 23)
          ++includeLoansCount;
      }
      return includeLoansCount;
    }
  }

  public int CapacityForTransferTier
  {
    get => this.Club.TransferTier.MaximumSquadSize - this.players.Count;
  }

  public int AverageRatingOfTeam
  {
    get
    {
      int num1 = 0;
      List<int> source = new List<int>();
      for (int index = 0; index < this.players.Count; ++index)
        source.Add((int) this.players[index].RatingQuick);
      if (source.Count > 11)
        source = source.OrderByDescending<int, int>((Func<int, int>) (i => i)).ToList<int>().Splice<int>(0, 11);
      foreach (int num2 in source)
        num1 += num2;
      return num1 / 11;
    }
  }

  public int AverageRating
  {
    get
    {
      int num = 0;
      for (int index = 0; index < this.players.Count; ++index)
        num += (int) this.players[index].RatingQuick;
      return num / this.players.Count;
    }
  }

  public int TotalWages
  {
    get
    {
      int totalWages = 0;
      for (int index = 0; index < this.players.Count; ++index)
        totalWages += this.players[index].Contract.Wage;
      return totalWages;
    }
  }

  public int Rating
  {
    get
    {
      int averageRatingOfTeam = this.AverageRatingOfTeam;
      return averageRatingOfTeam < 82 ? (averageRatingOfTeam >= 75 ? 2 : 1) : (averageRatingOfTeam >= 91 ? 5 : (averageRatingOfTeam >= 87 ? 4 : 3));
    }
  }

  public PlayerData OldestPlayer
  {
    get
    {
      int num = 0;
      PlayerData oldestPlayer = (PlayerData) null;
      foreach (PlayerData player in this.players)
      {
        int age = player.Age;
        if (age > num)
        {
          oldestPlayer = player;
          num = age;
        }
      }
      return oldestPlayer;
    }
  }

  public PlayerData YoungestPlayer
  {
    get
    {
      int num = int.MaxValue;
      PlayerData youngestPlayer = (PlayerData) null;
      foreach (PlayerData player in this.players)
      {
        int age = player.Age;
        if (age < num)
        {
          youngestPlayer = player;
          num = age;
        }
      }
      return youngestPlayer;
    }
  }

  public int NumKeepers => this.CountPlayersByPos(1);

  public int NumDefenders => this.CountPlayersByPos(126);

  public int NumMidfielders => this.CountPlayersByPos(8176);

  public int NumForwards => this.CountPlayersByPos(57344 /*0xE000*/);

  public int CountPlayersByPos(int mask)
  {
    int num = 0;
    for (int index = 0; index < this.players.Count; ++index)
    {
      if ((this.players[index].Position & mask) > 0)
        ++num;
    }
    return num;
  }

  public int CountPlayersBySquadStatus(ePlayerSquadStatus squadStatus)
  {
    int num = 0;
    for (int index = 0; index < this.players.Count; ++index)
    {
      if (this.players[index].SquadStatus == squadStatus)
        ++num;
    }
    return num;
  }

  public int PlayersAvailableForNextMatchInternational(Fixture fixture = null)
  {
    int num = 0;
    foreach (PlayerData player in this.players)
    {
      if (!player.IsInjured && (!(fixture != (Fixture) null) || !player.IsSuspendedInternational(fixture.competitiontype, fixture.CompetitionID)))
        ++num;
    }
    return num;
  }

  public PlayerSquad.SquadMinMaxRating GetPlayersMaxMinRating(int idxfrom, int idxto)
  {
    int num1 = 99;
    int num2 = 0;
    for (int index = idxfrom; index < idxto; ++index)
    {
      int ratingQuick = (int) this.players[index].RatingQuick;
      if (ratingQuick < num1)
        num1 = ratingQuick;
      if (ratingQuick > num2)
        num2 = ratingQuick;
    }
    return new PlayerSquad.SquadMinMaxRating()
    {
      Min = num1,
      Max = num2
    };
  }

  public bool IsSquadTooSmall => this.players.Count < 22;

  public bool HasEnoughPlayers(PlayerData playerData)
  {
    int position = playerData.Position;
    bool flag = !this.IsSquadTooSmall;
    if ((position & 1) != 0)
    {
      if (this.CountPlayersByPos(1) < 3)
        flag = true;
    }
    else if ((position & 126) != 0)
    {
      if (this.CountPlayersByPos(126) < 6)
        flag = true;
    }
    else if ((position & 8176) != 0)
    {
      if (this.CountPlayersByPos(8176) < 8)
        flag = true;
    }
    else if ((position & 57344 /*0xE000*/) != 0 && this.CountPlayersByPos(57344 /*0xE000*/) < 5)
      flag = true;
    return flag;
  }

  public int GoalkeeperCount
  {
    get
    {
      int goalkeeperCount = 0;
      foreach (PlayerStaticData player in this.players)
      {
        if (player.Position == 1)
          ++goalkeeperCount;
      }
      return goalkeeperCount;
    }
  }

  public int PrimeCount
  {
    get
    {
      int primeCount = 0;
      foreach (PersonData player in this.players)
      {
        int age = player.Age;
        if (age > 22 && age < 31 /*0x1F*/)
          ++primeCount;
      }
      return primeCount;
    }
  }

  public int Under21ActualCount
  {
    get
    {
      int under21ActualCount = 0;
      foreach (PlayerData playerData in this.AllPlayersData)
      {
        if (!playerData.IsLoanedToClub((int) this.ClubId) && playerData.Age < 21)
          ++under21ActualCount;
      }
      return under21ActualCount;
    }
  }

  public int UnderAgeCount(int age)
  {
    int num = 0;
    foreach (PersonData player in this.players)
    {
      if (player.Age < age)
        ++num;
    }
    return num;
  }

  public int CountAgeGroup(int playerDataAge)
  {
    return playerDataAge < 23 ? this.Under23Count : (playerDataAge > 30 ? this.Over30Count : this.PrimeCount);
  }

  public PlayerData BestPlayerInPosition(int position)
  {
    PlayerData playerData = (PlayerData) null;
    int num = 0;
    foreach (PlayerData player in this.players)
    {
      if (player.Position == position && (int) player.RatingQuick > num)
      {
        num = (int) player.RatingQuick;
        playerData = player;
      }
    }
    return playerData;
  }

  public PlayerData BestPlayerInBasicPosition(BasicPosition basicPosition)
  {
    PlayerData playerData = (PlayerData) null;
    int num = 0;
    foreach (PlayerData player in this.players)
    {
      if (player.BasicPosition == basicPosition && (int) player.RatingQuick > num)
      {
        num = (int) player.RatingQuick;
        playerData = player;
      }
    }
    return playerData;
  }

  public void PlayerRetiredFromUserClub(PlayerData retiringPlayerData)
  {
    if (retiringPlayerData.IsGoalKeeper && this.GoalkeeperCount < 2)
    {
      PlayerRespawnController.GiveRespawnToManagedClub(this.ClubId, 1);
    }
    else
    {
      if (this.Count >= 22)
        return;
      PlayerRespawnController.GiveRespawnToManagedClub(this.ClubId, Helpers.GetPlayerBasicPositionMask(retiringPlayerData.FavouredPosition()));
    }
  }

  public int CompareTop15RatingWith(PlayerSquad otherSquad)
  {
    return this.Top15AverageRating - otherSquad.Top15AverageRating;
  }

  public void HealthCheck()
  {
    short currentUserClubId = Game.GetCurrentUserClubID();
    List<int> intList = new List<int>();
    NextFixtureInfo nextFixtureForTeam = FixtureListHelpers.GetNextFixtureForTeam(currentUserClubId);
    int count = this.players.Count;
    int num1 = 0;
    int num2 = 0;
    int num3 = 0;
    int num4 = 0;
    int num5 = 0;
    for (int index = 0; index < this.players.Count; ++index)
    {
      PlayerData player = this.players[index];
      if (!player.IsInjured && !player.IsAbsentFromSquad && !player.IsOnInternationalDuty && (nextFixtureForTeam == null || !player.IsSuspended(player.AssociationID, nextFixtureForTeam.fixture.competitiontype, nextFixtureForTeam.fixture.CompetitionID)))
      {
        if (player.GetFirstTeam())
        {
          if (player.IsGoalKeeper)
            ++num3;
          ++num1;
        }
        else
          intList.Add(player.Id);
        if (player.IsGoalKeeper)
          ++num2;
      }
      if (player.IsOnLoan)
      {
        ++num5;
        if (player.IsGoalKeeper)
          ++num4;
      }
    }
    intList.Sort((Comparison<int>) ((x, y) => Game.playerData(y).RatingQuick.CompareTo(Game.playerData(x).RatingQuick)));
    if (num2 - num4 < 2)
    {
      int managedClub = PlayerRespawnController.GiveRespawnToManagedClub(currentUserClubId, 1);
      intList.Add(managedClub);
      ++count;
    }
    if (num3 < 2)
    {
      for (int index1 = 0; index1 < intList.Count; ++index1)
      {
        int playerId = intList[index1];
        PlayerData playerData = Game.playerData(playerId);
        if (playerData.IsGoalKeeper)
        {
          if (num1 == 25)
          {
            int num6 = 100;
            int index2 = 0;
            for (int index3 = 0; index3 < this.players.Count; ++index3)
            {
              PlayerData player = this.players[index3];
              if (player.IsFirstTeam && (int) player.Rating < num6)
              {
                num6 = (int) player.Rating;
                index2 = index3;
              }
            }
            this.players[index2].SetReserveTeam();
          }
          playerData.SetFirstTeam();
          intList.Remove(playerId);
          ++num1;
          break;
        }
      }
    }
    if (count - num5 < 22)
    {
      int num7 = 22 - (count - num5);
      for (int index = 0; index < num7; ++index)
      {
        int managedClub = PlayerRespawnController.GiveRespawnToManagedClub(currentUserClubId, Constants.outfieldPos[Game.instance.Random.GetRand() % 3]);
        intList.Add(managedClub);
      }
    }
    if (num1 >= 22)
      return;
    int num8 = 22 - num1;
    for (int index = 0; index < num8; ++index)
    {
      if (intList.Count > 0)
      {
        Game.playerData(intList[0]).SetFirstTeam();
        intList.RemoveAt(0);
      }
    }
  }

  internal bool CheckCanSparePlayerFromPosition(PlayerPosition playerPosition, int reputation)
  {
    return this.CountPlayersByPos((int) playerPosition) > this.NumberOfPlayersRequiredForPosition(playerPosition, reputation);
  }

  internal bool CheckCanSparePlayer(PlayerData playerData)
  {
    return this.Count > 22 && (!playerData.IsGoalKeeper || this.GoalkeeperCount > 2);
  }

  public int NumberOfPlayersRequiredForPosition(PlayerPosition positionMask, int reputation)
  {
    if (reputation == 20)
    {
      int num;
      switch (positionMask)
      {
        case PlayerPosition.GK:
          num = 3;
          break;
        case PlayerPosition.AnyDef:
          num = 8;
          break;
        case PlayerPosition.AnyMid:
          num = 9;
          break;
        case PlayerPosition.AnyFwd:
          num = 6;
          break;
        default:
          num = 9999;
          break;
      }
      return num;
    }
    if (reputation >= 13)
    {
      int num;
      switch (positionMask)
      {
        case PlayerPosition.GK:
          num = 2;
          break;
        case PlayerPosition.AnyDef:
          num = 7;
          break;
        case PlayerPosition.AnyMid:
          num = 7;
          break;
        case PlayerPosition.AnyFwd:
          num = 4;
          break;
        default:
          num = 9999;
          break;
      }
      return num;
    }
    int num1;
    switch (positionMask)
    {
      case PlayerPosition.GK:
        num1 = 1;
        break;
      case PlayerPosition.AnyDef:
        num1 = 4;
        break;
      case PlayerPosition.AnyMid:
        num1 = 4;
        break;
      case PlayerPosition.AnyFwd:
        num1 = 2;
        break;
      default:
        num1 = 9999;
        break;
    }
    return num1;
  }

  public void ProcessDailyFitness()
  {
    for (int index = 0; index < this.players.Count; ++index)
    {
      PlayerData player = this.players[index];
      if (!player.IsInjured)
        player.ProcessDailyFitnessIncrease();
    }
  }

  public void ProcessTrainingFitness(int trainingIncrease)
  {
    for (int index = 0; index < this.players.Count; ++index)
    {
      PlayerData player = this.players[index];
      if (!player.IsInjured || player.InjuryDaysLeft < 7.0)
        player.ProcessTrainingFitnessIncrease(trainingIncrease);
    }
  }

  public int ProcessDailyInjuries()
  {
    int num1 = -1;
    if (this.GetNumberOfInjuries() < 5 && Game.instance.Random.GetRand(100) > 50)
    {
      float injuryPronePercentage = Training.GetTrainingInjuryPronePercentage();
      if ((double) Game.instance.Random.GetRand(100) < (double) injuryPronePercentage)
      {
        PlayerData randomPlayerToInjure = this.GetRandomPlayerToInjure();
        if (randomPlayerToInjure == null)
          return -1;
        num1 = randomPlayerToInjure.Id;
        List<int> intList = new List<int>();
        foreach (KeyValuePair<int, cInjuries.cInjuredPart> keyValuePair in cInjuries.dataStatic)
        {
          cInjuries.cInjuredPart cInjuredPart = keyValuePair.Value;
          if (cInjuredPart.severity <= 2)
            intList.Add(keyValuePair.Key);
          if (cInjuredPart.severity <= 4)
          {
            if (Game.instance.Random.GetRand() % 10 == 0)
              intList.Add(keyValuePair.Key);
          }
          else if (Game.instance.Random.GetRand() % 20 == 0)
            intList.Add(keyValuePair.Key);
        }
        int num2 = intList[Game.instance.Random.GetRand(intList.Count - 1)];
        cInjuries.cInjuredPart cInjuredPart1 = cInjuries.dataStatic[num2];
        int num3 = Game.instance.Random.GetRand(cInjuredPart1.minDays, cInjuredPart1.maxDays);
        float clubzoneInjuryRecovery = Facilities.GetClubzoneInjuryRecovery();
        if ((double) clubzoneInjuryRecovery > 0.0)
        {
          int num4 = (int) ((double) num3 * ((double) clubzoneInjuryRecovery / 100.0));
          num3 -= num4;
        }
        if (num3 == 0)
          num3 = 1;
        DateTime endDate = Game.instance.CurrentDate.AddDays((double) num3);
        Game.instance.g_injuredPlayers.AddPlayerInjury(num1, Game.instance.CurrentDate, endDate, num2);
        if (num3 >= 28)
          MessageManager.PlayerLongTermInjured(num1, num3, num2);
        else if (num3 > 4)
          MessageManager.PlayerInjuredFromTraining(num1, num3, num2);
        Game.playerData(num1).ReduceFitnessForInjury(num3);
        EventSystemController.TriggerEvents(RandomGameEvent.TriggerPoint.TrainingInjury);
      }
    }
    return num1;
  }

  private int GetNumberOfInjuries(PlayerPosition position = PlayerPosition.Any)
  {
    int numberOfInjuries = 0;
    foreach (PlayerData player in this.players)
    {
      if (player.IsInjured && player.CanPlayPosition(position))
        ++numberOfInjuries;
    }
    return numberOfInjuries;
  }

  private PlayerData GetRandomPlayerToInjure()
  {
    PlayerData randomPlayerToInjure = (PlayerData) null;
    bool flag = this.GetNumberOfInjuries(PlayerPosition.GK) > 0;
    int num = 0;
    while (num++ < 100)
    {
      randomPlayerToInjure = this.players[Game.Rand.Next() % this.players.Count];
      if ((!flag || !randomPlayerToInjure.IsGoalKeeper) && !randomPlayerToInjure.IsInjured && randomPlayerToInjure.IsFirstTeam)
        break;
    }
    return randomPlayerToInjure;
  }

  public List<PlayerData> GetInjuredPlayers()
  {
    List<PlayerData> injuredPlayers = new List<PlayerData>();
    foreach (PlayerData player in this.players)
    {
      if (player.IsInjured)
        injuredPlayers.Add(player);
    }
    return injuredPlayers;
  }

  public List<PlayerData> GetPlayersWithLowFitness()
  {
    List<PlayerData> playersWithLowFitness = new List<PlayerData>();
    foreach (PlayerData player in this.players)
    {
      if (player.Fitness <= (byte) 65)
        playersWithLowFitness.Add(player);
    }
    return playersWithLowFitness;
  }

  internal void ProcessBoosts()
  {
    foreach (PlayerData player in this.players)
    {
      PlayerStatusInfo statusInfo = player.StatusInfo;
      if (statusInfo.moraleBoost > (byte) 0)
      {
        DateTime dateTime = Game.instance.CurrentDate;
        DateTime date1 = dateTime.Date;
        dateTime = statusInfo.moraleBoostDate;
        DateTime date2 = dateTime.Date;
        if (date1 > date2)
        {
          dateTime = Game.instance.CurrentDate;
          DateTime date3 = dateTime.Date;
          dateTime = statusInfo.moraleBoostDate;
          DateTime date4 = dateTime.Date;
          if ((date3 - date4).Days % 7 == 0)
            --statusInfo.moraleBoost;
        }
      }
    }
  }

  internal void ProcessWeekly()
  {
    List<FixtureScheduleInfo> playedFixturesSince = Game.CurrentUserClubData.GetPlayedFixturesSince(Game.instance.CurrentDate.AddDays(-7.0));
    foreach (PlayerData player in this.players)
    {
      Training.ApplyTeamChemistryDecreaseWeekly(player);
      if (playedFixturesSince.Count > 0)
        player.TeamCohesion.AlterMatchCohesionWeekly(player);
    }
    List<PlayerData> loanedOutPlayers = this.LoanedOutPlayers;
    for (int index = 0; index < loanedOutPlayers.Count; ++index)
      Training.ApplyLoanedOutPlayerIncrease(loanedOutPlayers[index]);
  }

  public void Process()
  {
    this.ProcessDailyFitness();
    this.ProcessDailyInjuries();
    this.ProcessBoosts();
    if (Game.instance.CurrentDate.DayOfWeek != DayOfWeek.Wednesday)
      return;
    this.ProcessWeekly();
  }

  public void RefreshPlayerCachedRatings()
  {
    int seed = Game.instance.Random.GetSeed();
    foreach (PlayerData playerData in this.AllPlayersData)
      playerData.RefreshCachedRating();
    Game.instance.Random.SetSeed(seed);
  }

  public Dictionary<int, StatContainer> GetPlayersForStat(StatType statType, int playerCount)
  {
    List<KeyValuePair<int, StatContainer>> list = this.PlayerStats.ToList<KeyValuePair<int, StatContainer>>();
    Dictionary<int, StatContainer> playersForStat = new Dictionary<int, StatContainer>();
    if (statType == StatType.AveragePerformance)
    {
      list.Sort((Comparison<KeyValuePair<int, StatContainer>>) ((pair1, pair2) => pair2.Value.GetAveragePerformance().CompareTo(pair1.Value.GetAveragePerformance())));
      for (int index = 0; index < list.Count && playersForStat.Count < playerCount; ++index)
      {
        KeyValuePair<int, StatContainer> keyValuePair = list[index];
        if ((double) keyValuePair.Value.GetAveragePerformance() > 0.0)
          playersForStat.Add(keyValuePair.Key, keyValuePair.Value);
      }
      return playersForStat;
    }
    list.Sort((Comparison<KeyValuePair<int, StatContainer>>) ((pair1, pair2) => pair2.Value.GetStat(statType).CompareTo(pair1.Value.GetStat(statType))));
    for (int index = 0; index < list.Count && playersForStat.Count < playerCount; ++index)
    {
      KeyValuePair<int, StatContainer> keyValuePair = list[index];
      if (keyValuePair.Value.GetStat(statType) > 0)
        playersForStat.Add(keyValuePair.Key, keyValuePair.Value);
    }
    return playersForStat;
  }

  public void Sort() => PlayerSquad.ClubPlayerSort.Sort(this);

  internal void CheckForPlayersToRetire(
    ref AssociationRetirementStats associationRetirementStats)
  {
    for (int index = this.players.Count - 1; index >= 0; --index)
    {
      ++associationRetirementStats.TotalPlayers;
      associationRetirementStats.TotalAge += this.players[index].Age;
      if (this.players[index].ConsiderRetiring())
        ++associationRetirementStats.Count;
    }
  }

  public class ES2UserType_ClubPlayer : ES2Type
  {
    public override void Write(object obj, ES2Writer writer)
    {
      PlayerSquad playerSquad = (PlayerSquad) obj;
      writer.writer.Write(playerSquad.players.Count);
      for (int index = 0; index < playerSquad.players.Count; ++index)
        writer.writer.Write(playerSquad.players[index].Id);
      writer.writer.Write(playerSquad.ClubId);
      writer.writer.Write((int) playerSquad.SquadMode);
      writer.writer.Write(playerSquad.BestLineup.IsSet);
      if (!playerSquad.BestLineup.IsSet)
        return;
      for (int index = 0; index < 11; ++index)
        writer.writer.Write(playerSquad.BestLineup.Lineup[index].Id);
    }

    public override object Read(ES2Reader reader)
    {
      PlayerSquad c = new PlayerSquad();
      this.Read(reader, (object) c);
      return (object) c;
    }

    public override void Read(ES2Reader reader, object c)
    {
      PlayerSquad playerSquad = (PlayerSquad) c;
      int num = reader.reader.ReadInt32();
      for (int index = 0; index < num; ++index)
        playerSquad.players.Add(Game.playerData(reader.reader.ReadInt32()));
      playerSquad.ClubId = reader.reader.ReadInt16();
      playerSquad.SquadMode = (GameMode) reader.reader.ReadInt32();
      if (Save.SaveVersion < Save.SaveVersions.TransferAI)
        return;
      playerSquad.BestLineup.IsSet = reader.reader.ReadBoolean();
      if (!playerSquad.BestLineup.IsSet)
        return;
      for (int index = 0; index < 11; ++index)
      {
        int id = reader.reader.ReadInt32();
        playerSquad.BestLineup.Lineup[index] = Game.instance.g_PlayerData[id];
      }
    }

    public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

    public ES2UserType_ClubPlayer()
      : base(typeof (PlayerSquad))
    {
    }
  }

  public class ClubPlayerSort
  {
    public static void Sort(PlayerSquad clubPlayer)
    {
      PlayerSquad.ClubPlayerSort.Sort(clubPlayer, 0, clubPlayer.Count - 1);
    }

    private static void Sort(PlayerSquad clubPlayer, int left, int right)
    {
      if (left >= right)
        return;
      float pivot = (float) left + (float) Math.Ceiling((double) (right - left) * 0.5);
      int num = PlayerSquad.ClubPlayerSort.Partition(clubPlayer, (int) pivot, left, right);
      PlayerSquad.ClubPlayerSort.Sort(clubPlayer, left, num - 1);
      PlayerSquad.ClubPlayerSort.Sort(clubPlayer, num + 1, right);
    }

    private static int Partition(PlayerSquad array, int pivot, int left, int right)
    {
      int indexB = left;
      int num = (int) array.MatchdayRatings(pivot);
      int id = array.players[pivot].Id;
      PlayerSquad.ClubPlayerSort.Swap(array, pivot, right);
      for (int index = left; index < right; ++index)
      {
        if ((int) array.MatchdayRatings(index) < num || (int) array.MatchdayRatings(index) == num && array.players[index].Id > id)
        {
          PlayerSquad.ClubPlayerSort.Swap(array, index, indexB);
          ++indexB;
        }
      }
      PlayerSquad.ClubPlayerSort.Swap(array, right, indexB);
      return indexB;
    }

    private static void Swap(PlayerSquad array, int indexA, int indexB)
    {
      PlayerData player = array.players[indexA];
      array.players[indexA] = array.players[indexB];
      array.players[indexB] = player;
    }
  }

  public class SquadMinMaxRating
  {
    public int Min;
    public int Max;
  }
}
