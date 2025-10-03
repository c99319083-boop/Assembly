// Decompiled with JetBrains decompiler
// Type: Competition
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

#nullable disable
public class Competition : ICompetitionScreenData
{
  public static readonly Dictionary<CountryAssociationID, byte> CopaLibGroups = new Dictionary<CountryAssociationID, byte>()
  {
    {
      CountryAssociationID.Brazil,
      (byte) 8
    },
    {
      CountryAssociationID.Argentina,
      (byte) 7
    },
    {
      CountryAssociationID.Colombia,
      (byte) 5
    },
    {
      CountryAssociationID.Chile,
      (byte) 5
    },
    {
      CountryAssociationID.Uruguay,
      (byte) 5
    }
  };
  public static readonly Dictionary<CountryAssociationID, byte> CopaSubGroups = new Dictionary<CountryAssociationID, byte>()
  {
    {
      CountryAssociationID.Brazil,
      (byte) 6
    },
    {
      CountryAssociationID.Argentina,
      (byte) 6
    },
    {
      CountryAssociationID.Colombia,
      (byte) 4
    },
    {
      CountryAssociationID.Chile,
      (byte) 4
    },
    {
      CountryAssociationID.Uruguay,
      (byte) 4
    }
  };
  public static readonly Dictionary<CountryAssociationID, byte> AsianChampGroups = new Dictionary<CountryAssociationID, byte>()
  {
    {
      CountryAssociationID.China,
      (byte) 3
    },
    {
      CountryAssociationID.Japan,
      (byte) 3
    },
    {
      CountryAssociationID.KoreaRepublic,
      (byte) 3
    },
    {
      CountryAssociationID.Australia,
      (byte) 3
    },
    {
      CountryAssociationID.SaudiArabia,
      (byte) 4
    }
  };
  public static readonly Dictionary<CountryAssociationID, byte> NorthAmericanChampGroups = new Dictionary<CountryAssociationID, byte>()
  {
    {
      CountryAssociationID.Mexico,
      (byte) 8
    },
    {
      CountryAssociationID.USA,
      (byte) 8
    }
  };
  public const int RequiredAutoLeaguePhaseClubsForConferenceLeague = 12;
  public const int RequiredAutoLeaguePhaseClubsForEuropaLeague = 24;
  public const int RequiredAutoLeaguePhaseClubsForChampionsLeague = 30;
  public const int RequiredAutoQualifierTeamsEuropeanCompetitions = 24;
  public const int TotalLeaguePhaseTeamsEuropeanCompetitions = 36;
  public const int TotalLeaguePhaseMatchWeeksChampionsLeague = 8;
  public const int TotalLeaguePhaseMatchWeeksEuropaLeague = 8;
  public const int TotalLeaguePhaseMatchWeeksEuropaConferenceLeague = 6;
  public const int NumLeaguePhaseTeamsThatQualifyForNextRound = 8;
  public const int NumLeaguePhaseTeamsThatGoThroughToPlayOffs = 16 /*0x10*/;
  public const int NumGroupStageTeamsThatQualify = 2;
  private InternationalConfig internationalConfig;

  private void PopulateAfcAsianCupGroupStageEntrants()
  {
    this.ClubIDs = Game.instance.g_InternationalTeam.Values.OrderByDescending<InternationalTeam, int>((Func<InternationalTeam, int>) (x => x.Rating)).ToList<InternationalTeam>().Where<InternationalTeam>((Func<InternationalTeam, bool>) (x => x.ContinentID == Continent.Asia)).Take<InternationalTeam>(this.NumClubs).Select<InternationalTeam, short>((Func<InternationalTeam, short>) (x => (short) x.AssociationID)).ToList<short>();
    this.ClubIDs.Shuffle<short>();
  }

  private Competition.GroupToNextRoundMap GetAfcAsianGroupToQuarterFinalsMap(int group)
  {
    switch (group)
    {
      case 0:
        return new Competition.GroupToNextRoundMap(0, 0, 1);
      case 1:
        return new Competition.GroupToNextRoundMap(1, 1, 0);
      case 2:
        return new Competition.GroupToNextRoundMap(2, 2, 3);
      case 3:
        return new Competition.GroupToNextRoundMap(3, 3, 2);
      default:
        return (Competition.GroupToNextRoundMap) null;
    }
  }

  private void ProgressAfcAsianGroupToQuarterFinals(int groupIndex)
  {
    CupGroup group = this.Groups[groupIndex];
    if (group.Finished)
      return;
    Competition.GroupToNextRoundMap quarterFinalsMap = this.GetAfcAsianGroupToQuarterFinalsMap(groupIndex);
    int winnerFixtureIndex = quarterFinalsMap.WinnerFixtureIndex;
    int index1 = winnerFixtureIndex / 2;
    int index2 = winnerFixtureIndex % 2;
    int runnerUpFixtureIndex = quarterFinalsMap.RunnerUpFixtureIndex;
    int index3 = runnerUpFixtureIndex / 2;
    int index4 = runnerUpFixtureIndex % 2;
    short teamId1 = group.TeamIDs[(int) group.ClubIndex[0]];
    short teamId2 = group.TeamIDs[(int) group.ClubIndex[1]];
    this.Cup.Turn[index1].Fixture[index2].SetHomeOrAwayTeamID(teamId1);
    this.Cup.Turn[index3].Fixture[index4].SetHomeOrAwayTeamID(teamId2);
    this.Cup.InCup.Add(teamId1);
    this.Cup.InCup.Add(teamId2);
    group.Finished = true;
  }

  private RoundTurnTracker GetAfcAsianTurnTrackerForRound(int round)
  {
    switch (round)
    {
      case 0:
        return new RoundTurnTracker(0, 0, 1);
      case 1:
        return new RoundTurnTracker(1, 2, 3);
      case 2:
        return new RoundTurnTracker(2, 4, 4);
      default:
        return (RoundTurnTracker) null;
    }
  }

  private void PopulateAfricaCupNationsGroupStageEntrants()
  {
    this.ClubIDs = Game.instance.g_InternationalTeam.Values.OrderByDescending<InternationalTeam, int>((Func<InternationalTeam, int>) (x => x.Rating)).ToList<InternationalTeam>().Where<InternationalTeam>((Func<InternationalTeam, bool>) (x => x.ContinentID == Continent.Africa)).Take<InternationalTeam>(this.NumClubs).Select<InternationalTeam, short>((Func<InternationalTeam, short>) (x => (short) x.AssociationID)).ToList<short>();
    this.ClubIDs.Shuffle<short>();
  }

  private Competition.GroupToNextRoundMap GetAfricaCupNationsGroupToQuarterFinalsMap(int group)
  {
    switch (group)
    {
      case 0:
        return new Competition.GroupToNextRoundMap(0, 0, 1);
      case 1:
        return new Competition.GroupToNextRoundMap(1, 1, 0);
      case 2:
        return new Competition.GroupToNextRoundMap(2, 2, 3);
      case 3:
        return new Competition.GroupToNextRoundMap(3, 3, 2);
      default:
        return (Competition.GroupToNextRoundMap) null;
    }
  }

  private void ProgressAfricaCupNationsGroupToQuarterFinals(int groupIndex)
  {
    CupGroup group = this.Groups[groupIndex];
    if (group.Finished)
      return;
    Competition.GroupToNextRoundMap quarterFinalsMap = this.GetAfricaCupNationsGroupToQuarterFinalsMap(groupIndex);
    int winnerFixtureIndex = quarterFinalsMap.WinnerFixtureIndex;
    int index1 = winnerFixtureIndex / 2;
    int index2 = winnerFixtureIndex % 2;
    int runnerUpFixtureIndex = quarterFinalsMap.RunnerUpFixtureIndex;
    int index3 = runnerUpFixtureIndex / 2;
    int index4 = runnerUpFixtureIndex % 2;
    short teamId1 = group.TeamIDs[(int) group.ClubIndex[0]];
    short teamId2 = group.TeamIDs[(int) group.ClubIndex[1]];
    this.Cup.Turn[index1].Fixture[index2].SetHomeOrAwayTeamID(teamId1);
    this.Cup.Turn[index3].Fixture[index4].SetHomeOrAwayTeamID(teamId2);
    this.Cup.InCup.Add(teamId1);
    this.Cup.InCup.Add(teamId2);
    group.Finished = true;
  }

  private RoundTurnTracker GetAfricaCupNationsTurnTrackerForRound(int round)
  {
    switch (round)
    {
      case 0:
        return new RoundTurnTracker(0, 0, 1);
      case 1:
        return new RoundTurnTracker(1, 2, 3);
      case 2:
        return new RoundTurnTracker(2, 4, 4);
      default:
        return (RoundTurnTracker) null;
    }
  }

  public ContinentalWinnersQualifyStatus WinnerQualifyStatus { get; set; }

  public GameMode Mode { get; set; }

  public CompetitionStage Stage { get; set; }

  public int CurrentCupTurnID { get; set; }

  public CompetitionID ID { get; set; }

  public int NumClubs { get; set; }

  public int StartMonth { get; set; } = 9;

  public int NumGroups { get; set; } = 8;

  public int CurrentQualifierTurnID { get; set; }

  public CountryAssociationID HostAssociationID { get; set; } = CountryAssociationID.NoAssociation;

  public bool IsInternationalMode => this.Mode == GameMode.International;

  public bool IsClubMode => this.Mode == GameMode.Club;

  public bool UseDatapackData { get; set; }

  public string SeasonID { get; set; } = "NOT_INITIALISED";

  public string Name { get; set; } = "";

  public string PackName { get; set; } = "NOT_INITIALISED";

  public string LogoFilename { get; set; }

  public DateTime StartDate { get; set; }

  public DateTime EndDate { get; set; }

  public DateTime NextTimeToCheckIfNeedsInitialising { get; set; }

  public List<Continent> Continents { get; set; } = new List<Continent>();

  public List<short> ClubIDs { get; set; } = new List<short>();

  public List<int> StadiumIDs { get; set; } = new List<int>();

  public List<ContinentalCompAssocInfo> Associations { get; set; } = new List<ContinentalCompAssocInfo>();

  public List<CupGroup> Groups { get; set; } = new List<CupGroup>();

  public LeaguePhase LeaguePhase { get; set; } = new LeaguePhase();

  public List<short> PlayoffAutoQualifyClubIDs { get; set; } = new List<short>();

  public List<short> QualifierFirstRoundDropdownClubs { get; set; } = new List<short>();

  public List<short> QualifierSecondRoundDropdownClubs { get; set; } = new List<short>();

  public List<ContinentalRound> QualifiersConfig { get; set; } = new List<ContinentalRound>();

  public List<ContinentalRound> GroupStageConfig { get; set; } = new List<ContinentalRound>();

  public List<ContinentalRound> LeaguePhaseConfig { get; set; } = new List<ContinentalRound>();

  public List<ContinentalRound> KnockoutConfig { get; set; } = new List<ContinentalRound>();

  public Dictionary<int, int> MatchBan { get; set; } = new Dictionary<int, int>();

  public Dictionary<short, short> Honours { get; set; } = new Dictionary<short, short>();

  public Cup Cup { get; set; } = new Cup();

  public Cup Qualifiers { get; set; } = new Cup();

  public Association HostAssociation => Game.instance.g_association[this.HostAssociationID];

  public void LoadNamePack(string nameString, string logoFileUrl)
  {
    this.Name = nameString;
    this.LogoFilename = logoFileUrl;
  }

  public void SetDefaultCompNamePack()
  {
    string str;
    switch (this.ID)
    {
      case CompetitionID.UefaEuropaLeague:
        str = $"{Translation.GetText("continental")} {Translation.GetText("shield")}";
        break;
      case CompetitionID.CopaSudamerica:
        str = $"{Translation.GetText("continental")} {Translation.GetText("shield")}";
        break;
      case CompetitionID.UefaSuperCup:
        str = $"{Translation.GetText("continental")} {Translation.GetText("super-cup")}";
        break;
      case CompetitionID.ClubWorldCup:
        str = Translation.GetText("world-cup-name");
        break;
      case CompetitionID.UefaConferenceLeague:
        str = $"{Translation.GetText("continental")} {Translation.GetText("shield")}";
        break;
      default:
        str = $"{Translation.GetText("continental")} {Translation.GetText("cup")}";
        break;
    }
    this.Name = str;
    this.LogoFilename = "";
  }

  public void LoadCupHonors(List<short> honours)
  {
    if (honours.Count % 2 != 0)
      return;
    this.Honours = new Dictionary<short, short>();
    for (int index = honours.Count - 1; index > 0; index -= 2)
    {
      int year = Game.GameStartDate.Year;
      if ((int) honours[index] <= year && !this.Honours.ContainsKey(honours[index]))
        this.Honours.Add(honours[index], honours[index - 1]);
    }
  }

  public void Reset()
  {
    this.Stage = CompetitionStage.NotInitialised;
    this.ClubIDs = new List<short>();
    this.Cup = new Cup();
    this.LeaguePhase = new LeaguePhase();
    this.Qualifiers.InCup = new List<short>();
    this.QualifierSecondRoundDropdownClubs = new List<short>();
    this.QualifierFirstRoundDropdownClubs = new List<short>();
    this.PlayoffAutoQualifyClubIDs = new List<short>();
  }

  public List<PlayerData> BuildAllGoalkeepersList(int minRating)
  {
    List<PlayerData> playerDataList = new List<PlayerData>();
    foreach (short team in this.LeaguePhase.Teams)
    {
      foreach (PlayerData player in (ReadOnlyList<PlayerData>) Game.clubData(team).squad.Players)
      {
        if (player.IsGoalKeeper && (int) player.RatingQuick >= minRating)
          playerDataList.Add(player);
      }
    }
    return playerDataList;
  }

  public List<PlayerData> BuildAllPlayersList()
  {
    List<PlayerData> list = new List<PlayerData>();
    if (Game.instance.SelectedContinent == Continent.Europe)
    {
      foreach (short team in this.LeaguePhase.Teams)
        list.AddRange<PlayerData>((ReadOnlyList<PlayerData>) Game.clubData(team).squad.Players);
    }
    else
    {
      foreach (CupGroup group in this.Groups)
      {
        foreach (short teamId in group.TeamIDs)
          list.AddRange<PlayerData>((ReadOnlyList<PlayerData>) Game.clubData(teamId).squad.Players);
      }
    }
    return list;
  }

  public void CreateQualifierRoundsForEuropeanContinentalCompetition()
  {
    this.Qualifiers.InCup.Shuffle<short>();
    this.Qualifiers.Turn = new List<Turn>();
    ContinentalRound continentalRound = this.QualifiersConfig[0];
    for (int index1 = 0; index1 <= 1; ++index1)
    {
      DateTime competitionKickOffTime = Competition.GetContinentalCompetitionKickOffTime(Schedule.GetFutureYearDate(continentalRound.FixtureWeekNums[index1], Game.instance.CurrentDate), this.ID);
      string roundName = $"{Translation.GetText("qualification-round")} - {Translation.GetText("leg")} {index1 + 1}";
      this.Qualifiers.Turn.Add(new Turn(competitionKickOffTime, roundName));
      this.Qualifiers.Turn[index1].Date = competitionKickOffTime;
      int num1 = 0;
      for (int index2 = 0; index2 < this.Qualifiers.InCup.Count / 2; ++index2)
      {
        Fixture fixture1 = new Fixture()
        {
          CompetitionID = this.ID,
          competitiontype = eCompetitionType.Continental,
          StageName = "Qualifier",
          Time = competitionKickOffTime
        };
        this.Qualifiers.Turn[index1].Fixture.Add(fixture1);
        Game.instance.g_season.Schedule.AddCupFixture(fixture1, fixture1.Time);
        if (index1 == 0)
        {
          List<short> inCup1 = this.Qualifiers.InCup;
          int index3 = num1;
          int num2 = index3 + 1;
          short homeTeamID = inCup1[index3];
          List<short> inCup2 = this.Qualifiers.InCup;
          int index4 = num2;
          num1 = index4 + 1;
          short awayTeamID = inCup2[index4];
          fixture1.SetTeamsAndStadium(homeTeamID, awayTeamID);
        }
        else
        {
          Fixture fixture2 = this.Qualifiers.Turn[0].Fixture[index2];
          short awayTeamId = fixture2.AwayTeamID;
          short homeTeamId = fixture2.HomeTeamID;
          fixture1.SetTeamsAndStadium(awayTeamId, homeTeamId);
        }
        fixture1.stadiumid = Club.GetStadiumDataID(fixture1.HomeTeamID);
      }
    }
  }

  public void CreateCompetition(string seasonID)
  {
    this.ReadContinentalStructure();
    this.StartDate = Game.instance.CurrentDate;
    this.SeasonID = seasonID;
    this.UseDatapackData = Season.IsFirstSeason(this.SeasonID);
    switch (this.ID)
    {
      case CompetitionID.UefaChampionsLeague:
        this.CreateChampionsLeague();
        break;
      case CompetitionID.UefaEuropaLeague:
        this.CreateEuropaLeague();
        break;
      case CompetitionID.CopaLibertadores:
        this.CreateCopaLibGroupStage(seasonID);
        break;
      case CompetitionID.AfcChampionsLeague:
        this.CreateAsianChampionshipCompetition(seasonID);
        break;
      case CompetitionID.CopaSudamerica:
        this.CreateCopaSudamericanaStage(seasonID);
        break;
      case CompetitionID.UefaSuperCup:
        this.CreateEuropeanSuperCup(seasonID);
        break;
      case CompetitionID.NorthCentralAmerican:
        this.CreateNorthAmericanChampionshipGroupStages(seasonID);
        break;
      case CompetitionID.ScottishLeagueCup:
        this.CreateScottishLeagueCup(seasonID);
        break;
      case CompetitionID.UefaConferenceLeague:
        this.CreateEuropaConferenceLeague();
        break;
      case CompetitionID.FifaWorldCup:
      case CompetitionID.Euros:
      case CompetitionID.AfcAsianCup:
      case CompetitionID.CopaAmerica:
      case CompetitionID.AfricaCupOfNations:
        this.TryCreateOrResetInternationalCompetition();
        break;
    }
  }

  public void ReadContinentalStructure()
  {
    this.QualifiersConfig = new List<ContinentalRound>();
    this.GroupStageConfig = new List<ContinentalRound>();
    this.LeaguePhaseConfig = new List<ContinentalRound>();
    this.KnockoutConfig = new List<ContinentalRound>();
    List<ContinentalRound> continentalRoundList = (List<ContinentalRound>) null;
    foreach (ContinentalCompScheduleRec continentalCompScheduleRec in Game.instance.sqLiteDataService.continentalCompScheduleTbl.GetCompetitionScheduleData(this.ID))
    {
      switch (continentalCompScheduleRec.compStage)
      {
        case "qualifiers":
          continentalRoundList = this.QualifiersConfig;
          break;
        case "groupstage":
          continentalRoundList = this.GroupStageConfig;
          break;
        case "leaguephase":
          continentalRoundList = this.LeaguePhaseConfig;
          break;
        case "knockout":
          continentalRoundList = this.KnockoutConfig;
          break;
      }
      continentalRoundList.Add(new ContinentalRound(continentalCompScheduleRec));
    }
  }

  private void CreateLeaguePhaseForChampionsLeague()
  {
    this.ClubIDs.AddRange((IEnumerable<short>) this.Qualifiers.InCup);
    this.CreateLeaguePhase(8);
  }

  private void CreateLeaguePhaseForEuropaLeague()
  {
    this.ClubIDs.AddRange((IEnumerable<short>) this.Qualifiers.InCup);
    this.ClubIDs.AddRange((IEnumerable<short>) Game.instance.g_competitions[CompetitionID.UefaChampionsLeague].QualifierSecondRoundDropdownClubs);
    this.CreateLeaguePhase(8);
  }

  private void CreateLeaguePhaseForEuropaConferenceLeague()
  {
    this.ClubIDs.AddRange((IEnumerable<short>) this.Qualifiers.InCup);
    this.ClubIDs.AddRange((IEnumerable<short>) Game.instance.g_competitions[CompetitionID.UefaChampionsLeague].QualifierFirstRoundDropdownClubs);
    this.ClubIDs.AddRange((IEnumerable<short>) Game.instance.g_competitions[CompetitionID.UefaEuropaLeague].QualifierSecondRoundDropdownClubs);
    if (this.ClubIDs.Count < 36)
      DebugSM.LogError("Less than 36 teams for conference league.");
    this.CreateLeaguePhase(6);
  }

  private void CreateLeaguePhase(int numMatchweeks)
  {
    int seed = Game.instance.Random.GetSeed();
    Game.instance.Random.SetSeed((int) (Game.instance.Seed + this.ID));
    this.Stage = CompetitionStage.LeaguePhase;
    this.LeaguePhase.Initialise(this.ClubIDs, 36, numMatchweeks);
    this.CreateFixturesForLeaguePhase();
    this.GiveLeaguePhaseStartingFee();
    Game.instance.Random.SetSeed(seed);
  }

  private void GiveLeaguePhaseStartingFee()
  {
    if (!this.ClubIDs.Contains(Game.GetCurrentUserClubID()))
      return;
    Economy.AwardPrizeMoneyForContinentalCompetition(this.ID, PrizeType.LeaguePhaseStartingFee);
  }

  private void CreateFixturesForLeaguePhase()
  {
    IEnumerable<ScheduleCompetitionFixturesRec> competitionFixturesRecs = (IEnumerable<ScheduleCompetitionFixturesRec>) Game.instance.sqLiteDataService.dbConnection.Table<ScheduleCompetitionFixturesRec>().Where((Expression<Func<ScheduleCompetitionFixturesRec, bool>>) (x => x.CompetitionID == (int) this.ID && x.Stage == 11));
    DateTime competitionKickOffTime = Competition.GetContinentalCompetitionKickOffTime(Schedule.GetFutureYearDate(DateTime.Parse(Game.instance.sqLiteDataService.dbConnection.Table<ScheduleCompetitionRec>().Where((Expression<Func<ScheduleCompetitionRec, bool>>) (x => x.CompetitionID == (int) this.ID)).ElementAt(0).OriginalStartFixtureDate), this.Qualifiers.Turn[0].Date), this.ID);
    foreach (ScheduleCompetitionFixturesRec competitionFixturesRec in competitionFixturesRecs)
    {
      Fixture fixture = new Fixture()
      {
        competitiontype = eCompetitionType.Continental,
        CompetitionID = this.ID,
        StageName = "league-phase",
        Time = competitionKickOffTime.AddDays((double) competitionFixturesRec.DateOffset)
      };
      fixture.SetTeamsAndStadium(this.ClubIDs[competitionFixturesRec.TeamOneOrdinal], this.ClubIDs[competitionFixturesRec.TeamTwoOrdinal]);
      Game.instance.g_season.Schedule.AddCupFixture(fixture, fixture.Time);
      this.LeaguePhase.AddFixture(fixture, competitionFixturesRec.Matchweek);
    }
  }

  public static void CreateGroups(Competition competition, string seasonID, short previousWinnerID)
  {
    competition.Stage = CompetitionStage.GroupStage;
    int seed = Game.instance.Random.GetSeed();
    Game.instance.Random.SetSeed((int) (Game.instance.Seed + competition.ID));
    foreach (short num in competition.ClubIDs.GroupBy<short, short>((Func<short, short>) (x => x)).Where<IGrouping<short, short>>((Func<IGrouping<short, short>, bool>) (group => group.Count<short>() > 1)).Select<IGrouping<short, short>, short>((Func<IGrouping<short, short>, short>) (group => group.Key)).ToList<short>())
    {
      competition.ClubIDs.Remove(num);
      DebugSM.LogError("ContinentalComp::CreateGroups() Ended up with duplicates in comp " + competition.ID.ToString());
    }
    int numPots = 4;
    int count1 = competition.GroupStageConfig.Count;
    List<List<short>> pots = Competition.CreatePots(competition.ClubIDs, numPots, previousWinnerID);
    List<short> shortList1 = new List<short>();
    List<List<short>> shortListList = new List<List<short>>();
    byte numteams = (byte) (competition.NumClubs / competition.NumGroups);
    for (int index = 0; index < competition.NumGroups; ++index)
      shortListList.Add(new List<short>());
    int count2 = pots[0].Count;
    for (int index1 = 0; index1 < numPots; ++index1)
    {
      List<short> shortList2 = pots[index1];
      int index2 = 0;
      for (int index3 = 0; index3 < count2; ++index3)
      {
        if (index1 == 0)
        {
          shortListList[index2++].Add(shortList2[index3]);
          shortList1.Add(shortList2[index3]);
        }
        else if (shortList1.IndexOf(shortList2[index3]) == -1)
        {
          CountryAssociationID associationId = Game.clubData(shortList2[index3]).AssociationId;
          List<int> rangedList = Helpers.CreateRangedList(competition.NumGroups);
          for (index2 = 0; index2 < competition.NumGroups; ++index2)
          {
            if (shortListList[index2].Count == (int) numteams)
            {
              rangedList.RemoveAt(rangedList.IndexOf(index2));
            }
            else
            {
              for (int index4 = 0; index4 < shortListList[index2].Count; ++index4)
              {
                if (Club.GetAssociationID(shortListList[index2][index4]) == associationId)
                {
                  rangedList.RemoveAt(rangedList.IndexOf(index2));
                  break;
                }
              }
            }
          }
          if (rangedList.Count > 0)
          {
            index2 = rangedList[Game.instance.Random.GetRand(0, rangedList.Count - 1)];
            shortListList[index2].Add(shortList2[index3]);
            shortList1.Add(shortList2[index3]);
          }
        }
      }
    }
    if (shortList1.Count < competition.NumClubs)
    {
      for (int index5 = 0; index5 < competition.NumGroups; ++index5)
      {
        for (int count3 = shortListList[index5].Count; count3 < (int) numteams; ++count3)
        {
          for (int index6 = 0; index6 < numPots && shortListList[index5].Count < (int) numteams; ++index6)
          {
            for (int index7 = 0; index7 < pots[index6].Count; ++index7)
            {
              if (shortList1.IndexOf(pots[index6][index7]) == -1 && shortListList[index5].Count < (int) numteams)
              {
                shortListList[index5].Add(pots[index6][index7]);
                shortList1.Add(pots[index6][index7]);
              }
            }
          }
        }
      }
    }
    if (shortList1.Count < competition.NumClubs)
    {
      foreach (short num in competition.ClubIDs.GroupBy<short, short>((Func<short, short>) (x => x)).Where<IGrouping<short, short>>((Func<IGrouping<short, short>, bool>) (group => group.Count<short>() > 1)).Select<IGrouping<short, short>, short>((Func<IGrouping<short, short>, short>) (group => group.Key)).ToList<short>())
      {
        competition.ClubIDs.Remove(num);
        short backupClub = competition.GetBackupClub();
        if (backupClub != (short) -1)
        {
          DebugSM.LogError($"****Continental Comp - Adding extra team into groups for comp id = {competition.ID.ToString()} because a duplicate was found");
          competition.ClubIDs.Add(backupClub);
          for (int index = 0; index < competition.NumGroups; ++index)
          {
            if (shortListList[index].Count < (int) numteams)
              shortListList[index].Add(backupClub);
          }
          shortList1.Add(backupClub);
        }
        else
          DebugSM.LogError("ContinentalComp::CreateGroups() Could not even enter a backup club for " + competition.ID.ToString());
      }
    }
    competition.Groups = new List<CupGroup>();
    for (int index = 0; index < shortListList.Count; ++index)
    {
      competition.Groups.Add(new CupGroup());
      competition.Groups[index].TeamIDs = new List<short>();
      competition.Groups[index].TeamIDs.AddRange((IEnumerable<short>) shortListList[index]);
      DateTime startdate = TimeDateHelpers.GetNthDayOfMonth(2, DayOfWeek.Wednesday, competition.StartMonth, Season.GetStartYear(seasonID)).AddDays(-1.0);
      CupGroup.Init(competition.Groups[index], competition.ID, index, 2, numteams, startdate);
    }
    Game.instance.Random.SetSeed(seed);
  }

  private void CreateChampionsLeague()
  {
    this.PopulateLeaguePhaseClubsForChampionsLeague();
    this.PopulateQualifiersForChampionsLeague();
    this.CreateQualifierRoundsForEuropeanContinentalCompetition();
    this.CancelFriendliesNearEuropeanQualifierRounds();
  }

  public void CreateEuropaLeague()
  {
    this.PopulateLeaguePhaseClubsForEuropaLeague();
    this.PopulateQualifiersForEuropaLeague();
    this.CreateQualifierRoundsForEuropeanContinentalCompetition();
    this.CancelFriendliesNearEuropeanQualifierRounds();
  }

  public void CreateEuropaConferenceLeague()
  {
    this.PopulateLeaguePhaseClubsForEuropaConferenceLeague();
    this.PopulateQualifiersForEuropaConferenceLeague();
    this.CreateQualifierRoundsForEuropeanContinentalCompetition();
    this.CancelFriendliesNearEuropeanQualifierRounds();
  }

  private short GetLastYearsEuropeanContinentalCompetitionWinner(CompetitionID competitionID)
  {
    string previousSeasonId = Season.GetPreviousSeasonID(this.SeasonID);
    int index = (int) competitionID;
    return !Game.instance.g_continental_seasonlog[index].ContainsKey(previousSeasonId) ? this.GetClubFromLastYearsLeaguePosition(CountryAssociationID.Romania, (int) (competitionID + 1)) : Game.instance.g_continental_seasonlog[index][previousSeasonId];
  }

  public void PopulateLeaguePhaseClubsForChampionsLeague()
  {
    if (this.UseDatapackData)
      return;
    this.ClubIDs = new List<short>();
    List<Competition.AssociationEntryForCompetition> entryForCompetitionList = new List<Competition.AssociationEntryForCompetition>();
    entryForCompetitionList.Add(new Competition.AssociationEntryForCompetition(CountryAssociationID.England, 5));
    entryForCompetitionList.Add(new Competition.AssociationEntryForCompetition(CountryAssociationID.Spain, 4));
    entryForCompetitionList.Add(new Competition.AssociationEntryForCompetition(CountryAssociationID.Germany, 4));
    entryForCompetitionList.Add(new Competition.AssociationEntryForCompetition(CountryAssociationID.Italy, 4));
    entryForCompetitionList.Add(new Competition.AssociationEntryForCompetition(CountryAssociationID.France, 3));
    entryForCompetitionList.Add(new Competition.AssociationEntryForCompetition(CountryAssociationID.Netherlands, 2));
    entryForCompetitionList.Add(new Competition.AssociationEntryForCompetition(CountryAssociationID.Portugal, 1));
    entryForCompetitionList.Add(new Competition.AssociationEntryForCompetition(CountryAssociationID.Belgium, 1));
    entryForCompetitionList.Add(new Competition.AssociationEntryForCompetition(CountryAssociationID.Scotland, 1));
    entryForCompetitionList.Add(new Competition.AssociationEntryForCompetition(CountryAssociationID.Austria, 1));
    entryForCompetitionList.Add(new Competition.AssociationEntryForCompetition(CountryAssociationID.Spain, 1));
    entryForCompetitionList.Add(new Competition.AssociationEntryForCompetition(CountryAssociationID.Serbia, 1));
    entryForCompetitionList.Add(new Competition.AssociationEntryForCompetition(CountryAssociationID.Switzerland, 1));
    entryForCompetitionList.Add(new Competition.AssociationEntryForCompetition(CountryAssociationID.Turkey, 1));
    short competitionWinner1 = this.GetLastYearsEuropeanContinentalCompetitionWinner(CompetitionID.UefaChampionsLeague);
    short competitionWinner2 = this.GetLastYearsEuropeanContinentalCompetitionWinner(CompetitionID.UefaEuropaLeague);
    CountryAssociationID associationId1 = Club.GetAssociationID(competitionWinner1);
    CountryAssociationID associationId2 = Club.GetAssociationID(competitionWinner2);
    foreach (Competition.AssociationEntryForCompetition entryForCompetition in entryForCompetitionList)
    {
      List<short> collection = new List<short>();
      int position = 1;
      while (collection.Count < entryForCompetition.NumClubs)
      {
        short yearsLeaguePosition = this.GetClubFromLastYearsLeaguePosition(entryForCompetition.AssociationID, position);
        if (!collection.Contains(yearsLeaguePosition) && !this.IsClubInContinentalCompetitionAlready(yearsLeaguePosition))
          collection.Add(yearsLeaguePosition);
        ++position;
      }
      if (entryForCompetition.AssociationID == associationId1 && !collection.Contains(competitionWinner1) && !this.IsClubInContinentalCompetitionAlready(competitionWinner1))
      {
        collection.RemoveAt(collection.Count - 1);
        collection.Insert(0, competitionWinner1);
      }
      if (entryForCompetition.AssociationID == associationId2 && !collection.Contains(competitionWinner2) && !this.IsClubInContinentalCompetitionAlready(competitionWinner2))
      {
        collection.RemoveAt(collection.Count - 1);
        collection.Insert(0, competitionWinner2);
      }
      this.ClubIDs.AddRange((IEnumerable<short>) collection);
    }
    if (!this.IsClubInContinentalCompetitionAlready(competitionWinner1))
    {
      this.ClubIDs.RemoveAt(this.ClubIDs.Count - 1);
      this.ClubIDs.Add(competitionWinner1);
    }
    if (this.IsClubInContinentalCompetitionAlready(competitionWinner2))
      return;
    this.ClubIDs.RemoveAt(this.ClubIDs.Count - 2);
    this.ClubIDs.Add(competitionWinner2);
  }

  public void PopulateLeaguePhaseClubsForEuropaLeague()
  {
    if (this.UseDatapackData)
      return;
    this.ClubIDs = new List<short>();
    foreach (Competition.AssociationEntryForCompetition entryForCompetition in new List<Competition.AssociationEntryForCompetition>()
    {
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Germany, 2, true),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Italy, 2, true),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.France, 2, true),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.England, 1, true),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Spain, 1, true),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Netherlands, 1, true),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Portugal, 1, true),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Belgium, 1, true),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Scotland, 1, true),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Austria, 1, true),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Serbia, 1, true),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Turkey, 1, true),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Switzerland, 1),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Croatia, 1),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Greece, 1),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Sweden, 1),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Poland, 1),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Romania, 1),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Ireland, 1),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Cyprus, 1),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Hungary, 1)
    })
    {
      List<short> collection = new List<short>();
      int position = 1;
      if (entryForCompetition.MainCupWinnerEntry)
      {
        short cupWinnerClub = this.GetCupWinnerClub(entryForCompetition.AssociationID);
        if (!this.IsClubInContinentalCompetitionAlready(cupWinnerClub))
          collection.Add(cupWinnerClub);
      }
      while (collection.Count < entryForCompetition.NumClubs)
      {
        short yearsLeaguePosition = this.GetClubFromLastYearsLeaguePosition(entryForCompetition.AssociationID, position);
        if (!collection.Contains(yearsLeaguePosition) && !this.IsClubInContinentalCompetitionAlready(yearsLeaguePosition))
          collection.Add(yearsLeaguePosition);
        ++position;
      }
      this.ClubIDs.AddRange((IEnumerable<short>) collection);
    }
    short competitionWinner = this.GetLastYearsEuropeanContinentalCompetitionWinner(CompetitionID.UefaConferenceLeague);
    if (this.IsClubInContinentalCompetitionAlready(competitionWinner))
      return;
    this.ClubIDs.RemoveAt(this.ClubIDs.Count - 1);
    this.ClubIDs.Add(competitionWinner);
  }

  public void PopulateLeaguePhaseClubsForEuropaConferenceLeague()
  {
    if (this.UseDatapackData)
      return;
    this.ClubIDs = new List<short>();
    foreach (Competition.AssociationEntryForCompetition entryForCompetition in new List<Competition.AssociationEntryForCompetition>()
    {
      new Competition.AssociationEntryForCompetition(CountryAssociationID.England, 1),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Spain, 1),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Germany, 1),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Italy, 1),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.France, 1),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Netherlands, 1),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Portugal, 1),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Belgium, 1),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Scotland, 1),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Austria, 1),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Serbia, 1),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Turkey, 1)
    })
    {
      List<short> collection = new List<short>();
      int position = 1;
      while (collection.Count < entryForCompetition.NumClubs)
      {
        short yearsLeaguePosition = this.GetClubFromLastYearsLeaguePosition(entryForCompetition.AssociationID, position);
        if (!collection.Contains(yearsLeaguePosition) && !this.IsClubInContinentalCompetitionAlready(yearsLeaguePosition))
          collection.Add(yearsLeaguePosition);
        ++position;
      }
      this.ClubIDs.AddRange((IEnumerable<short>) collection);
    }
  }

  public short GetClubFromLastYearsLeaguePosition(CountryAssociationID countryID, int position)
  {
    short yearsLeaguePosition = -1;
    if (Game.instance.ChosenCountries.Contains(countryID))
    {
      string previousSeasonId = Season.GetPreviousSeasonID(this.SeasonID);
      SeasonLog seasonLog = Season.GetSeasonLog(countryID, previousSeasonId);
      yearsLeaguePosition = seasonLog == null || seasonLog.Leagues[0].AllLeaguePositions.Count == 0 ? LeagueData.GetLeague(1, countryID).ClubIdList.OrderByDescending<short, byte>((Func<short, byte>) (x => Game.clubData(x).AverageRating)).ThenByDescending<short, short>((Func<short, short>) (x => x)).ToList<short>()[position - 1] : seasonLog.Leagues[0].AllLeaguePositions[position - 1];
    }
    else
    {
      List<short> playableClubsForAssoc = ClubList.GetAllUnPlayableClubsForAssoc(countryID);
      if (playableClubsForAssoc.Count > position)
        yearsLeaguePosition = playableClubsForAssoc[position - 1];
    }
    return yearsLeaguePosition;
  }

  public void PopulateQualifiersForChampionsLeague() => this.SetQualifiersRoundForChampionsLeague();

  private void SetQualifiersRoundForChampionsLeague()
  {
    this.Stage = CompetitionStage.Qualifiers;
    this.Qualifiers.NumRounds = (byte) this.QualifiersConfig.Count;
    if (this.UseDatapackData)
      return;
    this.SetChampionsLeagueQualifiersForFutureSeason();
  }

  private void SetChampionsLeagueQualifiersForFutureSeason()
  {
    this.Qualifiers.InCup = new List<short>();
    foreach (Competition.AssociationEntryForCompetition entryForCompetition in new List<Competition.AssociationEntryForCompetition>()
    {
      new Competition.AssociationEntryForCompetition(CountryAssociationID.France, 1),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Netherlands, 1),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Portugal, 1),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Belgium, 1),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Scotland, 1),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Austria, 1),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Serbia, 1),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Turkey, 2),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Switzerland, 2),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Ukraine, 2),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.CzechRepublic, 2),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Norway, 1),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Denmark, 1),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Russia, 1),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Croatia, 1),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Greece, 1),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Sweden, 1),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Poland, 1),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Romania, 1),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Ireland, 1)
    })
    {
      List<short> collection = new List<short>();
      int position = 1;
      while (collection.Count < entryForCompetition.NumClubs)
      {
        short yearsLeaguePosition = this.GetClubFromLastYearsLeaguePosition(entryForCompetition.AssociationID, position);
        if (!this.IsClubInContinentalCompetitionAlready(yearsLeaguePosition))
          collection.Add(yearsLeaguePosition);
        ++position;
      }
      this.Qualifiers.InCup.AddRange((IEnumerable<short>) collection);
    }
  }

  public void PopulateQualifiersForEuropaLeague() => this.SetQualifiersRoundForEuropaLeague();

  private void SetQualifiersRoundForEuropaLeague()
  {
    this.Stage = CompetitionStage.Qualifiers;
    this.Qualifiers.NumRounds = (byte) this.QualifiersConfig.Count;
    if (this.UseDatapackData)
      return;
    this.SetEuropaLeagueQualifiersForFutureSeason();
  }

  private void SetEuropaLeagueQualifiersForFutureSeason()
  {
    this.Qualifiers.InCup = new List<short>();
    foreach (Competition.AssociationEntryForCompetition entryForCompetition in new List<Competition.AssociationEntryForCompetition>()
    {
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Netherlands, 1),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Portugal, 1),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Belgium, 1),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Scotland, 1),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Austria, 1),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Serbia, 1),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Turkey, 1),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Romania, 1),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Ukraine, 1),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.CzechRepublic, 1),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Switzerland, 1, true),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Ukraine, 1, true),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.CzechRepublic, 1, true),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Norway, 1, true),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Denmark, 1, true),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Ireland, 1, true),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Croatia, 1, true),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Greece, 1, true),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Sweden, 1, true),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Poland, 1, true),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Romania, 1, true),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Bulgaria, 1, true),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Hungary, 1, true),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Norway, 1)
    })
    {
      List<short> collection = new List<short>();
      int position = 1;
      while (collection.Count < entryForCompetition.NumClubs)
      {
        short yearsLeaguePosition = this.GetClubFromLastYearsLeaguePosition(entryForCompetition.AssociationID, position);
        if (!this.IsClubInContinentalCompetitionAlready(yearsLeaguePosition))
          collection.Add(yearsLeaguePosition);
        ++position;
      }
      this.Qualifiers.InCup.AddRange((IEnumerable<short>) collection);
    }
  }

  public void PopulateQualifiersForEuropaConferenceLeague()
  {
    this.SetQualifiersRoundForEuropaConferenceLeague();
  }

  private void SetQualifiersRoundForEuropaConferenceLeague()
  {
    this.Stage = CompetitionStage.Qualifiers;
    this.Qualifiers.NumRounds = (byte) this.QualifiersConfig.Count;
    if (this.UseDatapackData)
      return;
    this.SetEuropaConferenceLeagueQualifiersForFutureSeason();
  }

  private void SetEuropaConferenceLeagueQualifiersForFutureSeason()
  {
    this.Qualifiers.InCup = new List<short>();
    foreach (Competition.AssociationEntryForCompetition entryForCompetition in new List<Competition.AssociationEntryForCompetition>()
    {
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Netherlands, 1),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Bulgaria, 1),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Cyprus, 1),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Israel, 1),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Hungary, 1),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Switzerland, 1),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Ukraine, 1),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.CzechRepublic, 1),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Norway, 2),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Denmark, 2),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Croatia, 2),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Greece, 2),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Sweden, 2),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Poland, 2),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Romania, 2),
      new Competition.AssociationEntryForCompetition(CountryAssociationID.Ireland, 2)
    })
    {
      List<short> collection = new List<short>();
      int position = 1;
      while (collection.Count < entryForCompetition.NumClubs)
      {
        short yearsLeaguePosition = this.GetClubFromLastYearsLeaguePosition(entryForCompetition.AssociationID, position);
        if (!this.IsClubInContinentalCompetitionAlready(yearsLeaguePosition))
          collection.Add(yearsLeaguePosition);
        ++position;
      }
      this.Qualifiers.InCup.AddRange((IEnumerable<short>) collection);
    }
  }

  private void CancelFriendliesNearEuropeanQualifierRounds()
  {
    PreSeason.CancelFriendliesNearCompetitiveMatches(this.Qualifiers.InCup, Schedule.GetFutureYearDate(this.QualifiersConfig[0].FixtureWeekNums[0], Game.instance.CurrentDate));
  }

  public void CreateCopaLibGroupStage(string seasonID)
  {
    this.Stage = CompetitionStage.GroupStage;
    this.PopulateCopaLibGroupClubs(seasonID);
    this.NumClubs = this.ClubIDs.Count;
    this.NumGroups = 8;
    GameHealthCheck.SetGroupStageSuccessState(this.ID, false);
    Competition.CreateGroups(this, seasonID, (short) 0);
    GameHealthCheck.SetGroupStageSuccessState(this.ID, GameHealthCheck.CheckGroupStageCreatedFully(this));
    this.QualifiedForContinentalCup(this.ClubIDs);
  }

  public void CreateCopaSudamericanaStage(string seasonID)
  {
    this.PopulateCopaSudamericanaClubs(seasonID);
    if (!GameHealthCheck.IsCopaSudamericanaValid(this))
      return;
    this.CreateCopaSudamericanaKnockoutCup();
    this.QualifiedForContinentalCup(this.ClubIDs);
  }

  public void CreateNorthAmericanChampionshipGroupStages(string seasonID)
  {
    this.Stage = CompetitionStage.GroupStage;
    this.PopulateGroupStageTeams(seasonID, Competition.NorthAmericanChampGroups);
    this.NumClubs = this.ClubIDs.Count;
    this.NumGroups = 4;
    GameHealthCheck.SetGroupStageSuccessState(this.ID, false);
    Competition.CreateGroups(this, seasonID, (short) 0);
    GameHealthCheck.SetGroupStageSuccessState(this.ID, GameHealthCheck.CheckGroupStageCreatedFully(this));
    this.QualifiedForContinentalCup(this.ClubIDs);
  }

  public void CreateAsianChampionshipCompetition(string seasonID)
  {
    this.Stage = CompetitionStage.GroupStage;
    this.PopulateGroupStageTeams(seasonID, Competition.AsianChampGroups);
    this.NumClubs = this.ClubIDs.Count;
    this.NumGroups = 4;
    GameHealthCheck.SetGroupStageSuccessState(this.ID, false);
    Competition.CreateGroups(this, seasonID, (short) 0);
    GameHealthCheck.SetGroupStageSuccessState(this.ID, GameHealthCheck.CheckGroupStageCreatedFully(this));
    this.QualifiedForContinentalCup(this.ClubIDs);
  }

  private void CreateEuropeanSuperCup(string seasonID)
  {
    this.Stage = CompetitionStage.CupStage;
    List<string> seasonIdsForDate = Game.CurrentUserClubAssociation.GetAllSeasonIDsForDate(Game.instance.CurrentDate);
    string seasonId = seasonIdsForDate[seasonIdsForDate.Count > 1 ? seasonIdsForDate.Count - 2 : 0];
    int num1 = seasonID == seasonIdsForDate[0] ? 1 : 0;
    List<short> shortList = new List<short>();
    if (num1 != 0)
    {
      shortList = this.ClubIDs;
    }
    else
    {
      int index1 = 0;
      short num2 = Game.instance.g_continental_seasonlog[index1][seasonId];
      int index2 = 1;
      short num3 = Game.instance.g_continental_seasonlog[index2][seasonId];
      shortList.Add(num2);
      shortList.Add(num3);
    }
    DateTime competitionKickOffTime = Competition.GetContinentalCompetitionKickOffTime(Schedule.GetFutureYearDate(this.KnockoutConfig[0].FixtureWeekNums[0], Game.instance.CurrentDate), this.ID);
    this.Cup.NumRounds = (byte) 1;
    this.Cup.InCup = new List<short>((IEnumerable<short>) shortList);
    this.QualifiedForContinentalCup(shortList);
    Fixture fixture = new Fixture();
    fixture.competitiontype = eCompetitionType.Continental;
    fixture.CompetitionID = this.ID;
    fixture.finalCompetitionFixture = true;
    fixture.stadiumid = Game.instance.g_competitions[CompetitionID.UefaChampionsLeague].StadiumIDs[Game.instance.Random.GetRand(0, Game.instance.g_competitions[CompetitionID.UefaChampionsLeague].StadiumIDs.Count - 1)];
    fixture.dateoffset = 0;
    fixture.HomeClubId(shortList.Pop<short>());
    fixture.AwayClubId(shortList.Pop<short>());
    fixture.Time = competitionKickOffTime;
    fixture.StageName = "final";
    this.Cup.Turn.Add(new Turn(competitionKickOffTime, Translation.GetText("final"))
    {
      Fixture = {
        fixture
      }
    });
    Game.instance.g_season.Schedule.AddCupFixture(fixture, competitionKickOffTime);
  }

  private short GetClubFromLeaguePosition(CountryAssociationID countryID, int position)
  {
    short fromLeaguePosition = -1;
    string seasonId = Game.instance.g_season.SeasonID;
    string previousSeasonId = Season.GetPreviousSeasonID(this.SeasonID);
    if (Game.instance.ChosenCountries.Contains(countryID))
    {
      if (!Season.IsFirstSeason(seasonId, countryID))
      {
        SeasonLog orGetSeasonLog = Season.CreateOrGetSeasonLog(countryID, previousSeasonId);
        if (((IEnumerable<short>) orGetSeasonLog.Leagues[0].PromotedClubIds).Count<short>() > position - 1)
          fromLeaguePosition = orGetSeasonLog.Leagues[0].PromotedClubIds[position - 1];
        else if (orGetSeasonLog.Leagues[0].AllLeaguePositions.Count > position - 1)
          fromLeaguePosition = orGetSeasonLog.Leagues[0].AllLeaguePositions[position - 1];
        else if (this.ID == CompetitionID.CopaLibertadores || this.ID == CompetitionID.CopaSudamerica)
        {
          LeagueData league = LeagueData.GetLeague(1, countryID);
          do
          {
            league.ClubIdList.Shuffle<short>();
            fromLeaguePosition = league.ClubIdList[position - 1];
          }
          while (this.ClubIDs.Contains(fromLeaguePosition));
        }
      }
      else
        fromLeaguePosition = LeagueData.GetLeague(1, countryID).ClubIdList.OrderByDescending<short, byte>((Func<short, byte>) (x => Game.clubData(x).AverageRating)).ThenByDescending<short, short>((Func<short, short>) (x => x)).ToList<short>()[position - 1];
    }
    if (fromLeaguePosition == (short) -1)
      fromLeaguePosition = LeagueData.GetLeague(1, countryID, true).ClubIdList.OrderByDescending<short, byte>((Func<short, byte>) (x => Game.clubData(x).AverageRating)).ThenByDescending<short, short>((Func<short, short>) (x => x)).ToList<short>()[position - 1];
    return fromLeaguePosition;
  }

  private short GetNextBestLeagueClub(CountryAssociationID countryID, int position)
  {
    short clubId = -1;
    bool flag = false;
    string seasonId = Game.instance.g_season.SeasonID;
    if (Game.instance.ChosenCountries.Contains(countryID))
    {
      clubId = position >= 0 ? this.GetClubFromLeaguePosition(countryID, position) : this.GetCupWinnerClub(countryID);
      if (clubId == (short) -1 || this.IsClubAlreadyInContinentalCompetition(clubId))
        flag = true;
    }
    else
      flag = true;
    if (flag)
    {
      List<short> orderedClubs = new List<short>();
      if (Game.instance.ChosenCountries.Contains(countryID))
      {
        string previousSeasonId = Season.GetPreviousSeasonID(seasonId);
        SeasonLog orGetSeasonLog = Season.CreateOrGetSeasonLog(countryID, previousSeasonId);
        if (orGetSeasonLog.Leagues[0].AllLeaguePositions.Count > 0)
          orderedClubs = orGetSeasonLog.Leagues[0].AllLeaguePositions;
      }
      if (orderedClubs.Count == 0)
        orderedClubs = LeagueData.GetLeague(1, countryID).ClubIdList.OrderByDescending<short, byte>((Func<short, byte>) (x => Game.clubData(x).AverageRating)).ThenByDescending<short, short>((Func<short, short>) (x => x)).ToList<short>();
      clubId = this.GetNextBestClub(countryID, orderedClubs, position < 0 ? 0 : position);
    }
    return clubId;
  }

  public bool IsClubAlreadyInContinentalCompetition(short clubId)
  {
    foreach (Competition competition in Game.instance.g_competitions.Values)
    {
      if (!competition.IsInternationalMode)
      {
        if (competition.Stage == CompetitionStage.CupStage)
          return competition.Cup != null && competition.Cup.InCup.Contains(clubId);
        if (competition.Stage == CompetitionStage.GroupStage)
          return competition.ClubIDs != null && competition.ClubIDs.Contains(clubId);
        if (competition.ClubIDs != null && competition.ClubIDs.Contains(clubId) || competition.PlayoffAutoQualifyClubIDs != null && competition.PlayoffAutoQualifyClubIDs.Contains(clubId) || competition.Qualifiers.InCup != null && competition.Qualifiers.InCup.Contains(clubId))
          return true;
      }
    }
    return false;
  }

  private short GetNextBestClub(
    CountryAssociationID countryID,
    List<short> orderedClubs,
    int nextPos = 0)
  {
    short orderedClub;
    bool groupStages;
    do
    {
      orderedClub = orderedClubs[nextPos++];
      groupStages = this.CanAddClubToGroupStages(orderedClub);
    }
    while (!groupStages && nextPos < orderedClubs.Count);
    return groupStages ? orderedClub : (short) -1;
  }

  private short GetBackupClub()
  {
    Continent continentId = Game.instance.ManagedClubCountry.ContinentId;
    if (continentId == Continent.Europe)
    {
      CountryAssociationID countryID = CountryAssociationID.Romania;
      short num = 1;
      short fromLeaguePosition;
      bool flag;
      do
      {
        fromLeaguePosition = this.GetClubFromLeaguePosition(countryID, (int) num++);
        flag = !this.IsClubAlreadyInContinentalCompetition(fromLeaguePosition);
      }
      while (!flag && num < (short) 14);
      if (flag)
        return fromLeaguePosition;
      DebugSM.LogError("ContinentalComp::GetBackupClub() could not find a club");
      return -1;
    }
    DebugSM.LogError("ContinentalComp::GetBackupClub() unsupported continent: " + continentId.ToString());
    return -1;
  }

  private short GetCupWinnerClub(CountryAssociationID countryID)
  {
    string seasonId = Game.instance.g_season.SeasonID;
    string previousSeasonId = Season.GetPreviousSeasonID(seasonId);
    int index = 0;
    short cupWinnerClub;
    if (Game.instance.ChosenCountries.Contains(countryID))
    {
      if (!Season.IsFirstSeason(seasonId, countryID))
      {
        cupWinnerClub = Season.CreateOrGetSeasonLog(countryID, previousSeasonId).CupWinnersClubIds[index];
      }
      else
      {
        List<short> list = LeagueData.GetLeague(1, countryID).ClubIdList.OrderByDescending<short, byte>((Func<short, byte>) (x => Game.clubData(x).AverageRating)).ThenByDescending<short, short>((Func<short, short>) (x => x)).ToList<short>();
        cupWinnerClub = this.GetNextBestClub(countryID, list);
      }
    }
    else
    {
      List<short> list = LeagueData.GetLeague(1, countryID).ClubIdList.OrderByDescending<short, byte>((Func<short, byte>) (x => Game.clubData(x).AverageRating)).ThenByDescending<short, short>((Func<short, short>) (x => x)).ToList<short>();
      cupWinnerClub = this.GetNextBestClub(countryID, list);
    }
    return cupWinnerClub;
  }

  public void PopulateGroupStageTeams(
    string seasonid,
    Dictionary<CountryAssociationID, byte> countries)
  {
    if (Season.IsFirstSeason(seasonid))
      return;
    this.ClubIDs = new List<short>();
    foreach (CountryAssociationID key in countries.Keys)
    {
      int country = (int) countries[key];
      int num = 0;
      LeagueData league = LeagueData.GetLeague(1, key);
      for (int position = 1; position < (int) league.NumClubs; ++position)
      {
        short fromLeaguePosition = this.GetClubFromLeaguePosition(key, position);
        if (!this.ClubIDs.Contains(fromLeaguePosition))
        {
          ++num;
          this.ClubIDs.Add(fromLeaguePosition);
        }
        if (num == country)
          break;
      }
    }
    Dictionary<short, short> dictionary = this.Honours.OrderByDescending<KeyValuePair<short, short>, short>((Func<KeyValuePair<short, short>, short>) (i => i.Key)).Take<KeyValuePair<short, short>>(1).ToDictionary<KeyValuePair<short, short>, short, short>((Func<KeyValuePair<short, short>, short>) (i => i.Key), (Func<KeyValuePair<short, short>, short>) (x => x.Value));
    if (dictionary.Count <= 0)
      return;
    short num1 = dictionary.First<KeyValuePair<short, short>>().Value;
    if (this.ClubIDs.Contains(num1))
      return;
    List<short> clubIds = this.ClubIDs;
    this.ClubIDs.Remove(clubIds[clubIds.Count - 1]);
    this.ClubIDs.Add(num1);
  }

  public void PopulateCopaLibGroupClubs(string seasonid)
  {
    string previousSeasonId = Season.GetPreviousSeasonID(seasonid);
    short clubId = 628;
    short num1 = 462;
    if (Season.IsFirstSeason(seasonid))
      return;
    this.ClubIDs = new List<short>();
    if (Game.instance.g_continental_seasonlog[2].ContainsKey(previousSeasonId))
      clubId = Game.instance.g_continental_seasonlog[2][previousSeasonId];
    if (Game.instance.g_continental_seasonlog[4].ContainsKey(previousSeasonId))
      num1 = Game.instance.g_continental_seasonlog[4][previousSeasonId];
    this.ClubIDs.Add(clubId);
    if ((int) clubId != (int) num1)
      this.ClubIDs.Add(num1);
    foreach (CountryAssociationID key in Competition.CopaLibGroups.Keys)
    {
      int copaLibGroup = (int) Competition.CopaLibGroups[key];
      int num2 = 0;
      if ((int) clubId == (int) num1 && key != Game.clubData(clubId).AssociationId)
      {
        num1 = this.GetClubFromLeaguePosition(key, 1);
        this.ClubIDs.Add(num1);
      }
      LeagueData league = LeagueData.GetLeague(1, key);
      for (int position = 1; position < (int) league.NumClubs; ++position)
      {
        short fromLeaguePosition = this.GetClubFromLeaguePosition(key, position);
        if (!this.ClubIDs.Contains(fromLeaguePosition))
        {
          ++num2;
          this.ClubIDs.Add(fromLeaguePosition);
        }
        if (num2 == copaLibGroup)
          break;
      }
    }
  }

  public void PopulateCopaSudamericanaClubs(string seasonid)
  {
    Competition gCompetition = Game.instance.g_competitions[CompetitionID.CopaLibertadores];
    if (!Season.IsFirstSeason(seasonid))
    {
      this.ClubIDs = new List<short>();
      foreach (CountryAssociationID key in Competition.CopaSubGroups.Keys)
      {
        int copaSubGroup = (int) Competition.CopaSubGroups[key];
        int num = 0;
        int copaLibGroup = (int) Competition.CopaLibGroups[key];
        LeagueData league = LeagueData.GetLeague(1, key);
        for (int position = copaLibGroup; position < (int) league.NumClubs; ++position)
        {
          short fromLeaguePosition = this.GetClubFromLeaguePosition(key, position);
          if (!this.ClubIDs.Contains(fromLeaguePosition) && !gCompetition.ClubIDs.Contains(fromLeaguePosition))
          {
            ++num;
            this.ClubIDs.Add(fromLeaguePosition);
          }
          if (num == copaSubGroup)
            break;
        }
      }
    }
    foreach (CupGroup group in gCompetition.Groups)
      this.ClubIDs.Add(group.TeamIDs[(int) group.ClubIndex[2]]);
  }

  private bool IsClubInCurrentOrGivenCompetition(short clubID, CompetitionID competitionID)
  {
    Competition gCompetition = Game.instance.g_competitions[competitionID];
    return (gCompetition.Qualifiers.InCup.Contains(clubID) || gCompetition.ClubIDs.Contains(clubID) ? 1 : (gCompetition.Cup.InCup.Contains(clubID) ? 1 : 0)) != 0 || this.IsClubInCurrentCompetition(clubID);
  }

  public bool IsClubInCurrentCompetition(short clubID)
  {
    return this.Qualifiers.InCup.Contains(clubID) || this.ClubIDs.Contains(clubID) || this.Cup.InCup.Contains(clubID);
  }

  private bool IsClubInContinentalCompetitionAlready(short clubID)
  {
    switch (this.ID)
    {
      case CompetitionID.UefaEuropaLeague:
        return this.IsClubInCurrentOrGivenCompetition(clubID, CompetitionID.UefaChampionsLeague);
      case CompetitionID.UefaConferenceLeague:
        return this.IsClubInCurrentOrGivenCompetition(clubID, CompetitionID.UefaChampionsLeague) || this.IsClubInCurrentOrGivenCompetition(clubID, CompetitionID.UefaEuropaLeague);
      default:
        return this.IsClubInCurrentCompetition(clubID);
    }
  }

  private bool CanAddClubToGroupStages(short clubID)
  {
    bool flag = this.ClubIDs.Contains(clubID) || this.IsClubInContinentalCompetitionAlready(clubID);
    return clubID != (short) -1 && !flag;
  }

  private void QualifiedForContinentalCup(List<short> clubIds)
  {
    foreach (short clubId in clubIds)
      Game.clubData(clubId).QualifiedForContinentalCup();
  }

  public static bool IsCompetitionInternational(CompetitionID competitionID)
  {
    switch (competitionID)
    {
      case CompetitionID.FifaWorldCup:
      case CompetitionID.Euros:
      case CompetitionID.AfcAsianCup:
      case CompetitionID.CopaAmerica:
      case CompetitionID.AfricaCupOfNations:
        return true;
      default:
        return false;
    }
  }

  private static DateTime GetContinentalCompetitionKickOffTime(
    DateTime date,
    CompetitionID competitionID)
  {
    if (Competition.IsCompetitionInternational(competitionID))
      return new DateTime(date.Year, date.Month, date.Day, 12, 0, 0);
    DateTime competitionKickOffTime = date.Date;
    competitionKickOffTime = competitionKickOffTime.AddHours(20.0);
    return competitionKickOffTime;
  }

  public void CreateCopaSudamericanaKnockoutCup()
  {
    int seed = Game.instance.Random.GetSeed();
    Game.instance.Random.SetSeed((int) (Game.instance.Seed + this.ID));
    this.Stage = CompetitionStage.CupStage;
    this.Cup = new Cup();
    this.Cup.InCup = new List<short>((IEnumerable<short>) this.ClubIDs);
    this.Cup.InCup.Shuffle<short>();
    this.Cup.NumRounds = (byte) 2;
    int num1 = this.Cup.InCup.Count / 2;
    for (int index1 = 0; index1 <= 1; ++index1)
    {
      DateTime competitionKickOffTime = Competition.GetContinentalCompetitionKickOffTime(Schedule.GetFutureYearDate(this.KnockoutConfig[0].FixtureWeekNums[index1], Game.instance.CurrentDate), this.ID);
      string roundName = $"{Translation.GetText("round-of-32")} {Translation.SingularReplace("leg", index1.ToString() + 1.ToString())}";
      this.Cup.Turn.Add(new Turn(competitionKickOffTime, roundName));
      int num2 = 0;
      for (int index2 = 0; index2 < num1; ++index2)
      {
        Fixture fixture1 = new Fixture();
        this.Cup.Turn[index1].Fixture.Add(fixture1);
        if (index1 == 0)
        {
          Fixture fixture2 = fixture1;
          List<short> inCup1 = this.Cup.InCup;
          int index3 = num2;
          int num3 = index3 + 1;
          int homeTeamID = (int) inCup1[index3];
          List<short> inCup2 = this.Cup.InCup;
          int index4 = num3;
          num2 = index4 + 1;
          int awayTeamID = (int) inCup2[index4];
          fixture2.SetTeamsAndStadium((short) homeTeamID, (short) awayTeamID);
        }
        else
          fixture1.SetTeamsAndStadium(this.Cup.Turn[0].Fixture[index2].AwayTeamID, this.Cup.Turn[0].Fixture[index2].HomeTeamID);
        fixture1.competitiontype = eCompetitionType.Continental;
        fixture1.CompetitionID = this.ID;
        fixture1.stadiumid = Club.GetStadiumDataID(fixture1.HomeTeamID);
        fixture1.Time = competitionKickOffTime;
        fixture1.StageName = this.Cup.GetRoundName(index1);
        Game.instance.g_season.Schedule.AddCupFixture(fixture1, fixture1.Time);
      }
    }
    Game.instance.Random.SetSeed(seed);
    if (this.Continents.IndexOf(Game.instance.ManagedClubCountry.ContinentId) == -1)
      return;
    MessageManager.ContiCupRoundDrawn(this.ID);
  }

  public static List<List<short>> CreatePots(List<short> clubids, int numPots, short seededTeam)
  {
    List<List<short>> pots = new List<List<short>>();
    for (int index = 0; index < numPots; ++index)
      pots.Add(new List<short>());
    List<Competition.ClubCoefficientInfo> clubCoefficientInfoList = new List<Competition.ClubCoefficientInfo>();
    int count = clubids.Count;
    for (int index = 0; index < count; ++index)
    {
      if ((int) clubids[index] == (int) seededTeam)
        clubCoefficientInfoList.Add(new Competition.ClubCoefficientInfo()
        {
          clubid = clubids[index],
          coeff = 1000
        });
      else
        clubCoefficientInfoList.Add(new Competition.ClubCoefficientInfo()
        {
          clubid = clubids[index],
          coeff = (int) Game.instance.g_ClubData[(int) clubids[index]].CoEfficient
        });
    }
    int num = count / numPots;
    int index1 = 0;
    for (int index2 = 0; index2 < count; ++index2)
    {
      pots[index1].Add(clubCoefficientInfoList[index2].clubid);
      if (pots[index1].Count == num)
        ++index1;
    }
    for (int index3 = 0; index3 < numPots; ++index3)
      pots[index3].Shuffle<short>();
    return pots;
  }

  public static void DrawNextRoundIfDueDayArrived()
  {
    ManagedClub currentUserClub = Game.CurrentUserClub;
    DateTime currentDate = Game.instance.CurrentDate;
    int month = currentDate.Month;
    int num = 1;
    foreach (Competition continentalComp in Game.instance.g_competitions.Values)
    {
      if (continentalComp.IsCompetitionEuropean())
        num = continentalComp.Qualifiers == null || continentalComp.Qualifiers.Turn.Count != 4 ? 0 : continentalComp.Qualifiers.Turn[3].Date.Day + 1;
      if (continentalComp.StartMonth == month + 1 && currentDate.Day == num && continentalComp.ClubIDs.Contains(currentUserClub.ClubID) && continentalComp.Stage == CompetitionStage.GroupStage)
        GameLoopController.Instance.PauseGameLoopForContinentalDraw(continentalComp);
      else if (continentalComp.Qualifiers != null && continentalComp.Qualifiers.InCup.Contains(currentUserClub.ClubID) && continentalComp.Stage == CompetitionStage.AwaitingPlayoffDraw)
      {
        continentalComp.DrawSecondQualificationRound();
        continentalComp.Qualifiers.CurrentRound = (byte) 2;
        GameLoopController.Instance.PauseGameLoopForCupDraw(continentalComp.Qualifiers);
      }
    }
  }

  public static void ProgressCompetitionIfRequired()
  {
    Season gSeason = Game.instance.g_season;
    foreach (Competition comp in Game.instance.g_competitions.Values)
    {
      switch (comp.Stage)
      {
        case CompetitionStage.NotInitialised:
        case CompetitionStage.InternationalFinal:
          if (comp.ID != CompetitionID.CopaSudamerica)
          {
            comp.CreateCompetition(gSeason.SeasonID);
            continue;
          }
          continue;
        case CompetitionStage.GroupStageComplete:
          Competition.DrawCupFromGroups(comp.ID);
          continue;
        case CompetitionStage.AwaitingCupDraw:
          if (comp.ID == CompetitionID.ScottishLeagueCup)
          {
            Competition.DrawNextRoundForScottishLeagueCup(comp.ID, gSeason.SeasonID, comp.CurrentCupTurnID);
            continue;
          }
          Competition.DrawNextRound(comp.ID, comp.CurrentCupTurnID);
          continue;
        case CompetitionStage.AwaitingPlayoffDraw:
          GameHealthCheck.SetPlayoffSuccessState(comp.ID, false);
          comp.DrawSecondQualificationRound();
          GameHealthCheck.SetPlayoffSuccessState(comp.ID, GameHealthCheck.RunContinentalPlayoffChecks(comp));
          continue;
        case CompetitionStage.LeaguePhaseComplete:
          comp.DrawPlayOffRoundPostLeaguePhase();
          continue;
        default:
          continue;
      }
    }
  }

  public static void DrawCupFromGroups(CompetitionID competitionId)
  {
    Competition.UpdateGroupTables(competitionId);
    List<short> collection1 = new List<short>();
    List<short> collection2 = new List<short>();
    Competition gCompetition1 = Game.instance.g_competitions[competitionId];
    gCompetition1.Stage = CompetitionStage.CupStage;
    List<CupGroup> groups = gCompetition1.Groups;
    for (int index = 0; index < groups.Count; ++index)
    {
      CupGroup cupGroup = groups[index];
      collection1.Add(cupGroup.TeamIDs[(int) cupGroup.ClubIndex[0]]);
      collection2.Add(cupGroup.TeamIDs[(int) cupGroup.ClubIndex[1]]);
    }
    int seed = Game.instance.Random.GetSeed();
    Game.instance.Random.SetSeed((int) (Game.instance.Seed + competitionId));
    Competition gCompetition2 = Game.instance.g_competitions[competitionId];
    bool flag = gCompetition2.KnockoutConfig.Count > 0;
    DateTime date = DateTime.MinValue;
    if (!flag)
    {
      switch (competitionId)
      {
        case CompetitionID.CopaLibertadores:
          DateTime dateTime1 = TimeDateHelpers.GetNthDayOfMonth(2, DayOfWeek.Wednesday, 7, gCompetition1.Groups[0].Turns[0].Date.Year);
          dateTime1 = dateTime1.AddHours(20.0);
          date = dateTime1.AddDays(-1.0);
          break;
        case CompetitionID.AfcChampionsLeague:
          DateTime dateTime2 = TimeDateHelpers.GetNthDayOfMonth(2, DayOfWeek.Wednesday, 8, gCompetition1.Groups[0].Turns[0].Date.Year);
          dateTime2 = dateTime2.AddHours(20.0);
          date = dateTime2.AddDays(-1.0);
          break;
        case CompetitionID.NorthCentralAmerican:
          DateTime dateTime3 = TimeDateHelpers.GetNthDayOfMonth(2, DayOfWeek.Wednesday, 6, gCompetition1.Groups[0].Turns[0].Date.Year);
          dateTime3 = dateTime3.AddHours(20.0);
          date = dateTime3.AddDays(-1.0);
          break;
        default:
          DebugSM.LogError("ContinentalComp::DrawCupFromGroups() - competitionID was outside of the valid range - big problem!");
          break;
      }
    }
    gCompetition1.Cup = new Cup();
    Cup cup = gCompetition1.Cup;
    List<short> collection3 = new List<short>();
    collection3.AddRange((IEnumerable<short>) collection2);
    collection3.AddRange((IEnumerable<short>) collection1);
    cup.InCup = new List<short>((IEnumerable<short>) collection3);
    int num1 = flag ? 1 : 0;
    cup.NumRounds = (byte) 2;
    int num2 = cup.InCup.Count / 2;
    cup.Turn = new List<Turn>();
    int num3 = gCompetition2.KnockoutConfig == null || gCompetition2.KnockoutConfig.Count <= 0 ? 2 : gCompetition2.KnockoutConfig[0].FixtureWeekNums.Count;
    for (int index1 = 0; index1 < num3; ++index1)
    {
      if (flag)
        date = Competition.GetContinentalCompetitionKickOffTime(Schedule.GetFutureYearDate(gCompetition2.KnockoutConfig[0].FixtureWeekNums[index1], Game.instance.CurrentDate), competitionId);
      string knockoutRoundName = Competition.GetKnockoutRoundName(cup.InCup.Count, index1 + 1);
      cup.Turn.Add(new Turn(date, knockoutRoundName));
      cup.Turn[index1].Date = date;
      List<Fixture> fixture1 = cup.Turn[index1].Fixture;
      int index2 = 0;
      for (int index3 = 0; index3 < num2; ++index3)
      {
        fixture1.Add(new Fixture());
        Fixture fixture2 = fixture1[index3];
        if (index1 == 0)
        {
          short homeTeamID;
          short awayTeamID;
          if (index2 % 2 == 0)
          {
            homeTeamID = collection2[index2];
            awayTeamID = collection1[index2 + 1];
          }
          else
          {
            homeTeamID = collection2[index2];
            awayTeamID = collection1[index2 - 1];
          }
          fixture2.SetTeamsAndStadium(homeTeamID, awayTeamID);
          ++index2;
        }
        else
          fixture2.SetTeamsAndStadium(cup.Turn[0].Fixture[index3].AwayTeamID, cup.Turn[0].Fixture[index3].HomeTeamID);
        fixture2.competitiontype = eCompetitionType.Continental;
        fixture2.CompetitionID = competitionId;
        fixture2.stadiumid = Club.GetStadiumDataID(fixture2.HomeTeamID);
        fixture2.Time = date;
        Game.instance.g_season.Schedule.AddCupFixture(fixture2, fixture2.Time);
      }
      if (!flag)
        date = date.AddDays(14.0);
    }
    Game.instance.Random.SetSeed(seed);
    if (gCompetition1.Continents.IndexOf(Game.instance.ManagedClubCountry.ContinentId) != -1)
      MessageManager.ContiCupRoundDrawn(gCompetition1.ID);
    if (gCompetition1.ID != CompetitionID.CopaLibertadores)
      return;
    Game.instance.g_competitions[CompetitionID.CopaSudamerica].CreateCompetition(Game.instance.g_season.SeasonID);
  }

  public static string GetKnockoutRoundName(int clubCount, int legCounter = 0)
  {
    string str = legCounter > 0 ? " Leg " + legCounter.ToString() : string.Empty;
    switch (clubCount)
    {
      case 2:
        return Translation.GetText("final") + str;
      case 4:
        return Translation.GetText("semi-final") + str;
      case 8:
        return Translation.GetText("quarter-final") + str;
      case 16 /*0x10*/:
        return Translation.GetText("round-of-16") + str;
      case 32 /*0x20*/:
        return Translation.GetText("round-of-32") + str;
      default:
        return string.Empty;
    }
  }

  public void DrawPlayOffRoundPostLeaguePhase()
  {
    this.Stage = CompetitionStage.PostLeaguePhasePlayoffs;
    this.Cup = new Cup();
    this.Cup.InCup = this.LeaguePhase.GetTeamsByRank(8, 16 /*0x10*/);
    this.Cup.NumRounds = (byte) 2;
    this.CreateFixturesForPostLeaguePhasePlayoffs();
  }

  private void CreateFixturesForPostLeaguePhasePlayoffs()
  {
    IEnumerable<ScheduleCompetitionFixturesRec> source = (IEnumerable<ScheduleCompetitionFixturesRec>) Game.instance.sqLiteDataService.dbConnection.Table<ScheduleCompetitionFixturesRec>().Where((Expression<Func<ScheduleCompetitionFixturesRec, bool>>) (x => x.CompetitionID == (int) this.ID && x.Stage == 13));
    DateTime competitionKickOffTime = Competition.GetContinentalCompetitionKickOffTime(Schedule.GetFutureYearDate(DateTime.Parse(Game.instance.sqLiteDataService.dbConnection.Table<ScheduleCompetitionRec>().Where((Expression<Func<ScheduleCompetitionRec, bool>>) (x => x.CompetitionID == (int) this.ID)).ElementAt(0).OriginalStartFixtureDate), this.Qualifiers.Turn[0].Date), this.ID);
    int dateOffset1 = source.First<ScheduleCompetitionFixturesRec>().DateOffset;
    int dateOffset2 = source.Last<ScheduleCompetitionFixturesRec>().DateOffset;
    string roundName1 = $"{Translation.GetText("knockout-playoffs")} - {Translation.GetText("leg")} {1}";
    string roundName2 = $"{Translation.GetText("knockout-playoffs")} - {Translation.GetText("leg")} {2}";
    Turn turn1 = new Turn(competitionKickOffTime.AddDays((double) dateOffset1), roundName1);
    Turn turn2 = new Turn(competitionKickOffTime.AddDays((double) dateOffset2), roundName2);
    foreach (ScheduleCompetitionFixturesRec competitionFixturesRec in source)
    {
      Fixture fixture = new Fixture()
      {
        competitiontype = eCompetitionType.Continental,
        CompetitionID = this.ID,
        StageName = "post-league-phase-playoffs"
      };
      if (competitionFixturesRec.DateOffset == dateOffset1)
      {
        fixture.Time = turn1.Date;
        turn1.Fixture.Add(fixture);
      }
      else
      {
        fixture.Time = turn2.Date;
        turn2.Fixture.Add(fixture);
      }
      fixture.SetTeamsAndStadium(this.Cup.InCup[competitionFixturesRec.TeamOneOrdinal], this.Cup.InCup[competitionFixturesRec.TeamTwoOrdinal]);
      Game.instance.g_season.Schedule.AddCupFixture(fixture, fixture.Time);
    }
    this.Cup.Turn.Add(turn1);
    this.Cup.Turn.Add(turn2);
  }

  private void SendEuropeanInboxMessageForLeaguePhaseComplete()
  {
    short currentUserClubId = Game.GetCurrentUserClubID();
    if (this.LeaguePhase.GetTeamsByRank(0, 8).Contains(currentUserClubId))
      MessageManager.LeaguePhaseQualifyRoundSixteen(this.ID);
    else if (this.LeaguePhase.GetTeamsByRank(8, 16 /*0x10*/).Contains(currentUserClubId))
    {
      MessageManager.LeaguePhaseQualifyPlayOffs(this.ID);
    }
    else
    {
      if (!this.LeaguePhase.GetTeamsByRank(24, 12).Contains(currentUserClubId))
        return;
      MessageManager.LeaguePhaseElimination(this.ID);
    }
  }

  private static void PostFixtureLeaguePhase(Fixture fixture, Competition competition)
  {
    competition.LeaguePhase.UpdateAfterFixturePlayed(fixture);
    Economy.AwardLeaguePhasePostMatchPrize(fixture, competition.ID);
    if (!competition.LeaguePhase.Finished)
      return;
    competition.ProcessLeagueStageFinished();
  }

  private void ProcessLeagueStageFinished()
  {
    this.Stage = CompetitionStage.LeaguePhaseComplete;
    this.SendEuropeanInboxMessageForLeaguePhaseComplete();
    this.LeaguePhase.ProcessLeaguePhaseFinishedPrizes(this.ID);
  }

  private static void PostFixtureLeaguePhasePlayoffs(Fixture fixture, Competition competition)
  {
    Turn turn1 = competition.Cup.Turn[0];
    Turn turn2 = competition.Cup.Turn[1];
    if (turn1.AllFixturesPlayed && turn2.AllFixturesPlayed)
    {
      competition.Stage = CompetitionStage.AwaitingCupDraw;
      competition.CurrentCupTurnID = 1;
      for (int index = 0; index < turn1.Fixture.Count; ++index)
      {
        Fixture fixture1 = turn1.Fixture[index];
        Fixture fixture2 = turn2.Fixture[index];
        int num1 = (int) fixture1.homeActualScore + (int) fixture2.awayActualScore > (int) fixture1.awayActualScore + (int) fixture2.homeActualScore ? 1 : 0;
        if (num1 == 0)
        {
          int awayTeamId = (int) fixture1.AwayTeamID;
        }
        else
        {
          int homeTeamId = (int) fixture1.HomeTeamID;
        }
        short num2 = num1 != 0 ? fixture1.AwayTeamID : fixture1.HomeTeamID;
        competition.Cup.InCup.Remove(num2);
      }
      List<short> teamsByRank = competition.LeaguePhase.GetTeamsByRank(0, 8);
      competition.Cup.InCup.AddRange((IEnumerable<short>) teamsByRank);
    }
    else
    {
      if (!turn1.Fixture.Contains(fixture))
        return;
      for (int index = 0; index < turn2.NumFixtures; ++index)
      {
        Fixture fixture3 = turn2.Fixture[index];
        if ((int) fixture3.HomeTeamID == (int) fixture.AwayTeamID && (int) fixture3.AwayTeamID == (int) fixture.HomeTeamID)
        {
          fixture3.setleg1Score((sbyte) fixture.homeScore, (sbyte) fixture.awayScore);
          break;
        }
      }
    }
  }

  public static bool AreGroupGamesFinished(CompetitionID competitionID)
  {
    bool flag = true;
    List<CupGroup> groups = Game.instance.g_competitions[competitionID].Groups;
    for (int index1 = 0; index1 < groups.Count & flag; ++index1)
    {
      CupGroup cupGroup = groups[index1];
      for (int index2 = 0; index2 < cupGroup.Turns.Count & flag; ++index2)
      {
        int numFixtures = cupGroup.Turns[index2].NumFixtures;
        for (int index3 = 0; index3 < numFixtures; ++index3)
        {
          if (!cupGroup.Turns[index2].Fixture[index3].IsPlayed)
          {
            flag = false;
            break;
          }
        }
      }
    }
    return flag;
  }

  private static void PostFixtureGroupStage(Fixture fixture, Competition competition)
  {
    Competition.UpdateGroupTables(fixture.CompetitionID);
    Economy.AwardGroupStagePrizeMoneyForContinentalResult(fixture, competition.ID);
    if (!Competition.AreGroupGamesFinished(fixture.CompetitionID))
      return;
    competition.Stage = CompetitionStage.GroupStageComplete;
    foreach (CupGroup group in competition.Groups)
    {
      short currentUserClubId = Game.GetCurrentUserClubID();
      if ((int) group.TeamIDs[0] == (int) currentUserClubId || (int) group.TeamIDs[1] == (int) currentUserClubId)
        Economy.AwardPrizeMoneyForContinentalCompetition(competition.ID, PrizeType.GroupTopTwo);
    }
  }

  private static void PostFixtureQualifierRoundOneStage(Fixture fixture, Competition competition)
  {
    Cup qualifiers = competition.Qualifiers;
    int index1 = 0;
    Turn turn = (Turn) null;
    int index2 = 0;
    int num1 = 0;
    for (int index3 = qualifiers.Turn.Count - 1; index3 >= 0; --index3)
    {
      num1 = qualifiers.Turn[index3].NumFixtures;
      for (int index4 = 0; index4 < num1; ++index4)
      {
        if ((int) qualifiers.Turn[index3].Fixture[index4].HomeTeamID == (int) fixture.HomeTeamID && (int) qualifiers.Turn[index3].Fixture[index4].AwayTeamID == (int) fixture.AwayTeamID)
        {
          index1 = index3;
          turn = qualifiers.Turn[index1];
          index2 = index4;
          competition.CurrentQualifierTurnID = index1;
          break;
        }
      }
      if (turn != null)
        break;
    }
    if (index1 % 2 == 1)
    {
      Fixture fixture1 = qualifiers.Turn[index1 - 1].Fixture[index2];
      int index5 = 1;
      int index6 = 0;
      if ((int) fixture1.HomeTeamID == (int) fixture.HomeTeamID)
      {
        index5 = 0;
        index6 = 1;
        DebugSM.LogError($"NEWCOMPS_postfixture() - continental 2nd leg game between {Club.GetName(fixture.HomeTeamID, true)} and {Club.GetName(fixture.AwayTeamID, true)} appears to have been played at the same venue as the first leg. Please let Jim have a copy of your save game! (Bug 1354)");
      }
      Fixture2LegHelper fixture2LegHelper = new Fixture2LegHelper(fixture);
      int num2 = fixture2LegHelper.homeInLeg1OverallAggregate();
      int num3 = fixture2LegHelper.awayInLeg1OverallAggregate();
      if (num2 > num3)
        Competition.RemoveClubFromFirstRoundQualifiersInCup(competition, fixture.TeamID(index6));
      else if (num3 > num2)
        Competition.RemoveClubFromFirstRoundQualifiersInCup(competition, fixture.TeamID(index5));
      else if (fixture.homePenalties > (short) 0 || fixture.awayPenalties > (short) 0)
      {
        if ((int) fixture.homePenalties > (int) fixture.awayPenalties)
          Competition.RemoveClubFromFirstRoundQualifiersInCup(competition, fixture.AwayTeamID);
        else
          Competition.RemoveClubFromFirstRoundQualifiersInCup(competition, fixture.HomeTeamID);
      }
      else
      {
        short currentUserClubId = Game.GetCurrentUserClubID();
        if ((int) fixture.HomeTeamID == (int) currentUserClubId)
          Competition.RemoveClubFromFirstRoundQualifiersInCup(competition, fixture.AwayTeamID);
        else if ((int) fixture.AwayTeamID == (int) currentUserClubId)
        {
          Competition.RemoveClubFromFirstRoundQualifiersInCup(competition, fixture.HomeTeamID);
        }
        else
        {
          short clubID = fixture.TeamID(Game.instance.Random.GetRand(0, 1));
          Competition.RemoveClubFromFirstRoundQualifiersInCup(competition, clubID);
        }
      }
      bool flag = true;
      for (int index7 = 0; index7 < num1; ++index7)
      {
        if (!turn.Fixture[index7].IsPlayed)
        {
          flag = false;
          break;
        }
      }
      if (!flag)
        return;
      competition.Stage = CompetitionStage.AwaitingPlayoffDraw;
    }
    else
    {
      for (int index8 = 0; index8 < qualifiers.Turn[index1 + 1].NumFixtures; ++index8)
      {
        Fixture fixture2 = qualifiers.Turn[index1 + 1].Fixture[index8];
        if ((int) fixture2.HomeTeamID == (int) fixture.AwayTeamID && (int) fixture2.AwayTeamID == (int) fixture.HomeTeamID)
        {
          fixture2.setleg1Score((sbyte) fixture.homeScore, (sbyte) fixture.awayScore);
          break;
        }
      }
    }
  }

  private static void RemoveClubFromFirstRoundQualifiersInCup(Competition competition, short clubID)
  {
    int index = competition.Qualifiers.InCup.IndexOf(clubID);
    if (index == -1)
      return;
    short num = competition.Qualifiers.InCup[index];
    competition.QualifierFirstRoundDropdownClubs.Add(num);
    competition.Qualifiers.InCup.Remove(num);
  }

  private static void RemoveClubFromSecondRoundQualifiersInCup(
    Competition competition,
    short clubID)
  {
    int index = competition.Qualifiers.InCup.IndexOf(clubID);
    if (index == -1)
      return;
    short num = competition.Qualifiers.InCup[index];
    competition.QualifierSecondRoundDropdownClubs.Add(num);
    competition.Qualifiers.InCup.Remove(num);
    if ((int) num != (int) Game.GetCurrentUserClubID())
      return;
    Economy.AwardPrizeMoneyForContinentalCompetition(competition.ID, PrizeType.QualifierLoss);
  }

  private static void PostFixtureQualifierPlayoffStage(Fixture fixture, Competition competition)
  {
    Cup qualifiers = competition.Qualifiers;
    int index1 = 0;
    Turn turn = (Turn) null;
    int index2 = 0;
    int num1 = 0;
    for (int index3 = qualifiers.Turn.Count - 1; index3 >= 0; --index3)
    {
      num1 = qualifiers.Turn[index3].NumFixtures;
      for (int index4 = 0; index4 < num1; ++index4)
      {
        if ((int) qualifiers.Turn[index3].Fixture[index4].HomeTeamID == (int) fixture.HomeTeamID && (int) qualifiers.Turn[index3].Fixture[index4].AwayTeamID == (int) fixture.AwayTeamID)
        {
          index1 = index3;
          turn = qualifiers.Turn[index1];
          index2 = index4;
          competition.CurrentQualifierTurnID = index1;
          break;
        }
      }
      if (turn != null)
        break;
    }
    if (index1 % 2 == 1)
    {
      Fixture fixture1 = qualifiers.Turn[index1 - 1].Fixture[index2];
      int homeTeamId1 = (int) fixture1.HomeTeamID;
      int index5 = 1;
      int index6 = 0;
      int homeTeamId2 = (int) fixture.HomeTeamID;
      if (homeTeamId1 == homeTeamId2)
      {
        index5 = 0;
        index6 = 1;
        DebugSM.LogError($"NEWCOMPS_postfixture() - continental 2nd leg game between {Club.GetName(fixture.HomeTeamID, true)} and {Club.GetName(fixture.AwayTeamID, true)} appears to have been played at the same venue as the first leg. Please let Jim have a copy of your save game! (Bug 1354)");
      }
      int num2 = (int) fixture1.homeScore + (int) fixture.score[index5];
      int num3 = (int) fixture1.awayScore + (int) fixture.score[index6];
      if (num2 > num3)
        Competition.RemoveClubFromSecondRoundQualifiersInCup(competition, fixture.TeamID(index6));
      else if (num3 > num2)
        Competition.RemoveClubFromSecondRoundQualifiersInCup(competition, fixture.TeamID(index5));
      else if (fixture.homePenalties > (short) 0 || fixture.awayPenalties > (short) 0)
      {
        if ((int) fixture.homePenalties > (int) fixture.awayPenalties)
          Competition.RemoveClubFromSecondRoundQualifiersInCup(competition, fixture.AwayTeamID);
        else
          Competition.RemoveClubFromSecondRoundQualifiersInCup(competition, fixture.HomeTeamID);
      }
      else
        Competition.RemoveClubFromSecondRoundQualifiersInCup(competition, fixture.HomeTeamID);
      bool flag = true;
      for (int index7 = 0; index7 < num1; ++index7)
      {
        if (!turn.Fixture[index7].IsPlayed)
        {
          flag = false;
          break;
        }
      }
      if (!flag)
        return;
      switch (competition.ID)
      {
        case CompetitionID.UefaChampionsLeague:
          competition.CreateLeaguePhaseForChampionsLeague();
          break;
        case CompetitionID.UefaEuropaLeague:
          competition.CreateLeaguePhaseForEuropaLeague();
          break;
        case CompetitionID.UefaConferenceLeague:
          competition.CreateLeaguePhaseForEuropaConferenceLeague();
          break;
        default:
          competition.ClubIDs.AddRange((IEnumerable<short>) qualifiers.InCup);
          Competition.CreateGroups(competition, Game.instance.g_season.SeasonID, (short) 0);
          break;
      }
    }
    else
    {
      for (int index8 = 0; index8 < qualifiers.Turn[index1 + 1].NumFixtures; ++index8)
      {
        Fixture fixture2 = qualifiers.Turn[index1 + 1].Fixture[index8];
        if ((int) fixture2.HomeTeamID == (int) fixture.AwayTeamID && (int) fixture2.AwayTeamID == (int) fixture.HomeTeamID)
        {
          fixture2.setleg1Score((sbyte) fixture.homeScore, (sbyte) fixture.awayScore);
          break;
        }
      }
    }
  }

  public static void PostFixtureScottishCupKnockoutStage(Fixture fixture, Competition competition)
  {
    Turn turn = (Turn) null;
    int num1 = 0;
    for (int index1 = competition.Cup.Turn.Count - 1; index1 >= 0; --index1)
    {
      num1 = competition.Cup.Turn[index1].NumFixtures;
      for (int index2 = 0; index2 < num1; ++index2)
      {
        if ((int) competition.Cup.Turn[index1].Fixture[index2].HomeTeamID == (int) fixture.HomeTeamID && (int) competition.Cup.Turn[index1].Fixture[index2].AwayTeamID == (int) fixture.AwayTeamID)
        {
          turn = competition.Cup.Turn[index1];
          competition.CurrentCupTurnID = index1;
          break;
        }
      }
      if (turn != null)
        break;
    }
    short num2 = fixture.HomeTeamID;
    if ((int) fixture.homeActualScore >= (int) fixture.awayActualScore)
      num2 = fixture.AwayTeamID;
    competition.Cup.InCup.Remove(num2);
    bool flag = true;
    for (int index = 0; index < num1; ++index)
    {
      if (!turn.Fixture[index].IsPlayed)
      {
        flag = false;
        break;
      }
    }
    if (!flag)
      return;
    competition.Stage = CompetitionStage.AwaitingCupDraw;
  }

  private static void PostFixtureKnockoutStage(Fixture fixture, Competition competition)
  {
    short currentUserClubId = Game.GetCurrentUserClubID();
    if (competition.Cup.InCup.Count == 2)
    {
      int num1 = (int) fixture.homeScore + (int) fixture.homePenalties > (int) fixture.awayScore + (int) fixture.awayPenalties ? 1 : 0;
      int index1 = num1 != 0 ? 0 : 1;
      int index2 = num1 != 0 ? 1 : 0;
      string competitionName = Helpers.GetCompetitionName(fixture.competitiontype, fixture.CompetitionID);
      switch (competition.ID)
      {
        case CompetitionID.UefaChampionsLeague:
        case CompetitionID.UefaEuropaLeague:
        case CompetitionID.CopaLibertadores:
        case CompetitionID.AfcChampionsLeague:
        case CompetitionID.CopaSudamerica:
        case CompetitionID.UefaSuperCup:
        case CompetitionID.NorthCentralAmerican:
          Game.clubData(fixture.TeamID(index1)).WonContinentalCup(competitionName);
          Game.clubData(fixture.TeamID(index2)).ContinentalCupRunnerUp(competitionName);
          break;
        case CompetitionID.ScottishLeagueCup:
          Game.clubData(fixture.TeamID(index1)).WonDomesticCup();
          break;
      }
      competition.RemoveFromCup(competition.Cup.InCup.IndexOf(fixture.TeamID(index2)));
      if (currentUserClubId != (short) -1)
      {
        if ((int) currentUserClubId == (int) competition.Cup.InCup[0])
        {
          int num2 = Economy.AwardPrizeMoneyForContinentalCompetition(competition.ID, PrizeType.Winner);
          ModalController.Instance().ShowCompetitionWinnersModal(fixture.competitiontype, num2, fixture.CompetitionID);
          AnalyticsController.TrackCupWonEvent(fixture.CompetitionName);
          MessageManager.ContiCupFinalWon(competition.ID, fixture, num2);
          ObjectivesController.Instance.UpdateObjectivesPostContinentalWin(fixture.CompetitionID);
          Game.instance.ManagedClubProfile.AddContinentalTrophy(competition.ID);
          Game.instance.ManagedClubProfile.CurrentClubConfidence.AwardCompetitionWinConfidence(eCompetitionType.Continental);
          Game.instance.ManagerController.UserManager.AdjustRating(1);
        }
        else if ((int) fixture.TeamID(index2) == (int) currentUserClubId)
          Economy.AwardPrizeMoneyForContinentalCompetition(competition.ID, PrizeType.RunnerUp);
        MessageManager.ContiCupFinalResult(competition.ID, fixture);
      }
      if (Game.instance.g_continental_seasonlog[(int) competition.ID] == null)
        Game.instance.g_continental_seasonlog[(int) competition.ID] = new ContinentalSeasonLogDictionary();
      Game.instance.g_continental_seasonlog[(int) competition.ID].Add(competition.SeasonID, fixture.TeamID(index1));
      new HonoursHelper().AddWinnerToHonours(competition, fixture.TeamID(index1), Game.instance.g_season.SeasonID);
      if (Game.instance.g_competitions.Keys.Min<CompetitionID>() != competition.ID)
        return;
      ObjectivesController.Instance.UpdateClubObjective(ClubObjectiveSubType.WinContComp);
      Awards.CalculateAnnualContinentalAwards();
    }
    else
    {
      int index3 = 0;
      Turn turn = (Turn) null;
      int index4 = 0;
      int num3 = 0;
      for (int index5 = competition.Cup.Turn.Count - 1; index5 >= 0; --index5)
      {
        num3 = competition.Cup.Turn[index5].NumFixtures;
        for (int index6 = 0; index6 < num3; ++index6)
        {
          if ((int) competition.Cup.Turn[index5].Fixture[index6].HomeTeamID == (int) fixture.HomeTeamID && (int) competition.Cup.Turn[index5].Fixture[index6].AwayTeamID == (int) fixture.AwayTeamID)
          {
            index3 = index5;
            turn = competition.Cup.Turn[index3];
            index4 = index6;
            competition.CurrentCupTurnID = index3;
            break;
          }
        }
        if (turn != null)
          break;
      }
      if (index3 % 2 == 1)
      {
        Fixture fixture1 = competition.Cup.Turn[index3 - 1].Fixture[index4];
        int homeTeamId1 = (int) fixture1.HomeTeamID;
        int index7 = 1;
        int index8 = 0;
        int homeTeamId2 = (int) fixture.HomeTeamID;
        if (homeTeamId1 == homeTeamId2)
        {
          index7 = 0;
          index8 = 1;
          DebugSM.LogError($"NEWCOMPS_postfixture() - continental 2nd leg game between {Club.GetName(fixture.HomeTeamID, true)} and {Club.GetName(fixture.AwayTeamID, true)} appears to have been played at the same venue as the first leg. Please let Jim have a copy of your save game! (Bug 1354)");
        }
        int num4 = (int) fixture1.homeScore + (int) fixture.score[index7];
        int num5 = (int) fixture1.awayScore + (int) fixture.score[index8];
        short num6 = -1;
        if (num4 > num5)
        {
          int index9 = competition.Cup.InCup.IndexOf(fixture.TeamID(index8));
          num6 = fixture.TeamID(index7);
          competition.RemoveFromCup(index9);
        }
        else if (num5 > num4)
        {
          int index10 = competition.Cup.InCup.IndexOf(fixture.TeamID(index7));
          num6 = fixture.TeamID(index8);
          competition.RemoveFromCup(index10);
        }
        else if (fixture.homePenalties > (short) 0 || fixture.awayPenalties > (short) 0)
        {
          if ((int) fixture.homePenalties > (int) fixture.awayPenalties)
          {
            int index11 = competition.Cup.InCup.IndexOf(fixture.AwayTeamID);
            num6 = fixture.HomeTeamID;
            competition.RemoveFromCup(index11);
          }
          else
          {
            int index12 = competition.Cup.InCup.IndexOf(fixture.HomeTeamID);
            num6 = fixture.AwayTeamID;
            competition.RemoveFromCup(index12);
          }
        }
        else if ((int) fixture.HomeTeamID == (int) currentUserClubId)
        {
          int index13 = competition.Cup.InCup.IndexOf(fixture.AwayTeamID);
          competition.RemoveFromCup(index13);
        }
        else if ((int) fixture.AwayTeamID == (int) currentUserClubId)
        {
          int index14 = competition.Cup.InCup.IndexOf(fixture.HomeTeamID);
          competition.RemoveFromCup(index14);
        }
        else
        {
          int index15 = competition.Cup.InCup.IndexOf(fixture.TeamID(Game.instance.Random.GetRand(0, 1)));
          competition.RemoveFromCup(index15);
        }
        if (competition.Cup.InCup.Count <= 2)
        {
          if ((int) num6 == (int) currentUserClubId)
            Economy.AwardPrizeMoneyForContinentalCompetition(competition.ID, PrizeType.Final);
        }
        else
        {
          int count1 = competition.Cup.InCup.Count;
          if (count1 <= 4 && count1 > 2)
          {
            if ((int) num6 == (int) currentUserClubId)
              Economy.AwardPrizeMoneyForContinentalCompetition(competition.ID, PrizeType.SemiFinal);
          }
          else
          {
            int count2 = competition.Cup.InCup.Count;
            if (count2 <= 8 && count2 > 4)
            {
              if ((int) num6 == (int) currentUserClubId)
                Economy.AwardPrizeMoneyForContinentalCompetition(competition.ID, PrizeType.QuarterFinal);
            }
            else
            {
              int count3 = competition.Cup.InCup.Count;
              if (count3 <= 16 /*0x10*/ && count3 > 8 && (int) num6 == (int) currentUserClubId)
                Economy.AwardPrizeMoneyForContinentalCompetition(competition.ID, PrizeType.RoundOf16);
            }
          }
        }
        bool flag = true;
        for (int index16 = 0; index16 < num3; ++index16)
        {
          if (!turn.Fixture[index16].IsPlayed)
          {
            flag = false;
            break;
          }
        }
        if (!flag)
          return;
        competition.Stage = CompetitionStage.AwaitingCupDraw;
      }
      else
      {
        for (int index17 = 0; index17 < competition.Cup.Turn[index3 + 1].NumFixtures; ++index17)
        {
          Fixture fixture2 = competition.Cup.Turn[index3 + 1].Fixture[index17];
          if ((int) fixture2.HomeTeamID == (int) fixture.AwayTeamID && (int) fixture2.AwayTeamID == (int) fixture.HomeTeamID)
          {
            fixture2.setleg1Score((sbyte) fixture.homeScore, (sbyte) fixture.awayScore);
            break;
          }
        }
      }
    }
  }

  public static void PostFixture(Fixture fixture)
  {
    Competition gCompetition = Game.instance.g_competitions[fixture.CompetitionID];
    if (gCompetition.Stage == CompetitionStage.GroupStage)
      Competition.PostFixtureGroupStage(fixture, gCompetition);
    else if (gCompetition.Stage == CompetitionStage.LeaguePhase)
      Competition.PostFixtureLeaguePhase(fixture, gCompetition);
    else if (gCompetition.Stage == CompetitionStage.PostLeaguePhasePlayoffs)
      Competition.PostFixtureLeaguePhasePlayoffs(fixture, gCompetition);
    else if (gCompetition.Stage == CompetitionStage.Qualifiers)
      Competition.PostFixtureQualifierRoundOneStage(fixture, gCompetition);
    else if (gCompetition.Stage == CompetitionStage.QualifierPlayOffs)
      Competition.PostFixtureQualifierPlayoffStage(fixture, gCompetition);
    else if (gCompetition.ID == CompetitionID.ScottishLeagueCup && gCompetition.Stage == CompetitionStage.CupStage && gCompetition.Cup.InCup.Count > 2)
      Competition.PostFixtureScottishCupKnockoutStage(fixture, gCompetition);
    else
      Competition.PostFixtureKnockoutStage(fixture, gCompetition);
  }

  private void RemoveFromCup(int index)
  {
    if (index == -1)
      return;
    this.Cup.InCup.RemoveAt(index);
  }

  private static void DrawContinentalCupFinal(Competition competition, int nextTurnIx)
  {
    competition.Cup.Turn.Add(new Turn(Competition.GetKnockoutRoundName(competition.Cup.InCup.Count)));
    if (competition.KnockoutConfig.Count > 0)
    {
      ContinentalRound continentalRound = competition.KnockoutConfig[nextTurnIx / 2];
      competition.Cup.Turn[nextTurnIx].Date = Schedule.GetFutureYearDate(continentalRound.FixtureWeekNums[nextTurnIx % 2], Game.instance.CurrentDate);
      competition.Cup.Turn[nextTurnIx].Date = Competition.GetContinentalCompetitionKickOffTime(competition.Cup.Turn[nextTurnIx].Date, competition.ID);
    }
    else if (competition.Continents.Contains(Continent.SouthAmerica))
    {
      competition.Cup.Turn[nextTurnIx].Date = competition.Cup.Turn[nextTurnIx - 1].Date.AddMonths(1);
      Turn turn = competition.Cup.Turn[nextTurnIx];
      int month = competition.Cup.Turn[nextTurnIx].Date.Month;
      DateTime dateTime1 = competition.Cup.Turn[nextTurnIx].Date;
      int year = dateTime1.Year;
      dateTime1 = TimeDateHelpers.GetNthDayOfMonth(2, DayOfWeek.Wednesday, month, year);
      DateTime dateTime2 = dateTime1.AddHours(20.0);
      turn.Date = dateTime2;
    }
    else
    {
      competition.Cup.Turn[nextTurnIx].Date = competition.Cup.Turn[nextTurnIx - 1].Date.AddMonths(1);
      Turn turn = competition.Cup.Turn[nextTurnIx];
      int month = competition.Cup.Turn[nextTurnIx].Date.Month;
      DateTime dateTime3 = competition.Cup.Turn[nextTurnIx].Date;
      int year = dateTime3.Year;
      dateTime3 = TimeDateHelpers.GetNthDayOfMonth(2, DayOfWeek.Wednesday, month, year);
      DateTime dateTime4 = dateTime3.AddHours(20.0);
      turn.Date = dateTime4;
    }
    competition.Cup.Turn[nextTurnIx].Fixture.Add(new Fixture());
    competition.Cup.Turn[nextTurnIx].Fixture[0].SetTeamsAndStadium(competition.Cup.InCup[0], competition.Cup.InCup[1]);
    competition.Cup.Turn[nextTurnIx].Fixture[0].dateoffset = 0;
    competition.Cup.Turn[nextTurnIx].Fixture[0].competitiontype = eCompetitionType.Continental;
    competition.Cup.Turn[nextTurnIx].Fixture[0].CompetitionID = competition.ID;
    competition.Cup.Turn[nextTurnIx].Fixture[0].finalCompetitionFixture = true;
    competition.Cup.Turn[nextTurnIx].Fixture[0].StageName = competition.Cup.GetRoundName((int) competition.Cup.CurrentRound);
    competition.Cup.Turn[nextTurnIx].Fixture[0].stadiumid = competition.StadiumIDs.Count <= 0 ? 1 : competition.StadiumIDs[Game.instance.Random.GetRand(0, competition.StadiumIDs.Count - 1)];
    Game.instance.g_season.Schedule.AddCupFixture(competition.Cup.Turn[nextTurnIx].Fixture[0], competition.Cup.Turn[nextTurnIx].Date);
    competition.Stage = CompetitionStage.CupStage;
    ++competition.Cup.CurrentRound;
  }

  public static void DrawNextRound(CompetitionID compid, int currentTurnID)
  {
    int seed = Game.instance.Random.GetSeed();
    Game.instance.Random.SetSeed((int) (compid + currentTurnID));
    Competition gCompetition = Game.instance.g_competitions[compid];
    Cup cup = gCompetition.Cup;
    int num1 = currentTurnID + 1;
    bool flag = gCompetition.KnockoutConfig.Count > 0;
    if (flag)
    {
      int numTeams = (int) gCompetition.KnockoutConfig[num1 / 2].NumTeams;
      int count = cup.InCup.Count;
    }
    if (cup.InCup.Count == 2)
    {
      Competition.DrawContinentalCupFinal(gCompetition, num1);
    }
    else
    {
      cup.Turn.Add(new Turn(Competition.GetKnockoutRoundName(cup.InCup.Count, 1)));
      List<short> list = new List<short>((IEnumerable<short>) cup.InCup);
      if (flag)
      {
        ContinentalRound continentalRound = gCompetition.KnockoutConfig[num1 / 2];
        cup.Turn[num1].Date = Schedule.GetFutureYearDate(continentalRound.FixtureWeekNums[num1 % 2], Game.instance.CurrentDate);
        cup.Turn[num1].Date = Competition.GetContinentalCompetitionKickOffTime(cup.Turn[num1].Date, compid);
      }
      else
      {
        cup.Turn[num1].Date = cup.Turn[num1 - 1].Date.AddMonths(1);
        cup.Turn[num1].Date = TimeDateHelpers.GetNthDayOfMonth(2, DayOfWeek.Tuesday, cup.Turn[num1].Date.Month, cup.Turn[num1].Date.Year).AddHours(20.0);
      }
      int num2 = cup.InCup.Count / 2;
      for (int index1 = 0; index1 < num2; ++index1)
      {
        cup.Turn[num1].Fixture.Add(new Fixture());
        short homeTeamID = list.Pop<short>();
        int index2 = list.Count - 1;
        short awayTeamID = list[index2];
        list.RemoveAt(index2);
        cup.Turn[num1].Fixture[index1].SetTeamsAndStadium(homeTeamID, awayTeamID);
        cup.Turn[num1].Fixture[index1].StageName = cup.GetRoundName((int) cup.CurrentRound);
        cup.Turn[num1].Fixture[index1].dateoffset = 0;
        cup.Turn[num1].Fixture[index1].competitiontype = eCompetitionType.Continental;
        cup.Turn[num1].Fixture[index1].CompetitionID = compid;
        Game.instance.g_season.Schedule.AddCupFixture(cup.Turn[num1].Fixture[index1], cup.Turn[num1].Date);
      }
      int index3 = num1 + 1;
      cup.Turn.Add(new Turn(Competition.GetKnockoutRoundName(cup.InCup.Count, 2)));
      if (flag)
      {
        ContinentalRound continentalRound = gCompetition.KnockoutConfig[index3 / 2];
        cup.Turn[index3].Date = Schedule.GetFutureYearDate(continentalRound.FixtureWeekNums[index3 % 2], Game.instance.CurrentDate);
        cup.Turn[index3].Date = Competition.GetContinentalCompetitionKickOffTime(cup.Turn[index3].Date, compid);
      }
      else
      {
        Turn turn = cup.Turn[index3];
        DateTime dateTime1 = cup.Turn[index3 - 1].Date;
        int month = dateTime1.Month;
        dateTime1 = cup.Turn[index3 - 1].Date;
        int year = dateTime1.Year;
        dateTime1 = TimeDateHelpers.GetNthDayOfMonth(4, DayOfWeek.Tuesday, month, year);
        DateTime dateTime2 = dateTime1.AddHours(20.0);
        turn.Date = dateTime2;
      }
      int num3 = cup.InCup.Count / 2;
      for (int index4 = 0; index4 < num3; ++index4)
      {
        cup.Turn[index3].Fixture.Add(new Fixture());
        short awayTeamId = cup.Turn[index3 - 1].Fixture[index4].AwayTeamID;
        short homeTeamId = cup.Turn[index3 - 1].Fixture[index4].HomeTeamID;
        cup.Turn[index3].Fixture[index4].SetTeamsAndStadium(awayTeamId, homeTeamId);
        cup.Turn[index3].Fixture[index4].dateoffset = 2;
        cup.Turn[index3].Fixture[index4].competitiontype = eCompetitionType.Continental;
        cup.Turn[index3].Fixture[index4].CompetitionID = compid;
        cup.Turn[index3].Fixture[index4].StageName = cup.GetRoundName((int) cup.CurrentRound);
        Game.instance.g_season.Schedule.AddCupFixture(cup.Turn[index3].Fixture[index4], cup.Turn[index3].Date);
      }
      if (Game.instance.g_competitions[compid].Continents.IndexOf(Game.instance.ManagedClubCountry.ContinentId) != -1)
        MessageManager.ContiCupRoundDrawn(compid);
      gCompetition.Stage = CompetitionStage.CupStage;
      ++cup.CurrentRound;
    }
    Game.instance.Random.SetSeed(seed);
  }

  public void DrawSecondQualificationRound()
  {
    Game.instance.Random.SetSeed((int) this.ID);
    int index1 = this.CurrentQualifierTurnID + 1;
    this.AddAutoPlayoffClubs();
    this.Qualifiers.InCup.Shuffle<short>();
    this.Qualifiers.Turn.Add(new Turn($"{Translation.SingularReplace("qualification-round", "2")} - {Translation.SingularReplace("leg", "1")}"));
    DateTime competitionKickOffTime1 = Competition.GetContinentalCompetitionKickOffTime(Schedule.GetFutureYearDate(this.QualifiersConfig[1].FixtureWeekNums[0], Game.instance.CurrentDate), this.ID);
    this.Qualifiers.Turn[index1].Date = competitionKickOffTime1;
    int num1 = this.Qualifiers.InCup.Count / 2;
    int num2 = 0;
    int num3 = 0;
    while (num2 < num1)
    {
      Fixture fixture1 = new Fixture()
      {
        dateoffset = 0,
        competitiontype = eCompetitionType.Continental,
        CompetitionID = this.ID,
        StageName = "Qualifier"
      };
      Fixture fixture2 = fixture1;
      List<short> inCup = this.Qualifiers.InCup;
      int index2 = num3;
      int index3 = index2 + 1;
      int homeTeamID = (int) inCup[index2];
      int awayTeamID = (int) this.Qualifiers.InCup[index3];
      fixture2.SetTeamsAndStadium((short) homeTeamID, (short) awayTeamID);
      this.Qualifiers.Turn[index1].Fixture.Add(fixture1);
      Game.instance.g_season.Schedule.AddCupFixture(fixture1, this.Qualifiers.Turn[index1].Date);
      ++num2;
      num3 = index3 + 1;
    }
    int index4 = index1 + 1;
    this.Qualifiers.Turn.Add(new Turn($"{Translation.SingularReplace("qualification-round", "2")} - {Translation.SingularReplace("leg", "2")}"));
    DateTime competitionKickOffTime2 = Competition.GetContinentalCompetitionKickOffTime(Schedule.GetFutureYearDate(this.QualifiersConfig[1].FixtureWeekNums[1], Game.instance.CurrentDate), this.ID);
    this.Qualifiers.Turn[index4].Date = competitionKickOffTime2;
    int num4 = this.Qualifiers.InCup.Count / 2;
    for (int index5 = 0; index5 < num4; ++index5)
    {
      Fixture fixture = new Fixture()
      {
        dateoffset = 2,
        competitiontype = eCompetitionType.Continental,
        CompetitionID = this.ID,
        StageName = "Qualifier"
      };
      fixture.SetTeamsAndStadium(this.Qualifiers.Turn[index4 - 1].Fixture[index5].AwayTeamID, this.Qualifiers.Turn[index4 - 1].Fixture[index5].HomeTeamID);
      this.Qualifiers.Turn[index4].Fixture.Add(fixture);
      Game.instance.g_season.Schedule.AddCupFixture(fixture, this.Qualifiers.Turn[index4].Date);
    }
    this.Stage = CompetitionStage.QualifierPlayOffs;
    ++this.Qualifiers.CurrentRound;
  }

  private void AddAutoPlayoffClubs()
  {
    for (int index = 0; index < this.PlayoffAutoQualifyClubIDs.Count; ++index)
      this.Qualifiers.InCup.Add(this.PlayoffAutoQualifyClubIDs[index]);
    if (this.Qualifiers.InCup.Count != 11)
      return;
    this.Qualifiers.InCup.Add(this.GetClubFromLeaguePosition(CountryAssociationID.Romania, 1));
  }

  public static List<CompetitionID> GetCompetitionsListForGivenContinent(Continent continentId)
  {
    List<CompetitionID> forGivenContinent = new List<CompetitionID>();
    foreach (Competition competition in Game.instance.g_competitions.Values)
    {
      if (competition.IsClubMode && competition.Continents.IndexOf(continentId) != -1)
        forGivenContinent.Add(competition.ID);
    }
    return forGivenContinent;
  }

  public static string GetName(CompetitionID compid)
  {
    return Game.instance.g_competitions.ContainsKey(compid) ? Game.instance.g_competitions[compid].Name : Translation.GetText("unknown");
  }

  public static CompetitionID GetCompetitionForClub(short clubid)
  {
    CompetitionID competitionForClub = CompetitionID.None;
    foreach (Competition competition in Game.instance.g_competitions.Values)
    {
      if (competition.ClubIDs.IndexOf(clubid) != -1)
      {
        competitionForClub = competition.ID;
        break;
      }
      if (competition.Qualifiers != null && competition.Qualifiers.InCup.Contains(clubid))
      {
        competitionForClub = competition.ID;
        break;
      }
      if (competition.Cup != null && competition.Cup.InCup.Contains(clubid))
      {
        competitionForClub = competition.ID;
        break;
      }
    }
    return competitionForClub;
  }

  public static CompetitionID GetCompetitionForInternationalTeam(Continent continentID)
  {
    CompetitionID internationalTeam;
    switch (continentID)
    {
      case Continent.Europe:
        internationalTeam = CompetitionID.Euros;
        break;
      case Continent.SouthAmerica:
        internationalTeam = CompetitionID.CopaAmerica;
        break;
      case Continent.NorthAmerica:
        internationalTeam = CompetitionID.CopaAmerica;
        break;
      case Continent.Asia:
        internationalTeam = CompetitionID.AfcAsianCup;
        break;
      case Continent.Africa:
        internationalTeam = CompetitionID.AfricaCupOfNations;
        break;
      case Continent.Australia:
        internationalTeam = CompetitionID.AfcAsianCup;
        break;
      default:
        internationalTeam = CompetitionID.None;
        break;
    }
    return internationalTeam;
  }

  public static void UpdateGroupTables(CompetitionID compid)
  {
    List<CupGroup> groups = Game.instance.g_competitions[compid].Groups;
    int count = groups.Count;
    for (int index1 = 0; index1 < count; ++index1)
    {
      CupGroup cupGroup = groups[index1];
      int numClubs = cupGroup.NumClubs;
      cupGroup.GamesPlayed = new List<byte>();
      cupGroup.GoalsFor = new List<short>();
      cupGroup.GoalsAgainst = new List<short>();
      cupGroup.GamesWon = new List<byte>();
      cupGroup.GamesDrawn = new List<byte>();
      for (int index2 = 0; index2 < numClubs; ++index2)
      {
        cupGroup.GamesPlayed.Add((byte) 0);
        cupGroup.GoalsFor.Add((short) 0);
        cupGroup.GoalsAgainst.Add((short) 0);
        cupGroup.GamesWon.Add((byte) 0);
        cupGroup.GamesDrawn.Add((byte) 0);
      }
    }
    for (int index3 = 0; index3 < count; ++index3)
    {
      CupGroup group = groups[index3];
      int numClubs1 = group.NumClubs;
      group.Form = new List<string>();
      for (int index4 = 0; index4 < numClubs1; ++index4)
        group.Form.Add("");
      for (int index5 = 0; index5 < group.Turns.Count; ++index5)
      {
        Turn turn = group.Turns[index5];
        for (int index6 = 0; index6 < turn.NumFixtures; ++index6)
        {
          Fixture fixture = turn.Fixture[index6];
          if (fixture.IsPlayed)
          {
            short homeTeamId = fixture.HomeTeamID;
            short awayTeamId = fixture.AwayTeamID;
            byte homeScore = fixture.homeScore;
            byte awayScore = fixture.awayScore;
            int numClubs2 = group.NumClubs;
            for (int index7 = 0; index7 < numClubs2; ++index7)
            {
              if ((int) group.TeamIDs[index7] == (int) homeTeamId)
              {
                group.GamesPlayed[index7]++;
                group.GoalsFor[index7] += (short) homeScore;
                group.GoalsAgainst[index7] += (short) awayScore;
                if ((int) homeScore > (int) awayScore)
                {
                  group.GamesWon[index7]++;
                  group.Form[index7] += Translation.GetText("w");
                }
                else if ((int) awayScore == (int) homeScore)
                {
                  group.GamesDrawn[index7]++;
                  group.Form[index7] += Translation.GetText("d");
                }
                else
                  group.Form[index7] += Translation.GetText("l");
              }
              else if ((int) group.TeamIDs[index7] == (int) awayTeamId)
              {
                group.GamesPlayed[index7]++;
                group.GoalsFor[index7] += (short) awayScore;
                group.GoalsAgainst[index7] += (short) homeScore;
                if ((int) awayScore > (int) homeScore)
                {
                  group.GamesWon[index7]++;
                  group.Form[index7] += Translation.GetText("w");
                }
                else if ((int) homeScore == (int) awayScore)
                {
                  group.GamesDrawn[index7]++;
                  group.Form[index7] += Translation.GetText("d");
                }
                else
                  group.Form[index7] += Translation.GetText("l");
              }
            }
          }
        }
      }
      Helpers.SortGroupTables(group);
    }
  }

  public static void RefreshScheduleAfterGameLoad()
  {
    Schedule schedule = Game.instance.g_season.Schedule;
    foreach (Competition competition in Game.instance.g_competitions.Values)
    {
      foreach (CupGroup group in competition.Groups)
      {
        foreach (Turn turn in group.Turns)
        {
          foreach (Fixture fixture in turn.Fixture)
          {
            if (!fixture.IsPlayed)
              schedule.AddFixture(fixture, fixture.Time, true);
          }
        }
      }
      if (competition.Cup != null)
      {
        foreach (Turn turn in competition.Cup.Turn)
        {
          foreach (Fixture fixture in turn.Fixture)
          {
            if (!fixture.IsPlayed)
              schedule.AddFixture(fixture, fixture.Time, true);
          }
        }
      }
      if (competition.Qualifiers != null)
      {
        foreach (Turn turn in competition.Qualifiers.Turn)
        {
          foreach (Fixture fixture in turn.Fixture)
          {
            if (!fixture.IsPlayed)
              schedule.AddFixture(fixture, fixture.Time, true);
          }
        }
      }
      if (competition.LeaguePhase != null)
      {
        foreach (Turn turn in competition.LeaguePhase.Turns.Values)
        {
          foreach (Fixture fixture in turn.Fixture)
          {
            if (!fixture.IsPlayed)
              schedule.AddFixture(fixture, fixture.Time, true);
          }
        }
      }
    }
  }

  public bool IsCompetitionEuropean()
  {
    return this.ID == CompetitionID.UefaChampionsLeague || this.ID == CompetitionID.UefaEuropaLeague || this.ID == CompetitionID.ScottishLeagueCup || this.ID == CompetitionID.UefaConferenceLeague || this.ID == CompetitionID.UefaSuperCup;
  }

  public bool HasLeaguePhaseStage
  {
    get
    {
      return this.ID == CompetitionID.UefaChampionsLeague || this.ID == CompetitionID.UefaEuropaLeague || this.ID == CompetitionID.UefaConferenceLeague;
    }
  }

  public bool HasGroupStage => this.Groups.Count > 0;

  public static ContinentalSecondLegDetails IsContinentalSecondLeg(Fixture fixture)
  {
    bool flag1 = false;
    Fixture fixture1 = (Fixture) null;
    bool flag2 = false;
    bool flag3 = false;
    Competition gCompetition = Game.instance.g_competitions[fixture.CompetitionID];
    if (gCompetition != null && (gCompetition.Stage == CompetitionStage.CupStage || gCompetition.Stage == CompetitionStage.AwaitingCupDraw || gCompetition.Stage == CompetitionStage.Qualifiers || gCompetition.Stage == CompetitionStage.QualifierPlayOffs || gCompetition.Stage == CompetitionStage.AwaitingPlayoffDraw || gCompetition.Stage == CompetitionStage.GroupStage && gCompetition.IsCompetitionEuropean()))
    {
      bool flag4 = false;
      List<Turn> turnList = (List<Turn>) null;
      if (gCompetition.Stage == CompetitionStage.CupStage || gCompetition.Stage == CompetitionStage.AwaitingCupDraw)
      {
        flag4 = gCompetition.Cup != null && (gCompetition.Cup.InCup.Count == 1 || gCompetition.Cup.InCup.Count == 2);
        turnList = gCompetition.Cup.Turn;
        if (flag4 && !turnList[turnList.Count - 1].Fixture.Contains(fixture))
          flag4 = false;
      }
      else if (gCompetition.Stage == CompetitionStage.Qualifiers || gCompetition.Stage == CompetitionStage.QualifierPlayOffs || gCompetition.Stage == CompetitionStage.AwaitingPlayoffDraw)
        turnList = gCompetition.Qualifiers.Turn;
      if (gCompetition.Stage == CompetitionStage.GroupStage && gCompetition.Qualifiers != null && gCompetition.Qualifiers.Turn.Count == 4 && gCompetition.Qualifiers.Turn[3].Fixture.Contains(fixture))
      {
        flag4 = false;
        turnList = gCompetition.Qualifiers.Turn;
      }
      if (turnList != null)
      {
        if (!flag4)
        {
          int num1 = 0;
          bool flag5 = false;
          for (int index1 = turnList.Count - 1; index1 >= 0 && !flag5; --index1)
          {
            Turn turn = turnList[index1];
            int numFixtures = turn.NumFixtures;
            for (int index2 = 0; index2 < numFixtures; ++index2)
            {
              Fixture fixture2 = turn.Fixture[index2];
              if ((int) fixture2.HomeTeamID == (int) fixture.HomeTeamID && (int) fixture2.AwayTeamID == (int) fixture.AwayTeamID)
              {
                num1 = index1;
                flag5 = true;
                break;
              }
            }
          }
          if (num1 % 2 == 1)
          {
            Turn turn = turnList[num1 - 1];
            fixture1 = (Fixture) null;
            flag1 = true;
            for (int index = 0; index < turn.Fixture.Count; ++index)
            {
              Fixture fixture3 = turn.Fixture[index];
              if ((int) fixture3.HomeTeamID == (int) fixture.AwayTeamID)
              {
                fixture1 = fixture3;
                break;
              }
            }
            if (fixture1 != (Fixture) null && fixture.isPlayed)
            {
              int[] numArray = new int[2]
              {
                (int) fixture1.homeScore,
                (int) fixture1.awayScore
              };
              int num2 = (int) fixture.homeScore + numArray[1];
              int num3 = (int) fixture.awayScore + numArray[0];
              if (num2 == num3)
              {
                if (num2 + numArray[1] == num3 + numArray[0])
                  flag2 = true;
                else
                  flag3 = true;
              }
            }
          }
        }
        else if ((int) fixture.homeScore == (int) fixture.awayScore)
          flag2 = true;
      }
    }
    return new ContinentalSecondLegDetails()
    {
      isSecondLeg = flag1,
      firstLegFix = fixture1,
      penaltiesRequired = flag2,
      awayGoalWin = flag3
    };
  }

  public CompetitionStage GetFixtureCompStage(Fixture fixture)
  {
    if (this.Cup != null && this.IsFixtureInTurnList(fixture, this.Cup.Turn))
      return CompetitionStage.CupStage;
    return this.Qualifiers != null && this.IsFixtureInTurnList(fixture, this.Qualifiers.Turn) ? CompetitionStage.Qualifiers : CompetitionStage.GroupStage;
  }

  public bool IsFixtureFinal(Fixture fixture)
  {
    if (this.Cup != null && this.Cup.Turn.Count > 0)
    {
      Turn turn = this.Cup.Turn[this.Cup.Turn.Count - 1];
      if (turn.Fixture.Count == 1 && fixture == turn.Fixture[0])
        return true;
    }
    return false;
  }

  private bool IsFixtureInTurnList(Fixture fixture, List<Turn> turnList)
  {
    for (int index1 = turnList.Count - 1; index1 >= 0; --index1)
    {
      for (int index2 = 0; index2 < turnList[index1].Fixture.Count; ++index2)
      {
        if (fixture == turnList[index1].Fixture[index2])
          return true;
      }
    }
    return false;
  }

  public string GetRoundName()
  {
    switch (this.Stage)
    {
      case CompetitionStage.Qualifiers:
        return Translation.GetText("qualifiers");
      case CompetitionStage.GroupStage:
        return Translation.GetText("group-stage");
      case CompetitionStage.InternationalSemiFinal:
        return Translation.GetText("semi-final");
      case CompetitionStage.InternationalFinal:
        return Translation.GetText("final");
      default:
        if (this.Cup.InCup.Count > 16 /*0x10*/)
          return Translation.GetText("round-of-32");
        if (this.Cup.InCup.Count > 4)
          return Translation.GetText("quarter-final");
        if (this.Cup.InCup.Count > 2)
          return Translation.GetText("semi-final");
        return this.Cup.InCup.Count >= 1 ? Translation.GetText("final") : string.Empty;
    }
  }

  internal void AddTeamOfTheYear(BestTeamDictionary bestTeam)
  {
    Game.instance.sqLiteService.bestTeamAwardTbl.AddSeason(Game.instance.g_season.SeasonID, this.ID, eCompetitionType.Continental, bestTeam);
  }

  public static PlayerForBestTeamList GetTeamOfTheYearAwards(
    string SeasonId,
    CompetitionID competitionId)
  {
    return Game.instance.sqLiteService.bestTeamAwardTbl.SeasonAwards(SeasonId, competitionId, eCompetitionType.Continental);
  }

  public static string GetLastWinnerClubName(CompetitionID compID)
  {
    return Club.GetName(Game.instance.g_competitions[compID].Honours.Last<KeyValuePair<short, short>>().Value);
  }

  public static short GetLastWinnerClubID(CompetitionID compID)
  {
    return Game.instance.g_competitions[compID].Honours.Last<KeyValuePair<short, short>>().Value;
  }

  public static void RemoveInvalidCompetitions()
  {
    List<CompetitionID> competitionIdList = new List<CompetitionID>();
    Continent selectedContinent = Game.instance.SelectedContinent;
    foreach (CompetitionID key in Game.instance.g_competitions.Keys)
    {
      Competition gCompetition = Game.instance.g_competitions[key];
      bool flag = !gCompetition.Continents.Contains(selectedContinent);
      if (gCompetition.ID == CompetitionID.ScottishLeagueCup && !Game.instance.ChosenCountries.Contains(CountryAssociationID.Scotland))
        flag = true;
      if (flag)
        competitionIdList.Add(key);
    }
    foreach (CompetitionID key in competitionIdList)
      Game.instance.g_competitions.Remove(key);
  }

  public Dictionary<short, short> GetHonours() => this.Honours;

  public Dictionary<int, StatContainer> GetPlayerStats()
  {
    return !this.IsInternationalMode ? this.GetContinentalPlayerStats() : this.GetInternationalPlayerStats();
  }

  private Dictionary<int, StatContainer> GetInternationalPlayerStats()
  {
    Dictionary<int, StatContainer> internationalPlayerStats = new Dictionary<int, StatContainer>();
    foreach (short internationalTeam in Helpers.GetAllInternationalTeams(this))
    {
      if (internationalTeam != (short) -1)
      {
        foreach (PlayerData player in (ReadOnlyList<PlayerData>) Game.GetInternationalTeam((int) internationalTeam).Squad.Players)
        {
          StatContainer competitionStats = player.CareerStats.GetCurrentCompetitionStats(this.ID);
          if (competitionStats.TotalAppearances > 0)
            internationalPlayerStats.Add(player.Id, competitionStats);
        }
      }
    }
    return internationalPlayerStats;
  }

  private Dictionary<int, StatContainer> GetContinentalPlayerStats()
  {
    Dictionary<int, StatContainer> continentalPlayerStats = new Dictionary<int, StatContainer>();
    foreach (short allContinentalClub in Helpers.GetAllContinentalClubs(this))
    {
      foreach (PlayerData player in (ReadOnlyList<PlayerData>) Game.clubData(allContinentalClub).squad.Players)
      {
        StatContainer continentalStats = player.CareerStats.GetCurrentContinentalStats(this.ID);
        if (continentalStats.TotalAppearances > 0)
          continentalPlayerStats.Add(player.Id, continentalStats);
      }
    }
    return continentalPlayerStats;
  }

  public ChosenLeague GetChosenLeague() => (ChosenLeague) null;

  public Competition GetCompetitionForStagesView() => (Competition) null;

  public Dictionary<string, List<Turn>> GetSchedule()
  {
    Dictionary<string, List<Turn>> schedule = new Dictionary<string, List<Turn>>();
    if (this.Qualifiers.Turn.Count > 0)
      schedule.Add(Translation.GetText("qualifiers"), this.Qualifiers.Turn);
    if (this.LeaguePhase.Turns.Values.Count > 0)
      schedule.Add(Translation.GetText("league-stage"), this.LeaguePhase.Turns.Values.ToList<Turn>());
    if (this.Groups.Count > 0)
      schedule.Add(Translation.GetText("group-stage"), this.GetTurnsFromGroups());
    if (this.Cup.Turn.Count > 0)
      schedule.Add(Translation.GetText("knockout-stage"), this.Cup.Turn);
    return schedule;
  }

  public List<Turn> GetTurnsFromGroups()
  {
    Dictionary<DateTime, Turn> dictionary1 = new Dictionary<DateTime, Turn>();
    if (this.Groups.Count > 0)
    {
      foreach (CupGroup group in this.Groups)
      {
        foreach (Turn turn1 in group.Turns)
        {
          DateTime date1;
          if (!dictionary1.ContainsKey(turn1.Date.Date))
          {
            Turn turn2 = new Turn(turn1.Date, turn1.RoundName);
            Dictionary<DateTime, Turn> dictionary2 = dictionary1;
            date1 = turn1.Date;
            DateTime date2 = date1.Date;
            Turn turn3 = turn2;
            dictionary2.Add(date2, turn3);
          }
          Dictionary<DateTime, Turn> dictionary3 = dictionary1;
          date1 = turn1.Date;
          DateTime date3 = date1.Date;
          dictionary3[date3].Fixture.AddRange((IEnumerable<Fixture>) turn1.Fixture);
        }
      }
    }
    return dictionary1.Values.ToList<Turn>();
  }

  private void PopulateCopaAmericaGroupStageEntrants()
  {
    List<InternationalTeam> list = Game.instance.g_InternationalTeam.Values.OrderByDescending<InternationalTeam, int>((Func<InternationalTeam, int>) (x => x.Rating)).ToList<InternationalTeam>();
    this.ClubIDs = list.Where<InternationalTeam>((Func<InternationalTeam, bool>) (x => x.ContinentID == Continent.SouthAmerica)).Take<InternationalTeam>(10).Select<InternationalTeam, short>((Func<InternationalTeam, short>) (x => (short) x.AssociationID)).ToList<short>();
    this.ClubIDs.AddRange((IEnumerable<short>) list.Where<InternationalTeam>((Func<InternationalTeam, bool>) (x => x.ContinentID == Continent.NorthAmerica)).Take<InternationalTeam>(6).Select<InternationalTeam, short>((Func<InternationalTeam, short>) (x => (short) x.AssociationID)).ToList<short>());
    this.ClubIDs.Shuffle<short>();
  }

  private Competition.GroupToNextRoundMap GetCopaAmericaGroupToQuarterFinalsMap(int group)
  {
    switch (group)
    {
      case 0:
        return new Competition.GroupToNextRoundMap(0, 0, 1);
      case 1:
        return new Competition.GroupToNextRoundMap(1, 1, 0);
      case 2:
        return new Competition.GroupToNextRoundMap(2, 2, 3);
      case 3:
        return new Competition.GroupToNextRoundMap(3, 3, 2);
      default:
        return (Competition.GroupToNextRoundMap) null;
    }
  }

  private void ProgressCopaAmericaGroupToQuarterFinals(int groupIndex)
  {
    CupGroup group = this.Groups[groupIndex];
    if (group.Finished)
      return;
    Competition.GroupToNextRoundMap quarterFinalsMap = this.GetCopaAmericaGroupToQuarterFinalsMap(groupIndex);
    int winnerFixtureIndex = quarterFinalsMap.WinnerFixtureIndex;
    int index1 = winnerFixtureIndex / 2;
    int index2 = winnerFixtureIndex % 2;
    int runnerUpFixtureIndex = quarterFinalsMap.RunnerUpFixtureIndex;
    int index3 = runnerUpFixtureIndex / 2;
    int index4 = runnerUpFixtureIndex % 2;
    short teamId1 = group.TeamIDs[(int) group.ClubIndex[0]];
    short teamId2 = group.TeamIDs[(int) group.ClubIndex[1]];
    this.Cup.Turn[index1].Fixture[index2].SetHomeOrAwayTeamID(teamId1);
    this.Cup.Turn[index3].Fixture[index4].SetHomeOrAwayTeamID(teamId2);
    this.Cup.InCup.Add(teamId1);
    this.Cup.InCup.Add(teamId2);
    group.Finished = true;
  }

  private RoundTurnTracker GetCopaAmericaTurnTrackerForRound(int round)
  {
    switch (round)
    {
      case 0:
        return new RoundTurnTracker(0, 0, 1);
      case 1:
        return new RoundTurnTracker(1, 2, 3);
      case 2:
        return new RoundTurnTracker(2, 4, 5);
      default:
        return (RoundTurnTracker) null;
    }
  }

  private void PopulateEurosGroupStageEntrants()
  {
    this.ClubIDs = Game.instance.g_InternationalTeam.Values.OrderByDescending<InternationalTeam, int>((Func<InternationalTeam, int>) (x => x.Rating)).ToList<InternationalTeam>().Where<InternationalTeam>((Func<InternationalTeam, bool>) (x => x.ContinentID == Continent.Europe)).Take<InternationalTeam>(this.NumClubs).Select<InternationalTeam, short>((Func<InternationalTeam, short>) (x => (short) x.AssociationID)).ToList<short>();
    this.ClubIDs.Shuffle<short>();
  }

  private Competition.GroupToNextRoundMap GetEurosGroupToRoundSixteenMap(int group)
  {
    switch (group)
    {
      case 0:
        return new Competition.GroupToNextRoundMap(0, 0, 1);
      case 1:
        return new Competition.GroupToNextRoundMap(1, 2, 1);
      case 2:
        return new Competition.GroupToNextRoundMap(2, 3, 0);
      case 3:
        return new Competition.GroupToNextRoundMap(3, 7, 5);
      case 4:
        return new Competition.GroupToNextRoundMap(4, 6, 5);
      case 5:
        return new Competition.GroupToNextRoundMap(5, 4, 7);
      default:
        return (Competition.GroupToNextRoundMap) null;
    }
  }

  private void ProgressEurosGroupIntoRoundOfSixteen(int groupIndex)
  {
    CupGroup group = this.Groups[groupIndex];
    if (group.Finished)
      return;
    Competition.GroupToNextRoundMap toRoundSixteenMap = this.GetEurosGroupToRoundSixteenMap(groupIndex);
    int winnerFixtureIndex = toRoundSixteenMap.WinnerFixtureIndex;
    int index1 = winnerFixtureIndex / 2;
    int index2 = winnerFixtureIndex % 2;
    int runnerUpFixtureIndex = toRoundSixteenMap.RunnerUpFixtureIndex;
    int index3 = runnerUpFixtureIndex / 2;
    int index4 = runnerUpFixtureIndex % 2;
    short teamId1 = group.TeamIDs[(int) group.ClubIndex[0]];
    short teamId2 = group.TeamIDs[(int) group.ClubIndex[1]];
    this.Cup.Turn[index1].Fixture[index2].SetHomeOrAwayTeamID(teamId1);
    this.Cup.Turn[index3].Fixture[index4].SetHomeOrAwayTeamID(teamId2);
    this.Cup.InCup.Add(teamId1);
    this.Cup.InCup.Add(teamId2);
    group.Finished = true;
  }

  private void ProgressBestFourThirdPlaceTeamsFromEurosGroups()
  {
    List<Competition.ThirdPlaceGroupStatistics> source = new List<Competition.ThirdPlaceGroupStatistics>();
    for (int index1 = 0; index1 < this.Groups.Count; ++index1)
    {
      int index2 = (int) this.Groups[index1].ClubIndex[2];
      short teamId = this.Groups[index1].TeamIDs[index2];
      int num1 = (int) this.Groups[index1].GamesPlayed[index2];
      byte gamesWon = this.Groups[index1].GamesWon[index2];
      byte num2 = this.Groups[index1].GamesDrawn[index2];
      int points = (int) gamesWon * 3 + (int) num2;
      short goalsFor = this.Groups[index1].GoalsFor[index2];
      short goalsAgainst = this.Groups[index1].GoalsAgainst[index2];
      source.Add(new Competition.ThirdPlaceGroupStatistics(index1, teamId, gamesWon, goalsFor, goalsAgainst, points));
    }
    List<short> list = source.OrderByDescending<Competition.ThirdPlaceGroupStatistics, int>((Func<Competition.ThirdPlaceGroupStatistics, int>) (i => i.Points)).ThenByDescending<Competition.ThirdPlaceGroupStatistics, int>((Func<Competition.ThirdPlaceGroupStatistics, int>) (i => i.GoalsDifference)).ThenByDescending<Competition.ThirdPlaceGroupStatistics, short>((Func<Competition.ThirdPlaceGroupStatistics, short>) (i => i.GoalsFor)).Select<Competition.ThirdPlaceGroupStatistics, short>((Func<Competition.ThirdPlaceGroupStatistics, short>) (i => i.TeamID)).Take<short>(4).ToList<short>();
    RoundTurnTracker turnTrackerForRound = this.GetEurosTurnTrackerForRound(0);
    foreach (short teamID in list)
    {
      bool flag = false;
      for (int index = 0; index <= turnTrackerForRound.LastTurnIndex; ++index)
      {
        foreach (Fixture fixture in this.Cup.Turn[index].Fixture)
        {
          fixture.SetHomeOrAwayTeamID(teamID);
          if (((IEnumerable<short>) fixture.TeamIDs).Contains<short>(teamID))
          {
            flag = true;
            this.Cup.InCup.Add(teamID);
            break;
          }
        }
        if (flag)
          break;
      }
    }
  }

  private RoundTurnTracker GetEurosTurnTrackerForRound(int round)
  {
    switch (round)
    {
      case 0:
        return new RoundTurnTracker(0, 0, 3);
      case 1:
        return new RoundTurnTracker(1, 4, 5);
      case 2:
        return new RoundTurnTracker(2, 6, 7);
      case 3:
        return new RoundTurnTracker(3, 8, 8);
      default:
        return (RoundTurnTracker) null;
    }
  }

  private void PopulateFifaWorldCupGroupStageEntrants()
  {
    List<InternationalTeam> list1 = Game.instance.g_InternationalTeam.Values.OrderByDescending<InternationalTeam, int>((Func<InternationalTeam, int>) (x => x.Rating)).ToList<InternationalTeam>();
    List<short> list2 = list1.Where<InternationalTeam>((Func<InternationalTeam, bool>) (x => x.ContinentID == Continent.Europe)).Take<InternationalTeam>(13).Select<InternationalTeam, short>((Func<InternationalTeam, short>) (x => (short) x.AssociationID)).ToList<short>();
    List<short> list3 = list1.Where<InternationalTeam>((Func<InternationalTeam, bool>) (x => x.ContinentID == Continent.NorthAmerica)).Take<InternationalTeam>(3).Select<InternationalTeam, short>((Func<InternationalTeam, short>) (x => (short) x.AssociationID)).ToList<short>();
    List<short> list4 = list1.Where<InternationalTeam>((Func<InternationalTeam, bool>) (x => x.ContinentID == Continent.Australia)).Take<InternationalTeam>(1).Select<InternationalTeam, short>((Func<InternationalTeam, short>) (x => (short) x.AssociationID)).ToList<short>();
    List<short> list5 = list1.Where<InternationalTeam>((Func<InternationalTeam, bool>) (x => x.ContinentID == Continent.Asia)).Take<InternationalTeam>(5).Select<InternationalTeam, short>((Func<InternationalTeam, short>) (x => (short) x.AssociationID)).ToList<short>();
    List<short> list6 = list1.Where<InternationalTeam>((Func<InternationalTeam, bool>) (x => x.ContinentID == Continent.Africa)).Take<InternationalTeam>(5).Select<InternationalTeam, short>((Func<InternationalTeam, short>) (x => (short) x.AssociationID)).ToList<short>();
    List<short> list7 = list1.Where<InternationalTeam>((Func<InternationalTeam, bool>) (x => x.ContinentID == Continent.SouthAmerica)).Take<InternationalTeam>(5).Select<InternationalTeam, short>((Func<InternationalTeam, short>) (x => (short) x.AssociationID)).ToList<short>();
    list2.Shuffle<short>();
    list3.Shuffle<short>();
    list4.Shuffle<short>();
    list5.Shuffle<short>();
    list6.Shuffle<short>();
    list7.Shuffle<short>();
    this.ClubIDs = new List<short>();
    this.ClubIDs.Add(list2[0]);
    this.ClubIDs.Add(list7[0]);
    this.ClubIDs.Add(list3[0]);
    this.ClubIDs.Add(list5[0]);
    this.ClubIDs.Add(list2[1]);
    this.ClubIDs.Add(list6[0]);
    this.ClubIDs.Add(list7[1]);
    this.ClubIDs.Add(list2[2]);
    this.ClubIDs.Add(list7[2]);
    this.ClubIDs.Add(list2[3]);
    this.ClubIDs.Add(list3[1]);
    this.ClubIDs.Add(list5[1]);
    this.ClubIDs.Add(list2[4]);
    this.ClubIDs.Add(list6[1]);
    this.ClubIDs.Add(list4[0]);
    this.ClubIDs.Add(list2[5]);
    this.ClubIDs.Add(list2[6]);
    this.ClubIDs.Add(list5[2]);
    this.ClubIDs.Add(list2[7]);
    this.ClubIDs.Add(list7[3]);
    this.ClubIDs.Add(list6[2]);
    this.ClubIDs.Add(list2[8]);
    this.ClubIDs.Add(list5[3]);
    this.ClubIDs.Add(list2[9]);
    this.ClubIDs.Add(list2[10]);
    this.ClubIDs.Add(list3[2]);
    this.ClubIDs.Add(list5[4]);
    this.ClubIDs.Add(list6[3]);
    this.ClubIDs.Add(list7[4]);
    this.ClubIDs.Add(list2[11]);
    this.ClubIDs.Add(list6[4]);
    this.ClubIDs.Add(list2[12]);
  }

  private Competition.GroupToNextRoundMap GetWorldCupGroupToRoundSixteenMap(int group)
  {
    switch (group)
    {
      case 0:
        return new Competition.GroupToNextRoundMap(0, 0, 3);
      case 1:
        return new Competition.GroupToNextRoundMap(1, 3, 0);
      case 2:
        return new Competition.GroupToNextRoundMap(2, 1, 2);
      case 3:
        return new Competition.GroupToNextRoundMap(3, 2, 1);
      case 4:
        return new Competition.GroupToNextRoundMap(4, 4, 6);
      case 5:
        return new Competition.GroupToNextRoundMap(5, 6, 4);
      case 6:
        return new Competition.GroupToNextRoundMap(6, 5, 7);
      case 7:
        return new Competition.GroupToNextRoundMap(7, 7, 5);
      default:
        return (Competition.GroupToNextRoundMap) null;
    }
  }

  private void ProgressWorldCupGroupIntoRoundOfSixteen(int groupIndex)
  {
    CupGroup group = this.Groups[groupIndex];
    if (group.Finished)
      return;
    Competition.GroupToNextRoundMap toRoundSixteenMap = this.GetWorldCupGroupToRoundSixteenMap(groupIndex);
    int winnerFixtureIndex = toRoundSixteenMap.WinnerFixtureIndex;
    int index1 = winnerFixtureIndex / 2;
    int index2 = winnerFixtureIndex % 2;
    int runnerUpFixtureIndex = toRoundSixteenMap.RunnerUpFixtureIndex;
    int index3 = runnerUpFixtureIndex / 2;
    int index4 = runnerUpFixtureIndex % 2;
    short teamId1 = group.TeamIDs[(int) group.ClubIndex[0]];
    short teamId2 = group.TeamIDs[(int) group.ClubIndex[1]];
    this.Cup.Turn[index1].Fixture[index2].SetHomeTeamID(teamId1);
    this.Cup.Turn[index3].Fixture[index4].SetAwayTeamID(teamId2);
    this.Cup.InCup.Add(teamId1);
    this.Cup.InCup.Add(teamId2);
    group.Finished = true;
  }

  private RoundTurnTracker GetWorldCupTurnTrackerForRound(int round)
  {
    switch (round)
    {
      case 0:
        return new RoundTurnTracker(0, 0, 3);
      case 1:
        return new RoundTurnTracker(1, 4, 5);
      case 2:
        return new RoundTurnTracker(2, 6, 7);
      case 3:
        return new RoundTurnTracker(3, 8, 9);
      default:
        return (RoundTurnTracker) null;
    }
  }

  private void PopulateScottishGroupStageClubs()
  {
    CompetitionID key = CompetitionID.ScottishLeagueCup;
    Game.instance.g_competitions[key].ClubIDs = new List<short>((IEnumerable<short>) Game.instance.g_LeagueData[eLeagueDataId.SCO_PREMIERSHIP].ClubIdList);
    Game.instance.g_competitions[key].ClubIDs.AddRange((IEnumerable<short>) Game.instance.g_LeagueData[eLeagueDataId.SCO_CHAMPIONSHIP].ClubIdList);
    Game.instance.g_competitions[key].ClubIDs.AddRange((IEnumerable<short>) Game.instance.g_LeagueData[eLeagueDataId.SCO_LEAGUE_ONE].ClubIdList);
    Game.instance.g_competitions[key].ClubIDs.AddRange((IEnumerable<short>) Game.instance.g_LeagueData[eLeagueDataId.SCO_LEAGUE_TWO].ClubIdList);
    Game.instance.g_competitions[key].ClubIDs.AddRange((IEnumerable<short>) ClubList.GetAllUnPlayableClubsForAssoc(CountryAssociationID.Scotland));
  }

  public static void InitialiseScottishGroup(
    CupGroup group,
    CompetitionID compID,
    int groupNum,
    int numrounds,
    byte numteams,
    DateTime startdate)
  {
    List<byte> shuffledRangedList = Helpers.CreateShuffledRangedList(numteams);
    group.ClubIndex = new List<byte>((IEnumerable<byte>) shuffledRangedList);
    group.NumClubs = (int) numteams;
    Competition gCompetition = Game.instance.g_competitions[compID];
    List<short> shortList = new List<short>((int) numteams);
    for (int index = 0; index < (int) numteams; ++index)
      shortList.Add(group.TeamIDs[index]);
    int[][][] fixtureArray = FixtureData.GetFixtureArray((int) numteams, numrounds);
    int num1 = 5;
    int num2 = (int) numteams / 2;
    for (int index1 = 0; index1 < num1; ++index1)
    {
      Turn turn = group.Turns[index1];
      turn.Date = Schedule.GetFutureYearDate(gCompetition.GroupStageConfig[0].FixtureWeekNums[index1], Game.instance.CurrentDate);
      turn.Date = turn.Date.AddHours(20.0);
      turn.Fixture = new List<Fixture>();
      for (int index2 = 0; index2 < num2; ++index2)
      {
        Fixture fixture = new Fixture()
        {
          competitiontype = eCompetitionType.Continental,
          CompetitionID = compID,
          Time = turn.Date
        };
        fixture.SetTeamsAndStadium(shortList[fixtureArray[index1][index2][0]], shortList[fixtureArray[index1][index2][1]]);
        turn.Fixture.Add(fixture);
        Game.instance.g_season.Schedule.AddCupFixture(fixture, turn.Date);
      }
    }
    group.GroupNumber = groupNum;
  }

  private void CreateScottishGroups(string seasonId)
  {
    DateTime startdate = TimeDateHelpers.GetNthDayOfMonth(2, DayOfWeek.Wednesday, this.StartMonth, Season.GetStartYear(seasonId)).AddDays(-1.0);
    this.Groups = new List<CupGroup>();
    for (int index1 = 0; index1 < this.NumGroups; ++index1)
    {
      int index2 = index1 * 5;
      this.Groups.Add(new CupGroup());
      this.Groups[index1].TeamIDs = new List<short>();
      this.Groups[index1].TeamIDs.AddRange((IEnumerable<short>) this.ClubIDs.GetRange(index2, 5));
      Competition.InitialiseScottishGroup(this.Groups[index1], this.ID, index1, 1, (byte) 5, startdate);
    }
  }

  private void CreateScottishLeagueCup(string seasonId)
  {
    this.Stage = CompetitionStage.GroupStage;
    this.LogoFilename = "https://cdn.soccerwiki.org/images/logos/cups/105.jpg";
    Cup cup = Game.instance.g_season.Cups.First<Cup>((Func<Cup, bool>) (x => x.CupDataID == 105));
    if (cup != null)
    {
      this.Name = cup.Name;
      this.Honours = cup.Honours;
    }
    this.PopulateScottishGroupStageClubs();
    GameHealthCheck.SetGroupStageSuccessState(this.ID, false);
    this.CreateScottishGroups(seasonId);
    GameHealthCheck.SetGroupStageSuccessState(this.ID, GameHealthCheck.CheckGroupStageCreatedFully(this));
    this.QualifiedForContinentalCup(this.ClubIDs);
  }

  public static void DrawNextRoundForScottishLeagueCup(
    CompetitionID compid,
    string seasonid,
    int currentturnid)
  {
    int seed = Game.instance.Random.GetSeed();
    Game.instance.Random.SetSeed((int) (compid + currentturnid));
    Competition gCompetition = Game.instance.g_competitions[compid];
    Cup cup = gCompetition.Cup;
    int index1 = currentturnid + 1;
    if (cup.InCup.Count == 2)
    {
      cup.Turn.Add(new Turn());
      ContinentalRound continentalRound = gCompetition.KnockoutConfig[index1];
      cup.Turn[index1].Date = Schedule.GetFutureYearDate(continentalRound.FixtureWeekNums[0], Game.instance.CurrentDate);
      cup.Turn[index1].Date = Competition.GetContinentalCompetitionKickOffTime(cup.Turn[index1].Date, compid);
      cup.Turn[index1].Fixture.Add(new Fixture());
      cup.Turn[index1].Fixture[0].SetTeamsAndStadium(cup.InCup[0], cup.InCup[1]);
      cup.Turn[index1].Fixture[0].dateoffset = 0;
      cup.Turn[index1].Fixture[0].competitiontype = eCompetitionType.Continental;
      cup.Turn[index1].Fixture[0].CompetitionID = compid;
      cup.Turn[index1].Fixture[0].finalCompetitionFixture = true;
      cup.Turn[index1].Fixture[0].stadiumid = Club.GetStadiumDataID(cup.InCup[0]);
      Game.instance.g_season.Schedule.AddCupFixture(cup.Turn[index1].Fixture[0], cup.Turn[index1].Date);
    }
    else
    {
      cup.InCup.Shuffle<short>();
      cup.Turn.Add(new Turn());
      ContinentalRound continentalRound = gCompetition.KnockoutConfig[index1];
      cup.Turn[index1].Date = Schedule.GetFutureYearDate(continentalRound.FixtureWeekNums[0], Game.instance.CurrentDate);
      cup.Turn[index1].Date = Competition.GetContinentalCompetitionKickOffTime(cup.Turn[index1].Date, compid);
      int num1 = cup.InCup.Count / 2;
      int index2 = 0;
      int num2 = 0;
      while (index2 < num1)
      {
        cup.Turn[index1].Fixture.Add(new Fixture());
        Fixture fixture = cup.Turn[index1].Fixture[index2];
        List<short> inCup = cup.InCup;
        int index3 = num2;
        int index4 = index3 + 1;
        int homeTeamID = (int) inCup[index3];
        int awayTeamID = (int) cup.InCup[index4];
        fixture.SetTeamsAndStadium((short) homeTeamID, (short) awayTeamID);
        cup.Turn[index1].Fixture[index2].dateoffset = 0;
        cup.Turn[index1].Fixture[index2].competitiontype = eCompetitionType.Continental;
        cup.Turn[index1].Fixture[index2].CompetitionID = compid;
        Game.instance.g_season.Schedule.AddCupFixture(cup.Turn[index1].Fixture[index2], cup.Turn[index1].Date);
        ++index2;
        num2 = index4 + 1;
      }
      if (Game.instance.g_competitions[compid].Continents.IndexOf(Game.instance.ManagedClubCountry.ContinentId) != -1)
        MessageManager.ContiCupRoundDrawn(compid);
    }
    gCompetition.Stage = CompetitionStage.CupStage;
    ++cup.CurrentRound;
    Game.instance.Random.SetSeed(seed);
  }

  public PlayerSuspensions Suspensions { get; set; } = new PlayerSuspensions();

  public DateTime InternationalSquadSelectionDeadline
  {
    get
    {
      DateTime dateTime = this.StartDate;
      dateTime = dateTime.AddDays(-7.0);
      dateTime = dateTime.Date;
      return dateTime.AddHours(9.0);
    }
  }

  private DateTime OnInternationalDutyDate
  {
    get
    {
      DateTime dateTime = this.StartDate;
      dateTime = dateTime.AddDays(-1.0);
      return dateTime.Date;
    }
  }

  public static void ProcessInternationalCompSquadSelection()
  {
    foreach (Competition competition in Game.instance.g_competitions.Values)
    {
      if (competition.IsInternationalMode && competition.Stage == CompetitionStage.GroupStage)
      {
        if (competition.ProcessInternationalSquadConfirmation())
          InternationalController.Instance.RequestSquadConfirmation();
        competition.ProcessTeamsOnInternationalDuty();
      }
    }
  }

  private string GetInternationalScheduleDatasourceFilename()
  {
    string datasourceFilename;
    switch (this.ID)
    {
      case CompetitionID.FifaWorldCup:
        datasourceFilename = "worldcup";
        break;
      case CompetitionID.Euros:
        datasourceFilename = "euros";
        break;
      case CompetitionID.AfcAsianCup:
        datasourceFilename = "asia";
        break;
      case CompetitionID.CopaAmerica:
        datasourceFilename = "copamaerica";
        break;
      case CompetitionID.AfricaCupOfNations:
        datasourceFilename = "africa";
        break;
      default:
        datasourceFilename = (string) null;
        break;
    }
    return datasourceFilename;
  }

  private void PopulateInternationalGroupStageEntrants()
  {
    switch (this.ID)
    {
      case CompetitionID.FifaWorldCup:
        this.PopulateFifaWorldCupGroupStageEntrants();
        break;
      case CompetitionID.Euros:
        this.PopulateEurosGroupStageEntrants();
        break;
      case CompetitionID.AfcAsianCup:
        this.PopulateAfcAsianCupGroupStageEntrants();
        break;
      case CompetitionID.CopaAmerica:
        this.PopulateCopaAmericaGroupStageEntrants();
        break;
      case CompetitionID.AfricaCupOfNations:
        this.PopulateAfricaCupNationsGroupStageEntrants();
        break;
    }
  }

  public DateTime GetStartDateForFutureCompetition()
  {
    if (this.internationalConfig == null)
      this.internationalConfig = new InternationalConfig(this.GetInternationalScheduleDatasourceFilename());
    DateTime futureCompetition = DateTime.MinValue;
    foreach (int validYear in this.internationalConfig.Data.Config.ValidYears)
    {
      DateTime targetStartDate = this.GetTargetStartDate(validYear);
      if (targetStartDate > Game.instance.CurrentDate)
      {
        futureCompetition = targetStartDate;
        break;
      }
    }
    return futureCompetition;
  }

  private DateTime GetTargetStartDate(int targetYear)
  {
    return new DateTime(targetYear, this.internationalConfig.Data.Config.StartMonth, this.internationalConfig.Data.Config.TargetStartDay);
  }

  public bool ProcessInternationalSquadConfirmation()
  {
    if (this.StartDate != DateTime.MinValue && Game.instance.CurrentDate.Date == this.InternationalSquadSelectionDeadline.Date)
    {
      this.ConfirmAIInternationalSquadSelection();
      if (this.IsManagedAssociationInCompetition())
        return true;
    }
    return false;
  }

  public bool IsManagedAssociationInCompetition()
  {
    return this.ClubIDs.Contains((short) Game.instance.CurrentManagedAssociationId);
  }

  private void ConfirmAIInternationalSquadSelection()
  {
    foreach (short clubId in this.ClubIDs)
    {
      if ((CountryAssociationID) clubId != Game.CurrentUserManagedAssociation.AssociationID)
        Game.GetInternationalTeam((int) clubId).BuildSquad();
      Game.GetInternationalTeam((int) clubId).SquadSelectionLockedEnd = this.EndDate.AddDays(1.0);
    }
  }

  private void ProcessTeamsOnInternationalDuty()
  {
    if (!(this.StartDate != DateTime.MinValue))
      return;
    DateTime date1 = Game.instance.CurrentDate.Date;
    DateTime dateTime = this.OnInternationalDutyDate;
    DateTime date2 = dateTime.Date;
    if (!(date1 == date2))
      return;
    dateTime = this.EndDate;
    DateTime returnDate = dateTime.AddDays(1.0);
    foreach (int clubId in this.ClubIDs)
      Game.GetInternationalTeam(clubId).InternationalDutyEnd = returnDate;
    Game.instance.InformUserOfInternationalAbsences(returnDate);
  }

  private void TryCreateOrResetInternationalCompetition()
  {
    if (!(Game.instance.CurrentDate > this.NextTimeToCheckIfNeedsInitialising))
      return;
    this.NextTimeToCheckIfNeedsInitialising = Game.instance.CurrentDate.AddMonths(3);
    this.internationalConfig = new InternationalConfig(this.GetInternationalScheduleDatasourceFilename());
    if (this.Stage == CompetitionStage.NotInitialised && this.ShouldStartInternationalCompetition())
    {
      this.StartDate = this.GetStartDateForFutureCompetition();
      this.Stage = CompetitionStage.GroupStage;
      this.SetInternationalHostData();
      this.PopulateInternationalGroupStageEntrants();
      this.SetHostToFirstTeam();
      GameHealthCheck.SetGroupStageSuccessState(this.ID, false);
      this.CreateInternationalCompetitionGroups();
      GameHealthCheck.SetGroupStageSuccessState(this.ID, GameHealthCheck.CheckGroupStageCreatedFully(this));
      this.CreateInternationalKnockoutTurns();
      InternationalExpectations.SetExpectations(this);
      this.Suspensions.Configure(new PlayerSuspensionsConfig()
      {
        RedCardBanLength = 1,
        TwoYellowCardInMatchBanLength = 1,
        NumYellowCardsForBan = 2,
        YellowCardsBanLength = 1
      });
      MessageManager.InternationalHostConfirmedNews(this);
      this.LogTournamentStartEvent();
    }
    else
    {
      if (!(this.EndDate.AddMonths(3) < Game.instance.CurrentDate))
        return;
      this.ResetInternationalCompetitionIfRequired();
    }
  }

  private void LogTournamentStartEvent()
  {
    AnalyticsController.LogEvent("internationalTournamentStart", new Dictionary<string, string>()
    {
      {
        "tournament",
        this.Name
      },
      {
        "seasonNumber",
        App.instance.NumSeasonsPlayedThisSave.ToString()
      },
      {
        "saveID",
        FirebaseEventParam.GetsaveUIDParamValue()
      }
    });
  }

  private void CreateInternationalCompetitionGroups()
  {
    this.Groups = new List<CupGroup>();
    for (int index1 = 0; index1 < this.NumGroups; ++index1)
    {
      int index2 = index1 * 4;
      this.Groups.Add(new CupGroup());
      this.Groups[index1].TeamIDs = new List<short>();
      this.Groups[index1].TeamIDs.AddRange((IEnumerable<short>) this.ClubIDs.GetRange(index2, 4));
      this.InitialiseInternationalGroup(this.Groups[index1], index1, (byte) 4);
      if (this.Groups[index1].TeamIDs.Contains((short) Game.instance.CurrentManagedAssociationId))
        MessageManager.InternationalGroupDrawn(this.ID, Helpers.GetCupGroupLetter(index1), InternationalController.Instance.ManagedAssociation.Data.Name);
    }
    this.PopulateInternationalGroupFixtures();
  }

  private void InitialiseInternationalGroup(CupGroup group, int groupNum, byte numTeams)
  {
    group.ClubIndex = Helpers.CreateRangedList(numTeams);
    group.NumClubs = (int) numTeams;
    group.GroupNumber = groupNum;
    group.Turns = new List<Turn>();
  }

  private void PopulateInternationalGroupFixtures()
  {
    foreach (InternationalConfig.Turn turn1 in this.internationalConfig.Data.Turns)
    {
      this.StadiumIDs.Shuffle<int>();
      int index1 = 0;
      if (!(turn1.Stage == "group-stage"))
        break;
      DateTime turnDate = this.StartDate.AddDays((double) turn1.DayOfTournament);
      turnDate = Competition.GetContinentalCompetitionKickOffTime(turnDate, this.ID);
      foreach (InternationalConfig.GroupFixture groupFixture in turn1.GroupFixtures)
      {
        CupGroup group = this.Groups[groupFixture.Group];
        int index2 = group.Turns.FindIndex((Predicate<Turn>) (x => x.Date == turnDate));
        Turn turn2;
        if (index2 >= 0)
        {
          turn2 = group.Turns[index2];
        }
        else
        {
          turn2 = new Turn();
          turn2.Date = turnDate;
          group.Turns.Add(turn2);
        }
        int stadiumId = this.StadiumIDs[index1];
        Fixture fixture = new Fixture()
        {
          competitiontype = eCompetitionType.International,
          CompetitionID = this.ID,
          Time = turnDate,
          MatchType = 1,
          stadiumid = stadiumId,
          Group = (int) Helpers.GetCupGroupLetter(turn1.TurnID),
          StageName = turn1.Stage
        };
        int size = StadiumData.GetSize(fixture.stadiumid);
        fixture.attendance = (int) ((double) size * Game.instance.Random.GetRand(0.95, 1.0));
        fixture.SetTeams(group.TeamIDs[groupFixture.TeamOneOrdinal], group.TeamIDs[groupFixture.TeamTwoOrdinal]);
        turn2.Fixture.Add(fixture);
        Game.instance.g_season.Schedule.AddCupFixture(fixture, turnDate);
        ++index1;
      }
    }
  }

  private bool ShouldStartInternationalCompetition()
  {
    bool flag = false;
    int year1 = Game.instance.CurrentDate.Year;
    int year2 = year1 + 1;
    InternationalConfig.Config config = this.internationalConfig.Data.Config;
    if (config.ValidYears.Contains(year1))
      flag = new DateTime(year1, config.StartMonth, config.TargetStartDay) > Game.instance.CurrentDate;
    else if (config.ValidYears.Contains(year2))
      flag = new DateTime(year2, config.StartMonth, config.TargetStartDay) > Game.instance.CurrentDate;
    return flag;
  }

  private void ResetInternationalCompetitionIfRequired()
  {
    if (this.internationalConfig.Data.Config.ValidYears.Contains(Game.instance.CurrentDate.Year))
      return;
    Game.instance.g_season.Schedule.RemoveFixturesForInternationalCompetition(this.ID);
    this.Reset();
  }

  private void CreateInternationalKnockoutTurns()
  {
    foreach (InternationalConfig.Turn turn1 in this.internationalConfig.Data.Turns)
    {
      this.StadiumIDs.Shuffle<int>();
      if (turn1.Stage != "group-stage")
      {
        DateTime competitionKickOffTime = Competition.GetContinentalCompetitionKickOffTime(this.StartDate.AddDays((double) turn1.DayOfTournament), this.ID);
        Turn turn2 = new Turn(competitionKickOffTime, Translation.GetText(turn1.Stage));
        int index = 0;
        while (true)
        {
          int num = index;
          int? fixtures = turn1.Fixtures;
          int valueOrDefault = fixtures.GetValueOrDefault();
          if (num < valueOrDefault & fixtures.HasValue)
          {
            Fixture fixture = new Fixture()
            {
              competitiontype = eCompetitionType.International,
              CompetitionID = this.ID,
              Time = competitionKickOffTime,
              MatchType = 1,
              stadiumid = this.StadiumIDs[index],
              StageName = turn1.Stage
            };
            int size = StadiumData.GetSize(fixture.stadiumid);
            fixture.attendance = (int) ((double) size * Game.instance.Random.GetRand(0.95, 1.0));
            turn2.Fixture.Add(fixture);
            Game.instance.g_season.Schedule.AddCupFixture(fixture, fixture.Time);
            ++index;
          }
          else
            break;
        }
        if (turn1.Stage == "final")
          this.EndDate = competitionKickOffTime;
        this.Cup.Turn.Add(turn2);
      }
    }
  }

  public static List<short> GetHonoursForInternationalCompetition(
    CompetitionID competitionID,
    CountryAssociationID associationID)
  {
    Competition competition;
    return Game.instance.g_competitions.TryGetValue(competitionID, out competition) ? competition.Honours.Where<KeyValuePair<short, short>>((Func<KeyValuePair<short, short>, bool>) (x => (CountryAssociationID) x.Value == associationID)).Select<KeyValuePair<short, short>, short>((Func<KeyValuePair<short, short>, short>) (x => x.Key)).ToList<short>() : new List<short>();
  }

  public static CupID GetCupIDForInternationalCompetition(CompetitionID competitionID)
  {
    switch (competitionID)
    {
      case CompetitionID.FifaWorldCup:
        return CupID.FifaWorldCup;
      case CompetitionID.Euros:
        return CupID.Euros;
      case CompetitionID.AfcAsianCup:
        return CupID.AfcAsianCup;
      case CompetitionID.CopaAmerica:
        return CupID.CopaAmerica;
      case CompetitionID.AfricaCupOfNations:
        return CupID.AfricaCupOfNations;
      default:
        return CupID.None;
    }
  }

  private void SetInternationalHostData()
  {
    InternationalConfig.Host host = this.internationalConfig.Data.Hosts.Where<InternationalConfig.Host>((Func<InternationalConfig.Host, bool>) (i => i.Year == this.StartDate.Year)).FirstOrDefault<InternationalConfig.Host>();
    if (host != null)
    {
      this.HostAssociationID = host.AssociationID;
    }
    else
    {
      Random random = new Random();
      List<CountryAssociationID> hostAssociations = this.internationalConfig.Data.Config.PossibleHostAssociations;
      this.HostAssociationID = hostAssociations[random.Next(hostAssociations.Count - 1)];
    }
    this.Name = $"{this.PackName} ({this.HostAssociation.Name})";
    this.StadiumIDs = Game.instance.g_StadiumData.Where<KeyValuePair<int, StadiumData>>((Func<KeyValuePair<int, StadiumData>, bool>) (kvp => kvp.Value.CountryDataID == this.HostAssociation.ID)).OrderByDescending<KeyValuePair<int, StadiumData>, int>((Func<KeyValuePair<int, StadiumData>, int>) (kvp => kvp.Value.Size)).Take<KeyValuePair<int, StadiumData>>(10).Select<KeyValuePair<int, StadiumData>, int>((Func<KeyValuePair<int, StadiumData>, int>) (kvp => kvp.Key)).ToList<int>();
  }

  private void SetHostToFirstTeam()
  {
    if (!this.ClubIDs.Contains((short) this.HostAssociationID))
      return;
    this.ClubIDs.Remove((short) this.HostAssociationID);
    this.ClubIDs.Insert(0, (short) this.HostAssociationID);
  }

  private void PostFirstMatchNewsIfFirstMatch(Fixture fixture)
  {
    DateTime dateTime = this.StartDate;
    DateTime date1 = dateTime.Date;
    dateTime = fixture.Time;
    DateTime date2 = dateTime.Date;
    if (!(date1 == date2))
      return;
    MessageManager.InternationalOpeningCeremonyMatch(fixture);
  }

  public void ProcessInternationalCompetitionFixture(Fixture fixture)
  {
    if (fixture.InternationalFixturePlayedAndProcessed)
      return;
    switch (this.Stage)
    {
      case CompetitionStage.GroupStage:
        Competition.UpdateGroupTables(this.ID);
        this.ProgressFinishedGroups();
        this.PostFirstMatchNewsIfFirstMatch(fixture);
        break;
      case CompetitionStage.CupStage:
        this.AddWinnerToNextKnockoutRound(fixture);
        break;
      case CompetitionStage.InternationalSemiFinal:
        this.ProgressTeamsToFinalRound(fixture);
        break;
      case CompetitionStage.InternationalFinal:
        this.ProcessFinalRoundFixtures(fixture);
        break;
    }
    fixture.InternationalFixturePlayedAndProcessed = true;
  }

  private bool IsCupGroupFinished(CupGroup group)
  {
    bool flag = true;
    for (int index1 = 0; index1 < group.Turns.Count; ++index1)
    {
      int numFixtures = group.Turns[index1].NumFixtures;
      for (int index2 = 0; index2 < numFixtures; ++index2)
      {
        if (!group.Turns[index1].Fixture[index2].IsPlayed)
        {
          flag = false;
          break;
        }
      }
    }
    return flag;
  }

  private void ProgressFinishedGroups()
  {
    bool flag = true;
    for (int index = 0; index < this.Groups.Count; ++index)
    {
      if (this.IsCupGroupFinished(this.Groups[index]))
      {
        this.ProgressGroupIntoNextRound(index);
        this.ProcessGroupTeamExpectations(this.Groups[index]);
      }
      else
        flag = false;
    }
    if (!flag)
      return;
    this.AllInternationalGroupsFinished();
  }

  private void AllInternationalGroupsFinished()
  {
    if (this.ID == CompetitionID.Euros)
      this.ProgressBestFourThirdPlaceTeamsFromEurosGroups();
    this.Stage = CompetitionStage.CupStage;
    if (!this.IsManagedAssociationInCompetition())
      return;
    MessageManager.InternationalGroupsFinished(this.ID);
  }

  private void ProgressGroupIntoNextRound(int groupIndex)
  {
    switch (this.ID)
    {
      case CompetitionID.FifaWorldCup:
        this.ProgressWorldCupGroupIntoRoundOfSixteen(groupIndex);
        break;
      case CompetitionID.Euros:
        this.ProgressEurosGroupIntoRoundOfSixteen(groupIndex);
        break;
      case CompetitionID.AfcAsianCup:
        this.ProgressAfcAsianGroupToQuarterFinals(groupIndex);
        break;
      case CompetitionID.CopaAmerica:
        this.ProgressCopaAmericaGroupToQuarterFinals(groupIndex);
        break;
      case CompetitionID.AfricaCupOfNations:
        this.ProgressAfricaCupNationsGroupToQuarterFinals(groupIndex);
        break;
    }
  }

  private void ProcessFinalRoundFixtures(Fixture fixture)
  {
    int num = (int) fixture.homeActualScore > (int) fixture.awayActualScore ? 1 : 0;
    CountryAssociationID countryAssociationId = num != 0 ? fixture.InternationalHomeTeamID : fixture.InternationalAwayTeamID;
    CountryAssociationID key = num != 0 ? fixture.InternationalAwayTeamID : fixture.InternationalHomeTeamID;
    if (!fixture.finalCompetitionFixture)
      return;
    this.AddInternationalHonour((int) (short) fixture.Time.Year, countryAssociationId);
    Game.instance.g_InternationalTeam[countryAssociationId].ProcessCompRemoval(InternationalTeam.CompetitionResult.WIN);
    Game.instance.g_InternationalTeam[key].ProcessCompRemoval(InternationalTeam.CompetitionResult.FINAL);
    this.Suspensions.ResetYellowCardsAndBans();
    if (countryAssociationId == Game.instance.CurrentManagedAssociationId)
    {
      Game.instance.ManagedInternationalTeamProfile.AddTrophy(fixture.CompetitionID);
      MessageManager.InternationalYouWin(fixture.CompetitionID);
      ModalController.Instance().ShowCompetitionWinnersModal(fixture.competitiontype, 0, fixture.CompetitionID);
      AnalyticsController.TrackCupWonEvent(fixture.CompetitionName);
    }
    this.LogTournamentCompleteEvent((short) countryAssociationId);
  }

  private void LogTournamentCompleteEvent(short winner)
  {
    AnalyticsController.LogEvent("internationalTournamentComplete", new Dictionary<string, string>()
    {
      {
        "tournament",
        this.Name
      },
      {
        "winningTeam",
        Game.GetInternationalTeam((int) winner).Name
      },
      {
        "saveID",
        FirebaseEventParam.GetsaveUIDParamValue()
      }
    });
  }

  private void AddInternationalHonour(int year, CountryAssociationID winnerID)
  {
    if (this.Honours.ContainsKey((short) year))
      return;
    this.Honours.Add((short) year, (short) winnerID);
  }

  private void ProgressTeamsToFinalRound(Fixture fixture)
  {
    RoundTurnTracker turnTrackerForRound = this.GetTurnTrackerForRound((int) this.Cup.CurrentRound + 1, this.ID);
    if (turnTrackerForRound == null)
      return;
    int num1 = (int) fixture.homeActualScore > (int) fixture.awayActualScore ? 1 : 0;
    short teamID = num1 != 0 ? fixture.HomeTeamID : fixture.AwayTeamID;
    short num2 = num1 != 0 ? fixture.AwayTeamID : fixture.HomeTeamID;
    if (turnTrackerForRound.FirstTurnIndex < turnTrackerForRound.LastTurnIndex)
      this.Cup.Turn[turnTrackerForRound.FirstTurnIndex].Fixture[0].SetHomeOrAwayTeamID(num2);
    Fixture fixture1 = this.Cup.Turn[turnTrackerForRound.LastTurnIndex].Fixture[0];
    fixture1.finalCompetitionFixture = true;
    fixture1.SetHomeOrAwayTeamID(teamID);
    Game.instance.g_InternationalTeam[(CountryAssociationID) num2].ProcessCompRemoval(InternationalTeam.CompetitionResult.SEMI);
    if (!fixture1.TeamsInitialised)
      return;
    ++this.Cup.CurrentRound;
    this.Stage = CompetitionStage.InternationalFinal;
  }

  private void AddWinnerToNextKnockoutRound(Fixture fixture)
  {
    RoundTurnTracker turnTrackerForRound = this.GetTurnTrackerForRound((int) this.Cup.CurrentRound + 1, this.ID);
    if (turnTrackerForRound == null)
      return;
    int num1 = (int) fixture.homeActualScore > (int) fixture.awayActualScore ? 1 : 0;
    short num2 = num1 != 0 ? fixture.HomeTeamID : fixture.AwayTeamID;
    short num3 = num1 != 0 ? fixture.AwayTeamID : fixture.HomeTeamID;
    bool flag = false;
    for (int firstTurnIndex = turnTrackerForRound.FirstTurnIndex; firstTurnIndex <= turnTrackerForRound.LastTurnIndex; ++firstTurnIndex)
    {
      foreach (Fixture fixture1 in this.Cup.Turn[firstTurnIndex].Fixture)
      {
        if (fixture1.HomeTeamID == (short) -1)
        {
          fixture1.SetHomeTeamID(num2);
          flag = true;
          break;
        }
        if (fixture1.AwayTeamID == (short) -1)
        {
          fixture1.SetAwayTeamID(num2);
          flag = true;
          break;
        }
      }
      if (flag)
      {
        this.Cup.InCup.Remove(num3);
        this.SendNextRoundMessageForManagedUser((CountryAssociationID) num2, (CountryAssociationID) num3);
        this.ProcessKnockoutRoundTeamExpectation((CountryAssociationID) num3);
        this.ProgressToNextKnockoutRoundIfRequired();
        break;
      }
    }
  }

  private void SendNextRoundMessageForManagedUser(
    CountryAssociationID winner,
    CountryAssociationID loser)
  {
    if (winner == Game.instance.CurrentManagedAssociationId)
    {
      MessageManager.InternationalYouProgressToNextRound(this.ID, InternationalController.Instance.ManagedAssociation.Data.Name);
    }
    else
    {
      if (loser != Game.instance.CurrentManagedAssociationId)
        return;
      MessageManager.InternationalYouGotKnockedOut(this.ID, InternationalController.Instance.ManagedAssociation.Data.Name);
    }
  }

  private void ProcessGroupTeamExpectations(CupGroup group)
  {
    for (int index = 0; index < group.TeamIDs.Count; ++index)
    {
      if (!this.Cup.InCup.Contains(group.TeamIDs[index]))
        Game.instance.g_InternationalTeam[(CountryAssociationID) group.TeamIDs[index]].ProcessCompRemoval(InternationalTeam.CompetitionResult.GROUP);
    }
  }

  private void ProcessKnockoutRoundTeamExpectation(CountryAssociationID teamID)
  {
    if (this.Cup.InCup.Count >= 8)
    {
      Game.instance.g_InternationalTeam[teamID].ProcessCompRemoval(InternationalTeam.CompetitionResult.R16);
    }
    else
    {
      if (this.Cup.InCup.Count < 4)
        return;
      Game.instance.g_InternationalTeam[teamID].ProcessCompRemoval(InternationalTeam.CompetitionResult.QUARTER);
    }
  }

  private void ProgressToNextKnockoutRoundIfRequired()
  {
    if (this.Cup.InCup.Count != 8 && this.Cup.InCup.Count != 4)
      return;
    ++this.Cup.CurrentRound;
    this.ProgressStatusIfRequired();
  }

  private void ProgressStatusIfRequired()
  {
    if (this.Cup.InCup.Count != 4)
      return;
    this.Stage = CompetitionStage.InternationalSemiFinal;
    this.Suspensions.ResetYellowCards();
  }

  private RoundTurnTracker GetTurnTrackerForRound(int round, CompetitionID competitionID)
  {
    switch (competitionID)
    {
      case CompetitionID.FifaWorldCup:
        return this.GetWorldCupTurnTrackerForRound(round);
      case CompetitionID.Euros:
        return this.GetEurosTurnTrackerForRound(round);
      case CompetitionID.AfcAsianCup:
        return this.GetAfcAsianTurnTrackerForRound(round);
      case CompetitionID.CopaAmerica:
        return this.GetCopaAmericaTurnTrackerForRound(round);
      case CompetitionID.AfricaCupOfNations:
        return this.GetAfricaCupNationsTurnTrackerForRound(round);
      default:
        return (RoundTurnTracker) null;
    }
  }

  public static void ProcessInternationalChecksForFirstDayOfCurrentMonth(DateTime currentDate)
  {
    foreach (CompetitionID key in Game.instance.g_competitions.Keys)
    {
      if (Competition.IsCompetitionInternational(key))
      {
        Competition gCompetition = Game.instance.g_competitions[key];
        if ((!(currentDate.AddMonths(1) < gCompetition.StartDate) ? 0 : (gCompetition.StartDate < currentDate.AddMonths(2) ? 1 : 0)) != 0)
        {
          MessageManager.InternationalSquadsNamed(gCompetition.ID);
          if (gCompetition.IsManagedAssociationInCompetition())
            MessageManager.PickYourInternationalSquad(gCompetition.ID);
        }
      }
    }
  }

  public static CompetitionID GetNextOrCurrentCompetitionIDForManagedAssociation()
  {
    CompetitionID managedAssociation = CompetitionID.None;
    foreach (CompetitionID key in Game.instance.g_competitions.Keys)
    {
      if (Competition.IsCompetitionInternational(key))
      {
        Competition gCompetition = Game.instance.g_competitions[key];
        if (gCompetition.IsManagedAssociationInCompetition() && Game.instance.CurrentDate < gCompetition.EndDate && gCompetition.StartDate < Game.instance.CurrentDate.AddYears(1))
        {
          managedAssociation = gCompetition.ID;
          break;
        }
      }
    }
    return managedAssociation;
  }

  public class AssociationEntryForCompetition
  {
    public CountryAssociationID AssociationID;
    public bool MainCupWinnerEntry;
    public int NumClubs;

    public AssociationEntryForCompetition(
      CountryAssociationID associationID,
      int numClubs,
      bool useCupWinner = false)
    {
      this.AssociationID = associationID;
      this.MainCupWinnerEntry = useCupWinner;
      this.NumClubs = numClubs;
    }
  }

  public class ClubCoefficientInfo
  {
    public short clubid;
    public int coeff;
  }

  private class ThirdPlaceGroupStatistics
  {
    public int GroupID;
    public short TeamID = -1;
    public byte GamesWon;
    public short GoalsFor;
    public short GoalsAgainst;
    public int GoalsDifference;
    public int Points;

    public ThirdPlaceGroupStatistics(
      int groupID,
      short teamID,
      byte gamesWon,
      short goalsFor,
      short goalsAgainst,
      int points)
    {
      this.GroupID = groupID;
      this.TeamID = teamID;
      this.GamesWon = gamesWon;
      this.GoalsFor = goalsFor;
      this.GoalsAgainst = goalsAgainst;
      this.GoalsDifference = (int) goalsFor - (int) goalsAgainst;
      this.Points = points;
    }
  }

  private class GroupToNextRoundMap
  {
    public int Group;
    public int WinnerFixtureIndex;
    public int RunnerUpFixtureIndex;

    public GroupToNextRoundMap(int group, int winnerFixtureIndex, int runnerUpFixtureIndex)
    {
      this.Group = group;
      this.WinnerFixtureIndex = winnerFixtureIndex;
      this.RunnerUpFixtureIndex = runnerUpFixtureIndex;
    }
  }
}
