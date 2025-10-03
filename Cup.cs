// Decompiled with JetBrains decompiler
// Type: Cup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
[Serializable]
public class Cup : ICompetitionScreenData
{
  public CountryAssociationID AssocID { get; set; }

  public int CupDataID { get; set; }

  public byte NumRounds { get; set; }

  public byte CurrentRound { get; set; }

  public byte CurrentTurnIx { get; set; }

  public bool DrawIsDue { get; set; }

  public List<short> InCup { get; set; } = new List<short>();

  public List<global::Turn> Turn { get; set; } = new List<global::Turn>();

  public DateTime HideCurrentRoundUntil { get; set; }

  public int CupOrderIndex { get; set; }

  public int CupRating { get; set; }

  public string Name { get; set; }

  public Dictionary<short, short> Honours { get; set; } = new Dictionary<short, short>();

  public Dictionary<byte, byte> LeagueTeamsForRound { get; set; } = new Dictionary<byte, byte>();

  public Dictionary<byte, byte> ByesForRound { get; set; } = new Dictionary<byte, byte>();

  public Dictionary<byte, byte> LegsForRound { get; set; } = new Dictionary<byte, byte>();

  public Dictionary<byte, bool> ExtraTimeForRound { get; set; } = new Dictionary<byte, bool>();

  public Dictionary<byte, byte> ContinentalTeamsForRound { get; set; } = new Dictionary<byte, byte>();

  public Dictionary<byte, RoundData> RoundsData { get; set; } = new Dictionary<byte, RoundData>();

  public Dictionary<byte, string> RoundNames { get; set; } = new Dictionary<byte, string>();

  public List<byte> NumTeamsPerRound { get; set; } = new List<byte>();

  public List<CupTeamsInfo> TeamsLeftToJoin { get; set; } = new List<CupTeamsInfo>();

  public Continent ContinentId => Game.instance.g_CountryData[(int) this.AssocID].ContinentId;

  public string LogoFilename { get; set; }

  public static void Initialise(int cupID, CountryAssociationID assocID, string seasonID)
  {
    CupData cupData = Game.instance.g_CupData[cupID];
    CupTypeID subType = cupData.SubType;
    List<Cup> cups = Game.instance.g_season.Cups;
    short index1 = -1;
    Cup cup = (Cup) null;
    for (short index2 = 0; (int) index2 < cups.Count; ++index2)
    {
      if (cups[(int) index2].AssocID == cupData.CountryID)
      {
        if (cups[(int) index2].CupDataID == (int) cupData.CupDataID)
        {
          cup = cups[(int) index2];
          break;
        }
        index1 = (short) ((int) index2 + 1);
      }
    }
    if (cup == null)
    {
      cup = new Cup();
      if (index1 != (short) -1)
        cups.Insert((int) index1, cup);
      else
        cups.Add(cup);
    }
    cup.NewSeason(cupData, cupID, assocID);
    if (cup.LogoFilename == null)
    {
      CountryData countryData = Game.instance.g_CountryData[(int) assocID];
      cup.Name = CountryData.GetCupName(cup.CupOrderIndex, countryData.Nationality);
    }
    int seed = Game.instance.Random.GetSeed();
    Game.instance.Random.SetSeed(Game.instance.Seed + cup.CupOrderIndex + int.Parse(seasonID.Substring(seasonID.Length - 1)) + (int) assocID * (int) subType);
    if (cup.ReadCupStructureFromDatabase(cupID))
      cup.StartCupWithDatabaseData();
    else if (cupID != 105)
      DebugSM.LogError("No schedule data exists for cup " + cupID.ToString());
    Game.instance.Random.SetSeed(seed);
  }

  private void NewSeason(CupData cupData, int cupID, CountryAssociationID assocID)
  {
    this.Name = cupData.Name;
    this.LogoFilename = cupData.LogoFilename;
    this.CupDataID = cupID;
    this.CupOrderIndex = cupData.CupOrderIndex;
    this.AssocID = assocID;
    this.CurrentRound = (byte) 0;
    this.CurrentTurnIx = (byte) 0;
    this.DrawIsDue = false;
    this.Honours = cupData.Honours;
  }

  private bool ReadCupStructureFromDatabase(int cupID)
  {
    bool flag = false;
    this.NumRounds = (byte) 0;
    this.NumTeamsPerRound = new List<byte>();
    this.LeagueTeamsForRound = new Dictionary<byte, byte>();
    this.ByesForRound = new Dictionary<byte, byte>();
    this.LegsForRound = new Dictionary<byte, byte>();
    this.ExtraTimeForRound = new Dictionary<byte, bool>();
    this.ContinentalTeamsForRound = new Dictionary<byte, byte>();
    this.RoundsData = new Dictionary<byte, RoundData>();
    this.RoundNames = new Dictionary<byte, string>();
    CupScheduleTbl cupScheduleTbl = Game.instance.sqLiteDataService.cupScheduleTbl;
    IEnumerable<CupScheduleRec> source = cupScheduleTbl.ReadForCup(cupID);
    if (source.Any<CupScheduleRec>())
    {
      flag = true;
      foreach (CupScheduleRec cupScheduleRec in source)
      {
        byte numRounds = this.NumRounds;
        ++this.NumRounds;
        this.NumTeamsPerRound.Add((byte) cupScheduleRec.numteams);
        if (cupScheduleRec.roundname != null)
        {
          string translatedRoundName = cupScheduleTbl.GetTranslatedRoundName(cupScheduleRec.roundname);
          this.RoundNames.Add(numRounds, translatedRoundName);
        }
        else if (cupScheduleRec.roundnumber > 0)
        {
          string str = $"{Helpers.GetOrdinalString(cupScheduleRec.roundnumber).FirstLetterToUpperCaseOrConvertNullToEmptyString()} {Translation.GetText("cup-round")}";
          this.RoundNames.Add(numRounds, str);
        }
        else
        {
          switch (cupScheduleRec.numteams)
          {
            case 2:
              this.RoundNames.Add(numRounds, Translation.GetText("final"));
              break;
            case 4:
              this.RoundNames.Add(numRounds, Translation.GetText("semi-final"));
              break;
            case 8:
              this.RoundNames.Add(numRounds, Translation.GetText("quarter-final"));
              break;
          }
        }
        this.LegsForRound.Add(numRounds, (byte) cupScheduleRec.legs);
        this.ExtraTimeForRound.Add(numRounds, cupScheduleRec.extratime);
        RoundData roundData = new RoundData();
        roundData.CompetitionID = (CompetitionID) this.CupDataID;
        roundData.Dates = new List<DateTime>();
        if (cupScheduleRec.weeknum != null)
          roundData.Dates.Add(DateTime.Parse(cupScheduleRec.weeknum));
        if (cupScheduleRec.weeknum2 != null)
          roundData.Dates.Add(DateTime.Parse(cupScheduleRec.weeknum2));
        this.RoundsData.Add(numRounds, roundData);
        if (cupScheduleRec.continental)
          this.ContinentalTeamsForRound.Add(numRounds, (byte) cupScheduleRec.newTeams);
        else
          this.LeagueTeamsForRound.Add(numRounds, (byte) cupScheduleRec.newTeams);
        this.ByesForRound.Add(numRounds, (byte) cupScheduleRec.byenumteams);
      }
    }
    return flag;
  }

  private static int GetStadiumID(int cupDataId, short homeClubId)
  {
    int stadiumId = 0;
    if (Game.instance.g_CupData[cupDataId].SubType == CupTypeID.CommunityShield)
      stadiumId = Cup.GetCupFinalStadiumID(cupDataId);
    if (stadiumId == 0)
      stadiumId = Club.GetStadiumDataID(homeClubId);
    return stadiumId;
  }

  private void StartCupWithDatabaseData()
  {
    this.CreateListOfAllTeamsInvolved();
    foreach (CupTeamsInfo cupTeamsInfo in this.TeamsLeftToJoin)
      this.CupRating += (int) Game.clubData(cupTeamsInfo.ClubId).AverageRating;
    this.CupRating /= this.TeamsLeftToJoin.Count;
    this.InCup = new List<short>();
    byte count = this.LeagueTeamsForRound[(byte) 0];
    if (this.TeamsLeftToJoin.Count < (int) count)
      count = (byte) this.TeamsLeftToJoin.Count;
    List<short> clubList = new List<short>();
    short num1 = (short) this.ByesForRound[(byte) 0];
    byte num2 = (byte) ((uint) count - (uint) num1);
    for (int index = 0; index < (int) num1; ++index)
      this.InCup.Add(this.TeamsLeftToJoin.Pop<CupTeamsInfo>().ClubId);
    for (int index = 0; index < (int) num2; ++index)
    {
      CupTeamsInfo cupTeamsInfo = this.TeamsLeftToJoin.Pop<CupTeamsInfo>();
      clubList.Add(cupTeamsInfo.ClubId);
      this.InCup.Add(cupTeamsInfo.ClubId);
    }
    DateTime futureRoundDate1 = Cup.GetFutureRoundDate((byte) 0, this);
    byte index1 = 0;
    this.Turn = new List<global::Turn>();
    this.Turn.Add(new global::Turn(this.RoundNames.Count > 0 ? this.RoundNames[(byte) 0] : string.Empty));
    this.Turn[(int) index1].Date = futureRoundDate1;
    int num3 = clubList.Count / 2;
    PreSeason.CancelFriendliesNearCompetitiveMatches(clubList, futureRoundDate1);
    List<int> rangedList = Helpers.CreateRangedList(clubList.Count);
    rangedList.Shuffle<int>();
    int num4 = 0;
    this.Turn[(int) index1].Fixture = new List<Fixture>();
    byte currentRound = 0;
    for (int index2 = 0; index2 < num3; ++index2)
    {
      this.Turn[(int) index1].Fixture.Add(new Fixture()
      {
        countryid = this.AssocID,
        competitiontype = eCompetitionType.Cup,
        CompetitionID = (CompetitionID) this.CupDataID,
        finalCompetitionFixture = num3 == 1,
        StageName = this.GetRoundName((int) currentRound),
        dateoffset = 0,
        Time = futureRoundDate1
      });
      List<short> shortList1 = clubList;
      List<int> intList1 = rangedList;
      int index3 = num4;
      int num5 = index3 + 1;
      int index4 = intList1[index3];
      short num6 = shortList1[index4];
      List<short> shortList2 = clubList;
      List<int> intList2 = rangedList;
      int index5 = num5;
      num4 = index5 + 1;
      int index6 = intList2[index5];
      short awayTeamID = shortList2[index6];
      this.Turn[(int) index1].Fixture[index2].SetTeamsAndStadium(num6, awayTeamID);
      this.Turn[(int) index1].Fixture[index2].stadiumid = Cup.GetStadiumID(this.CupDataID, num6);
      Game.instance.g_season.Schedule.AddCupFixture(this.Turn[(int) index1].Fixture[index2], futureRoundDate1);
    }
    byte num7 = (byte) ((uint) currentRound + 1U);
    byte index7 = (byte) ((uint) index1 + 1U);
    for (; (int) num7 < (int) this.NumRounds; ++num7)
    {
      byte legNum = 1;
      if (this.LegsForRound.ContainsKey(num7))
        legNum = this.LegsForRound[num7];
      short num8 = (short) this.ByesForRound[num7];
      int num9 = ((int) this.NumTeamsPerRound[(int) num7] - (int) num8) / 2;
      DateTime futureRoundDate2 = Cup.GetFutureRoundDate(num7, this);
      this.Turn.Add(new global::Turn(this.RoundNames[num7]));
      this.Turn[(int) index7].Date = futureRoundDate2;
      this.Turn[(int) index7].Fixture = new List<Fixture>();
      for (int index8 = 0; index8 < num9; ++index8)
      {
        this.Turn[(int) index7].Fixture.Add(new Fixture()
        {
          countryid = this.AssocID,
          competitiontype = eCompetitionType.Cup,
          CompetitionID = (CompetitionID) this.CupDataID,
          StageName = this.GetRoundName((int) num7),
          dateoffset = 0
        });
        if (num9 == 1)
        {
          this.Turn[(int) index7].Fixture[index8].stadiumid = Cup.GetCupFinalStadiumID(this.CupDataID);
          this.Turn[(int) index7].Fixture[index8].finalCompetitionFixture = true;
        }
      }
      ++index7;
      if (legNum == (byte) 2)
      {
        DateTime futureRoundDate3 = Cup.GetFutureRoundDate(num7, this, legNum);
        this.Turn.Add(new global::Turn(this.RoundNames[num7]));
        this.Turn[(int) index7].Date = futureRoundDate3;
        this.Turn[(int) index7].Fixture = new List<Fixture>();
        for (int index9 = 0; index9 < num9; ++index9)
        {
          this.Turn[(int) index7].Fixture.Add(new Fixture()
          {
            countryid = this.AssocID,
            competitiontype = eCompetitionType.Cup,
            CompetitionID = (CompetitionID) this.CupDataID,
            StageName = this.GetRoundName((int) num7),
            dateoffset = 0
          });
          if (num9 == 1)
          {
            this.Turn[(int) index7].Fixture[index9].stadiumid = Cup.GetCupFinalStadiumID(this.CupDataID);
            this.Turn[(int) index7].Fixture[index9].finalCompetitionFixture = true;
            this.Turn[(int) index7].Fixture[index9].StageName = "final";
          }
        }
        ++index7;
      }
    }
  }

  private static DateTime GetFutureRoundDate(byte roundNum, Cup cup, byte legNum = 1)
  {
    DateTime futureRoundDate = DateTime.MinValue;
    if (Game.instance.g_CupData[cup.CupDataID].SubType == CupTypeID.CommunityShield && cup.NumRounds == (byte) 1)
    {
      futureRoundDate = Schedule.GetFutureYearDate(cup.RoundsData[roundNum].Dates[0], Game.instance.CurrentDate);
      futureRoundDate = futureRoundDate.AddHours((double) Schedule.GetKickOffTimeForDay(futureRoundDate.DayOfWeek));
    }
    else if (cup.RoundsData.ContainsKey(roundNum))
    {
      RoundData roundData = cup.RoundsData[roundNum];
      if (roundData.Dates.Count > 0)
      {
        futureRoundDate = Schedule.GetFutureYearDate(roundData.Dates[(int) legNum - 1], Game.instance.CurrentDate);
        futureRoundDate = futureRoundDate.AddHours((double) Schedule.GetKickOffTimeForDay(futureRoundDate.DayOfWeek));
      }
    }
    else
      futureRoundDate = Cup.GetMainCupFirstRoundDate(cup.AssocID, (int) cup.NumRounds);
    return futureRoundDate;
  }

  private void CreateListOfAllTeamsInvolved()
  {
    CupData cupData = Game.instance.g_CupData[this.CupDataID];
    if (cupData.SubType == CupTypeID.CommunityShield)
    {
      this.CreateClubListForShield();
    }
    else
    {
      if (cupData.SubType != CupTypeID.DomesticCup)
        return;
      this.CreateClubListForKnockoutCup();
    }
  }

  private void CreateClubListForKnockoutCup()
  {
    List<ChosenLeague> list1 = Game.instance.g_season.Leagues.Where<ChosenLeague>((Func<ChosenLeague, bool>) (x => x.AssocID == this.AssocID)).ToList<ChosenLeague>();
    byte num1 = 0;
    byte num2 = 0;
    foreach (byte num3 in this.LeagueTeamsForRound.Values)
      num1 += num3;
    foreach (byte num4 in this.ContinentalTeamsForRound.Values)
    {
      num1 += num4;
      num2 += num4;
    }
    this.TeamsLeftToJoin = new List<CupTeamsInfo>();
    if (this.ContinentalTeamsForRound.Count > 0)
    {
      List<Competition> competitionList = new List<Competition>();
      if (this.ContinentId == Continent.Europe)
      {
        competitionList.Add(Game.instance.g_competitions[CompetitionID.UefaChampionsLeague]);
        competitionList.Add(Game.instance.g_competitions[CompetitionID.UefaEuropaLeague]);
        competitionList.Add(Game.instance.g_competitions[CompetitionID.UefaConferenceLeague]);
      }
      if (this.ContinentId == Continent.SouthAmerica)
      {
        competitionList.Add(Game.instance.g_competitions[CompetitionID.CopaLibertadores]);
        competitionList.Add(Game.instance.g_competitions[CompetitionID.CopaSudamerica]);
      }
      byte num5 = 0;
      using (Dictionary<byte, byte>.Enumerator enumerator = this.ContinentalTeamsForRound.GetEnumerator())
      {
        if (enumerator.MoveNext())
          num5 = enumerator.Current.Value;
      }
      byte pos = 1;
      foreach (Competition competition in competitionList)
      {
        try
        {
          List<short> list2 = competition.Qualifiers.InCup.Where<short>((Func<short, bool>) (x => Game.clubData(x).AssociationId == this.AssocID)).ToList<short>();
          for (int index = 0; index < list2.Count && num5 != (byte) 0; ++index)
          {
            this.AddTeamToCupObject((byte) 1, pos, (byte) 1, list2[index]);
            ++pos;
            --num5;
            --num1;
          }
          if (num5 != (byte) 0)
          {
            List<short> list3 = competition.ClubIDs.Where<short>((Func<short, bool>) (x => Game.clubData(x).AssociationId == this.AssocID)).ToList<short>();
            for (int index = 0; index < list3.Count && num5 != (byte) 0; ++index)
            {
              this.AddTeamToCupObject((byte) 1, pos, (byte) 1, list3[index]);
              ++pos;
              --num5;
              --num1;
            }
          }
          if (num5 != (byte) 0)
          {
            List<short> list4 = competition.PlayoffAutoQualifyClubIDs.Where<short>((Func<short, bool>) (x => Game.clubData(x).AssociationId == this.AssocID)).ToList<short>();
            for (int index = 0; index < list4.Count; ++index)
            {
              if (num5 != (byte) 0)
              {
                this.AddTeamToCupObject((byte) 1, pos, (byte) 1, list4[index]);
                ++pos;
                --num5;
                --num1;
              }
              else
                break;
            }
          }
        }
        catch
        {
          string message = $"Error in Cup.CreateClubListForKnockoutCup() cupID:{this.CupDataID.ToString()}\n\n";
          for (int index = 0; index < competition.Qualifiers.InCup.Count; ++index)
          {
            short clubId = competition.Qualifiers.InCup[index];
            try
            {
              message = $"{message}\nID: {clubId.ToString()}, Club: {Game.clubData(clubId).Name}, Club Assoc: {Game.clubData(clubId).AssociationId.ToString()}";
            }
            catch
            {
              DebugSM.LogError($"Problem with using club ID: {clubId.ToString()} for competition: {competition.ID.ToString()}");
            }
          }
          DebugSM.LogError(message);
        }
      }
    }
    if (this.TeamsLeftToJoin.Count != (int) num2)
      DebugSM.LogError($"Cup data check error in cup: {this.CupDataID.ToString()}. Cup requires {num2.ToString()} Continental qualifing teams to be added but {this.TeamsLeftToJoin.Count.ToString()} were actually added.");
    byte pos1 = 1;
    foreach (ChosenLeague chosenLeague in list1)
    {
      foreach (LeagueTableItem leagueTableItem in chosenLeague.LeagueTable.LeagueTableItems)
      {
        if ((int) chosenLeague.NumClubs >= (int) pos1)
        {
          short clubId = leagueTableItem.ClubId;
          if (num1 != (byte) 0)
          {
            if (this.AddTeamToCupObject((byte) 0, pos1, chosenLeague.Division, clubId))
              --num1;
            ++pos1;
          }
          else
            break;
        }
        else
          break;
      }
      pos1 = (byte) 1;
      if (num1 == (byte) 0)
        break;
    }
    if (num1 != (byte) 0)
    {
      List<short> playableClubsForAssoc = ClubList.GetAllUnPlayableClubsForAssoc(this.AssocID);
      if (playableClubsForAssoc.Count + (int) this.ByesForRound[(byte) 0] < (int) num1)
        DebugSM.LogError($"Cup data error. Cup: {this.CupDataID}. Incorrect num teams to fill. Unplayable.Count = {playableClubsForAssoc.Count}, byes = {this.ByesForRound[(byte) 0]}, numTeamsLeftToJoin = {num1}");
      for (int index = 0; index < playableClubsForAssoc.Count && index < (int) num1; ++index)
        this.TeamsLeftToJoin.Add(new CupTeamsInfo()
        {
          ContinentalQualified = (byte) 0,
          LeaguePos = (byte) 99,
          Division = (byte) 99,
          ClubId = playableClubsForAssoc[index]
        });
    }
    this.TeamsLeftToJoin = this.TeamsLeftToJoin.OrderByDescending<CupTeamsInfo, byte>((Func<CupTeamsInfo, byte>) (x => x.ContinentalQualified)).ThenBy<CupTeamsInfo, byte>((Func<CupTeamsInfo, byte>) (x => x.Division)).ThenBy<CupTeamsInfo, byte>((Func<CupTeamsInfo, byte>) (x => x.LeaguePos)).Reverse<CupTeamsInfo>().ToList<CupTeamsInfo>();
  }

  private void CreateClubListForShield()
  {
    string seasonId = Game.instance.g_season.SeasonID;
    byte num1 = 0;
    foreach (byte num2 in this.LeagueTeamsForRound.Values)
      num1 += num2;
    if (Season.IsFirstSeason(seasonId, this.AssocID))
    {
      CupData cupData = Game.instance.g_CupData[this.CupDataID];
      for (int index = 0; index < (int) num1; ++index)
      {
        if (index < cupData.Entrants.Count)
          this.AddTeamToCupObject((byte) 0, (byte) (index + 1), (byte) 1, cupData.Entrants[index]);
      }
    }
    else
    {
      SeasonLog orGetSeasonLog = Season.CreateOrGetSeasonLog(this.AssocID, Season.GetPreviousSeasonID(seasonId));
      short allLeaguePosition1 = orGetSeasonLog.Leagues[0].AllLeaguePositions[0];
      short allLeaguePosition2 = orGetSeasonLog.Leagues[0].AllLeaguePositions[1];
      short cupWinnersClubId = orGetSeasonLog.CupWinnersClubIds[0];
      short num3 = -1;
      short firstCupIdForCountry = CupData.GetFirstCupIDForCountry(this.AssocID);
      if (orGetSeasonLog.CupRunnersUpClubIds.ContainsKey((int) firstCupIdForCountry))
        num3 = orGetSeasonLog.CupRunnersUpClubIds[(int) firstCupIdForCountry];
      else
        DebugSM.LogError("CUP Error getting teams for shield match. No Cup runner up was found for cup: " + firstCupIdForCountry.ToString());
      List<short> shortList = new List<short>();
      if (!shortList.Contains(allLeaguePosition1))
        shortList.Add(allLeaguePosition1);
      if (!shortList.Contains(cupWinnersClubId))
        shortList.Add(cupWinnersClubId);
      if (num1 > (byte) 2)
      {
        if (!shortList.Contains(allLeaguePosition2))
          shortList.Add(allLeaguePosition2);
        if (!shortList.Contains(num3))
          shortList.Add(num3);
      }
      for (short index = 1; shortList.Count < (int) num1 && (int) index < orGetSeasonLog.Leagues[0].AllLeaguePositions.Count; ++index)
      {
        short allLeaguePosition3 = orGetSeasonLog.Leagues[0].AllLeaguePositions[(int) index];
        if (!shortList.Contains(allLeaguePosition3))
          shortList.Add(allLeaguePosition3);
      }
      for (int index = 0; index < (int) num1; ++index)
        this.AddTeamToCupObject((byte) 0, (byte) (index + 1), (byte) 1, shortList[index]);
    }
  }

  private bool AddTeamToCupObject(byte isContinental, byte pos, byte div, short clubID)
  {
    bool flag = false;
    foreach (CupTeamsInfo cupTeamsInfo in this.TeamsLeftToJoin)
    {
      if ((int) cupTeamsInfo.ClubId == (int) clubID)
      {
        flag = true;
        break;
      }
    }
    bool cupObject = false;
    if (!flag)
    {
      this.TeamsLeftToJoin.Add(new CupTeamsInfo()
      {
        ContinentalQualified = isContinental,
        LeaguePos = pos,
        Division = div,
        ClubId = clubID
      });
      cupObject = true;
    }
    return cupObject;
  }

  public static DateTime GetMainCupFirstRoundDate(CountryAssociationID associd, int numRounds)
  {
    DateTime cupFirstRoundDate = Game.instance.g_association[associd].GetSeasonStartDate(Game.instance.g_season.SeasonID).AddDays((double) ((18 + (7 - numRounds) * 4) * 7));
    cupFirstRoundDate = cupFirstRoundDate.AddHours((double) Schedule.GetKickOffTimeForDay(cupFirstRoundDate.DayOfWeek));
    return cupFirstRoundDate;
  }

  public static int GetCupFinalStadiumID(int cupDataID)
  {
    if (Game.instance.g_CupData.ContainsKey(cupDataID))
    {
      List<int> stadiumId = Game.instance.g_CupData[cupDataID].stadiumID;
      if (stadiumId.Count > 0)
      {
        int key = stadiumId[Game.instance.Random.GetRand(0, stadiumId.Count - 1)];
        return Game.instance.g_StadiumDataIDLookup[key];
      }
    }
    int ID = 0;
    CountryAssociationID countryIdFromCode = CountryData.GetCountryIDFromCode(Game.instance.g_CupData[cupDataID].CountryCode);
    foreach (int key in Game.instance.g_StadiumData.Keys)
    {
      if (StadiumData.GetCountryDataID(key) == countryIdFromCode && (ID == 0 || StadiumData.GetSize(ID) < StadiumData.GetSize(key)))
        ID = key;
    }
    if (ID != 0)
      return ID;
    foreach (int key in Game.instance.g_StadiumData.Keys)
    {
      if (StadiumData.GetName(key) == "Wembley Stadium")
        return key;
    }
    return 0;
  }

  public string GetRoundName(int currentRound = -1)
  {
    if (currentRound == -1)
      currentRound = (int) this.CurrentRound;
    string roundName;
    if (this.RoundNames.ContainsKey((byte) currentRound))
    {
      roundName = this.RoundNames[(byte) currentRound];
    }
    else
    {
      switch ((int) this.NumRounds - currentRound)
      {
        case 0:
          roundName = Translation.GetText("cup-final");
          break;
        case 1:
          roundName = Translation.GetText("cup-semi-final");
          break;
        case 2:
          roundName = Translation.GetText("cup-quarter-final");
          break;
        default:
          roundName = $"{Helpers.GetOrdinalString(currentRound + 1).FirstLetterToUpperCaseOrConvertNullToEmptyString()} {Translation.GetText("cup-round")}";
          break;
      }
    }
    return roundName;
  }

  public static void PostFixture(Fixture fix, DateTime fixturetime)
  {
    Cup cupFromId = Game.instance.g_season.GetCupFromID(fix.CompetitionID);
    byte num1 = 1;
    if (cupFromId.LegsForRound.ContainsKey(cupFromId.CurrentRound))
      num1 = cupFromId.LegsForRound[cupFromId.CurrentRound];
    switch (num1)
    {
      case 1:
        int num2 = (int) fix.homeScore <= (int) fix.awayScore ? ((int) fix.awayScore <= (int) fix.homeScore ? ((int) fix.homePenalties <= (int) fix.awayPenalties ? ((int) fix.awayPenalties <= (int) fix.homePenalties ? 2 : 1) : 0) : 1) : 0;
        if (num2 == 2)
        {
          int currentManagedClubId = (int) Game.instance.CurrentManagedClubId;
          if ((int) fix.HomeTeamID == currentManagedClubId)
          {
            fix.setPenalties((sbyte) 5, (sbyte) 4);
            num2 = 0;
            DebugSM.LogError("CUP_postfixure() - managed club were involved (ix 1). Putting them through");
          }
          else if ((int) fix.AwayTeamID == currentManagedClubId)
          {
            fix.setPenalties((sbyte) 4, (sbyte) 5);
            num2 = 1;
            DebugSM.LogError("CUP_postfixure() - managed club were involved (ix 1). Putting them through");
          }
          else
          {
            int rand = Game.instance.Random.GetRand(0, 1);
            fix.setPenalties(rand == 0 ? (sbyte) 5 : (sbyte) 4, rand == 1 ? (sbyte) 5 : (sbyte) 4);
            num2 = rand == 0 ? 0 : 1;
            DebugSM.LogError("CUP_postfixure() - managed club were not involved. Putting random team through");
          }
        }
        int count = cupFromId.InCup.Count;
        if (num2 == 0)
        {
          for (int index = 0; index < count; ++index)
          {
            if ((int) cupFromId.InCup[index] == (int) fix.AwayTeamID)
            {
              cupFromId.InCup.RemoveAt(index);
              break;
            }
          }
        }
        else if (num2 == 1)
        {
          for (int index = 0; index < count; ++index)
          {
            if ((int) cupFromId.InCup[index] == (int) fix.HomeTeamID)
            {
              cupFromId.InCup.RemoveAt(index);
              break;
            }
          }
        }
        else
          DebugSM.LogError("ERROR - Cup game was drawn - this is not yet handled");
        if ((Game.instance.CurrentDate - fixturetime).Hours < 3 && ((int) fix.HomeTeamID == (int) Game.instance.CurrentManagedClubId || (int) fix.AwayTeamID == (int) Game.instance.CurrentManagedClubId) && cupFromId.InCup.Count > 1)
        {
          switch (num2)
          {
            case 0:
              if ((int) fix.HomeTeamID == (int) Game.instance.CurrentManagedClubId)
              {
                double prizeMoney4Cup = Economy.GetPrizeMoney4Cup(cupFromId, (int) cupFromId.CurrentRound);
                int stringToUse = Messages.ChoseCupRoundMessage(cupFromId);
                MessageManager.CupProgress(fix, (int) prizeMoney4Cup, cupFromId, stringToUse);
                Economy.AwardPrizeMoney4Cup(cupFromId, (int) cupFromId.CurrentRound);
                ObjectivesController.Instance.UpdateCupRunObjectivePostSemiFinalRoundWin(cupFromId);
                break;
              }
              MessageManager.CupKnockedOut(fix);
              break;
            case 1:
              if ((int) fix.AwayTeamID == (int) Game.instance.CurrentManagedClubId)
              {
                double prizeMoney4Cup = Economy.GetPrizeMoney4Cup(cupFromId, (int) cupFromId.CurrentRound);
                int stringToUse = Messages.ChoseCupRoundMessage(cupFromId);
                MessageManager.CupProgress(fix, (int) prizeMoney4Cup, cupFromId, stringToUse);
                Economy.AwardPrizeMoney4Cup(cupFromId, (int) cupFromId.CurrentRound);
                ObjectivesController.Instance.UpdateCupRunObjectivePostSemiFinalRoundWin(cupFromId);
                break;
              }
              MessageManager.CupKnockedOut(fix);
              break;
          }
        }
        if (cupFromId.InCup.Count == 1)
        {
          if ((Game.instance.CurrentDate - fixturetime).Hours >= 3)
            break;
          SeasonLog orGetSeasonLog = Season.CreateOrGetSeasonLog(fix.countryid, Game.instance.g_season.SeasonID);
          short winnerId;
          if ((int) fix.HomeTeamID == (int) Game.instance.CurrentManagedClubId || (int) fix.AwayTeamID == (int) Game.instance.CurrentManagedClubId)
          {
            string competitionName = Helpers.GetCompetitionName(fix.competitiontype, fix.CompetitionID);
            if (num2 == 0)
            {
              if ((int) fix.HomeTeamID == (int) Game.instance.CurrentManagedClubId)
              {
                int num3 = (int) Economy.AwardPrizeMoney4Cup(cupFromId, (int) cupFromId.CurrentRound);
                ModalController.Instance().ShowCompetitionWinnersModal(fix.competitiontype, num3, fix.CompetitionID);
                MessageManager.CupFinalWon(fix, num3);
                AnalyticsController.TrackCupWonEvent(competitionName);
                ObjectivesController.Instance.UpdateObjectivesPostCupWin(cupFromId);
                Game.instance.ManagedClubProfile.AddCupTrophy(CupData.GetCupData(cupFromId.CupDataID));
                Game.instance.ManagedClubProfile.CurrentClubConfidence.AwardCompetitionWinConfidence(eCompetitionType.Cup);
                Game.instance.ManagerController.UserManager.AdjustRating(1);
              }
              else
                MessageManager.CupFinalLost(fix);
              winnerId = fix.HomeTeamID;
              orGetSeasonLog.CupRunnersUpClubIds[(int) fix.CompetitionID] = fix.AwayTeamID;
            }
            else
            {
              if ((int) fix.AwayTeamID == (int) Game.instance.CurrentManagedClubId)
              {
                int num4 = (int) Economy.AwardPrizeMoney4Cup(cupFromId, (int) cupFromId.CurrentRound);
                ModalController.Instance().ShowCompetitionWinnersModal(fix.competitiontype, num4, fix.CompetitionID);
                MessageManager.CupFinalWon(fix, num4);
                AnalyticsController.TrackCupWonEvent(competitionName);
                ObjectivesController.Instance.UpdateObjectivesPostCupWin(cupFromId);
                Game.instance.ManagedClubProfile.AddCupTrophy(CupData.GetCupData(cupFromId.CupDataID));
                Game.instance.ManagedClubProfile.CurrentClubConfidence.AwardCompetitionWinConfidence(eCompetitionType.Cup);
                Game.instance.ManagerController.UserManager.AdjustRating(1);
              }
              else
                MessageManager.CupFinalLost(fix);
              winnerId = fix.AwayTeamID;
              orGetSeasonLog.CupRunnersUpClubIds[(int) fix.CompetitionID] = fix.HomeTeamID;
            }
          }
          else if (num2 == 0)
          {
            MessageManager.CupFinalResult(fix);
            winnerId = fix.HomeTeamID;
            orGetSeasonLog.CupRunnersUpClubIds[(int) fix.CompetitionID] = fix.AwayTeamID;
          }
          else
          {
            MessageManager.CupFinalResult(fix);
            winnerId = fix.AwayTeamID;
            orGetSeasonLog.CupRunnersUpClubIds[(int) fix.CompetitionID] = fix.HomeTeamID;
          }
          new HonoursHelper().AddWinnerToHonours(cupFromId, winnerId, Game.instance.g_season.SeasonID);
          break;
        }
        cupFromId.DrawIsDue = Cup.AreAllMatchesInCurrentTurnPlayed(cupFromId);
        break;
      case 2:
        int num5 = Cup.IsCurrentRoundSecondLeg(cupFromId) ? 1 : 0;
        short currentManagedClubId1 = Game.instance.CurrentManagedClubId;
        if (num5 != 0)
        {
          Fixture2LegHelper fixture2LegHelper = new Fixture2LegHelper(fix);
          int num6 = fixture2LegHelper.homeInLeg1OverallAggregate();
          int num7 = fixture2LegHelper.awayInLeg1OverallAggregate();
          if (cupFromId.InCup.Count == 2)
          {
            SeasonLog orGetSeasonLog = Season.CreateOrGetSeasonLog(fix.countryid, Game.instance.g_season.SeasonID);
            short winnerId;
            short num8;
            if (num6 > num7)
            {
              winnerId = fix.AwayTeamID;
              num8 = fix.HomeTeamID;
            }
            else if (num7 > num6)
            {
              winnerId = fix.HomeTeamID;
              num8 = fix.AwayTeamID;
            }
            else if (fix.homePenalties > (short) 0 || fix.awayPenalties > (short) 0)
            {
              if ((int) fix.homePenalties > (int) fix.awayPenalties)
              {
                winnerId = fix.HomeTeamID;
                num8 = fix.AwayTeamID;
              }
              else
              {
                winnerId = fix.AwayTeamID;
                num8 = fix.HomeTeamID;
              }
            }
            else if ((int) fix.HomeTeamID == (int) currentManagedClubId1)
            {
              winnerId = fix.HomeTeamID;
              num8 = fix.AwayTeamID;
            }
            else if ((int) fix.AwayTeamID == (int) currentManagedClubId1)
            {
              winnerId = fix.AwayTeamID;
              num8 = fix.HomeTeamID;
            }
            else
            {
              winnerId = fix.AwayTeamID;
              num8 = fix.HomeTeamID;
            }
            int index = cupFromId.InCup.IndexOf(num8);
            if (index != -1)
              cupFromId.InCup.RemoveAt(index);
            if ((int) winnerId == (int) currentManagedClubId1)
            {
              double prizemoney = Economy.AwardPrizeMoney4Cup(cupFromId, (int) cupFromId.CurrentRound);
              MessageManager.CupFinalWon(fix, (int) prizemoney);
              Game.instance.ManagedClubProfile.AddCupTrophy(CupData.GetCupData(cupFromId.CupDataID));
              Game.instance.ManagedClubProfile.CurrentClubConfidence.AwardCompetitionWinConfidence(eCompetitionType.Cup);
              Game.instance.ManagerController.UserManager.AdjustRating(1);
              ObjectivesController.Instance.UpdateObjectivesPostCupWin(cupFromId);
            }
            else if ((int) num8 == (int) currentManagedClubId1)
              MessageManager.CupFinalLost(fix);
            orGetSeasonLog.CupRunnersUpClubIds[(int) fix.CompetitionID] = num8;
            new HonoursHelper().AddWinnerToHonours(cupFromId, winnerId, Game.instance.g_season.SeasonID);
            break;
          }
          short num9 = num6 <= num7 ? (num7 <= num6 ? (fix.homePenalties > (short) 0 || fix.awayPenalties > (short) 0 ? ((int) fix.homePenalties <= (int) fix.awayPenalties ? fix.HomeTeamID : fix.AwayTeamID) : ((int) fix.HomeTeamID != (int) currentManagedClubId1 ? ((int) fix.AwayTeamID != (int) currentManagedClubId1 ? fix.HomeTeamID : fix.HomeTeamID) : fix.AwayTeamID)) : fix.AwayTeamID) : fix.HomeTeamID;
          int index1 = cupFromId.InCup.IndexOf(num9);
          if (index1 != -1)
            cupFromId.InCup.RemoveAt(index1);
          cupFromId.DrawIsDue = Cup.AreAllMatchesInCurrentTurnPlayed(cupFromId);
          if (((int) num9 != (int) fix.HomeTeamID ? (int) fix.HomeTeamID : (int) fix.AwayTeamID) == (int) currentManagedClubId1)
          {
            int prizeMoney4Cup = (int) Economy.GetPrizeMoney4Cup(cupFromId, (int) cupFromId.CurrentRound);
            MessageManager.CupProgress(fix, prizeMoney4Cup, cupFromId, Messages.ChoseCupRoundMessage(cupFromId));
            Economy.AwardPrizeMoney4Cup(cupFromId, (int) cupFromId.CurrentRound);
            ObjectivesController.Instance.UpdateCupRunObjectivePostSemiFinalRoundWin(cupFromId);
            break;
          }
          if ((int) num9 != (int) currentManagedClubId1)
            break;
          MessageManager.CupKnockedOut(fix);
          break;
        }
        foreach (Fixture fixture in cupFromId.Turn[(int) cupFromId.CurrentTurnIx + 1].Fixture)
        {
          if ((int) fix.HomeTeamID == (int) fixture.AwayTeamID && (int) fix.AwayTeamID == (int) fixture.HomeTeamID)
          {
            fixture.setleg1Score((sbyte) fix.homeScore, (sbyte) fix.awayScore);
            break;
          }
        }
        if (!Cup.AreAllMatchesInCurrentTurnPlayed(cupFromId))
          break;
        ++cupFromId.CurrentTurnIx;
        break;
    }
  }

  public void ValidateAndCorrectIsDrawDue()
  {
    if (this.InCup.Count != 2 || this.Turn.Count <= 0 || this.Turn[this.Turn.Count - 1].Fixture.Count <= 0 || this.Turn[this.Turn.Count - 1].Fixture[0].TeamIDs[0] != (short) -1 || this.DrawIsDue)
      return;
    this.DrawIsDue = true;
  }

  private static bool AreAllMatchesInCurrentTurnPlayed(Cup cup)
  {
    bool flag = true;
    List<Fixture> fixture = cup.Turn[(int) cup.CurrentTurnIx].Fixture;
    int numFixtures = cup.Turn[(int) cup.CurrentTurnIx].NumFixtures;
    for (int index = 0; index < numFixtures; ++index)
    {
      if (!fixture[index].IsPlayed)
      {
        flag = false;
        break;
      }
    }
    return flag;
  }

  public static bool IsCurrentRoundSecondLeg(Cup cup)
  {
    return Cup.IsRoundSecondLeg(cup, cup.CurrentTurnIx);
  }

  public static bool IsRoundSecondLeg(Cup cup, byte turnIx)
  {
    byte num1 = 0;
    for (byte key = 0; (int) key <= (int) cup.NumRounds; ++key)
    {
      byte num2 = 1;
      if (cup.LegsForRound.ContainsKey(key))
        num2 = cup.LegsForRound[key];
      num1 += num2;
      if ((int) num1 > (int) turnIx)
        break;
    }
    byte num3 = (byte) ((uint) num1 - 1U);
    return (int) turnIx >= (int) num3;
  }

  public static byte GetRoundNumFromTurnIx(Cup cup, int index)
  {
    byte roundNumFromTurnIx = 0;
    byte num1 = 0;
    for (byte key = 0; (int) key < (int) cup.NumRounds; ++key)
    {
      byte num2 = 1;
      if (cup.LegsForRound.ContainsKey(key))
        num2 = cup.LegsForRound[key];
      num1 += num2;
      if (index < (int) num1)
      {
        roundNumFromTurnIx = key;
        break;
      }
    }
    return roundNumFromTurnIx;
  }

  public static byte GetTurnIxFromCupFixture(Cup cup, Fixture fix)
  {
    bool flag = false;
    byte index1;
    for (index1 = (byte) 0; (int) index1 < cup.Turn.Count; ++index1)
    {
      List<Fixture> fixture = cup.Turn[(int) index1].Fixture;
      for (int index2 = 0; index2 < fixture.Count; ++index2)
      {
        if (fix == fixture[index2])
        {
          flag = true;
          break;
        }
      }
      if (flag)
        break;
    }
    return index1;
  }

  public static bool IsRoundMultiLegged(Cup cup, byte roundNum)
  {
    return cup.LegsForRound.ContainsKey(roundNum) && cup.LegsForRound[roundNum] > (byte) 1;
  }

  public static bool DoesRoundHaveExtraTime(Cup cup, byte roundNum)
  {
    return !cup.ExtraTimeForRound.ContainsKey(roundNum) || cup.ExtraTimeForRound[roundNum];
  }

  public static DateTime DrawNextRound(Cup cup)
  {
    ++cup.CurrentRound;
    ++cup.CurrentTurnIx;
    int count1 = cup.InCup.Count;
    byte num1 = 1;
    if (cup.LegsForRound.ContainsKey(cup.CurrentRound))
      num1 = cup.LegsForRound[cup.CurrentRound];
    byte num2 = cup.NumTeamsPerRound[(int) cup.CurrentRound];
    int num3 = (int) num2;
    if (count1 != num3)
    {
      byte num4 = 0;
      if (cup.LeagueTeamsForRound.ContainsKey(cup.CurrentRound))
        num4 = cup.LeagueTeamsForRound[cup.CurrentRound];
      if (cup.ContinentalTeamsForRound.ContainsKey(cup.CurrentRound))
        num4 += cup.ContinentalTeamsForRound[cup.CurrentRound];
      for (int index = 0; index < (int) num4; ++index)
        cup.InCup.Add(cup.TeamsLeftToJoin.Pop<CupTeamsInfo>().ClubId);
    }
    $"Cup::DrawNextRound() check 1. clubs expected: {num2}, actual: {cup.InCup.Count}, cup: {cup.CupDataID}";
    if (cup.InCup.Count < (int) num2)
    {
      List<short> clubIdList = Game.instance.g_association[cup.AssocID].GetClubIdList();
      for (int index = 0; cup.InCup.Count < (int) num2 && index < clubIdList.Count; ++index)
      {
        short clubId = clubIdList[index];
        if (!Cup.IsClubInCup(cup.CupDataID, clubId))
          cup.InCup.Add(clubId);
      }
    }
    else if (cup.InCup.Count > (int) num2)
    {
      int count2 = cup.InCup.Count - (int) num2;
      cup.InCup.RemoveRange(0, count2);
    }
    $"Cup::DrawNextRound() check 2. clubs expected: {num2}, actual: {cup.InCup.Count}, cup: {cup.CupDataID}";
    if (cup.InCup.Count != (int) num2)
      return DateTime.MinValue;
    List<int> rangedList = Helpers.CreateRangedList(cup.InCup.Count);
    rangedList.Shuffle<int>();
    short currentManagedClubId = Game.instance.CurrentManagedClubId;
    byte currentTurnIx = cup.CurrentTurnIx;
    for (int index1 = 0; index1 < (int) num1; ++index1)
    {
      byte num5 = 0;
      if (index1 != 0)
        ++currentTurnIx;
      List<Fixture> fixture1 = cup.Turn[(int) currentTurnIx].Fixture;
      int numFixtures = cup.Turn[(int) currentTurnIx].NumFixtures;
      for (int index2 = 0; index2 < numFixtures; ++index2)
      {
        Fixture fixture2 = fixture1[index2];
        if (index1 == 0)
        {
          Fixture fixture3 = fixture2;
          List<short> inCup1 = cup.InCup;
          List<int> intList1 = rangedList;
          int index3 = (int) num5;
          byte num6 = (byte) (index3 + 1);
          int index4 = intList1[index3];
          int homeTeamID = (int) inCup1[index4];
          List<short> inCup2 = cup.InCup;
          List<int> intList2 = rangedList;
          int index5 = (int) num6;
          num5 = (byte) (index5 + 1);
          int index6 = intList2[index5];
          int awayTeamID = (int) inCup2[index6];
          fixture3.SetTeamsAndStadium((short) homeTeamID, (short) awayTeamID);
          if ((int) fixture2.HomeTeamID == (int) currentManagedClubId)
            RandomEvent.SendMediaQuestion(RandomEvent.QuestionType.Cup, fixture2);
          else if ((int) fixture2.AwayTeamID == (int) currentManagedClubId)
            RandomEvent.SendMediaQuestion(RandomEvent.QuestionType.Cup, fixture2);
        }
        else
        {
          List<short> inCup3 = cup.InCup;
          List<int> intList3 = rangedList;
          int index7 = (int) num5;
          byte num7 = (byte) (index7 + 1);
          int index8 = intList3[index7];
          short num8 = inCup3[index8];
          Fixture fixture4 = fixture2;
          List<short> inCup4 = cup.InCup;
          List<int> intList4 = rangedList;
          int index9 = (int) num7;
          num5 = (byte) (index9 + 1);
          int index10 = intList4[index9];
          int homeTeamID = (int) inCup4[index10];
          int awayTeamID = (int) num8;
          fixture4.SetTeamsAndStadium((short) homeTeamID, (short) awayTeamID);
        }
        fixture2.stadiumid = numFixtures != 1 ? Club.GetStadiumDataID(fixture2.HomeTeamID) : Cup.GetCupFinalStadiumID(cup.CupDataID);
        fixture2.StageName = cup.GetRoundName((int) cup.CurrentRound);
        fixture2.Time = cup.Turn[(int) currentTurnIx].Date;
        Game.instance.g_season.Schedule.AddCupFixture(fixture2, fixture2.Time);
      }
    }
    cup.DrawIsDue = false;
    return cup.Turn[(int) cup.CurrentTurnIx].Date;
  }

  public static Cup GetCupFromCompID(CompetitionID compID)
  {
    List<Cup> cups = Game.instance.g_season.Cups;
    Cup cupFromCompId = (Cup) null;
    for (short index = 0; (int) index < cups.Count; ++index)
    {
      if ((CompetitionID) cups[(int) index].CupDataID == compID)
      {
        cupFromCompId = cups[(int) index];
        break;
      }
    }
    return cupFromCompId;
  }

  public static int GetCupOrderIndex(CompetitionID compID)
  {
    List<Cup> cups = Game.instance.g_season.Cups;
    int cupOrderIndex = -1;
    for (short index = 0; (int) index < cups.Count; ++index)
    {
      if ((CompetitionID) cups[(int) index].CupDataID == compID)
      {
        cupOrderIndex = cups[(int) index].CupOrderIndex;
        break;
      }
    }
    return cupOrderIndex;
  }

  public static void RefreshScheduleAfterGameLoad()
  {
    Schedule schedule = Game.instance.g_season.Schedule;
    foreach (Cup cup in Game.instance.g_season.Cups)
    {
      foreach (global::Turn turn in cup.Turn)
      {
        foreach (Fixture fixture in turn.Fixture)
        {
          if (!fixture.IsPlayed && fixture.HomeTeamID != (short) -1)
            schedule.AddFixture(fixture, fixture.Time, true);
        }
      }
    }
  }

  public static void DrawNextRoundIfDue()
  {
    Season gSeason = Game.instance.g_season;
    int count = gSeason.Cups.Count;
    for (int index = 0; index < count; ++index)
    {
      gSeason.Cups[index].ValidateAndCorrectIsDrawDue();
      if (gSeason.Cups[index].DrawIsDue)
      {
        Cup.DrawNextRound(gSeason.Cups[index]);
        if (gSeason.Cups[index].AssocID == Game.CurrentUserClub.AssociationID && gSeason.Cups[index].InCup.Count > 2)
          GameLoopController.Instance.PauseGameLoopForCupDraw(gSeason.Cups[index]);
      }
    }
  }

  public static bool IsClubInCup(int cupId, short clubId)
  {
    bool flag = false;
    for (int index1 = 0; index1 < Game.instance.g_season.Cups.Count; ++index1)
    {
      Cup cup = Game.instance.g_season.Cups[index1];
      if (cup.CupDataID == cupId)
      {
        flag = cup.InCup.Contains(clubId);
        if (!flag)
        {
          for (int index2 = 0; index2 < cup.TeamsLeftToJoin.Count; ++index2)
          {
            if ((int) cup.TeamsLeftToJoin[index2].ClubId == (int) clubId)
            {
              flag = true;
              break;
            }
          }
          break;
        }
        break;
      }
    }
    return flag;
  }

  public bool ShouldIgnoreFixture(short homeTeamID, short awayTeamID)
  {
    bool flag = false;
    if (this.HideCurrentRoundUntil > Game.instance.CurrentDate)
    {
      for (int index = 0; index < this.Turn[(int) this.CurrentRound].NumFixtures; ++index)
      {
        if (this.Turn[(int) this.CurrentRound].Fixture[index].IsBetween(homeTeamID, awayTeamID))
        {
          flag = true;
          break;
        }
      }
    }
    return flag;
  }

  public Dictionary<short, short> GetHonours() => this.Honours;

  public Dictionary<int, StatContainer> GetPlayerStats()
  {
    if (this.CupDataID == 105)
      return Game.instance.g_competitions[CompetitionID.ScottishLeagueCup].GetPlayerStats();
    Dictionary<int, StatContainer> playerStats = new Dictionary<int, StatContainer>();
    List<PlayerData> list = new List<PlayerData>();
    foreach (short allCupClub in Helpers.GetAllCupClubs(this))
    {
      if (allCupClub != (short) -1)
        list.AddRange<PlayerData>((ReadOnlyList<PlayerData>) Game.clubData(allCupClub).squad.Players);
    }
    foreach (PlayerData playerData in list)
    {
      if (!playerStats.ContainsKey(playerData.Id))
      {
        StatContainer currentCupStats = playerData.CareerStats.GetCurrentCupStats((CompetitionID) this.CupDataID);
        if (currentCupStats.GetStat(StatType.Appearances) + currentCupStats.GetStat(StatType.SubstituteAppearances) > 0)
          playerStats.Add(playerData.Id, currentCupStats);
      }
    }
    return playerStats;
  }

  public ChosenLeague GetChosenLeague() => (ChosenLeague) null;

  public Competition GetCompetitionForStagesView()
  {
    return this.CupDataID == 105 ? Game.instance.g_competitions[CompetitionID.ScottishLeagueCup] : (Competition) null;
  }

  public Dictionary<string, List<global::Turn>> GetSchedule()
  {
    if (this.CupDataID == 105)
      return Game.instance.g_competitions[CompetitionID.ScottishLeagueCup].GetSchedule();
    Dictionary<string, List<global::Turn>> schedule = new Dictionary<string, List<global::Turn>>();
    for (byte index = 0; (int) index < this.Turn.Count; ++index)
    {
      global::Turn turn = this.Turn[(int) index];
      string roundName = turn.RoundName;
      if (!schedule.ContainsKey(roundName))
        schedule.Add(roundName, new List<global::Turn>());
      schedule[roundName].Add(turn);
    }
    return schedule;
  }
}
