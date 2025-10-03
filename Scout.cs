// Decompiled with JetBrains decompiler
// Type: Scout
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public class Scout
{
  public const byte ReportWorldClass = 1;
  public const byte ReportExcellent = 2;
  public const byte ReportVeryGood = 3;
  public const byte ReportGood = 4;
  public const byte ReportDecent = 5;
  public const byte ReportNotGoodEnough = 6;
  public const short TooGoodForClub = -2;
  public const short NotGoodEnough = -1;
  public const byte ForStartingLineup = 0;
  public const byte ForSquad = 1;
  public const byte ForYouthTeam = 2;
  public int id;
  protected int startingMaxRating;
  protected int startingMinRating;
  protected int squadMaxRating;
  protected int squadMinRating;
  protected int youthMaxRating;
  protected int maxContractLength;
  private PlayerRatingEstimation playerRatingEstimation;
  public static readonly Dictionary<ScoutAssignmentTypes, ScoutAssignmentTypeDefaults> scoutAssignmentTypeDefaults = new Dictionary<ScoutAssignmentTypes, ScoutAssignmentTypeDefaults>()
  {
    {
      ScoutAssignmentTypes.Player,
      new ScoutAssignmentTypeDefaults(15, 1, 1)
    },
    {
      ScoutAssignmentTypes.Club,
      new ScoutAssignmentTypeDefaults(30, 2, 30)
    },
    {
      ScoutAssignmentTypes.Country,
      new ScoutAssignmentTypeDefaults(30, 4, 30)
    }
  };

  public Scout(int id = -1)
  {
    if (id != -1)
      this.id = id;
    this.playerRatingEstimation = PlayerRatingEstimation.Create(ClubFacility.ScoutNetwork);
  }

  public int GetCurrentAssignmentIndex()
  {
    List<ScoutSearch> gScoutingSearch = Game.instance.g_scoutManager.g_ScoutingSearch;
    int currentAssignmentIndex = -1;
    for (int index = 0; index < gScoutingSearch.Count; ++index)
    {
      ScoutSearch scoutSearch = gScoutingSearch[index];
      if (scoutSearch.staffid == this.id && scoutSearch.dateend > Game.instance.CurrentDate)
      {
        currentAssignmentIndex = index;
        break;
      }
    }
    return currentAssignmentIndex;
  }

  public ScoutSearch GetCurrentSearch()
  {
    List<ScoutSearch> gScoutingSearch = Game.instance.g_scoutManager.g_ScoutingSearch;
    for (int index = 0; index < gScoutingSearch.Count; ++index)
    {
      ScoutSearch currentSearch = gScoutingSearch[index];
      if (currentSearch.staffid == this.id && currentSearch.dateend > Game.instance.CurrentDate)
        return currentSearch;
    }
    return (ScoutSearch) null;
  }

  public int CreateCountryScoutReport(ScoutAssignmentTypes type, ScoutingOptions options)
  {
    if (this.GetCurrentAssignmentIndex() != -1)
      return -1;
    List<ScoutSearch> gScoutingSearch = Game.instance.g_scoutManager.g_ScoutingSearch;
    string searchid = ((double) (gScoutingSearch.Count + this.id) + Game.instance.CurrentDate.Subtract(new DateTime(1970, 1, 1)).TotalSeconds).ToString();
    ScoutSearch scoutSearch = new ScoutSearch();
    scoutSearch.FillNewCountryScoutSearch(searchid, this.id, (int) type, options);
    if (options.country.Count > 0)
      scoutSearch.country = options.country[0];
    Game.instance.g_scoutManager.g_ScoutingSearch.Add(scoutSearch);
    Game.instance.g_scoutManager.g_lastScoutSearch = scoutSearch;
    return gScoutingSearch.Count - 1;
  }

  public int CreatePlayerScoutReport(int playerId)
  {
    if (this.GetCurrentAssignmentIndex() == -1)
    {
      List<Continent> searchContinents = Scouting.GetAvailableSearchContinents();
      short clubId = Game.playerData(playerId).ClubId;
      if (clubId != (short) -1 && searchContinents.Contains(Game.clubData(clubId).Country.ContinentId) || clubId == (short) -1)
      {
        List<ScoutSearch> gScoutingSearch = Game.instance.g_scoutManager.g_ScoutingSearch;
        string searchid = ((double) (gScoutingSearch.Count + this.id) + Game.instance.CurrentDate.Subtract(new DateTime(1970, 1, 1)).TotalSeconds).ToString();
        ScoutSearch scoutSearch = new ScoutSearch();
        scoutSearch.FillNewScoutSearch(searchid, this.id, 0, new int[1]
        {
          playerId
        });
        gScoutingSearch.Add(scoutSearch);
        return gScoutingSearch.Count - 1;
      }
    }
    return -1;
  }

  public bool RecallScout()
  {
    int currentAssignmentIndex = this.GetCurrentAssignmentIndex();
    if (currentAssignmentIndex <= -1)
      return false;
    Scout.DeleteScoutReport(Game.instance.g_scoutManager.g_ScoutingSearch[currentAssignmentIndex].searchid);
    return true;
  }

  public void ProcessAssignment(bool paid = false)
  {
    int currentAssignmentIndex = this.GetCurrentAssignmentIndex();
    if (currentAssignmentIndex == -1)
      return;
    this.CalculateClubRatingBoundaries();
    switch ((ScoutAssignmentTypes) Game.instance.g_scoutManager.g_ScoutingSearch[currentAssignmentIndex].type)
    {
      case ScoutAssignmentTypes.Player:
        this.ProcessPlayerAssignment(currentAssignmentIndex, paid);
        break;
      case ScoutAssignmentTypes.Country:
        this.ProcessCountryAssignment(currentAssignmentIndex);
        break;
    }
    TasklistManager.CreateTask(TaskType.ScoutReturned, true, 66);
    MessageManager.ScoutReportReady();
  }

  public void ProcessPlayerAssignment(int idx, bool paid = false)
  {
    ScoutSearch scoutSearch = Game.instance.g_scoutManager.g_ScoutingSearch[idx];
    if (scoutSearch.id.Length < 1)
      return;
    ScoutSearchPlayer scoutSearchPlayer = this.AnalysePlayer(Game.playerData(scoutSearch.id[0]));
    scoutSearch.dateend = Game.instance.CurrentDate;
    scoutSearch.results = new List<ScoutSearchPlayer>()
    {
      scoutSearchPlayer
    };
    this.RevealScoutReportPlayerAttributes(idx, paid);
  }

  private bool PlayerIsMatchForReport(PlayerData playerData, ScoutSearch scoutReport)
  {
    if (Scouting.HasPlayerBeenScouted(playerData.Id))
      return false;
    int position = playerData.Position;
    int clubID = playerData.IsOnLoan ? (int) playerData.LoanParentClubId : (int) playerData.ClubId;
    if (clubID == (int) Game.instance.CurrentManagedClubId || scoutReport.positions != 0 && (position & scoutReport.positions) <= 0 || scoutReport.roleID != 0 && (int) playerData.Description != scoutReport.roleID)
      return false;
    if (scoutReport.minAge != 0)
    {
      int age = playerData.Age;
      if (age < scoutReport.minAge || age > scoutReport.maxAge)
        return false;
    }
    if (scoutReport.minValue != 0)
    {
      double num = (double) playerData.Value;
      if (num < (double) scoutReport.minValue || num > (double) scoutReport.maxValue)
        return false;
    }
    if (scoutReport.contractLength != 0 && ((int) playerData.Contract.RemainingDays / 30 > scoutReport.contractLength || playerData.IsFreeAgent))
      return false;
    if (scoutReport.countries.Count > 0)
    {
      if (scoutReport.league != eLeagueDataId.NoLeague)
      {
        if (Club.GetLeagueDataId((short) clubID) != scoutReport.league)
          return false;
      }
      else if (LeagueData.GetAssocID(Club.GetLeagueDataId((short) clubID)) != scoutReport.countries[0])
        return false;
    }
    if (scoutReport.nationality != CountryAssociationID.NoAssociation && playerData.CountryDataId != scoutReport.nationality || scoutReport.transferStatus != 0 && (scoutReport.transferStatus == 2 && (clubID == -1 || !playerData.IsTransferListed) || scoutReport.transferStatus == 3 && (clubID == -1 || !TransfersController.instance.LoanManager.IsPlayerOnLoanList(playerData)) || scoutReport.transferStatus == 1 && (clubID == -1 || playerData.IsTransferListed || TransfersController.instance.LoanManager.IsPlayerOnLoanList(playerData)) || scoutReport.transferStatus == 4 && !playerData.IsFreeAgent))
      return false;
    if (scoutReport.chemistryStatus != ChemistrySearchStatus.Any)
    {
      switch (RGYBCodeHelpers.GetCodeCompatibility(Game.CurrentUserClubData.RGYBCode, playerData.RGYBCode))
      {
        case RGYBCompatibility.Low:
          return false;
        case RGYBCompatibility.Medium:
          if (scoutReport.chemistryStatus == ChemistrySearchStatus.High)
            return false;
          break;
      }
    }
    return playerData.CanGoToClub(Game.GetCurrentUserClubID());
  }

  public bool IsPlayerInRatingRange(int clubAverage, int playerRating)
  {
    return playerRating > clubAverage - 5 && playerRating < clubAverage + 10;
  }

  public void ProcessCountryAssignment(int idx)
  {
    Club currentUserClubData = Game.CurrentUserClubData;
    ScoutSearch scoutReport = Game.instance.g_scoutManager.g_ScoutingSearch[idx];
    ScoutRecommendations scoutRecommendations = new ScoutRecommendations();
    this.SetRecommendedPlayers(scoutRecommendations, scoutReport, currentUserClubData);
    this.AddPlayersFromRecommendedList(scoutRecommendations, scoutRecommendations.PlayerPerfectRecommendations);
    if (this.NotEnoughPlayers(scoutRecommendations))
      this.AddPlayersFromRecommendedList(scoutRecommendations, scoutRecommendations.PlayerRecommendations);
    scoutReport.SetComplete(scoutRecommendations.FinalPlayerList);
    this.RevealScoutReportPlayerAttributes(idx);
  }

  private bool NotEnoughPlayers(ScoutRecommendations scoutRecommendations)
  {
    return scoutRecommendations.FinalPlayerList.Count < scoutRecommendations.PlayersToFind;
  }

  private void AddPlayersFromRecommendedList(
    ScoutRecommendations scoutRecommendations,
    List<ScoutSearchPlayer> Recommendations)
  {
    byte num = (byte) (scoutRecommendations.PlayersToFind - scoutRecommendations.FinalPlayerList.Count);
    for (int index = 0; index < (int) num && Recommendations.Count >= 1; ++index)
    {
      if (index == 0 || index == 1)
      {
        scoutRecommendations.FinalPlayerList.Add(Recommendations[0]);
        Recommendations.RemoveAt(0);
      }
      else
      {
        byte rand = (byte) Game.instance.Random.GetRand(Recommendations.Count - 1);
        scoutRecommendations.FinalPlayerList.Add(Recommendations[(int) rand]);
        Recommendations.RemoveAt((int) rand);
      }
    }
  }

  private void SetRecommendedPlayers(
    ScoutRecommendations scoutRecommendations,
    ScoutSearch scoutReport,
    Club clubData)
  {
    List<int> playerList = Scout.GetPlayerList(scoutReport, clubData.AssociationId);
    int averageRating = (int) clubData.AverageRating;
    if (scoutReport.maxAge == 35)
      scoutReport.maxAge = 99;
    int count = playerList.Count;
    for (int index = 0; index < count; ++index)
    {
      PlayerData playerData = Game.playerData(playerList[index]);
      if (this.PlayerIsMatchForReport(playerData, scoutReport))
      {
        ScoutSearchPlayer scoutSearchPlayer = this.AnalysePlayer(playerData);
        if (!this.IsPlayerInRatingRange(averageRating, (int) playerData.GetRating()))
        {
          scoutRecommendations.PlayerRecommendations.Add(scoutSearchPlayer);
        }
        else
        {
          scoutRecommendations.PlayerPerfectRecommendations.Add(scoutSearchPlayer);
          if (scoutRecommendations.PlayerPerfectRecommendations.Count == scoutRecommendations.PlayersToFind)
            break;
        }
      }
    }
  }

  public static List<int> GetPlayerList(ScoutSearch scoutReport, CountryAssociationID assocID)
  {
    List<int> list = new List<int>();
    if (scoutReport.country != ~CountryAssociationID.Undefined)
      list.AddRange((IEnumerable<int>) Game.instance.g_association[scoutReport.country].GetPlayerList());
    else if (scoutReport.countries.Count > 0)
    {
      for (int index = 0; index < scoutReport.countries.Count; ++index)
        list.AddRange((IEnumerable<int>) Game.instance.g_association[scoutReport.countries[index]].GetPlayerList());
    }
    else
    {
      Continent continentId = Game.instance.g_CountryData[(int) assocID].ContinentId;
      foreach (CountryData countryData in Game.instance.g_CountryData.Values)
      {
        if (countryData != null && countryData.ContinentId == continentId && countryData.Popular)
          list.AddRange((IEnumerable<int>) Game.instance.g_association[countryData.ID].GetPlayerList());
      }
      list.AddRange((IEnumerable<int>) TransfersController.instance.FreeAgents.List);
    }
    list.Shuffle<int>();
    return list;
  }

  public void RevealScoutReportPlayerAttributes(int idx, bool paid = false)
  {
    if (Game.instance.g_scoutManager.g_ScoutingSearch.Count <= idx)
      return;
    foreach (ScoutSearchPlayer result in Game.instance.g_scoutManager.g_ScoutingSearch[idx].results)
      Game.instance.g_scoutManager.g_PlayersScouted[result.playerid] = new ScoutedAttributesPlayer()
      {
        date = Game.instance.CurrentDate,
        attributeEffect = 1f
      };
  }

  public void CalculateClubRatingBoundaries()
  {
    Club currentUserClubData = Game.CurrentUserClubData;
    PlayerSquad.SquadMinMaxRating playersMaxMinRating1 = currentUserClubData.squad.GetPlayersMaxMinRating(0, 11);
    this.startingMinRating = playersMaxMinRating1.Min;
    this.startingMaxRating = playersMaxMinRating1.Max + 3;
    int num = this.startingMinRating + 5;
    this.startingMaxRating = num > this.startingMaxRating ? num : this.startingMaxRating;
    PlayerSquad.SquadMinMaxRating playersMaxMinRating2 = currentUserClubData.squad.GetPlayersMaxMinRating(11, Math.Min(24, currentUserClubData.NumPlayers));
    this.squadMinRating = playersMaxMinRating2.Min;
    this.squadMaxRating = playersMaxMinRating2.Max;
    this.youthMaxRating = currentUserClubData.squad.GetPlayersMaxMinRating(0, 1).Max + 4;
  }

  public ScoutSearchPlayer AnalysePlayer(PlayerData playerData, int[] preferredAttributes = null)
  {
    int seed = Game.instance.Random.GetSeed();
    Game.instance.Random.SetSeed((playerData.Id + this.id) * 1234 % 32768 /*0x8000*/);
    ScoutSearchPlayer player = new ScoutSearchPlayer();
    int rating = (int) playerData.GetRating(Game.instance.CurrentDate);
    int generatedPotential = (int) playerData.GeneratedPotential;
    int position = playerData.Position;
    int age = playerData.Age;
    this.SetPotentialRange(player, playerData);
    this.SetRatingRange(player, playerData);
    player.playerid = playerData.Id;
    player.rating = rating;
    int num = player.lowerRating + player.higherRating / 2;
    int potentialEstimate = player.predictedPotential.Lower + player.predictedPotential.Upper / 2;
    int[] playerRecommendation1 = this.GetDetailedPlayerRecommendation(num, num, age);
    int[] playerRecommendation2 = this.GetDetailedPlayerRecommendation(num, potentialEstimate, age);
    player.recommendation = playerRecommendation1[0] >= playerRecommendation2[0] ? playerRecommendation1[0] : playerRecommendation2[0];
    if (player.recommendation > -1)
    {
      player.recommendationAttributes = preferredAttributes == null;
      if (preferredAttributes != null && this.PlayerHasRequiredAttributes(playerData, preferredAttributes))
        player.recommendationAttributes = true;
    }
    Game.instance.Random.SetSeed(seed);
    return player;
  }

  public void SetPotentialRange(ScoutSearchPlayer player, PlayerData playerData)
  {
    PlayerRatingEstimateRange potentialRangePrediction = this.playerRatingEstimation.GetPotentialRangePrediction(playerData);
    player.predictedPotential.Lower = potentialRangePrediction.LowerRange;
    player.predictedPotential.Upper = potentialRangePrediction.UpperRange;
  }

  private void SetRatingRange(ScoutSearchPlayer player, PlayerData playerData)
  {
    PlayerRatingEstimateRange ratingRangePrediction = this.playerRatingEstimation.GetCurrentRatingRangePrediction(playerData);
    player.lowerRating = ratingRangePrediction.LowerRange;
    player.higherRating = ratingRangePrediction.UpperRange;
  }

  public int GetPlayerRecommendation(int ratingEstimate, int potentialEstimate, int playerAge)
  {
    if (ratingEstimate >= this.startingMinRating && ratingEstimate <= this.startingMaxRating)
      return 0;
    if (ratingEstimate >= this.squadMinRating && ratingEstimate <= this.squadMaxRating)
      return 1;
    if (potentialEstimate >= this.squadMinRating && potentialEstimate <= this.youthMaxRating && playerAge <= 23)
      return 2;
    return ratingEstimate > this.startingMaxRating || potentialEstimate > this.youthMaxRating ? -2 : -1;
  }

  public int[] GetDetailedPlayerRecommendation(
    int ratingEstimate,
    int potentialEstimate,
    int playerAge)
  {
    int playerRecommendation = this.GetPlayerRecommendation(ratingEstimate, potentialEstimate, playerAge);
    int ratingDesc = 0;
    int potentialDesc = 0;
    int num = 0;
    switch (playerRecommendation)
    {
      case -1:
label_9:
        return new int[2]{ playerRecommendation, num };
      case 2:
        potentialDesc = potentialEstimate < this.startingMinRating ? 5 : Scout.GetPlayerRatingRelativeStrength(potentialEstimate, this.startingMinRating, this.startingMaxRating);
        break;
      default:
        if (playerAge > 26)
          break;
        goto case 2;
    }
    switch (playerRecommendation)
    {
      case 0:
        ratingDesc = Scout.GetPlayerRatingRelativeStrength(ratingEstimate, this.startingMinRating, this.startingMaxRating);
        break;
      case 1:
        ratingDesc = Scout.GetPlayerRatingRelativeStrength(ratingEstimate, this.squadMinRating, this.squadMaxRating);
        break;
    }
    if (playerRecommendation == 0 && ratingDesc <= potentialDesc)
      potentialDesc = 0;
    num = Scouting.EncodeRatingAndPotentialDescriptions(ratingDesc, potentialDesc);
    goto label_9;
  }

  public static int GetPlayerRatingRelativeStrength(
    int ratingEstimate,
    int catMinRating,
    int catMaxRating)
  {
    int relativeStrength = -1;
    if (ratingEstimate >= catMinRating)
    {
      if (ratingEstimate >= 94)
        return 1;
      float num = (float) (catMaxRating - catMinRating) / 4f;
      float a = (float) catMaxRating - num;
      relativeStrength = 2;
      for (; (double) ratingEstimate < Math.Round((double) a); a -= num)
        ++relativeStrength;
    }
    return relativeStrength;
  }

  public bool PlayerHasRequiredAttributes(
    PlayerData playerData,
    int[] preferredAttributes,
    PlayerAttributes attributes = null)
  {
    if (attributes == null)
      attributes = Attribs.SetAttributesForPlayer(playerData);
    bool flag = true;
    double num1 = ((IEnumerable<double>) attributes.attrs).Sum();
    ((IEnumerable<double>) attributes.attrs).Max();
    double num2 = attributes.isKeeper ? (double) Attribs.allAttributesKeeper.Length : (double) Attribs.allAttributesOutfield.Length;
    float num3 = (float) Math.Ceiling(num1 / num2);
    foreach (int preferredAttribute in preferredAttributes)
    {
      if (attributes.attrs[preferredAttribute] < (double) num3 || (double) attributes.attrsDisplay[preferredAttribute] < 0.0)
      {
        flag = false;
        break;
      }
    }
    return flag;
  }

  public static void Init() => Scout.CreateAnyMissingScouts();

  public static void CreateAnyMissingScouts()
  {
    int noOfScouts = Scouting.GetNoOfScouts(Facilities.GetFacilityLevel(Facility.Scouting));
    for (int count = Game.instance.g_scoutManager.g_Scouts.Count; count < noOfScouts; ++count)
      Scout.CreateScout();
  }

  public static int CreateScout()
  {
    int seed = Game.instance.Random.GetSeed();
    Game.instance.Random.SetSeed(Game.instance.Seed + (Game.instance.managedClub != null ? (int) Game.instance.CurrentManagedClubId : (int) Game.instance.g_startClubID));
    List<int> intList = new List<int>((IEnumerable<int>) Game.instance.g_scoutManager.g_Scouts.Keys);
    bool flag;
    int rand;
    do
    {
      flag = true;
      rand = Game.instance.Random.GetRand(0, 2147483646);
      if (intList.Contains(rand))
        flag = false;
    }
    while (!flag);
    Game.instance.g_scoutManager.g_Scouts[rand] = new Scout(rand);
    Game.instance.Random.SetSeed(seed);
    return rand;
  }

  public static int FindScoutReportById(string reportId)
  {
    List<ScoutSearch> gScoutingSearch = Game.instance.g_scoutManager.g_ScoutingSearch;
    int scoutReportById = -1;
    for (int index = 0; index < gScoutingSearch.Count; ++index)
    {
      if (gScoutingSearch[index].searchid == reportId)
      {
        scoutReportById = index;
        break;
      }
    }
    return scoutReportById;
  }

  public static void DeleteScoutReport(string reportId)
  {
    List<ScoutSearch> gScoutingSearch = Game.instance.g_scoutManager.g_ScoutingSearch;
    int scoutReportById = Scout.FindScoutReportById(reportId);
    if (scoutReportById <= -1)
      return;
    gScoutingSearch.RemoveAt(scoutReportById);
  }

  public static float GetTotalAssignmentDuration(
    int scoutId,
    int[] items,
    ScoutAssignmentTypes type)
  {
    return (float) Game.instance.g_scoutManager.g_Scouts[scoutId].GetAssignmentDuration(type) * (float) items.Length;
  }

  public int GetAssignmentDuration(ScoutAssignmentTypes type)
  {
    int assignmentDuration = Scout.scoutAssignmentTypeDefaults[type].duration;
    if (type == ScoutAssignmentTypes.Club || type == ScoutAssignmentTypes.Country)
      assignmentDuration = Facilities.GetScoutReturnTime(Facilities.GetFacilityLevel(Facility.Scouting));
    return assignmentDuration;
  }
}
