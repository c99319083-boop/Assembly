// Decompiled with JetBrains decompiler
// Type: Association
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable enable
public class Association
{
  private const byte FirstDayOfSeasonWeekOfMonth = 2;
  private const DayOfWeek FirstDayOfWeekInSeason = DayOfWeek.Saturday;
  public 
  #nullable disable
  Dictionary<int, int> MatchBan = new Dictionary<int, int>();
  public List<Club> ClubBuyingList = new List<Club>();
  public List<Cup> CupList = new List<Cup>();

  public CountryAssociationID ID { get; set; }

  public AssociationTransferWindow TransferWindowDates { get; } = new AssociationTransferWindow();

  private List<short> ClubIdList { get; } = new List<short>();

  private List<Club> ClubList { get; } = new List<Club>();

  private List<string> SeasonList { get; } = new List<string>();

  private List<ChosenLeague> AllChosenLeagues { get; } = new List<ChosenLeague>();

  private List<LeagueData> AllLeagues { get; } = new List<LeagueData>();

  public bool isTransferWindowOpen { get; set; }

  public bool IsFirstSevenDaysOfTransferWindow
  {
    get
    {
      return this.IsTransferWindowOpen && Game.instance.CurrentDate <= this.TransferWindowDates.StartDate.AddDays(7.0);
    }
  }

  public bool IsLastSevenDaysOfTransferWindow
  {
    get
    {
      return this.IsTransferWindowOpen && Game.instance.CurrentDate >= this.TransferWindowDates.EndDate.AddDays(-7.0);
    }
  }

  public DateTime MidSeasonTransferWindowDate
  {
    get => this.TransferWindowDates.MidSeasonTransferWindowDate;
  }

  public bool IsTransferWindowOpen => this.TransferWindowDates.EndDate != DateTime.MinValue;

  internal void BuildBuyingClubList(DateTime oneWeekAgo, eLeagueDataId leagueId)
  {
    this.ClubBuyingList.Clear();
    foreach (Club club in Game.instance.g_ClubData.Values)
    {
      if (!club.IsUserManaged && club.AssociationId == this.ID && club.WillBuyPlayers(oneWeekAgo) && club.LeagueID == leagueId)
        this.ClubBuyingList.Add(club);
    }
    this.ClubBuyingList.Shuffle<Club>();
  }

  internal bool IsBigPlayerBidPeriod
  {
    get
    {
      if (this.TransferWindowDates.IsBigPlayerBidPeriod)
      {
        switch (this.ID)
        {
          case CountryAssociationID.England:
          case CountryAssociationID.Spain:
          case CountryAssociationID.France:
          case CountryAssociationID.Germany:
          case CountryAssociationID.Italy:
          case CountryAssociationID.SaudiArabia:
            return true;
        }
      }
      return false;
    }
  }

  internal bool IsPreSeasonWindow
  {
    get => this.TransferWindowDates.WindowId == eWhichTransferWindow.PreSeason;
  }

  internal List<DateTime> LoanEndDates => this.TransferWindowDates.ValidLoanEndDates(this.ID);

  public bool IsFirstDayOfTransferWindow
  {
    get
    {
      DateTime dateTime = this.TransferWindowDates.NextStartDate;
      DateTime date1 = dateTime.Date;
      dateTime = Game.instance.CurrentDate;
      dateTime = dateTime.Date;
      DateTime date2 = dateTime.Date;
      return date1 == date2;
    }
  }

  public bool IsLastDayOfTransferWindow
  {
    get
    {
      DateTime dateTime = this.TransferWindowDates.EndDate;
      DateTime date1 = dateTime.Date;
      dateTime = Game.instance.CurrentDate;
      dateTime = dateTime.Date;
      DateTime date2 = dateTime.Date;
      return date1 == date2;
    }
  }

  public DateTime NextTransferWindowStartDate => this.TransferWindowDates.NextStartDate;

  public DateTime CurrentTransferWindowEndDate => this.TransferWindowDates.EndDate;

  public bool IsOutsideOfTransferWindow
  {
    get
    {
      AssociationTransferWindow transferWindowDates = this.TransferWindowDates;
      if (transferWindowDates == null)
        return false;
      DateTime date = Game.instance.CurrentDate.Date.Date;
      return !(date >= transferWindowDates.StartDate) || !(date <= transferWindowDates.EndDate);
    }
  }

  public string Name => Game.instance.g_CountryData[(int) this.ID].Name;

  public void SetIsTransferWindowOpen()
  {
    this.isTransferWindowOpen = !this.IsOutsideOfTransferWindow;
  }

  public DateTime GetSeasonStartDate(string seasonid)
  {
    return TimeDateHelpers.GetNthDayOfMonth(2, DayOfWeek.Saturday, (int) this.GetTopDivision().SeasonOneStart, int.Parse(seasonid.Substring(0, 4)));
  }

  public DateTime GetSeasonStartDate() => this.GetSeasonStartDate(this.GetCurrentSeasonID());

  public string GetCurrentSeasonID()
  {
    List<string> seasonIdsForDate = this.GetAllSeasonIDsForDate(Game.instance.CurrentDate);
    return seasonIdsForDate[seasonIdsForDate.Count - 1];
  }

  public List<string> GetAllSeasonIDsForDate(DateTime thedate)
  {
    this.SeasonList.Clear();
    DateTime firstOfMonthDate1 = TimeDateHelpers.GetFirstOfMonthDate(thedate);
    LeagueData topDivision = this.GetTopDivision();
    byte seasonOneStart = topDivision.SeasonOneStart;
    byte seasonOneEnd = topDivision.SeasonOneEnd;
    Association.FirstSeasonDetails firstSeasonDetails = this.GetFirstSeasonDetails();
    DateTime firstOfMonthDate2 = TimeDateHelpers.GetFirstOfMonthDate(firstSeasonDetails.StartDate);
    if (firstOfMonthDate2 <= firstOfMonthDate1)
    {
      this.SeasonList.Add(firstSeasonDetails.SeasonID);
      DateTime dateTime = firstOfMonthDate2;
      while (true)
      {
        dateTime = dateTime.AddYears(1);
        int num;
        if (dateTime <= firstOfMonthDate1)
        {
          if ((int) seasonOneStart > (int) seasonOneEnd)
          {
            List<string> seasonList = this.SeasonList;
            num = dateTime.Year;
            string str1 = num.ToString();
            num = dateTime.Year + 1;
            string str2 = num.ToString();
            string str3 = $"{str1}/{str2}";
            seasonList.Add(str3);
          }
          else
          {
            List<string> seasonList = this.SeasonList;
            num = dateTime.Year;
            string str = num.ToString();
            seasonList.Add(str);
          }
        }
        else
          break;
      }
    }
    else
    {
      List<string> seasonList = this.SeasonList;
      int num = firstOfMonthDate2.Year;
      string str4 = num.ToString();
      num = firstOfMonthDate2.Year + 1;
      string str5 = num.ToString();
      string str6 = $"{str4}/{str5}";
      seasonList.Add(str6);
    }
    return this.SeasonList;
  }

  public void CreateFirstSeason(CountryAssociationID assocID)
  {
    int latitude = (int) Game.instance.g_CountryData[(int) assocID].Latitude;
    if (Game.instance.Seed != -1)
      latitude += Game.instance.Seed;
    int seed = Game.instance.Random.GetSeed();
    Game.instance.Random.SetSeed(latitude);
    Association.FirstSeasonDetails firstSeasonDetails = this.GetFirstSeasonDetails();
    Game.instance.g_season.NewSeason(firstSeasonDetails.SeasonID, this.ID, firstSeasonDetails.StartDate, true);
    Game.instance.Random.SetSeed(seed);
  }

  public bool IsSingleYearSeason()
  {
    LeagueData topDivision = this.GetTopDivision();
    return (int) topDivision.SeasonOneStart < (int) topDivision.SeasonOneEnd;
  }

  public Association.FirstSeasonDetails GetFirstSeasonDetails()
  {
    Association.FirstSeasonDetails firstSeasonDetails = new Association.FirstSeasonDetails();
    firstSeasonDetails.StartDate = new DateTime();
    firstSeasonDetails.SeasonID = "";
    DateTime dateTime = !(Game.instance.StartDate == DateTime.MinValue) ? Game.instance.StartDate : Game.GameStartDate;
    int year = dateTime.Year;
    int month = dateTime.Month;
    LeagueData topDivision = this.GetTopDivision();
    if (topDivision != null)
    {
      int seasonOneStart = (int) topDivision.SeasonOneStart;
      int seasonOneEnd = (int) topDivision.SeasonOneEnd;
      bool flag = this.IsSingleYearSeason();
      if (month > seasonOneEnd && seasonOneStart < seasonOneEnd || month > seasonOneEnd && month <= seasonOneStart)
      {
        if (month > seasonOneStart)
        {
          firstSeasonDetails.StartDate = TimeDateHelpers.GetNthDayOfMonth(2, DayOfWeek.Saturday, seasonOneStart, year + 1);
          firstSeasonDetails.SeasonID = !flag ? $"{(year + 1).ToString()}/{(year + 2).ToString()}" : (year + 1).ToString();
        }
        else
        {
          firstSeasonDetails.StartDate = TimeDateHelpers.GetNthDayOfMonth(2, DayOfWeek.Saturday, seasonOneStart, year);
          firstSeasonDetails.SeasonID = !flag ? $"{year.ToString()}/{(year + 1).ToString()}" : year.ToString();
        }
      }
      else if (seasonOneStart <= month)
      {
        firstSeasonDetails.StartDate = TimeDateHelpers.GetNthDayOfMonth(2, DayOfWeek.Saturday, seasonOneStart, year);
        firstSeasonDetails.SeasonID = !flag ? $"{year.ToString()}/{(year + 1).ToString()}" : year.ToString();
      }
      else
      {
        firstSeasonDetails.StartDate = TimeDateHelpers.GetNthDayOfMonth(2, DayOfWeek.Saturday, seasonOneStart, year - 1);
        firstSeasonDetails.SeasonID = !flag ? $"{(year - 1).ToString()}/{year.ToString()}" : (year - 1).ToString();
      }
    }
    return firstSeasonDetails;
  }

  public 
  #nullable enable
  LeagueData? GetTopDivision()
  {
    LeagueData topDivision = (LeagueData) null;
    foreach (LeagueData leagueData in Game.instance.g_LeagueData.Values)
    {
      if (leagueData.AssociationID == this.ID && leagueData.Division == (byte) 1)
      {
        topDivision = leagueData;
        break;
      }
    }
    return topDivision;
  }

  public 
  #nullable disable
  List<short> GetClubIdList()
  {
    this.ClubIdList.Clear();
    foreach (LeagueData leagueData in this.LeaguesInAssociation)
    {
      foreach (short clubId in leagueData.ClubIdList)
        this.ClubIdList.Add(clubId);
    }
    return this.ClubIdList;
  }

  public List<Club> GetClubList()
  {
    if (this.ClubList.Count == 0)
    {
      foreach (LeagueData leagueData in this.LeaguesInAssociation)
      {
        foreach (Club club in leagueData.Clubs)
          this.ClubList.Add(club);
      }
    }
    return this.ClubList;
  }

  public List<int> GetPlayerList()
  {
    List<int> playerList = new List<int>();
    if (this.ID == CountryAssociationID.NoAssociation)
    {
      playerList.AddRange((IEnumerable<int>) TransfersController.instance.FreeAgents.List);
    }
    else
    {
      List<short> clubIdList = this.GetClubIdList();
      int count1 = clubIdList.Count;
      for (int index1 = 0; index1 < count1; ++index1)
      {
        Club club = Game.clubData(clubIdList[index1]);
        int count2 = club.squad.Players.Count;
        playerList.Capacity = playerList.Count + count2;
        for (int index2 = 0; index2 < count2; ++index2)
          playerList.Add(club.squad.Players[index2].Id);
      }
    }
    return playerList;
  }

  public int GetPlayerCount()
  {
    int playerCount = 0;
    if (this.ID == CountryAssociationID.NoAssociation)
    {
      foreach (PlayerData playerData in Game.instance.g_PlayerData.Values)
      {
        if (!playerData.IsRetired && playerData.IsFreeAgent)
          ++playerCount;
      }
    }
    else
    {
      foreach (short clubId in this.GetClubIdList())
        playerCount += Game.clubData(clubId).squad.Players.Count;
    }
    return playerCount;
  }

  public List<ChosenLeague> GetAllLeagues()
  {
    this.AllChosenLeagues.Clear();
    foreach (ChosenLeague league in Game.instance.g_season.Leagues)
    {
      if (league.AssocID == this.ID)
        this.AllChosenLeagues.Add(league);
    }
    return this.AllChosenLeagues;
  }

  public List<LeagueData> LeaguesInAssociation
  {
    get
    {
      if (this.AllLeagues.Count == 0)
      {
        foreach (LeagueData leagueData in Game.instance.g_LeagueData.Values)
        {
          if (leagueData.AssociationID == this.ID)
            this.AllLeagues.Add(leagueData);
        }
      }
      return this.AllLeagues;
    }
  }

  public int NumberOfDivisions => this.LeaguesInAssociation.Count;

  public void BuildCupList()
  {
    this.CupList.Clear();
    foreach (Cup cup in Game.instance.g_season.Cups)
    {
      if (cup.AssocID == this.ID)
        this.CupList.Add(cup);
    }
  }

  public List<short> GetTopDivisionClubs()
  {
    LeagueData topDivision = this.GetTopDivision();
    if (topDivision == null)
      return new List<short>();
    if (!Game.instance.g_association_seasonlog.ContainsKey(this.ID))
      return new List<short>((IEnumerable<short>) topDivision.ClubIdList);
    List<short> topDivisionClubs = new List<short>();
    List<short> clubIdList = this.GetClubIdList();
    byte numClubs = topDivision.NumClubs;
    int count = clubIdList.Count;
    for (int index = 0; index < count && topDivisionClubs.Count < (int) numClubs; ++index)
    {
      if (Game.clubData(clubIdList[index]).Division == (byte) 0)
        topDivisionClubs.Add(clubIdList[index]);
    }
    return topDivisionClubs;
  }

  public void CheckForPlayersToRetire()
  {
    Game.instance.Random.SetSeed((int) (Game.instance.Seed + Game.instance.CurrentDate.GetEpochSeconds() + this.ID) % 32768 /*0x8000*/);
    AssociationRetirementStats associationRetirementStats = new AssociationRetirementStats();
    TransfersController.instance.FreeAgentManager.CheckForPlayersToRetire();
    foreach (Club club in Game.instance.g_ClubData.Values)
    {
      if (club.AssociationId == this.ID)
        club.squad.CheckForPlayersToRetire(ref associationRetirementStats);
    }
  }

  public void ProcessLastDayOfTransferWindow()
  {
  }

  public void NewSeason()
  {
    this.MatchBan.Clear();
    foreach (eLeagueDataId key in Game.instance.g_LeagueData.Keys)
    {
      if (Game.instance.g_LeagueData[key].AssociationID == this.ID)
        ChosenLeague.GetOrCreateChosenLeague(key).NewSeason();
    }
  }

  public struct FirstSeasonDetails
  {
    public string SeasonID;
    public DateTime StartDate;
  }
}
