// Decompiled with JetBrains decompiler
// Type: ChosenLeague
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

#nullable disable
public class ChosenLeague
{
  public CountryAssociationID AssocID
  {
    get => Game.instance.g_LeagueData[this.LeagueDataID].AssociationID;
  }

  public eLeagueDataId LeagueDataID { get; set; }

  public List<short> ClubIdList => this.LeagueData.ClubIdList;

  public byte Division => this.LeagueData.Division;

  public byte NumClubs => this.LeagueData.NumClubs;

  internal LeagueData LeagueData => Game.instance.g_LeagueData[this.LeagueDataID];

  public byte NumRounds => this.LeagueData.NumRounds;

  public LeagueTable LeagueTable { get; set; } = new LeagueTable();

  public List<ClubRating> PredictedStandings { get; set; } = new List<ClubRating>();

  public byte GamesPlayed => this.LeagueTable.OverallLeagueTableList.LeagueTableItems[0].GamesPld;

  internal ManagerOfTheMonth ManagerOfTheMonth { get; set; } = new ManagerOfTheMonth();

  internal ManagerPerformance ManagerOfTheSeason { get; set; } = new ManagerPerformance();

  private DateTime SeasonStartDate { get; set; }

  private DateTime SeasonEndDate { get; set; }

  public ChosenLeague()
  {
  }

  private ChosenLeague(eLeagueDataId leagueDataId)
  {
    this.LeagueDataID = leagueDataId;
    this.LeagueTable = new LeagueTable(this.LeagueData.ClubIdList);
    this.ManagerOfTheMonth.NumTeamsInLeague = this.LeagueData.ClubIdList.Count;
  }

  public bool IsUserLeague
  {
    get
    {
      List<short> clubIdList = this.ClubIdList;
      short currentUserClubId = Game.GetCurrentUserClubID();
      for (int index = 0; index < clubIdList.Count; ++index)
      {
        if ((int) clubIdList[index] == (int) currentUserClubId)
          return true;
      }
      return false;
    }
  }

  public static ChosenLeague GetOrCreateChosenLeague(eLeagueDataId leagueId)
  {
    ChosenLeague chosenLeague = (ChosenLeague) null;
    LeagueData leagueData = Game.instance.g_LeagueData[leagueId];
    foreach (ChosenLeague league in Game.instance.g_season.Leagues)
    {
      if (league.AssocID == leagueData.AssociationID && (int) league.Division == (int) leagueData.Division)
        chosenLeague = league;
    }
    if (chosenLeague == null)
    {
      chosenLeague = new ChosenLeague(leagueId);
      Game.instance.g_season.Leagues.Add(chosenLeague);
    }
    return chosenLeague;
  }

  private static short[] GetEastWestConferenceClubIdList(List<short> clubIDs)
  {
    int num = clubIDs.Count == 30 ? 1 : 0;
    List<int> intList1;
    if (num == 0)
    {
      intList1 = new List<int>()
      {
        4,
        0,
        9,
        3,
        6,
        2,
        10,
        12,
        15,
        11,
        26,
        8,
        1,
        13,
        14
      };
    }
    else
    {
      intList1 = new List<int>();
      intList1.Add(0);
      intList1.Add(1);
      intList1.Add(3);
      intList1.Add(7);
      intList1.Add(8);
      intList1.Add(11);
      intList1.Add(14);
      intList1.Add(17);
      intList1.Add(18);
      intList1.Add(20);
      intList1.Add(21);
      intList1.Add(22);
      intList1.Add(24);
      intList1.Add(25);
      intList1.Add(27);
    }
    List<int> list1 = intList1;
    List<int> intList2;
    if (num == 0)
    {
      intList2 = new List<int>()
      {
        17,
        21,
        25,
        28,
        16 /*0x10*/,
        18,
        7,
        5,
        20,
        24,
        19,
        23,
        27,
        22
      };
    }
    else
    {
      intList2 = new List<int>();
      intList2.Add(2);
      intList2.Add(4);
      intList2.Add(5);
      intList2.Add(6);
      intList2.Add(9);
      intList2.Add(10);
      intList2.Add(12);
      intList2.Add(13);
      intList2.Add(15);
      intList2.Add(16 /*0x10*/);
      intList2.Add(19);
      intList2.Add(23);
      intList2.Add(26);
      intList2.Add(28);
      intList2.Add(29);
    }
    List<int> list2 = intList2;
    clubIDs.Shuffle<short>();
    short[] conferenceClubIdList = new short[clubIDs.Count];
    for (int index = 0; index < clubIDs.Count; ++index)
    {
      Club club = Game.clubData(clubIDs[index]);
      if (club.Conference == LeagueConference.Eastern)
        conferenceClubIdList[list1.Pop<int>()] = club.ID;
      else
        conferenceClubIdList[list2.Pop<int>()] = club.ID;
    }
    return conferenceClubIdList;
  }

  public void NewSeason()
  {
    this.InitialiseWithScheduleDatasource();
    this.ManagerOfTheSeason.Reset();
  }

  private void GenerateLeagueFixtures()
  {
    if (this.LeagueDataID == eLeagueDataId.USA_MLS)
      this.GenerateMajorLeagueSoccerFixtures();
    else
      this.GenerateStandardLeagueFixtures();
  }

  private IEnumerable<ScheduleFixturesRec> GetLeagueFixtureRecordsFromStaticDatabase()
  {
    if (VersionControl.IsAtLeastVersion(Save.buildVersion, VersionControl.GameVersion.SM26))
    {
      IEnumerable<ScheduleFixturesRec> source = Game.instance.sqLiteDataService.dbConnection.Table<ScheduleFixturesRec26>().Where((Expression<Func<ScheduleFixturesRec26, bool>>) (x => x.LeagueID == (int) this.LeagueDataID)).Cast<ScheduleFixturesRec>();
      if (source.Any<ScheduleFixturesRec>())
        return source;
    }
    return (IEnumerable<ScheduleFixturesRec>) Game.instance.sqLiteDataService.dbConnection.Table<ScheduleFixturesRec>().Where((Expression<Func<ScheduleFixturesRec, bool>>) (x => x.LeagueID == (int) this.LeagueDataID));
  }

  private void GenerateMajorLeagueSoccerFixtures()
  {
    IEnumerable<ScheduleFixturesRec> fromStaticDatabase = this.GetLeagueFixtureRecordsFromStaticDatabase();
    short[] conferenceClubIdList = ChosenLeague.GetEastWestConferenceClubIdList(this.ClubIdList);
    foreach (ScheduleFixturesRec scheduleFixturesRec in fromStaticDatabase)
    {
      DateTime dateTime1 = this.SeasonStartDate;
      this.SeasonEndDate = dateTime1.AddDays((double) scheduleFixturesRec.DateOffset);
      Fixture fixture1 = new Fixture()
      {
        countryid = this.AssocID,
        CompetitionID = (CompetitionID) this.LeagueDataID,
        competitiontype = eCompetitionType.League,
        Time = this.SeasonEndDate
      };
      fixture1.Time = Schedule.GetFutureYearDate(fixture1.Time, Game.instance.CurrentDate);
      Fixture fixture2 = fixture1;
      dateTime1 = fixture1.Time;
      dateTime1 = dateTime1.Date;
      DateTime dateTime2 = dateTime1.AddHours((double) Schedule.GetKickOffTimeForDay(fixture1.Time.DayOfWeek));
      fixture2.Time = dateTime2;
      short homeTeamID = conferenceClubIdList[scheduleFixturesRec.TeamOneOrdinal];
      short awayTeamID = conferenceClubIdList[scheduleFixturesRec.TeamTwoOrdinal];
      fixture1.SetTeamsAndStadium(homeTeamID, awayTeamID);
      Game.instance.g_season.Schedule.AddFixture(fixture1, fixture1.Time, true);
    }
  }

  private void GenerateStandardLeagueFixtures()
  {
    List<short> clubIdList = this.ClubIdList;
    clubIdList.Shuffle<short>();
    foreach (ScheduleFixturesRec scheduleFixturesRec in this.GetLeagueFixtureRecordsFromStaticDatabase())
    {
      this.SeasonEndDate = this.SeasonStartDate.AddDays((double) scheduleFixturesRec.DateOffset);
      Fixture fixture = new Fixture(this.SeasonEndDate, this.AssocID, this.LeagueDataID, clubIdList[scheduleFixturesRec.TeamOneOrdinal], clubIdList[scheduleFixturesRec.TeamTwoOrdinal]);
      Game.instance.g_season.Schedule.AddFixture(fixture, fixture.Time, true);
    }
  }

  public void InitialiseWithScheduleDatasource()
  {
    this.SeasonStartDate = DateTime.Parse(Game.instance.sqLiteDataService.dbConnection.Table<ScheduleLeagueRec>().Where((Expression<Func<ScheduleLeagueRec, bool>>) (x => x.LeagueID == (int) this.LeagueDataID)).ElementAt(0).OriginalStartFixtureDate);
    this.GenerateLeagueFixtures();
    this.SeasonEndDate = Schedule.GetFutureYearDate(this.SeasonEndDate, Game.instance.CurrentDate);
    Game.instance.g_LeagueData[this.LeagueDataID].CreatePlayoffs(this.SeasonEndDate);
    this.GeneratePredictedLeagueStandings();
  }

  public static void SortAllLeagueTables()
  {
    foreach (ChosenLeague league in Game.instance.g_season.Leagues)
      league.SortLeagueTables();
  }

  private void SortLeagueTables() => this.LeagueTable.SortLeagueTables();

  public MatchResult[] LastSixFormData(short clubId) => this.ClubForm(clubId);

  public List<PlayerData> BuildAllPlayersList()
  {
    List<PlayerData> list = new List<PlayerData>();
    List<short> clubIdList = this.ClubIdList;
    for (int index = 0; index < (int) this.NumClubs; ++index)
      list.AddRange<PlayerData>((ReadOnlyList<PlayerData>) Game.clubData(clubIdList[index]).squad.Players);
    return list;
  }

  public static short GetPromotionPlayoffAggWinner(Fixture _Fixture)
  {
    short[] numArray = new short[2]
    {
      _Fixture.HomeTeamID,
      _Fixture.AwayTeamID
    };
    return new Fixture2LegHelper(Game.instance.g_season.Schedule.GetPromotionPlayoffPlayedLegs((eLeagueDataId) _Fixture.CompetitionID, numArray[0])[1]).winningClub;
  }

  public static short GetRelegationPlayoffAggLoser(Fixture _Fixture)
  {
    short[] numArray = new short[2]
    {
      _Fixture.HomeTeamID,
      _Fixture.AwayTeamID
    };
    return new Fixture2LegHelper(Game.instance.g_season.Schedule.GetRelegationPlayoffPlayedLegs((eLeagueDataId) _Fixture.CompetitionID, numArray[0])[1]).losingClub;
  }

  public static short GetCurrentTopClub(eLeagueDataId leagueID)
  {
    short currentTopClub = -1;
    foreach (ChosenLeague league in Game.instance.g_season.Leagues)
    {
      if (league.LeagueDataID == leagueID)
      {
        currentTopClub = league.ClubIdAtLeaguePosition(0);
        break;
      }
    }
    return currentTopClub;
  }

  public static short GetNumTeams(eLeagueDataId leagueId)
  {
    LeagueData leagueData;
    return Game.instance.g_LeagueData.TryGetValue(leagueId, out leagueData) ? (short) leagueData.NumClubs : (short) 20;
  }

  public static List<short> GetPromotionPlayoffTeams(eLeagueDataId leagueId)
  {
    List<short> promotionPlayoffTeams = new List<short>();
    Dictionary<eLeagueDataId, LeagueData> gLeagueData = Game.instance.g_LeagueData;
    ChosenLeague chosenLeague = (ChosenLeague) null;
    foreach (ChosenLeague league in Game.instance.g_season.Leagues)
    {
      if (league.LeagueDataID == gLeagueData[leagueId].Id)
      {
        chosenLeague = league;
        break;
      }
    }
    int num = (int) gLeagueData[leagueId].NumPromoted - 1;
    for (int index = 0; index < (int) gLeagueData[leagueId].NumPlayoffPromoted; ++index)
      promotionPlayoffTeams.Add(chosenLeague.ClubIdAtLeaguePosition(num + index));
    return promotionPlayoffTeams;
  }

  public static List<short> GetRelegationPlayoffTeams(eLeagueDataId leagueId)
  {
    List<short> relegationPlayoffTeams = new List<short>();
    Dictionary<eLeagueDataId, LeagueData> gLeagueData = Game.instance.g_LeagueData;
    ChosenLeague chosenLeague = (ChosenLeague) null;
    foreach (ChosenLeague league in Game.instance.g_season.Leagues)
    {
      if (league.LeagueDataID == gLeagueData[leagueId].Id)
      {
        chosenLeague = league;
        break;
      }
    }
    int num = (int) gLeagueData[leagueId].NumClubs - ((int) gLeagueData[leagueId].NumRelegated + 1);
    for (int index = 0; index < (int) gLeagueData[leagueId].NumPlayoffRelegated; ++index)
      relegationPlayoffTeams.Add(chosenLeague.ClubIdAtLeaguePosition(num + index));
    return relegationPlayoffTeams;
  }

  internal void AddTeamOfTheYear(BestTeamDictionary bestTeam)
  {
    Game.instance.sqLiteService.bestTeamAwardTbl.AddSeason(Game.instance.g_season.SeasonID, (CompetitionID) this.LeagueDataID, eCompetitionType.League, bestTeam);
  }

  internal void AddTeamOfTheMonth(int month, BestTeamDictionary bestTeam)
  {
    Game.instance.sqLiteService.bestTeamAwardTbl.Add(Game.instance.g_season.SeasonID, month, (CompetitionID) this.LeagueDataID, eCompetitionType.League, bestTeam);
    int ownPlayerCount = 0;
    foreach (KeyValuePair<int, PlayerForBestTeamList> keyValuePair in bestTeam.List)
    {
      foreach (PlayerForBestTeam playerForBestTeam in keyValuePair.Value.List)
      {
        PlayerData playerData = Game.playerData(playerForBestTeam.playerId);
        playerData.AddAward(AwardType.LeagueTeamMonth, eCompetitionType.League, (CompetitionID) this.LeagueDataID);
        if ((int) playerData.ClubId == (int) Game.GetCurrentUserClubID())
          ++ownPlayerCount;
      }
    }
    if (!this.IsUserLeague)
      return;
    MessageManager.LeagueTeamMonth(this.LeagueDataID, ownPlayerCount);
    TasklistManager.CreateTask(TaskType.TeamMonthAward, true, 87);
  }

  internal void AddPlayerOfTheMonth(int month, List<int> playerIdList, float rating)
  {
    Game.instance.sqLiteService.playerAwardTbl.AddMonthAward(playerIdList[0], rating, AwardType.LeaguePlayerMonth, month, eCompetitionType.League, (CompetitionID) this.LeagueDataID);
    if (!this.IsUserLeague)
      return;
    MessageManager.LeaguePlayerMonth(this.LeagueDataID, playerIdList, AwardType.LeaguePlayerMonth);
    ObjectivesController.Instance.UpdatePlayerOfMonthObjective(playerIdList[0]);
  }

  private void UpdateManagerOfTheMonth(Fixture fixture)
  {
    Club club1 = Game.clubData(fixture.HomeTeamID);
    Club club2 = Game.clubData(fixture.AwayTeamID);
    this.ManagerOfTheMonth.AddResult(new ManagerOfTheMonth.MatchTeam(club1.ManagerId, (int) club1.AverageRating, (int) fixture.homeScore), new ManagerOfTheMonth.MatchTeam(club2.ManagerId, (int) club2.AverageRating, (int) fixture.awayScore));
  }

  internal void UpdateManagerOfTheSeasonScores()
  {
    foreach (KeyValuePair<int, float> keyValuePair in this.ManagerOfTheMonth.ManagerPerformance.ManagerScore)
      this.ManagerOfTheSeason.UpdateManagerScore(keyValuePair.Key, keyValuePair.Value);
  }

  internal void AwardManagerOfTheMonth()
  {
    List<int> topManagers = this.ManagerOfTheMonth.GetTopManagers(3);
    if (this.ManagerOfTheMonth.IsAwardValid && topManagers.Count == 3)
    {
      ManagerData managerData = Game.instance.ManagerController.ManagerDataList[topManagers[0]];
      short clubId = managerData.ClubId;
      if (!this.ClubIdList.Contains(clubId))
        clubId = managerData.GetLastClubFromLeague(this.LeagueDataID);
      Game.instance.sqLiteService.managerAwardTbl.AddMonthAward(Game.instance.g_season.SeasonID, AwardType.LeagueManagerMonth, Game.instance.CurrentDate.AddMonths(-1).Month, (CompetitionID) this.LeagueDataID, managerData.Id, clubId);
      if (this.IsUserLeague)
      {
        MessageManager.LeagueManagerMonth(this.LeagueDataID, topManagers, AwardType.LeagueManagerMonth);
        if (managerData.IsUser)
          ObjectivesController.Instance.UpdateClubObjectiveDynamically(ClubObjectiveSubType.ManagerOfMonth);
      }
    }
    this.ManagerOfTheMonth.Reset();
  }

  internal void AwardManagerOfTheSeason()
  {
    this.UpdateManagerOfTheSeasonScores();
    List<int> topManagers = this.ManagerOfTheSeason.GetTopManagers(3);
    if (topManagers.Count != 3)
      return;
    ManagerData managerData = Game.instance.ManagerController.ManagerDataList[topManagers[0]];
    short clubId = managerData.ClubId;
    if (!this.ClubIdList.Contains(clubId))
      clubId = managerData.GetLastClubFromLeague(this.LeagueDataID);
    Game.instance.sqLiteService.managerAwardTbl.AddMonthAward(Game.instance.g_season.SeasonID, AwardType.LeagueManagerYear, 0, (CompetitionID) this.LeagueDataID, managerData.Id, clubId);
    if (!this.IsUserLeague)
      return;
    MessageManager.LeagueManagerYear(this.LeagueDataID, topManagers);
    if (!managerData.IsUser)
      return;
    ObjectivesController.Instance.UpdateClubObjectiveDynamically(ClubObjectiveSubType.ManagerOfSeason);
  }

  internal PlayerForBestTeamList GetTeamOfTheYearAwards(string SeasonId)
  {
    return Game.instance.sqLiteService.bestTeamAwardTbl.SeasonAwards(SeasonId, (CompetitionID) this.LeagueDataID, eCompetitionType.League);
  }

  internal PlayerForBestTeamList GetTeamOfTheMonthAwards(string seasonId, int month)
  {
    return Game.instance.sqLiteService.bestTeamAwardTbl.MonthAwards(seasonId, month, this.LeagueDataID, eCompetitionType.League);
  }

  private void GeneratePredictedLeagueStandings()
  {
    this.PredictedStandings.Clear();
    foreach (short clubId in LeagueList.GetLeagueFromSeason(this.LeagueDataID).ClubIdList)
      this.PredictedStandings.Add(new ClubRating()
      {
        ClubId = clubId,
        Rating = Game.clubData(clubId).AverageRating
      });
    this.PredictedStandings = this.PredictedStandings.OrderByDescending<ClubRating, byte>((Func<ClubRating, byte>) (s => s.Rating)).ToList<ClubRating>();
  }

  internal int GetPredictedLeaguePosition(short clubId)
  {
    int predictedLeaguePosition = 0;
    for (int index = 0; index < this.PredictedStandings.Count; ++index)
    {
      if ((int) this.PredictedStandings[index].ClubId == (int) clubId)
        predictedLeaguePosition = index + 1;
    }
    return predictedLeaguePosition;
  }

  private int GetLeaguePosition(short clubId)
  {
    for (int index = 0; index < this.LeagueTable.LeagueTableItems.Count; ++index)
    {
      if ((int) this.LeagueTable.LeagueTableItems[index].ClubId == (int) clubId)
        return index;
    }
    return -1;
  }

  public List<int> GetClubAndNeighbourPositions(short clubId, int rowAmount)
  {
    List<int> neighbourPositions = new List<int>();
    int leaguePosition = this.GetLeaguePosition(clubId);
    int count = this.LeagueTable.LeagueTableItems.Count;
    int num1 = rowAmount / 2;
    if (leaguePosition != -1)
    {
      int num2 = Math.Max(0, leaguePosition - num1);
      int num3 = Math.Min(count - 1, leaguePosition + num1);
      int num4 = num3 - num2 + 1;
      int num5 = 2 * num1 + 1;
      if (num4 < num5)
      {
        if (num2 > 0)
          num2 = Math.Max(0, num2 - (num5 - num4));
        int num6 = num3 - num2 + 1;
        if (num6 < num5 && num3 < count - 1)
          num3 = Math.Min(count - 1, num3 + (num5 - num6));
      }
      for (int index = num2; index <= num3; ++index)
        neighbourPositions.Add(index);
    }
    return neighbourPositions;
  }

  internal List<short> AddValidTransferPartnerClubs(
    int minAverageRating,
    eLeagueDataId leagueId,
    short ignoreClubId = -1)
  {
    List<short> shortList = new List<short>();
    if (Game.instance.g_LeagueData[this.LeagueDataID].IsLeagueValidTransferPartner(leagueId))
    {
      foreach (short clubId in this.ClubIdList)
      {
        if ((int) clubId != (int) ignoreClubId && (int) Game.clubData(clubId).AverageRating >= minAverageRating)
          shortList.Add(clubId);
      }
    }
    return shortList;
  }

  public short ClubIdAtLeaguePosition(int pos) => this.LeagueTable.ClubIdAtLeaguePosition(pos);

  public LeagueTableItem LeagueTableItemForClubAtLeaguePosition(int pos)
  {
    return this.LeagueTable.ItemForClubAtLeaguePosition(pos);
  }

  public int LeaguePositionOfClub(short clubId) => this.LeagueTable.LeaguePositionOfClub(clubId);

  private MatchResult[] ClubForm(short clubId) => this.LeagueTable.ClubForm(clubId);

  public short PointsFromLast6Games(short clubId) => this.LeagueTable.PointsFromLast6Games(clubId);

  public float RecentPointsPerGame(short clubId) => this.LeagueTable.RecentPointsPerGame(clubId);

  public short GamesPld(short clubId) => this.LeagueTable.GamesPlayed(clubId);

  public void PostFixture(Fixture fixture)
  {
    this.LeagueTable.UpdateForFixture(fixture);
    this.UpdateManagerOfTheMonth(fixture);
  }

  public void InitLeagueTablesForNewSeason()
  {
    this.LeagueTable.InitLeagueTablesForNewSeason(this.ClubIdList);
  }

  public int PointsAwayFromRelegationPlace(int position)
  {
    LeagueData leagueData = LeagueData.GetLeagueData(this.LeagueDataID);
    int pos = (int) this.NumClubs - ((int) leagueData.NumPlayoffRelegated + (int) leagueData.NumRelegated) - 1;
    return this.LeagueTableItemForClubAtLeaguePosition(position).Points - this.LeagueTableItemForClubAtLeaguePosition(pos).Points;
  }

  public void RelegateClub(short promotedClubId, short relegatedClubId, eLeagueDataId leagueDataId)
  {
    List<short> clubIdList = this.ClubIdList;
    for (int index = 0; index < (int) this.NumClubs; ++index)
    {
      if ((int) clubIdList[index] == (int) promotedClubId)
      {
        this.LeagueTable.ItemForClub(promotedClubId).ClubId = relegatedClubId;
        Game.clubData(relegatedClubId).Relegated(leagueDataId);
        this.LeagueData.SwapClubIds(relegatedClubId, promotedClubId);
        break;
      }
    }
  }

  public void PromoteClub(
    short promotedClubId,
    short relegatedClubId,
    eLeagueDataId leagueAboveLeagueDataId)
  {
    List<short> clubIdList = this.ClubIdList;
    for (int index = 0; index < (int) this.NumClubs; ++index)
    {
      if ((int) clubIdList[index] == (int) relegatedClubId)
      {
        this.LeagueTable.ItemForClub(relegatedClubId).ClubId = promotedClubId;
        Game.clubData(promotedClubId).Promoted(leagueAboveLeagueDataId);
        this.LeagueData.SwapClubIds(promotedClubId, relegatedClubId);
        break;
      }
    }
  }

  public CurrentFormTable LeagueFormStats() => this.LeagueTable.CurrentFormTable();

  public struct ClubValue
  {
    public short ClubID;
    public int Value;
  }
}
