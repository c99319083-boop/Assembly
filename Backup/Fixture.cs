// Decompiled with JetBrains decompiler
// Type: Fixture
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
[Serializable]
public class Fixture
{
  private const int NoDbRecordId = -1;
  public const byte SuspensionMatchesTwoYellows = 1;
  public const byte SuspensionMatchesRedCard = 3;
  private Fixture.PreMatchPlan preMatchPlan = new Fixture.PreMatchPlan();

  public short[] TeamIDs { get; set; } = new short[2]
  {
    (short) -1,
    (short) -1
  };

  public FixtureClub[] fixtureClubs { get; set; }

  public DateTime Time { get; set; }

  public int FixtureDbRecordId { get; set; } = -1;

  public bool isPlayed { get; set; }

  public bool isTournament { get; set; }

  public bool isPlaceholder { get; set; }

  public int dateoffset { get; set; }

  public CountryAssociationID countryid { get; set; } = CountryAssociationID.NoAssociation;

  public eCompetitionType competitiontype { get; set; } = eCompetitionType.None;

  public bool finalCompetitionFixture { get; set; }

  public CompetitionID CompetitionID { get; set; }

  public int MatchType { get; set; }

  public bool InternationalFixturePlayedAndProcessed { get; set; }

  public bool IsInternationalMode => this.MatchType == 1;

  public bool IsClubMode => this.MatchType == 0;

  public bool IsCompetitiveFixture
  {
    get
    {
      return this.competitiontype != eCompetitionType.Friendly && this.competitiontype != eCompetitionType.InternationalFriendly && this.competitiontype != eCompetitionType.PreSeasonComp;
    }
  }

  public int Group { get; set; }

  public string StageName { get; set; } = "";

  public sbyte[] leg1Score { get; set; } = new sbyte[2]
  {
    (sbyte) -1,
    (sbyte) -1
  };

  public byte[] score { get; set; } = new byte[2];

  public sbyte[] penalty { get; set; } = new sbyte[2]
  {
    (sbyte) -1,
    (sbyte) -1
  };

  public int stadiumid { get; set; }

  public int attendance { get; set; }

  public List<Goal> goal { get; set; }

  public List<Assist> assist { get; set; }

  public List<FixtureEvent> yellow { get; set; }

  public List<FixtureEvent> red { get; set; }

  public List<Injury> injury { get; set; }

  public List<Sub> sub { get; set; }

  public int manofmatch { get; set; }

  public string CompetitionName
  {
    get => Helpers.GetCompetitionName(this.competitiontype, this.CompetitionID);
  }

  public string HomeClubName => this.GetHomeTeamName();

  public string AwayClubName => this.GetAwayTeamName();

  public CountryData Country => Game.instance.g_CountryData[(int) this.countryid];

  public Fixture()
  {
    this.leg1Score[0] = this.leg1Score[1] = (sbyte) -1;
    this.penalty[0] = this.penalty[1] = (sbyte) -1;
  }

  public void InitPreMatch()
  {
    this.CreateClubs();
    this.CreateEventLists();
  }

  public bool HomeTeamInitialised => this.HomeTeamID != (short) -1;

  public bool AwayTeamInitialised => this.AwayTeamID != (short) -1;

  public bool TeamsInitialised => this.HomeTeamInitialised && this.AwayTeamInitialised;

  public void SetHomeOrAwayTeamID(short teamID)
  {
    if (this.HomeTeamID == (short) -1)
    {
      this.SetHomeTeamID(teamID);
    }
    else
    {
      if (this.AwayTeamID != (short) -1)
        return;
      this.SetAwayTeamID(teamID);
    }
  }

  public string GetHomeTeamName() => this.GetTeamName(this.HomeTeamID);

  public string GetAwayTeamName() => this.GetTeamName(this.AwayTeamID);

  public string GetTeamName(short id)
  {
    if (id == (short) -1)
      return Translation.GetText("tba");
    return this.IsInternationalMode ? Game.instance.g_CountryData[(int) id].Name : Club.GetName(id);
  }

  public bool IsUserTeamInvolved => this.GetUserTeamIndex() > -1;

  public int GetUserTeamIndex()
  {
    return !this.IsClubMode ? Array.IndexOf<short>(this.TeamIDs, (short) Game.instance.CurrentManagedAssociationId) : Array.IndexOf<short>(this.TeamIDs, Game.GetCurrentUserClubID());
  }

  internal void CreateEventLists()
  {
    this.injury = new List<Injury>();
    this.red = new List<FixtureEvent>();
    this.yellow = new List<FixtureEvent>();
    this.sub = new List<Sub>();
    this.assist = new List<Assist>();
    this.goal = new List<Goal>();
  }

  internal void CreateClubs()
  {
    this.fixtureClubs = new FixtureClub[2];
    this.fixtureClubs[0] = new FixtureClub();
    this.fixtureClubs[1] = new FixtureClub();
    this.fixtureClubs[0].clubId = this.HomeTeamID;
    this.fixtureClubs[1].clubId = this.AwayTeamID;
  }

  public Fixture(Fixture fixture)
  {
    this.dateoffset = fixture.dateoffset;
    this.competitiontype = fixture.competitiontype;
    this.CompetitionID = fixture.CompetitionID;
    this.leg1Score = fixture.leg1Score;
    this.TeamIDs = fixture.TeamIDs;
    this.stadiumid = fixture.stadiumid;
    this.attendance = fixture.attendance;
    this.goal = new List<Goal>((IEnumerable<Goal>) fixture.goal);
    this.assist = new List<Assist>((IEnumerable<Assist>) fixture.assist);
    this.yellow = new List<FixtureEvent>((IEnumerable<FixtureEvent>) fixture.yellow);
    this.red = new List<FixtureEvent>((IEnumerable<FixtureEvent>) fixture.red);
    this.injury = new List<Injury>((IEnumerable<Injury>) fixture.injury);
    this.sub = new List<Sub>((IEnumerable<Sub>) fixture.sub);
    this.manofmatch = fixture.manofmatch;
    this.TeamIDs = fixture.TeamIDs;
  }

  public static bool operator ==(Fixture f1, Fixture f2)
  {
    return (object) f1 == null ? (object) f2 == null : f1.Equals((object) f2);
  }

  public static bool operator !=(Fixture f1, Fixture f2) => !(f1 == f2);

  public override bool Equals(object obj)
  {
    if (obj == null || !this.GetType().Equals(obj.GetType()))
      return false;
    Fixture fixture = (Fixture) obj;
    return fixture.Time == this.Time && (int) fixture.HomeTeamID == (int) this.HomeTeamID && (int) fixture.AwayTeamID == (int) this.AwayTeamID;
  }

  public CountryAssociationID InternationalOpponentId(CountryAssociationID managedClubId)
  {
    return (CountryAssociationID) this.OpponentId((short) managedClubId);
  }

  public short OpponentId(short managedClubId)
  {
    short num = 0;
    if ((int) this.HomeTeamID == (int) managedClubId)
      num = this.AwayTeamID;
    else if ((int) this.AwayTeamID == (int) managedClubId)
      num = this.HomeTeamID;
    return num;
  }

  public string FixtureLocation(short managedClubId)
  {
    if ((int) this.HomeTeamID == (int) managedClubId)
      return Translation.GetText("next-fixture-home");
    return (int) this.AwayTeamID == (int) managedClubId ? Translation.GetText("next-fixture-away") : "";
  }

  public override int GetHashCode()
  {
    short num = this.HomeTeamID;
    int hashCode1 = num.GetHashCode();
    num = this.AwayTeamID;
    int hashCode2 = num.GetHashCode();
    return hashCode1 ^ hashCode2 ^ this.Time.GetHashCode();
  }

  public int goalsForPlayer(int playerID)
  {
    int num = 0;
    for (int index = 0; index < this.goal.Count; ++index)
    {
      if (this.goal[index].playerid == playerID)
        ++num;
    }
    return num;
  }

  public Fixture.FixtureResult GetFixtureResultForTeam(short teamID)
  {
    Fixture.FixtureResult fixtureResultForTeam = Fixture.FixtureResult.Lose;
    if ((int) this.AwayTeamID != (int) teamID && (int) this.HomeTeamID != (int) teamID)
      DebugSM.LogError($"Wrong teamID detected for  {this.GetTeamName(teamID)}. It's not applicable to fixture:  {this.GetHomeTeamName()} v {this.GetAwayTeamName()}");
    if ((int) this.homeActualScore > (int) this.awayActualScore)
      fixtureResultForTeam = (int) teamID == (int) this.HomeTeamID ? Fixture.FixtureResult.Win : Fixture.FixtureResult.Lose;
    else if ((int) this.homeActualScore < (int) this.awayActualScore)
      fixtureResultForTeam = (int) teamID == (int) this.AwayTeamID ? Fixture.FixtureResult.Win : Fixture.FixtureResult.Lose;
    else if ((int) this.homeActualScore == (int) this.awayActualScore)
      fixtureResultForTeam = Fixture.FixtureResult.Draw;
    return fixtureResultForTeam;
  }

  public Fixture.FixtureResult GetFixtureResult()
  {
    Fixture.FixtureResult fixtureResult = Fixture.FixtureResult.Draw;
    if ((int) this.homeActualScore > (int) this.awayActualScore)
      fixtureResult = Fixture.FixtureResult.HomeWin;
    else if ((int) this.homeActualScore < (int) this.awayActualScore)
      fixtureResult = Fixture.FixtureResult.AwayWin;
    else if ((int) this.homeActualScore == (int) this.awayActualScore)
      fixtureResult = Fixture.FixtureResult.Draw;
    return fixtureResult;
  }

  public int GetGoalsForClub(short teamID)
  {
    if ((int) this.AwayTeamID != (int) teamID && (int) this.HomeTeamID != (int) teamID)
      DebugSM.LogError("ClubID not applicable to fixture");
    return (int) teamID != (int) this.HomeTeamID ? (int) this.awayScore : (int) this.homeScore;
  }

  public int GetGoalDifferenceForClub(short clubID)
  {
    if ((int) this.AwayTeamID != (int) clubID && (int) this.HomeTeamID != (int) clubID)
      DebugSM.LogError("ClubID not applicable to fixture");
    return (int) clubID != (int) this.HomeTeamID ? (int) this.awayScore - (int) this.homeScore : (int) this.homeScore - (int) this.awayScore;
  }

  public void addAssist(int _playerId, int _time, int _type)
  {
    List<Assist> assist1 = this.assist;
    Assist assist2 = new Assist();
    assist2.playerid = _playerId;
    assist2.time = _time;
    assist2.type = _type;
    assist1.Add(assist2);
  }

  public int addGoal(int _PlayerId, int _Time, int _Type)
  {
    List<Goal> goal1 = this.goal;
    Goal goal2 = new Goal();
    goal2.playerid = _PlayerId;
    goal2.time = _Time;
    goal2.type = _Type;
    goal1.Add(goal2);
    return this.goal.Count - 1;
  }

  public void addInjury(int _playerId, int _time, int _length, int _type)
  {
    List<Injury> injury1 = this.injury;
    Injury injury2 = new Injury();
    injury2.playerid = _playerId;
    injury2.time = _time;
    injury2.length = _length;
    injury2.type = _type;
    injury1.Add(injury2);
  }

  public void addSub(int _playerOffId, int _playerOnId, int _time)
  {
    this.sub.Add(new Sub()
    {
      playeroffid = _playerOffId,
      playeronid = _playerOnId,
      time = _time
    });
  }

  public void addYellow(int _playerId, int _time)
  {
    this.yellow.Add(new FixtureEvent()
    {
      playerid = _playerId,
      time = _time
    });
  }

  public int countYellowForPlayer(int _playerId)
  {
    int num = 0;
    foreach (FixtureEvent fixtureEvent in this.yellow)
    {
      if (fixtureEvent.playerid == _playerId)
        ++num;
    }
    return num;
  }

  public void addRed(int _playerId, int _time)
  {
    if (this.countYellowForPlayer(_playerId) == 2)
    {
      foreach (FixtureEvent fixtureEvent in this.yellow)
      {
        if (fixtureEvent.playerid == _playerId && fixtureEvent.time > _time)
          _time = fixtureEvent.time;
      }
    }
    this.red.Add(new FixtureEvent()
    {
      playerid = _playerId,
      time = _time
    });
  }

  public bool IsPlayed => this.isPlayed;

  public bool IsForSpecificTeam(short teamID)
  {
    return (int) this.HomeTeamID == (int) teamID || (int) this.AwayTeamID == (int) teamID;
  }

  public static byte GetFavouritesValue(short clubid)
  {
    Club club = Game.clubData(clubid);
    int predictedLeaguePosition = club.PredictedLeaguePosition;
    int leaguePosition = LeagueList.GetLeaguePosition(clubid);
    byte averageRating = club.AverageRating;
    int num1 = (int) LeagueList.GetLeagueFromSeason(club.LeagueID).PointsFromLast6Games(clubid);
    byte num2 = 0;
    byte num3 = 0;
    byte playedCurrentClub = Game.instance.ManagedClubProfile.GetGamesPlayedCurrentClub();
    if (!Game.instance.g_LeagueData.ContainsKey(club.LeagueID))
      return 0;
    int numClubs = (int) Game.instance.g_LeagueData[club.LeagueID].NumClubs;
    for (int index = 0; index < numClubs; ++index)
    {
      if (index == predictedLeaguePosition)
        num2 = (byte) (numClubs - predictedLeaguePosition);
      if (index == leaguePosition && playedCurrentClub > (byte) 9)
        num3 = predictedLeaguePosition <= leaguePosition ? (byte) (-leaguePosition + predictedLeaguePosition) : (byte) (predictedLeaguePosition - leaguePosition);
    }
    return (byte) ((uint) ((int) num3 + (int) averageRating + num1) + (uint) num2);
  }

  public bool IsForClub(int clubid)
  {
    return (int) this.TeamIDs[0] == clubid || (int) this.TeamIDs[1] == clubid;
  }

  public static bool IsBigMatch(Fixture fixture)
  {
    bool flag = false;
    if (fixture.competitiontype == eCompetitionType.Cup)
    {
      if (fixture.countryid != CountryAssociationID.USA)
      {
        if (Game.instance.g_season.GetCupFromID(fixture.CompetitionID).InCup.Count <= 8)
          flag = true;
      }
      else
        flag = true;
    }
    else if (fixture.competitiontype == eCompetitionType.Continental)
    {
      Competition gCompetition = Game.instance.g_competitions[fixture.CompetitionID];
      Cup cup = gCompetition.Cup;
      if (gCompetition.Stage == CompetitionStage.CupStage && cup.InCup.Count <= 8)
        flag = true;
    }
    else if (fixture.competitiontype == eCompetitionType.League)
    {
      ChosenLeague leagueFromSeason = LeagueList.GetLeagueFromSeason((eLeagueDataId) fixture.CompetitionID);
      LeagueTableItem leagueTableItem1 = leagueFromSeason.LeagueTable.ItemForClub(fixture.HomeTeamID);
      LeagueTableItem leagueTableItem2 = leagueFromSeason.LeagueTable.ItemForClub(fixture.AwayTeamID);
      if ((leagueTableItem1.GamesPld >= (byte) 15 || leagueTableItem2.GamesPld >= (byte) 15) && Math.Abs(leagueTableItem1.Points - leagueTableItem2.Points) <= 5)
        flag = true;
    }
    if (Club.AreRivals(fixture.HomeTeamID, fixture.AwayTeamID))
      flag = true;
    return flag;
  }

  public void UpdateClubStats(
    int _HorA,
    byte _Posession,
    byte _ShotsOnGoal,
    byte _ShotsOnTarget,
    byte _Corners)
  {
    this.fixtureClubs[_HorA].UpdateStats(_Posession, _ShotsOnGoal, _ShotsOnTarget, _Corners);
  }

  public void SetPosession(byte _Home, byte _Away)
  {
    this.fixtureClubs[0].possession = _Home;
    this.fixtureClubs[1].possession = _Away;
  }

  public void SetHomeTeamID(short teamID) => this.TeamIDs[0] = teamID;

  public void SetAwayTeamID(short teamID) => this.TeamIDs[1] = teamID;

  public void SetTeams(short homeTeamID, short awayTeamID)
  {
    this.SetHomeTeamID(homeTeamID);
    this.SetAwayTeamID(awayTeamID);
  }

  public void SetTeamsAndStadium(short homeTeamID, short awayTeamID)
  {
    this.SetTeams(homeTeamID, awayTeamID);
    Game.instance.g_season.Schedule.UpdateUnplayedFixtureDateForManagedClub(this);
    if (!this.IsClubMode)
      return;
    this.SetStadiumToHomeTeamGround();
  }

  private void SetStadiumToHomeTeamGround()
  {
    if (this.competitiontype == eCompetitionType.PreSeasonComp)
      return;
    this.stadiumid = Club.GetStadiumDataID(this.HomeTeamID);
  }

  public void setPenalties(sbyte _home, sbyte _away)
  {
    this.penalty[0] = _home;
    this.penalty[1] = _away;
  }

  public void setleg1Score(sbyte _home, sbyte _away)
  {
    this.leg1Score[0] = _home;
    this.leg1Score[1] = _away;
  }

  public byte homeScore => this.score[0];

  public byte awayScore => this.score[1];

  public void Score(int _Which, byte _Score) => this.score[_Which] = _Score;

  public void HomeScore(byte _x) => this.score[0] = _x;

  public void AwayScore(byte _x) => this.score[1] = _x;

  public byte homePosession => this.fixtureClubs[0].possession;

  public byte awayPosession => this.fixtureClubs[1].possession;

  public byte homeShotsOnTarget => this.fixtureClubs[0].shotsontarget;

  public byte awayShotsOnTarget => this.fixtureClubs[1].shotsontarget;

  public bool HadPenalties => this.homePenalties > (short) 0 || this.awayPenalties > (short) 0;

  public short homePenalties => (short) this.penalty[0];

  public short awayPenalties => (short) this.penalty[1];

  public void HomeClubId(short _Id)
  {
    this.TeamIDs[0] = _Id;
    this.homeClubData = Game.clubData(_Id);
  }

  public void AwayClubId(short _Id)
  {
    this.TeamIDs[1] = _Id;
    this.awayClubData = Game.clubData(_Id);
  }

  public short TeamID(int index) => this.TeamIDs[index];

  public short HomeTeamID => this.TeamIDs[0];

  public short AwayTeamID => this.TeamIDs[1];

  private Club homeClubData { get; set; }

  private Club awayClubData { get; set; }

  public CountryAssociationID InternationalHomeTeamID => (CountryAssociationID) this.TeamIDs[0];

  public CountryAssociationID InternationalAwayTeamID => (CountryAssociationID) this.TeamIDs[1];

  public byte homeFormationId => this.fixtureClubs[0].formationId;

  public byte awayFormationId => this.fixtureClubs[1].formationId;

  public void FormationId(int _Which, byte _formationId)
  {
    this.fixtureClubs[_Which].formationId = _formationId;
  }

  public sbyte homePenalty => this.penalty[0];

  public sbyte awayPenalty => this.penalty[1];

  public byte homeActualScore
  {
    get => (byte) ((uint) this.homeScore + (uint) Math.Max(this.homePenalty, (sbyte) 0));
  }

  public byte awayActualScore
  {
    get => (byte) ((uint) this.awayScore + (uint) Math.Max(this.awayPenalty, (sbyte) 0));
  }

  public FixturePlayer[] tm1 => this.fixtureClubs[0].playerFixtureData;

  public FixturePlayer[] tm2 => this.fixtureClubs[1].playerFixtureData;

  public void AddToSql()
  {
    if (this.fixtureClubs == null)
      return;
    Game.instance.sqLiteService.AddFixtureToSql(this);
    this.ClearSQL();
  }

  public void RestoreClubsFromSql()
  {
    if (!this.IsPlayed || this.FixtureDbRecordId == -1 || this.fixtureClubs != null)
      return;
    List<FixtureClubRec> list1 = Game.instance.sqLiteService.fixtureTableManager.fixtureClubTbl.GetClubRecsForFixture(this.FixtureDbRecordId).ToList<FixtureClubRec>();
    List<FixtureClubStatsRec> list2 = Game.instance.sqLiteService.fixtureTableManager.fixtureClubStatsTbl.GetClubStatsRecsForFixture(this.FixtureDbRecordId).ToList<FixtureClubStatsRec>();
    this.CreateClubs();
    for (int index = 0; index < 2; ++index)
    {
      if ((int) list1[index].ClubId == (int) this.HomeTeamID)
        this.fixtureClubs[0].RestoreFromSQL(this.FixtureDbRecordId, list1[index], list2[index]);
      else
        this.fixtureClubs[1].RestoreFromSQL(this.FixtureDbRecordId, list1[index], list2[index]);
    }
  }

  public bool RestoreFromSQL()
  {
    bool flag = true;
    if (this.IsPlayed)
    {
      if (this.FixtureDbRecordId != -1)
      {
        try
        {
          this.RestoreClubsFromSql();
          if (this.goal == null)
          {
            this.CreateEventLists();
            Game.instance.sqLiteService.RestoreFixtureEvents(this);
          }
        }
        catch (Exception ex)
        {
          DebugSM.LogError("SQLite doesn't contain match data");
          flag = false;
        }
      }
    }
    return flag;
  }

  public void PersistSQL()
  {
    if (this.FixtureDbRecordId != -1)
    {
      this.ClearSQL();
    }
    else
    {
      if (this.FixtureDbRecordId != -1 || !this.IsPlayed)
        return;
      this.AddToSql();
    }
  }

  public void ClearSQL()
  {
    int currentManagedClubId = (int) Game.instance.CurrentManagedClubId;
    if (!this.IsPlayed || this.FixtureDbRecordId == -1 || this.fixtureClubs == null || (int) this.fixtureClubs[0].clubId == currentManagedClubId || (int) this.fixtureClubs[1].clubId == currentManagedClubId)
      return;
    this.fixtureClubs = (FixtureClub[]) null;
    this.goal = (List<Goal>) null;
    this.assist = (List<Assist>) null;
    this.yellow = (List<FixtureEvent>) null;
    this.red = (List<FixtureEvent>) null;
    this.injury = (List<Injury>) null;
    this.sub = (List<Sub>) null;
  }

  public void DebugForceResult()
  {
    int num = !this.IsInternationalMode ? (int) Game.instance.CurrentManagedClubId : (int) Game.instance.CurrentManagedAssociationId;
    if ((int) this.HomeTeamID != num && (int) this.AwayTeamID != num)
      return;
    int index1 = (int) this.HomeTeamID == num ? 0 : 1;
    int index2 = index1 == 0 ? 1 : 0;
    switch (Game.debugForceResults)
    {
      case Game.DebugForceResults.WIN:
        this.score[index1] = (byte) 5;
        this.score[index2] = (byte) 0;
        break;
      case Game.DebugForceResults.LOSE:
        this.score[index1] = (byte) 0;
        this.score[index2] = (byte) 5;
        break;
      case Game.DebugForceResults.DRAW:
        this.score[index1] = (byte) 5;
        this.score[index2] = (byte) 5;
        break;
    }
  }

  private bool WasPlayerSentOff(int playerId)
  {
    bool flag = false;
    foreach (FixtureEvent fixtureEvent in this.red)
    {
      if (fixtureEvent.playerid == playerId)
      {
        flag = true;
        break;
      }
    }
    return flag;
  }

  public bool IsHomeAggregateScoreSecondLegWinner()
  {
    Fixture2LegHelper fixture2LegHelper = new Fixture2LegHelper(this);
    int num1 = fixture2LegHelper.homeInLeg1OverallAggregate();
    int num2 = fixture2LegHelper.awayInLeg1OverallAggregate();
    return (num1 <= num2 ? (num2 <= num1 ? (this.homePenalties > (short) 0 || this.awayPenalties > (short) 0 ? ((int) this.homePenalties <= (int) this.awayPenalties ? (int) this.HomeTeamID : (int) this.AwayTeamID) : ((int) this.HomeTeamID != (int) Game.instance.CurrentManagedClubId ? ((int) this.AwayTeamID != (int) Game.instance.CurrentManagedClubId ? (int) this.HomeTeamID : (int) this.HomeTeamID) : (int) this.AwayTeamID)) : (int) this.AwayTeamID) : (int) this.HomeTeamID) != (int) this.HomeTeamID;
  }

  private bool WasPlayerInjured(int playerId) => false;

  public FixtureHelper GetFixtureHelper() => FixtureHelperFactory.GetFixtureHelper(this);

  public int GetMatchRatingDiffFromManagedClub()
  {
    if (!this.IsForSpecificTeam(Game.instance.CurrentManagedClubId))
      return 0;
    int num1 = Game.clubData(this.HomeTeamID).Top15AverageDisplayRating();
    int num2 = Game.clubData(this.AwayTeamID).Top15AverageDisplayRating();
    return (int) this.HomeTeamID != (int) Game.instance.CurrentManagedClubId ? num2 - num1 : num1 - num2;
  }

  internal Fixture(
    DateTime genericFixtureDate,
    CountryAssociationID associationID,
    eLeagueDataId leagueID,
    short homeClubID,
    short awayClubID)
  {
    this.countryid = associationID;
    this.CompetitionID = (CompetitionID) leagueID;
    this.competitiontype = eCompetitionType.League;
    this.Time = Schedule.GetFutureYearDate(genericFixtureDate, Game.instance.CurrentDate);
    this.Time = this.Time.AddHours((double) Schedule.GetKickOffTimeForDay(this.Time.DayOfWeek));
    this.SetTeamsAndStadium(homeClubID, awayClubID);
  }

  public bool IsBetween(short homeTeamID, short awayTeamID)
  {
    return (int) this.HomeTeamID == (int) homeTeamID && (int) this.AwayTeamID == (int) awayTeamID;
  }

  public int GetManagedClubGoalsForPosition(BasicPosition playerPosition)
  {
    int goalsForPosition = 0;
    foreach (Goal goal in this.goal)
    {
      if (Game.CurrentUserClubData.squad.GetPlayerById(goal.playerid) != null && Game.playerData(goal.playerid).BasicPosition == playerPosition)
        ++goalsForPosition;
    }
    return goalsForPosition;
  }

  public Fixture.FixtureResult GetManagedClubResult()
  {
    return this.GetFixtureResultForTeam(Game.instance.GetUserTeamId(this));
  }

  public int GetManagedClubGoals() => this.GetGoalsForClub(Game.instance.GetUserTeamId(this));

  public int GetOppositionClubGoals()
  {
    return this.GetGoalsForClub((int) this.HomeTeamID != (int) Game.instance.GetUserTeamId(this) ? this.HomeTeamID : this.AwayTeamID);
  }

  public int GetManagedClubSubs()
  {
    int managedClubSubs = 0;
    foreach (Sub sub in this.sub)
    {
      if (Game.CurrentUserClubData.squad.GetPlayerById(sub.playeronid) != null)
        ++managedClubSubs;
    }
    return managedClubSubs;
  }

  public byte GetManagedClubShots()
  {
    return this.fixtureClubs[(int) this.HomeTeamID == (int) Game.instance.GetUserTeamId(this) ? 0 : 1].shotsongoal;
  }

  public byte GetManagedClubPossession()
  {
    return this.fixtureClubs[(int) this.HomeTeamID == (int) Game.instance.GetUserTeamId(this) ? 0 : 1].possession;
  }

  public void PostMatch(DateTime fixtureTime)
  {
    if (this.IsClubMode)
      this.PostMatchClub(fixtureTime);
    else
      this.PostMatchInternational();
  }

  public void PostMatchClub(DateTime fixtureTime)
  {
    short currentManagedClubId = Game.instance.CurrentManagedClubId;
    if (!this.IsPlayed && ((int) this.HomeTeamID == (int) currentManagedClubId || (int) this.AwayTeamID == (int) currentManagedClubId))
    {
      Game.instance.CurrentManagedClub.FirstGameNotifications();
      this.ScheduleLeagueGameNotification();
      this.SetPosession((byte) 50, (byte) 50);
      int _Which = (int) this.HomeTeamID == (int) Game.instance.CurrentManagedClubId ? 0 : 1;
      this.Score(_Which, (byte) 5);
      this.Score(1 - _Which, (byte) 0);
    }
    bool flag = false;
    switch (this.competitiontype)
    {
      case eCompetitionType.League:
        if (this.countryid != CountryAssociationID.USA || !MLSPlayoffs.Instance.isMLSPlayoffsActive)
        {
          this.CancelMatchFirstNotification();
          Game.instance.g_ClubData[(int) this.HomeTeamID].PostFixtureManagerCheck(this.score[0], this.score[1], this.AwayTeamID);
          Game.instance.g_ClubData[(int) this.AwayTeamID].PostFixtureManagerCheck(this.score[1], this.score[0], this.HomeTeamID);
          break;
        }
        break;
      case eCompetitionType.Friendly:
        flag = true;
        break;
    }
    int managedClubIndex = -1;
    if ((int) this.HomeTeamID == (int) currentManagedClubId)
      managedClubIndex = 0;
    else if ((int) this.AwayTeamID == (int) currentManagedClubId)
      managedClubIndex = 1;
    PlayerSquad playerSquad = (PlayerSquad) null;
    CountryAssociationID associationId = Game.CurrentUserClubData.AssociationId;
    if (managedClubIndex != -1)
    {
      playerSquad = Game.CurrentUserClubData.squad;
      if (fixtureTime >= Game.instance.CurrentManagedClub.LatestFixturePlayedDate)
        Game.instance.CurrentManagedClub.LatestFixturePlayedDate = fixtureTime;
    }
    if ((int) currentManagedClubId == (int) this.HomeTeamID || (int) currentManagedClubId == (int) this.AwayTeamID)
      this.ProcessManagedClubUnfitPlayers();
    this.ProcessInjuries(fixtureTime, associationId, managedClubIndex, currentManagedClubId, playerSquad);
    this.ReduceMatchBans();
    if (!flag)
      this.ProcessSuspensions(fixtureTime, managedClubIndex, currentManagedClubId, playerSquad);
    if (managedClubIndex != -1 && (Game.instance.CurrentDate - fixtureTime).Minutes < 180)
      Economy.ApplyPostMatchFinances((int) this.HomeTeamID == (int) currentManagedClubId, this.attendance, this.competitiontype);
    if (this.StageName != "Qualifier")
      PlayerClubCareerStatsManager.GetInstance().RecordAllPlayerStats(this);
    this.isPlayed = true;
    if (this.IsForSpecificTeam(Game.instance.CurrentManagedClubId))
    {
      Game.instance.CurrentManagedClub.PostMatch(this);
      ++App.instance.NumGamesPlayedThisSave;
    }
    Game.instance.g_ClubData[(int) this.HomeTeamID].PostFixture(this.score[0], this.score[1]);
    Game.instance.g_ClubData[(int) this.AwayTeamID].PostFixture(this.score[1], this.score[0]);
    switch (this.competitiontype)
    {
      case eCompetitionType.League:
        this.homeClubData.ActiveChosenLeague().PostFixture(this);
        break;
      case eCompetitionType.Cup:
        Cup.PostFixture(this, fixtureTime);
        break;
      case eCompetitionType.Continental:
        Competition.PostFixture(this);
        break;
      case eCompetitionType.PromotionPlayoff:
        this.PromotionPlayOffPostFixture();
        break;
      case eCompetitionType.RelegationPlayoff:
        this.RelegationPlayOffPostFixture();
        break;
      case eCompetitionType.PreSeasonComp:
        PreSeason.preSeasonSelectedEvent?.UpdateTableWithMatchResult(this);
        break;
    }
  }

  private void CancelMatchFirstNotification()
  {
    if ((int) this.HomeTeamID != (int) Game.instance.CurrentManagedClubId && (int) this.AwayTeamID != (int) Game.instance.CurrentManagedClubId || Game.CurrentUserClubData.NumberOfGamesPlayedThisSeason != (short) 4)
      return;
    NotificationController.Instance.CancelNotificationByType(202);
  }

  private void ScheduleLeagueGameNotification()
  {
    NextFixtureInfo nextFixtureForTeam = FixtureListHelpers.GetNextFixtureForTeam(Game.instance.CurrentManagedClubId);
    if (nextFixtureForTeam == null || nextFixtureForTeam.fixture.competitiontype != eCompetitionType.League)
      return;
    NotificationController.Instance.ScheduleNotification(NotificationController.NotificationTime.TwelveHours, "Soccer Manager 2026", Translation.SingularReplace("push-notification-season-start", (int) this.HomeTeamID == (int) Game.GetCurrentUserClubID() ? Club.GetName(this.AwayTeamID) : Club.GetName(this.HomeTeamID)), 202);
  }

  private void ProcessManagedClubUnfitPlayers()
  {
    FixturePlayer[] fixturePlayerArray = (int) this.HomeTeamID == (int) Game.instance.CurrentManagedClubId ? this.tm1 : this.tm2;
    List<int> unfitPlayers = new List<int>();
    PlayerSquad squad = Game.clubData(Game.instance.CurrentManagedClubId).squad;
    foreach (FixturePlayer fixturePlayer in fixturePlayerArray)
    {
      if (Game.playerData(fixturePlayer.Id).Fitness < (byte) 65)
        unfitPlayers.Add(fixturePlayer.Id);
    }
    if (unfitPlayers.Count <= 0)
      return;
    unfitPlayers.Add(squad.AllPlayersData[0].Id);
    unfitPlayers.Add(squad.AllPlayersData[2].Id);
    MessageManager.PlayersLowFitness(unfitPlayers);
  }

  private void ProcessInjuries(
    DateTime fixtureTime,
    CountryAssociationID managedClubCountry,
    int managedClubIndex,
    short managedClubId,
    PlayerSquad userPlayerSquad)
  {
    for (int index = 0; index < this.injury.Count; ++index)
    {
      int playerid = this.injury[index].playerid;
      PlayerData playerData = Game.playerData(playerid);
      if (playerData.AssociationID == managedClubCountry)
      {
        DateTime endDate = fixtureTime.AddDays((double) this.injury[index].length);
        Game.instance.g_injuredPlayers.AddPlayerInjury(playerid, fixtureTime, endDate, this.injury[index].type);
        if (managedClubIndex != -1 && userPlayerSquad.Players.Contains(playerData) && (Game.instance.CurrentDate - fixtureTime).Minutes < 180)
        {
          MessageManager.PlayerInjuredFromLastMatch(playerid, this.injury[index], (int) this.HomeTeamID == (int) managedClubId ? this.AwayTeamID : this.HomeTeamID);
          if (this.injury[index].length > 60)
            MessageManager.PlayerLongTermInjured(playerid, this.injury[index].length, this.injury[index].type);
          playerData.ReduceFitnessForInjury(this.injury[index].length);
        }
      }
    }
  }

  private void RelegationPlayOffPostFixture()
  {
    if (Game.instance.g_season.Schedule.GetRelegationPlayoffUnplayedFixtures((eLeagueDataId) this.CompetitionID).Count != 0)
      return;
    LeagueData leagueData = Game.instance.g_LeagueData[(eLeagueDataId) this.CompetitionID];
    List<string> seasonIdsForDate = leagueData.Association.GetAllSeasonIDsForDate(Game.instance.CurrentDate);
    Season.CreateOrGetSeasonLog(leagueData.AssociationID, seasonIdsForDate[seasonIdsForDate.Count - 1]).Leagues[(int) leagueData.Division - 1].RelegatedClubIds[(int) leagueData.NumRelegated - 1] = ChosenLeague.GetRelegationPlayoffAggLoser(this);
  }

  private void PromotionPlayOffPostFixture()
  {
    if (this.countryid == CountryAssociationID.USA)
    {
      MLSPlayoffs.Instance.PostFixture(this);
    }
    else
    {
      List<Fixture> unplayedFixtures = Game.instance.g_season.Schedule.GetAllPromotionPlayoffUnplayedFixtures((eLeagueDataId) this.CompetitionID);
      if (unplayedFixtures.Count > 2)
      {
        foreach (Fixture fixture in unplayedFixtures)
        {
          if ((int) fixture.AwayTeamID == (int) this.HomeTeamID && (int) fixture.HomeTeamID == (int) this.AwayTeamID)
          {
            fixture.setleg1Score((sbyte) this.homeScore, (sbyte) this.awayScore);
            break;
          }
        }
      }
      if (unplayedFixtures.Count == 2)
        unplayedFixtures.RemoveAt(1);
      if (unplayedFixtures.Count == 1)
      {
        short playoffAggWinner = ChosenLeague.GetPromotionPlayoffAggWinner(this);
        if (unplayedFixtures[0].HomeTeamID == (short) -1)
        {
          unplayedFixtures[0].HomeClubId(playoffAggWinner);
          unplayedFixtures[0].stadiumid = Club.GetStadiumDataID(playoffAggWinner);
        }
        else
          unplayedFixtures[0].AwayClubId(playoffAggWinner);
      }
      else
      {
        if (unplayedFixtures.Count != 0)
          return;
        short num = (int) this.homeScore + (int) this.homePenalties <= (int) this.awayScore + (int) this.awayPenalties ? ((int) this.homeScore + (int) this.homePenalties >= (int) this.awayScore + (int) this.awayPenalties ? this.HomeTeamID : this.AwayTeamID) : this.HomeTeamID;
        LeagueData leagueData = Game.instance.g_LeagueData[(eLeagueDataId) this.CompetitionID];
        List<string> seasonIdsForDate = leagueData.Association.GetAllSeasonIDsForDate(Game.instance.CurrentDate);
        string seasonId = seasonIdsForDate[seasonIdsForDate.Count - 1];
        SeasonLog orGetSeasonLog = Season.CreateOrGetSeasonLog(leagueData.AssociationID, seasonId);
        int index = (int) leagueData.NumPromoted - 1;
        if (CountryAssociationID.USA == leagueData.AssociationID)
          return;
        orGetSeasonLog.Leagues[(int) leagueData.Division - 1].PromotedClubIds[index] = num;
      }
    }
  }

  private void ReduceMatchBans()
  {
    Dictionary<int, int> matchBanDict = (Dictionary<int, int>) null;
    if (this.competitiontype == eCompetitionType.Continental)
    {
      matchBanDict = Game.instance.g_competitions[this.CompetitionID].MatchBan;
    }
    else
    {
      switch (this.competitiontype)
      {
        case eCompetitionType.Friendly:
        case eCompetitionType.PreSeasonComp:
          break;
        default:
          Association association;
          if (Game.instance.g_association.TryGetValue(this.countryid, out association))
          {
            matchBanDict = association.MatchBan;
            break;
          }
          break;
      }
    }
    if (matchBanDict == null)
      return;
    for (int index = 0; index < 2; ++index)
      this.ReduceMatchBan(matchBanDict, Game.clubData(this.TeamIDs[index]).squad);
  }

  private void ReduceMatchBan(Dictionary<int, int> matchBanDict, PlayerSquad players)
  {
    for (int key = 0; key < players.Count; ++key)
    {
      PlayerData player = players[key];
      if (matchBanDict.ContainsKey(player.Id))
      {
        if (matchBanDict[player.Id] > 1)
          matchBanDict[player.Id]--;
        else
          matchBanDict.Remove(player.Id);
      }
    }
  }

  private void ProcessSuspensions(
    DateTime fixtureTime,
    int managedClubIndex,
    short managedClubId,
    PlayerSquad playerSquad)
  {
    for (int index1 = 0; index1 < this.red.Count; ++index1)
    {
      int playerid = this.red[index1].playerid;
      byte banLength = 3;
      int num = 0;
      for (int index2 = 0; index2 < this.yellow.Count; ++index2)
      {
        if (this.yellow[index2].playerid == playerid && ++num >= 2)
        {
          banLength = (byte) 1;
          break;
        }
      }
      if (this.competitiontype == eCompetitionType.Continental)
        Game.instance.g_competitions[this.CompetitionID].MatchBan[playerid] = (int) banLength;
      else if (this.competitiontype != eCompetitionType.PreSeasonComp)
        Game.instance.g_association[this.countryid].MatchBan[playerid] = (int) banLength;
      if (managedClubIndex != -1)
      {
        PlayerData playerData = Game.playerData(playerid);
        if (playerSquad.Players.Contains(playerData) && (Game.instance.CurrentDate - fixtureTime).Minutes < 180)
        {
          short oppClubID = (int) this.HomeTeamID == (int) managedClubId ? this.AwayTeamID : this.HomeTeamID;
          MessageManager.PlayerBannedFromLastMatch(playerid, (int) banLength, this.CompetitionID, this.competitiontype, oppClubID);
        }
      }
    }
  }

  public void PreFixture(DateTime fixtureTime)
  {
    if (this.IsInternationalMode)
      this.InternationalPreFixture(fixtureTime);
    else
      this.ClubPreFixture(fixtureTime);
  }

  private void ClubPreFixture(DateTime fixtureTime)
  {
    this.homeClubData = Game.clubData(this.HomeTeamID);
    this.awayClubData = Game.clubData(this.AwayTeamID);
    this.homeClubData.SquadHealthCheck(this);
    this.awayClubData.SquadHealthCheck(this);
    int seed1 = Game.instance.Random.GetSeed();
    int seed2 = (Game.instance.Seed + fixtureTime.GetEpochSeconds() + (int) this.HomeTeamID + (int) this.AwayTeamID) * 1234 % 32768 /*0x8000*/;
    Game.instance.Random.SetSeed(seed2);
    int averageRating1 = (int) this.homeClubData.AverageRating;
    int averageRating2 = (int) this.awayClubData.AverageRating;
    bool quickLoad = ((int) this.HomeTeamID == (int) Game.instance.CurrentManagedClubId ? 1 : ((int) this.AwayTeamID == (int) Game.instance.CurrentManagedClubId ? 1 : 0)) == 0;
    int num1 = averageRating1 - averageRating2;
    int num2 = averageRating2 - averageRating1;
    Fixture.PreMatchPlan preMatchPlan = this.GetPreMatchPlan(num1, num2, this.IsBigMatch() || this.IsAgainstRivals());
    Team.LoadTeam(Game.instance.g_tm[0], 0, this.HomeTeamID, quickLoad, preMatchPlan.HomeTeam.Strength, preMatchPlan.HomeTeam.Aim, this.competitiontype, this.CompetitionID, num1);
    Team.LoadTeam(Game.instance.g_tm[1], 1, this.AwayTeamID, quickLoad, preMatchPlan.AwayTeam.Strength, preMatchPlan.AwayTeam.Aim, this.competitiontype, this.CompetitionID, num2);
    this.CalculateAttendance(averageRating1, averageRating2);
    this.SetSquadNumbers();
    Game.instance.Random.SetSeed(seed1);
  }

  private void CalculateAttendance(int homeAverageRating, int awayAverageRating)
  {
    int num = 0;
    switch (this.competitiontype)
    {
      case eCompetitionType.InternationalFriendly:
        this.stadiumid = this.HomeInternationalTeam.StadiumID;
        num = Game.instance.g_StadiumData[this.stadiumid].Size;
        this.attendance = (int) ((double) num * 0.85);
        break;
      case eCompetitionType.International:
      case eCompetitionType.WorldCup:
        num = StadiumData.GetSize(this.stadiumid);
        this.attendance = (int) ((double) num * Game.instance.Random.GetRand(0.99, 1.0));
        break;
      case eCompetitionType.League:
      case eCompetitionType.PromotionPlayoff:
      case eCompetitionType.RelegationPlayoff:
        this.attendance = Economy.CalcMatchAttendance(this.homeClubData, this.awayClubData);
        switch (this.competitiontype)
        {
          case eCompetitionType.PromotionPlayoff:
          case eCompetitionType.RelegationPlayoff:
            this.attendance += this.attendance / 8;
            break;
        }
        this.stadiumid = (int) this.homeClubData.StadiumDataId;
        num = Club.GetStadiumSize(this.homeClubData.ID);
        break;
      case eCompetitionType.Cup:
        if (this.stadiumid != (int) this.homeClubData.StadiumDataId)
        {
          num = StadiumData.GetSize(this.stadiumid);
          this.attendance = (int) ((double) num * Game.instance.Random.GetRand(0.99, 1.0));
          break;
        }
        this.attendance = Economy.CalcMatchAttendance(this.homeClubData, this.awayClubData);
        num = StadiumData.GetSize(this.stadiumid);
        break;
      case eCompetitionType.Continental:
      case eCompetitionType.PreSeasonComp:
        this.attendance = (int) ((double) this.homeClubData.Attendance * 1.4);
        num = StadiumData.GetSize(this.stadiumid);
        if (this.stadiumid == (int) Game.CurrentUserClubData.StadiumDataId)
          num -= Game.instance.g_BuildingSeats;
        if (this.awayClubData.Attendance > this.attendance)
        {
          this.attendance += this.awayClubData.Attendance / 4;
          break;
        }
        break;
      case eCompetitionType.Friendly:
        this.attendance = homeAverageRating < 90 || awayAverageRating < 90 ? (awayAverageRating < 90 ? (awayAverageRating <= homeAverageRating + 5 ? Economy.CalcMatchAttendance(this.homeClubData, this.awayClubData) / 4 : Economy.CalcMatchAttendance(this.homeClubData, this.awayClubData) / 2) : Economy.CalcMatchAttendance(this.homeClubData, this.awayClubData) / 3 * 2) : Economy.CalcMatchAttendance(this.homeClubData, this.awayClubData);
        this.stadiumid = (int) this.homeClubData.StadiumDataId;
        num = Club.GetStadiumSize(this.homeClubData.ID);
        break;
      default:
        DebugSM.LogError("Unhandled competition type in calc attendance");
        break;
    }
    this.attendance = this.attendance + 750 - Game.instance.Random.GetRand() % 1501;
    this.attendance = Math.Min(this.attendance, num - Game.instance.Random.GetRand() % 51);
    this.attendance = Math.Max(this.attendance, Game.instance.Random.GetRand(500, 600));
  }

  private Fixture.PreMatchPlan GetPreMatchPlan(
    int homeRatingDiff,
    int awayRatingDiff,
    bool isBigMatch)
  {
    eCompetitionType competitiontype = this.competitiontype;
    bool flag1 = (competitiontype == eCompetitionType.Friendly ? 0 : (competitiontype != 0 ? 1 : 0)) == 0;
    bool flag2 = this.competitiontype == eCompetitionType.Cup;
    bool flag3 = homeRatingDiff > 10;
    bool flag4 = awayRatingDiff > 10;
    bool flag5 = homeRatingDiff > 5;
    bool flag6 = awayRatingDiff > 5;
    this.preMatchPlan.Init();
    if (isBigMatch)
    {
      this.preMatchPlan.HomeTeam.Aim = 1;
      this.preMatchPlan.HomeTeam.Strength = 0;
      this.preMatchPlan.AwayTeam.Aim = 1;
      this.preMatchPlan.AwayTeam.Strength = 0;
    }
    else if (flag3 && flag2 | flag1)
    {
      this.preMatchPlan.HomeTeam.Aim = 1;
      this.preMatchPlan.HomeTeam.Strength = 3;
      this.preMatchPlan.AwayTeam.Aim = 0;
      this.preMatchPlan.AwayTeam.Strength = 0;
    }
    else if (flag4 && flag2 | flag1)
    {
      this.preMatchPlan.AwayTeam.Aim = 1;
      this.preMatchPlan.AwayTeam.Strength = 3;
      this.preMatchPlan.HomeTeam.Aim = 0;
      this.preMatchPlan.HomeTeam.Strength = 0;
    }
    else if (flag1)
    {
      this.preMatchPlan.HomeTeam.Aim = 0;
      this.preMatchPlan.HomeTeam.Strength = 2;
      this.preMatchPlan.AwayTeam.Aim = 0;
      this.preMatchPlan.AwayTeam.Strength = 2;
    }
    else if (flag5)
    {
      this.preMatchPlan.HomeTeam.Aim = 1;
      this.preMatchPlan.HomeTeam.Strength = 2;
      this.preMatchPlan.AwayTeam.Aim = 0;
      this.preMatchPlan.AwayTeam.Strength = 1;
    }
    else if (flag6)
    {
      this.preMatchPlan.HomeTeam.Aim = 0;
      this.preMatchPlan.HomeTeam.Strength = 1;
      this.preMatchPlan.AwayTeam.Aim = 1;
      this.preMatchPlan.AwayTeam.Strength = 2;
    }
    return this.preMatchPlan;
  }

  private bool IsBigMatch()
  {
    bool flag = false;
    if (this.competitiontype == eCompetitionType.Cup && Cup.GetCupFromCompID(this.CompetitionID).InCup.Count <= 4)
      flag = true;
    if (this.competitiontype == eCompetitionType.Continental)
    {
      Competition gCompetition = Game.instance.g_competitions[this.CompetitionID];
      if (gCompetition.Stage == CompetitionStage.CupStage && gCompetition.Cup.InCup.Count <= 8)
        flag = true;
    }
    switch (this.competitiontype)
    {
      case eCompetitionType.International:
      case eCompetitionType.WorldCup:
        flag = true;
        break;
    }
    return flag;
  }

  private bool IsAgainstRivals() => this.homeClubData.Rivals.Contains(this.awayClubData.ID);

  private void SetSquadNumbers()
  {
    short currentUserClubId = Game.GetCurrentUserClubID();
    if ((int) this.HomeTeamID == (int) currentUserClubId)
    {
      foreach (int playerId in Game.instance.g_tm[1].lineup)
      {
        PlayerData playerData = Game.playerData(playerId);
        if (playerData.SquadNo == (byte) 0)
          playerData.SquadNo = playerData.SetSquadNo();
      }
    }
    else
    {
      if ((int) this.AwayTeamID != (int) currentUserClubId)
        return;
      foreach (int playerId in Game.instance.g_tm[0].lineup)
      {
        PlayerData playerData = Game.playerData(playerId);
        if (playerData.SquadNo == (byte) 0)
          playerData.SquadNo = playerData.SetSquadNo();
      }
    }
  }

  public bool CheckClubsAreValid => this.HomeTeamID != (short) -1 && this.AwayTeamID != (short) -1;

  public bool EligibleToClashCheck
  {
    get
    {
      return this.competitiontype != eCompetitionType.Friendly && this.MatchType == 0 || this.MatchType == 1;
    }
  }

  public InternationalTeam HomeInternationalTeam
  {
    get => Game.GetInternationalTeam((int) this.HomeTeamID);
  }

  public InternationalTeam AwayInternationalTeam
  {
    get => Game.GetInternationalTeam((int) this.AwayTeamID);
  }

  public void PostMatchInternational()
  {
    InternationalManagerController.AdjustIntManagerConfidence(this);
    this.ProcessInternationalInjuries();
    if (this.competitiontype != eCompetitionType.InternationalFriendly)
    {
      this.ReduceInternationalMatchBans();
      this.ProcessInternationalSuspensions();
      InternationalPlayerCareerStatsManager.Instance.RecordAllPlayerStats(this);
    }
    this.isPlayed = true;
    if (this.IsUserTeamInvolved)
      ++App.instance.NumGamesPlayedThisSave;
    if (this.competitiontype == eCompetitionType.InternationalFriendly)
      return;
    Game.instance.g_competitions[this.CompetitionID].ProcessInternationalCompetitionFixture(this);
  }

  private void ProcessInternationalInjuries()
  {
    foreach (Injury injury in this.injury)
    {
      int playerid = injury.playerid;
      PlayerData playerData = Game.playerData(playerid);
      InternationalTeam internationalTeam = Game.GetInternationalTeam(playerData.CountryDataId);
      NextFixtureInfo nextFixtureForTeam = FixtureListHelpers.GetNextFixtureForTeam((short) internationalTeam.AssociationID, GameMode.International);
      if (nextFixtureForTeam != null && internationalTeam.Squad.PlayersAvailableForNextMatchInternational(nextFixtureForTeam.fixture) > 18)
      {
        DateTime endDate = this.Time.AddDays((double) injury.length);
        Game.instance.g_injuredPlayers.AddPlayerInjury(playerid, this.Time, endDate, injury.type);
        if ((int) playerData.ClubId == (int) Game.GetCurrentUserClubID())
          playerData.ReduceFitnessForInjury(injury.length);
      }
    }
  }

  private void ReduceInternationalMatchBans()
  {
    PlayerSuspensions suspensions = Game.instance.g_competitions[this.CompetitionID].Suspensions;
    for (int index = 0; index < 2; ++index)
      suspensions.ReduceMatchBans(Game.GetInternationalTeam((int) this.TeamIDs[index]).Squad);
  }

  private void ProcessInternationalSuspensions()
  {
    PlayerSuspensions suspensions = Game.instance.g_competitions[this.CompetitionID].Suspensions;
    foreach (FixtureEvent fixtureEvent1 in this.red)
    {
      bool flag = false;
      foreach (FixtureEvent fixtureEvent2 in this.yellow)
      {
        if (fixtureEvent2.playerid == fixtureEvent1.playerid)
        {
          flag = true;
          break;
        }
      }
      if (flag)
        suspensions.AddTwoYellowCardInMatchBan(fixtureEvent1.playerid);
      else
        suspensions.AddRedCardBan(fixtureEvent1.playerid);
    }
    foreach (FixtureEvent fixtureEvent3 in this.yellow)
    {
      bool flag = false;
      foreach (FixtureEvent fixtureEvent4 in this.red)
      {
        if (fixtureEvent4.playerid == fixtureEvent3.playerid)
        {
          flag = true;
          break;
        }
      }
      if (!flag)
        suspensions.AddYellowCard(fixtureEvent3.playerid);
    }
  }

  private void InternationalPreFixture(DateTime fixtureTime)
  {
    int seed1 = Game.instance.Random.GetSeed();
    int seed2 = (Game.instance.Seed + fixtureTime.GetEpochSeconds() + (int) this.HomeTeamID + (int) this.AwayTeamID) * 1234 % 32768 /*0x8000*/;
    Game.instance.Random.SetSeed(seed2);
    this.HomeInternationalTeam.BuildSquadIfNeeded(this);
    this.AwayInternationalTeam.BuildSquadIfNeeded(this);
    int rating1 = this.HomeInternationalTeam.Rating;
    int rating2 = this.AwayInternationalTeam.Rating;
    int homeTeamId = (int) this.HomeTeamID;
    CountryAssociationID awayTeamId = (CountryAssociationID) this.AwayTeamID;
    int managedAssociationId = (int) Game.instance.CurrentManagedAssociationId;
    bool quickLoad = (homeTeamId == managedAssociationId ? 1 : (awayTeamId == Game.instance.CurrentManagedAssociationId ? 1 : 0)) == 0;
    int num1 = rating1 - rating2;
    int num2 = rating2 - rating1;
    Fixture.PreMatchPlan preMatchPlan = this.GetPreMatchPlan(num1, num2, this.IsBigMatch());
    Team.LoadInternationalTeam(Game.instance.g_tm[0], 0, this.HomeTeamID, quickLoad, preMatchPlan.HomeTeam.Strength, preMatchPlan.HomeTeam.Aim, this.competitiontype, this.CompetitionID, num1);
    Team.LoadInternationalTeam(Game.instance.g_tm[1], 1, this.AwayTeamID, quickLoad, preMatchPlan.AwayTeam.Strength, preMatchPlan.AwayTeam.Aim, this.competitiontype, this.CompetitionID, num2);
    this.CalculateAttendance(rating1, rating2);
    Game.instance.Random.SetSeed(seed1);
  }

  public enum FixtureResult
  {
    HomeWin,
    AwayWin,
    Draw,
    Win,
    Lose,
  }

  private class PreMatchPlan
  {
    public (int Strength, int Aim) HomeTeam;
    public (int Strength, int Aim) AwayTeam;

    public void Init()
    {
      this.HomeTeam.Aim = 1;
      this.HomeTeam.Strength = 1;
      this.AwayTeam.Aim = 1;
      this.AwayTeam.Strength = 1;
    }
  }
}
