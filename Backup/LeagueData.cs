// Decompiled with JetBrains decompiler
// Type: LeagueData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.IO;

#nullable disable
public class LeagueData : ICompetitionScreenData
{
  private int continentalPlacesForLeague = -1;

  public eLeagueDataId Id { get; set; }

  public string Name { get; set; }

  public string PhotoFilename { get; set; }

  public short BaseImgURLType { get; set; }

  public CountryAssociationID AssociationID { get; set; }

  public byte Division { get; set; }

  public byte NumPromoted { get; set; }

  public byte NumRelegated { get; set; }

  public byte NumPlayoffPromoted { get; set; }

  public byte NumPlayoffRelegated { get; set; }

  public byte NumRounds { get; set; }

  public byte NumClubs { get; set; }

  public byte SeasonOneStart { get; set; }

  public byte SeasonOneEnd { get; set; }

  public List<short> ClubIdList { get; set; }

  private List<Club> AllClubs { get; set; } = new List<Club>();

  public Dictionary<short, short> Honours { get; set; }

  public static Dictionary<eLeagueDataId, IntValueCache> LeagueRatingCache { get; } = new Dictionary<eLeagueDataId, IntValueCache>();

  public LeagueToLeagueTransferList LeagueToLeagueTransfer { get; } = new LeagueToLeagueTransferList();

  public byte OrigAverageRating { get; set; }

  public byte OrigAverageTop25Rating { get; set; }

  public byte OrigAverageTop25Age { get; set; }

  public Association Association => Game.instance.g_association[this.AssociationID];

  public CountryData Country => Game.instance.g_CountryData[(int) this.AssociationID];

  public int ContinentalPlacesForLeague
  {
    get
    {
      if (this.continentalPlacesForLeague == -1)
        this.continentalPlacesForLeague = this.GetTotalContinentalPlacesForLeague();
      return this.continentalPlacesForLeague;
    }
  }

  public List<Club> Clubs
  {
    get
    {
      if (this.AllClubs.Count == 0)
      {
        foreach (short clubId in this.ClubIdList)
          this.AllClubs.Add(Game.clubData(clubId));
      }
      return this.AllClubs;
    }
  }

  public List<LeagueData> InternationalTransferLeaguePartnerLeagues
  {
    get => this.LeagueToLeagueTransfer.LeaguesFrom;
  }

  public List<Club> TransferLeaguesClubs
  {
    get
    {
      List<Club> clubsFrom = this.LeagueToLeagueTransfer.ClubsFrom;
      clubsFrom.AddRange((IEnumerable<Club>) this.Clubs);
      return clubsFrom;
    }
  }

  public LeagueData()
  {
    this.Id = ~eLeagueDataId.NoLeague;
    this.Name = "";
    this.PhotoFilename = (string) null;
    this.BaseImgURLType = (short) 0;
    this.AssociationID = CountryAssociationID.NoAssociation;
    this.Division = (byte) 0;
    this.NumPromoted = (byte) 0;
    this.NumRelegated = (byte) 0;
    this.NumPlayoffPromoted = (byte) 0;
    this.NumPlayoffRelegated = (byte) 0;
    this.NumRounds = (byte) 0;
    this.NumClubs = (byte) 0;
    this.SeasonOneStart = (byte) 0;
    this.SeasonOneEnd = (byte) 0;
    this.ClubIdList = new List<short>();
    this.OrigAverageRating = (byte) 0;
  }

  public LeagueData(BinaryReader reader)
  {
    this.Id = (eLeagueDataId) reader.ReadInt32();
    this.Name = "";
    this.PhotoFilename = (string) null;
    this.BaseImgURLType = (short) 0;
    this.AssociationID = (CountryAssociationID) reader.ReadInt32();
    this.Division = reader.ReadByte();
    this.NumPromoted = reader.ReadByte();
    this.NumRelegated = reader.ReadByte();
    this.NumRounds = reader.ReadByte();
    this.NumPlayoffRelegated = reader.ReadByte();
    this.NumPlayoffPromoted = reader.ReadByte();
    this.NumClubs = reader.ReadByte();
    this.SeasonOneStart = reader.ReadByte();
    this.SeasonOneEnd = reader.ReadByte();
    int num1 = (int) reader.ReadByte();
    int num2 = (int) reader.ReadByte();
    int num3 = (int) reader.ReadByte();
    int num4 = (int) reader.ReadInt16();
    int num5 = (int) reader.ReadInt16();
    int num6 = (int) reader.ReadInt16();
    int num7 = (int) reader.ReadInt16();
    int num8 = (int) reader.ReadByte();
    int num9 = (int) reader.ReadByte();
    int num10 = (int) reader.ReadByte();
    int num11 = (int) reader.ReadByte();
    this.OrigAverageRating = (byte) 0;
    if (this.SeasonOneStart == (byte) 0)
      this.SeasonOneStart = (byte) 12;
    if (this.NumRounds != (byte) 2 && this.NumRounds != (byte) 3 && this.NumRounds != (byte) 4)
      this.NumRounds = (byte) 2;
    if (this.AssociationID == CountryAssociationID.Argentina)
    {
      this.SeasonOneEnd = (byte) 11;
    }
    else
    {
      switch (this.AssociationID)
      {
        case CountryAssociationID.Spain:
        case CountryAssociationID.Italy:
          this.SeasonOneEnd = (byte) 6;
          break;
        default:
          if (this.AssociationID == CountryAssociationID.Uruguay)
          {
            this.SeasonOneEnd = (byte) 11;
            break;
          }
          if (this.AssociationID == CountryAssociationID.Brazil)
          {
            this.SeasonOneEnd = (byte) 1;
            break;
          }
          if (this.AssociationID == CountryAssociationID.Chile)
          {
            this.SeasonOneEnd = (byte) 9;
            break;
          }
          if (this.AssociationID == CountryAssociationID.SaudiArabia)
          {
            this.SeasonOneEnd = (byte) 12;
            this.SeasonOneStart = (byte) 3;
            break;
          }
          break;
      }
    }
    foreach (Competition competition in Game.instance.g_competitions.Values)
    {
      for (int index = 0; index < competition.Associations.Count; ++index)
      {
        if (this.AssociationID == competition.Associations[index].associd)
        {
          switch (this.Country.ContinentId)
          {
            case Continent.SouthAmerica:
            case Continent.NorthAmerica:
              this.SeasonOneStart = (byte) 1;
              this.SeasonOneEnd = (byte) 11;
              continue;
            case Continent.Asia:
            case Continent.Australia:
              this.SeasonOneStart = (byte) 3;
              this.SeasonOneEnd = (byte) 10;
              continue;
            default:
              this.SeasonOneStart = (byte) 7;
              this.SeasonOneEnd = (byte) 6;
              continue;
          }
        }
      }
    }
  }

  public void InitHonours(List<short> honours)
  {
    if (honours.Count % 2 != 0)
      return;
    this.Honours = new Dictionary<short, short>();
    for (int index = honours.Count - 1; index > 0; index -= 2)
    {
      short honour = honours[index];
      if ((int) this.SeasonOneStart < (int) this.SeasonOneEnd)
      {
        if ((int) honour >= Game.GameStartDate.Year)
          continue;
      }
      else if ((int) honour > Game.GameStartDate.Year)
        continue;
      if (!this.Honours.ContainsKey(honour))
        this.Honours.Add(honour, honours[index - 1]);
    }
  }

  public static bool IsLeagueForDFLLicense(eLeagueDataId leagueID)
  {
    return leagueID == eLeagueDataId.GER_BUNDESLIGA || leagueID == eLeagueDataId.GER_2_BUNDESLIGA;
  }

  public static string GetLink(eLeagueDataId ID)
  {
    string link = "UNKNOWN";
    if (Game.instance.g_LeagueData.ContainsKey(ID))
      link = Helpers.GetLinkText(LeagueData.GetName(ID), Helpers.LinkTextType.League, (int) ID);
    return link;
  }

  public static string GetName(eLeagueDataId id)
  {
    if (Game.instance.g_LeagueData.ContainsKey(id))
      return Game.instance.g_LeagueData[id].Name;
    return Game.instance.g_UnplayableLeagueData.ContainsKey(id) ? Game.instance.g_UnplayableLeagueData[id].Name : "UNKNOWN";
  }

  public static string GetLogoFilename(eLeagueDataId id)
  {
    if (Game.instance.g_LeagueData.ContainsKey(id))
      return Game.instance.g_LeagueData[id].PhotoFilename;
    return Game.instance.g_UnplayableLeagueData.ContainsKey(id) ? Game.instance.g_UnplayableLeagueData[id].PhotoFilename : "UNKNOWN";
  }

  public void Init() => this.OrigAverageRating = (byte) LeagueData.GetRating(this.Id);

  public int CalcAverageAttendance
  {
    get
    {
      int num = 0;
      foreach (short clubId in this.ClubIdList)
        num += Game.clubData(clubId).FanbaseSize;
      return num / (int) this.NumClubs;
    }
  }

  public int CalcOrigAverageClubRating
  {
    get
    {
      float num = 0.0f;
      foreach (short clubId in this.ClubIdList)
        num += (float) Game.clubData(clubId).OrigAverageRating;
      return (int) ((double) num / (double) this.NumClubs);
    }
  }

  public static int GetRating(eLeagueDataId id)
  {
    if (id != ~eLeagueDataId.NoLeague)
    {
      float num = 0.0f;
      if (Game.instance.g_LeagueData.ContainsKey(id))
      {
        foreach (short clubId in Game.instance.g_LeagueData[id].ClubIdList)
          num += (float) Game.clubData(clubId).AverageRating;
        return (int) ((double) num / (double) Game.instance.g_LeagueData[id].ClubIdList.Count);
      }
      if (Game.instance.g_UnplayableLeagueData.ContainsKey(id))
      {
        foreach (short clubId in Game.instance.g_UnplayableLeagueData[id].ClubIdList)
          num += (float) Game.clubData(clubId).AverageRating;
        return (int) ((double) num / (double) Game.instance.g_UnplayableLeagueData[id].ClubIdList.Count);
      }
    }
    return 0;
  }

  public void GeneratePlayerContracts(PlayerContractHelper playerContractHelper)
  {
    playerContractHelper.SetupLeague(this.Id, PlayerData.GetLeagueRatingMultiplier((float) this.CalcOrigAverageClubRating), this.SeasonOneStart);
    DateTime dateTime = new DateTime(Game.instance.CurrentDate.Year, (int) this.SeasonOneStart, 1);
    int year = Game.instance.CurrentDate.Year;
    if ((Game.instance.CurrentDate - dateTime).TotalDays >= 55.0)
      ++year;
    foreach (short clubId in this.ClubIdList)
    {
      Club club = Game.clubData(clubId);
      playerContractHelper.SetupClub(PlayerData.GetTeamRatingMultiplier((int) club.OrigAverageRating), (int) club.OrigAverageRating);
      club.squad.GeneratePlayerContracts(playerContractHelper, year);
    }
  }

  internal void ProcessUnmanagedClubsPlayerContracts(PlayerContractHelper playerContractHelper)
  {
    switch ((Player.GetNextContractExpiryDate(this) - Game.instance.CurrentDate).Days)
    {
      case 270:
      case 395:
        playerContractHelper.SetupLeague(this.Id, PlayerData.GetLeagueRatingMultiplier((float) LeagueData.GetRatingQuick(this.Id)), this.SeasonOneStart);
        for (int index = 0; index < this.ClubIdList.Count; ++index)
          Game.clubData(this.ClubIdList[index]).ProcessUnmanagedClubContracts(playerContractHelper);
        break;
    }
  }

  public static int GetRatingQuick(eLeagueDataId id)
  {
    IntValueCache intValueCache;
    if (LeagueData.LeagueRatingCache.TryGetValue(id, out intValueCache) && intValueCache.date.Date == Game.instance.CurrentDate.Date)
      return intValueCache.value;
    int rating = LeagueData.GetRating(id);
    if (intValueCache != null)
    {
      intValueCache.date = Game.instance.CurrentDate;
      intValueCache.value = rating;
    }
    else
      LeagueData.LeagueRatingCache.Add(id, new IntValueCache()
      {
        date = Game.instance.CurrentDate,
        value = rating
      });
    return rating;
  }

  public static int GetTopLeagueRating()
  {
    int topLeagueRating = 0;
    foreach (eLeagueDataId key in Game.instance.g_LeagueData.Keys)
    {
      int rating = LeagueData.GetRating(key);
      if (rating > topLeagueRating)
        topLeagueRating = rating;
    }
    return topLeagueRating;
  }

  public static int GetTopLeagueRatingQuick()
  {
    int leagueRatingQuick = 0;
    foreach (eLeagueDataId key in Game.instance.g_LeagueData.Keys)
    {
      int ratingQuick = LeagueData.GetRatingQuick(key);
      if (ratingQuick > leagueRatingQuick)
        leagueRatingQuick = ratingQuick;
    }
    return leagueRatingQuick;
  }

  public void LoadNamePack(string nameString, string photoURLString)
  {
    this.Name = nameString;
    this.PhotoFilename = photoURLString;
  }

  public static List<short> GetTopRatedClubsForLeague(eLeagueDataId leagueId, int count)
  {
    LeagueData leagueData;
    if (!Game.instance.g_LeagueData.TryGetValue(leagueId, out leagueData))
      return new List<short>();
    List<short> ratedClubsForLeague = new List<short>((IEnumerable<short>) leagueData.ClubIdList);
    ratedClubsForLeague.Sort((Comparison<short>) ((a, b) => (int) Game.clubData(b).AverageRating - (int) Game.clubData(a).AverageRating));
    ratedClubsForLeague.RemoveRange(count, ratedClubsForLeague.Count - count);
    return ratedClubsForLeague;
  }

  public bool IsTopClub(Club club, int numClubs = 5)
  {
    float averageRatingPrecise = club.AverageRatingPrecise;
    int num = 0;
    foreach (short clubId in this.ClubIdList)
    {
      if ((int) clubId != (int) club.ID && (double) Game.clubData(clubId).AverageRatingPrecise > (double) averageRatingPrecise)
      {
        ++num;
        if (num >= numClubs)
          return false;
      }
    }
    return true;
  }

  public static LeagueData GetLeague(
    int division,
    CountryAssociationID associd,
    bool inclUnplayable = false)
  {
    foreach (LeagueData league in Game.instance.g_LeagueData.Values)
    {
      if ((int) league.Division == division && league.AssociationID == associd)
        return league;
    }
    if (inclUnplayable)
    {
      foreach (KeyValuePair<eLeagueDataId, LeagueData> keyValuePair in Game.instance.g_UnplayableLeagueData)
      {
        LeagueData league = keyValuePair.Value;
        if ((int) league.Division == division && league.AssociationID == associd)
          return league;
      }
    }
    return (LeagueData) null;
  }

  public static LeagueData GetLeague(eLeagueDataId leagueId)
  {
    LeagueData leagueData;
    return Game.instance.g_LeagueData.TryGetValue(leagueId, out leagueData) ? leagueData : (LeagueData) null;
  }

  public static CountryAssociationID GetAssocID(eLeagueDataId leagueID)
  {
    return LeagueData.GetLeagueData(leagueID).AssociationID;
  }

  public static LeagueData GetLeagueData(eLeagueDataId leagueId)
  {
    LeagueData leagueData;
    return Game.instance.g_LeagueData.TryGetValue(leagueId, out leagueData) ? leagueData : Game.instance.g_UnplayableLeagueData[leagueId];
  }

  public static List<LeagueData> GetAllPlayableAndUnplayableLeagueData()
  {
    List<LeagueData> unplayableLeagueData = new List<LeagueData>();
    foreach (KeyValuePair<eLeagueDataId, LeagueData> keyValuePair in Game.instance.g_LeagueData)
      unplayableLeagueData.Add(keyValuePair.Value);
    foreach (KeyValuePair<eLeagueDataId, LeagueData> keyValuePair in Game.instance.g_UnplayableLeagueData)
      unplayableLeagueData.Add(keyValuePair.Value);
    return unplayableLeagueData;
  }

  public static string GetLastWinnerClubName(eLeagueDataId leagueID)
  {
    return Club.GetName((short) LeagueData.GetLastWinnerClubID(leagueID));
  }

  public static int GetLastWinnerClubID(eLeagueDataId leagueID)
  {
    int num = 0;
    int lastWinnerClubId = -1;
    foreach (KeyValuePair<short, short> honour in Game.instance.g_LeagueData[leagueID].Honours)
    {
      if ((int) honour.Key > num || num == 0)
      {
        num = (int) honour.Key;
        lastWinnerClubId = (int) honour.Value;
      }
    }
    return lastWinnerClubId;
  }

  public bool IsTopDivision
  {
    get => Game.instance.g_LeagueData.ContainsKey(this.Id) && this.Division == (byte) 1;
  }

  public bool IsUserLeague => this.Id == Game.instance.CurrentManagedLeagueId;

  public void LoadStaticSQLiteData(
    IEnumerable<global::LeagueToLeagueTransfer> leagueToLeagueTransferRecs)
  {
    foreach (global::LeagueToLeagueTransfer leagueTransferRec in leagueToLeagueTransferRecs)
    {
      if (leagueTransferRec.LeagueToId == this.Id)
        this.LeagueToLeagueTransfer.List.Add(leagueTransferRec);
    }
  }

  public bool IsLeagueValidTransferPartner(eLeagueDataId leagueId)
  {
    return this.LeagueToLeagueTransfer.IsLeagueValidTransferPartner(leagueId);
  }

  private void CreatePromotionPlayoffGames(DateTime seasonEndDate, int numFixturesPerTurn = 0)
  {
    DateTime dateTime = seasonEndDate;
    if (this.NumPlayoffPromoted != (byte) 4)
      return;
    if (this.Id == eLeagueDataId.NED_EERSTE_DIVISIE)
      dateTime = dateTime.AddDays(35.0);
    for (int index = 0; index < 4; ++index)
    {
      if (index == 2)
        dateTime = dateTime.AddDays(4.0);
      Fixture fixture = new Fixture()
      {
        countryid = this.AssociationID,
        dateoffset = numFixturesPerTurn + 1,
        competitiontype = eCompetitionType.PromotionPlayoff,
        CompetitionID = (CompetitionID) this.Id,
        Time = dateTime.AddDays(3.0)
      };
      fixture.Time = fixture.Time.Date.AddHours((double) Schedule.GetKickOffTimeForDay(fixture.Time.DayOfWeek));
      Game.instance.g_season.Schedule.AddFixture(fixture, fixture.Time, true);
    }
  }

  private void CreateRelegationPlayoffGames(DateTime seasonEndDate)
  {
    if (this.NumPlayoffRelegated != (byte) 2)
      return;
    for (int index = 0; index < 2; ++index)
    {
      Fixture fixture1 = new Fixture()
      {
        countryid = this.AssociationID,
        dateoffset = 1,
        competitiontype = eCompetitionType.RelegationPlayoff,
        CompetitionID = (CompetitionID) this.Id
      };
      int num = index == 0 ? 3 : 7;
      fixture1.Time = seasonEndDate.AddDays((double) num);
      Fixture fixture2 = fixture1;
      DateTime dateTime1 = fixture1.Time;
      dateTime1 = dateTime1.Date;
      DateTime dateTime2 = dateTime1.AddHours((double) Schedule.GetKickOffTimeForDay(fixture1.Time.DayOfWeek));
      fixture2.Time = dateTime2;
      Game.instance.g_season.Schedule.AddFixture(fixture1, fixture1.Time, true);
    }
  }

  internal void CreatePlayoffs(DateTime seasonEndDate)
  {
    this.CreatePromotionPlayoffGames(seasonEndDate);
    this.CreateRelegationPlayoffGames(seasonEndDate);
  }

  public void SwapClubIds(short newClubId, short oldClubId)
  {
    for (int index = 0; index < (int) this.NumClubs; ++index)
    {
      if ((int) this.ClubIdList[index] == (int) oldClubId)
      {
        this.ClubIdList[index] = newClubId;
        break;
      }
    }
  }

  public Competition GetCompetitionForStagesView() => (Competition) null;

  public Dictionary<short, short> GetHonours() => this.Honours;

  public Dictionary<int, StatContainer> GetPlayerStats()
  {
    Dictionary<int, StatContainer> playerStats = new Dictionary<int, StatContainer>();
    foreach (PlayerData playerData in Game.instance.g_PlayerData.Values)
    {
      if (playerData.CareerStats != null)
      {
        StatContainer statContainer = playerData.CareerStats.CurrentLeagueStats(this.Id);
        if (statContainer != null && statContainer.TotalAppearances > 0)
          playerStats.Add(playerData.Id, statContainer);
      }
    }
    return playerStats;
  }

  public List<PlayerAwardContainer> GetPlayerAwards()
  {
    List<PlayerAwardContainer> playerAwards = new List<PlayerAwardContainer>();
    string currentSeasonId = this.Association.GetCurrentSeasonID();
    DateTime dateTime = this.Association.GetSeasonStartDate(currentSeasonId);
    PlayerAwardTbl playerAwardTbl = Game.instance.sqLiteService.playerAwardTbl;
    for (int index = 0; index < 12; ++index)
    {
      int month = dateTime.Month;
      PlayerAwardContainer type = PlayerAwardContainerListHelper.FindType(playerAwardTbl.GetLeagueMonthAwards(this.Id, eCompetitionType.League, currentSeasonId, month), AwardType.LeaguePlayerMonth);
      playerAwards.Add(type);
      dateTime = dateTime.AddMonths(1);
    }
    return playerAwards;
  }

  internal List<ManagerAwardContainer> GetManagerAwards()
  {
    string currentSeasonId = this.Association.GetCurrentSeasonID();
    DateTime dateTime = this.Association.GetSeasonStartDate(currentSeasonId);
    ManagerAwardTbl managerAwardTbl = Game.instance.sqLiteService.managerAwardTbl;
    List<ManagerAwardContainer> managerAwards = new List<ManagerAwardContainer>();
    for (int index = 0; index < 12; ++index)
    {
      int month = dateTime.Month;
      ManagerAwardContainer leagueMonthAward = managerAwardTbl.GetLeagueMonthAward(this.Id, currentSeasonId, month);
      if (leagueMonthAward != null)
        managerAwards.Add(leagueMonthAward);
      dateTime = dateTime.AddMonths(1);
    }
    return managerAwards;
  }

  public ChosenLeague GetChosenLeague() => ChosenLeague.GetOrCreateChosenLeague(this.Id);

  public Dictionary<string, List<Turn>> GetSchedule()
  {
    DateTime dateTime = DateTime.MinValue;
    Dictionary<string, List<Turn>> schedule = new Dictionary<string, List<Turn>>();
    Dictionary<int, List<Turn>> dictionary = new Dictionary<int, List<Turn>>();
    foreach (FixtureSet fixtureSet in Game.instance.g_season.Schedule.schedule.List)
    {
      Turn turn = new Turn();
      turn.Date = fixtureSet.Date;
      foreach (Fixture fixture in fixtureSet.Fixtures)
      {
        if (this.IsThisLeagueRelatedFixture(fixture) && fixture.HomeTeamID != (short) -1)
          turn.Fixture.Add(fixture);
      }
      if (turn.Fixture.Count > 0)
      {
        dateTime = dateTime == DateTime.MinValue ? turn.Date : dateTime;
        int key = (int) (turn.Date - dateTime).TotalDays / 7;
        if (!dictionary.ContainsKey(key))
          dictionary.Add(key, new List<Turn>() { turn });
        else
          dictionary[key].Add(turn);
      }
    }
    int num = 1;
    foreach (KeyValuePair<int, List<Turn>> keyValuePair in dictionary)
    {
      string upper = string.Format(Translation.GetText("match-week").Replace("{Number}", "{0} - {1}"), (object) num, (object) keyValuePair.Value[0].Date.DateMonth()).ToUpper();
      schedule.Add(upper, keyValuePair.Value);
      ++num;
    }
    return schedule;
  }

  private bool IsThisLeagueRelatedFixture(Fixture fixture)
  {
    if (fixture.competitiontype == eCompetitionType.League && fixture.CompetitionID == (CompetitionID) this.Id || fixture.competitiontype == eCompetitionType.PromotionPlayoff && fixture.CompetitionID == (CompetitionID) this.Id)
      return true;
    return fixture.competitiontype == eCompetitionType.RelegationPlayoff && fixture.CompetitionID == (CompetitionID) this.Id;
  }

  public void ClearClubsList() => this.AllClubs.Clear();

  private int GetTotalContinentalPlacesForLeague()
  {
    int continentalPlacesForLeague = 0;
    if (this.Division == (byte) 1)
    {
      CountryAssociationID associationId = this.AssociationID;
      List<CompetitionID> forGivenContinent = Competition.GetCompetitionsListForGivenContinent(CountryData.GetContinent(associationId));
      forGivenContinent.Remove(CompetitionID.UefaSuperCup);
      forGivenContinent.Remove(CompetitionID.ScottishLeagueCup);
      for (int index1 = 0; index1 < forGivenContinent.Count; ++index1)
      {
        Competition gCompetition = Game.instance.g_competitions[forGivenContinent[index1]];
        for (int index2 = 0; index2 < gCompetition.Associations.Count; ++index2)
        {
          if (gCompetition.Associations[index2].associd == associationId)
          {
            continentalPlacesForLeague += gCompetition.Associations[index2].minteams;
            if (gCompetition.ID == CompetitionID.UefaEuropaLeague)
            {
              --continentalPlacesForLeague;
              break;
            }
            break;
          }
        }
      }
    }
    return continentalPlacesForLeague;
  }
}
