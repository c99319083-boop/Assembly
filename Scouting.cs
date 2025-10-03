// Decompiled with JetBrains decompiler
// Type: Scouting
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using UnityEngine.Networking;

#nullable disable
public class Scouting
{
  public static System.Action OnPurchasedScoutReport;
  private static readonly Continent[] continents = new Continent[5]
  {
    Continent.Europe,
    Continent.SouthAmerica,
    Continent.NorthAmerica,
    Continent.Asia,
    Continent.Australia
  };

  public static void Init() => Scout.Init();

  public static void ResetScouts()
  {
    int num1 = 2;
    List<int> intList = new List<int>((IEnumerable<int>) Game.instance.g_scoutManager.g_Scouts.Keys);
    UI.GetInstance().CheckForAndCreateScreenIfNeeded(66);
    int num2 = 0;
    foreach (int key in intList)
    {
      Scout gScout = Game.instance.g_scoutManager.g_Scouts[key];
      int currentAssignmentIndex = gScout.GetCurrentAssignmentIndex();
      if (currentAssignmentIndex > -1)
      {
        ScoutSearch scoutSearch = Game.instance.g_scoutManager.g_ScoutingSearch[currentAssignmentIndex];
        gScout.RecallScout();
      }
      if (++num2 > num1)
        Game.instance.g_scoutManager.g_Scouts.Remove(key);
    }
    if (Game.instance.g_scoutManager.g_ScoutingSearch.Count > 0)
      Game.instance.g_scoutManager.g_ScoutingSearch.Clear();
    Game.instance.g_scoutManager.g_PlayersScouted.Clear();
  }

  public static ScoutSearch GetScoutSearchById(string id)
  {
    for (int index = Game.instance.g_scoutManager.g_ScoutingSearch.Count - 1; index >= 0; --index)
    {
      if (Game.instance.g_scoutManager.g_ScoutingSearch[index].searchid == id)
        return Game.instance.g_scoutManager.g_ScoutingSearch[index];
    }
    return (ScoutSearch) null;
  }

  public static int GetAvailableScoutId()
  {
    int availableScoutId = -1;
    foreach (KeyValuePair<int, Scout> gScout in Game.instance.g_scoutManager.g_Scouts)
    {
      Scout scout = gScout.Value;
      if (scout.GetCurrentAssignmentIndex() == -1)
      {
        availableScoutId = scout.id;
        break;
      }
    }
    return availableScoutId;
  }

  public static int GetAvailableScoutAmounts()
  {
    int availableScoutAmounts = 0;
    foreach (KeyValuePair<int, Scout> gScout in Game.instance.g_scoutManager.g_Scouts)
    {
      if (gScout.Value.GetCurrentAssignmentIndex() != -1)
        ++availableScoutAmounts;
    }
    return availableScoutAmounts;
  }

  public static List<Continent> GetAvailableSearchContinents()
  {
    Continent continent = CountryData.GetContinent(Game.CurrentUserClubData.CountryDataId);
    Continent[] continentArray = new Continent[5]
    {
      Continent.Europe,
      Continent.SouthAmerica,
      Continent.NorthAmerica,
      Continent.Asia,
      Continent.Australia
    };
    List<Continent> searchContinents = new List<Continent>()
    {
      continent
    };
    int nationsSelectable = Scouting.GetNationsSelectable(Facilities.GetFacilityLevel(Facility.Scouting));
    int num = 1;
    for (int index = 0; index < continentArray.Length; ++index)
    {
      if (continentArray[index] != continent && num < nationsSelectable)
      {
        searchContinents.Add(continentArray[index]);
        ++num;
      }
    }
    return searchContinents;
  }

  public static bool CreateScoutCountryReport(int scoutId, ScoutingOptions options)
  {
    Scouting.LogScouting("Scouting::CreateScoutCountryReport()");
    Scout gScout = Game.instance.g_scoutManager.g_Scouts[scoutId];
    int countryScoutReport = gScout.CreateCountryScoutReport(ScoutAssignmentTypes.Country, options);
    EventManager.Instance.Trigger<OnCreateScoutReportEvent>(new OnCreateScoutReportEvent(gScout));
    return countryScoutReport > -1;
  }

  public static bool CreateScoutPlayerReport(int playerId)
  {
    int availableScoutId = Scouting.GetAvailableScoutId();
    if (availableScoutId > -1)
    {
      Scout gScout = Game.instance.g_scoutManager.g_Scouts[availableScoutId];
      if ((Game.playerData(playerId).IsFreeAgent || Scouting.GetAvailableSearchContinents().Contains(CountryData.GetContinent(Game.CurrentUserClubData.CountryDataId))) && gScout.CreatePlayerScoutReport(playerId) != -1)
        return true;
      Helpers.ShowToast(Translation.GetText("scout-player-invalid"));
    }
    else
      Helpers.ShowToast(Translation.GetText("no-available-scouts"));
    return false;
  }

  public static void BuyFinishReport(string reportId, int cost, int showPlayerModal = 0)
  {
    if (CustomerDataController.Instance.HasEnoughCredits(cost))
    {
      if (!Scouting.ProcessUncompleteScoutReports(reportId))
        return;
      ScoutSearch scoutSearchById = Scouting.GetScoutSearchById(reportId);
      if (scoutSearchById.type != 0)
        AnalyticsController.LogEvent("scouting_assignmentrushed");
      if ((scoutSearchById.type == 0 ? 1 : (scoutSearchById.results.Count > 0 ? 1 : 0)) != 0)
      {
        UI.GetInstance().ShowGenericLoading();
        CustomerDataController.Instance.ConsumeItem(0, cost, new AjaxRequestUnityWebRequestCallback(Scouting.BuyFinishReportCallback), new Dictionary<string, object>()
        {
          {
            "reportid",
            (object) reportId.ToString()
          },
          {
            "showplayermodal",
            (object) showPlayerModal.ToString()
          }
        });
      }
      else
      {
        Helpers.ShowToast(Translation.GetText("no-players"));
        ModalController.Instance().CloseAllModals();
      }
    }
    else
      Scouting.ShowNotEnoughCredits();
  }

  public static void HandleBuyFinishReportError(string reportId)
  {
    Scouting.GetScoutSearchById(reportId).results = new List<ScoutSearchPlayer>();
  }

  public static void BuyFinishReportCallback(UnityWebRequest response)
  {
    Scouting.LogScouting("BuyFinishReportCallback() response " + response.downloadHandler.text);
    UI.GetInstance().HideGenericLoading();
    JObject data = JObject.Parse(response.downloadHandler.text);
    JObject jobject = JObject.Parse(data["callback"].ToString());
    if (CustomerDataController.JsonDataGetSuccess(data))
    {
      int creditAmount = (int) data["updatedvalues"][(object) "Credits"];
      AnalyticsController.LogInGamePurchaseEvent("scoutreport", CustomerDataController.Instance.GoldBalance - creditAmount);
      System.Action purchasedScoutReport = Scouting.OnPurchasedScoutReport;
      if (purchasedScoutReport != null)
        purchasedScoutReport();
      CustomerDataController.Instance.SetCreditAmount(creditAmount, "finishScoutReport");
      Save.SaveData();
    }
    else
    {
      Scouting.HandleBuyFinishReportError((string) jobject["reportid"]);
      Scouting.ShowNotEnoughCredits();
    }
  }

  private static void ShowNotEnoughCredits()
  {
    ModalController.Instance().ShowInsufficientInGameCurrencyModal(CurrencyType.Gold);
  }

  public static ScoutSearchPlayer FindPlayerReportWithinScoutReports(int playerId)
  {
    ScoutSearchPlayer withinScoutReports = (ScoutSearchPlayer) null;
    for (int index1 = Game.instance.g_scoutManager.g_ScoutingSearch.Count - 1; index1 >= 0; --index1)
    {
      ScoutSearch scoutSearch = Game.instance.g_scoutManager.g_ScoutingSearch[index1];
      for (int index2 = 0; index2 < scoutSearch.results.Count; ++index2)
      {
        if (scoutSearch.results[index2].playerid == playerId)
        {
          withinScoutReports = scoutSearch.results[index2];
          break;
        }
      }
    }
    return withinScoutReports;
  }

  public static int IsPlayerBeingScouted(int playerId)
  {
    foreach (KeyValuePair<int, Scout> gScout in Game.instance.g_scoutManager.g_Scouts)
    {
      int currentAssignmentIndex = gScout.Value.GetCurrentAssignmentIndex();
      if (currentAssignmentIndex > -1)
      {
        ScoutSearch scoutSearch = Game.instance.g_scoutManager.g_ScoutingSearch[currentAssignmentIndex];
        if (scoutSearch.type == 0 && scoutSearch.id[0] == playerId)
          return currentAssignmentIndex;
      }
    }
    return -1;
  }

  public static bool HasPlayerBeenScouted(int playerId)
  {
    return Game.instance.g_scoutManager.g_PlayersScouted.ContainsKey(playerId);
  }

  public static int GetNumUnviewedScoutReports()
  {
    return Scouting.GetNumUnviewedCountryScoutReports() + Scouting.GetNumUnviewedPlayerScoutReports();
  }

  public static int GetNumUnviewedCountryScoutReports()
  {
    int countryScoutReports = 0;
    foreach (ScoutSearch scoutSearch in Game.instance.g_scoutManager.g_ScoutingSearch)
    {
      if (!scoutSearch.viewed && scoutSearch.dateend != DateTime.MaxValue && scoutSearch.type == 2)
        ++countryScoutReports;
    }
    return countryScoutReports;
  }

  public static int GetNumUnviewedPlayerScoutReports()
  {
    int playerScoutReports = 0;
    foreach (ScoutSearch scoutSearch in Game.instance.g_scoutManager.g_ScoutingSearch)
    {
      if (!scoutSearch.viewed && scoutSearch.dateend != DateTime.MaxValue && scoutSearch.type == 0)
        ++playerScoutReports;
    }
    return playerScoutReports;
  }

  public static int GetNumScoutingBlobs()
  {
    int num = 0;
    foreach (int key in Game.instance.FacilityManager.FacilityBlobs.Keys)
    {
      if (Game.instance.FacilityManager.FacilityBlobs[key] == Facility.Scouting)
        ++num;
    }
    if (Game.instance.g_scoutManager.g_ScoutingSearch.Count == 0)
      ++num;
    return num + Scouting.GetNumUnviewedScoutReports();
  }

  public static int EncodeRatingAndPotentialDescriptions(int ratingDesc, int potentialDesc)
  {
    return ratingDesc & (int) byte.MaxValue | (potentialDesc & (int) byte.MaxValue) << 8;
  }

  public static int GetScoutReportReturnTime(int level)
  {
    return FacilitiesConfig.SCOUT_REPORT_RETURN_TIME_BASE_AMOUNT - Facilities.GetUpgradeIncrease((byte) 21, level);
  }

  public static int GetNoOfScouts(int level)
  {
    return FacilitiesConfig.SCOUT_NO_OF_SCOUTS_BASE_AMOUNT + Facilities.GetUpgradeIncrease((byte) 20, level);
  }

  public static List<Continent> SelectableContinents(Continent selectedContinentID)
  {
    List<Continent> continentList = new List<Continent>()
    {
      selectedContinentID
    };
    int nationsSelectable = Scouting.GetNationsSelectable(Facilities.GetFacilityLevel(Facility.Scouting));
    int num = 1;
    for (int index = 0; index < Scouting.continents.Length; ++index)
    {
      if (Scouting.continents[index] != selectedContinentID && num < nationsSelectable)
      {
        continentList.Add(Scouting.continents[index]);
        ++num;
      }
    }
    return continentList;
  }

  public static int GetNationsSelectable(int level)
  {
    return FacilitiesConfig.SCOUT_NATION_BASE_AMOUNT + Facilities.GetUpgradeIncrease((byte) 22, level);
  }

  public static int GetPositionsSelectable(int level)
  {
    return FacilitiesConfig.SCOUT_POSITION_BASE_AMOUNT + Facilities.GetUpgradeIncrease((byte) 23, level);
  }

  public static int GetResultsAmount(int level)
  {
    return FacilitiesConfig.SCOUT_RESULTS_RETURNED + Facilities.GetUpgradeIncrease((byte) 24, level);
  }

  public static bool Process()
  {
    Scouting.LogScouting("Scouting::Process()");
    int num = Scouting.ProcessUncompleteScoutReports() ? 1 : 0;
    Scouting.ProcessExpiredScoutReports();
    return num != 0;
  }

  public static bool ProcessUncompleteScoutReports(string scoutReportId = null)
  {
    bool flag = false;
    for (int index = 0; index < Game.instance.g_scoutManager.g_ScoutingSearch.Count; ++index)
    {
      ScoutSearch search = Game.instance.g_scoutManager.g_ScoutingSearch[index];
      if (Scouting.IsUnprocessedAssignment(search))
      {
        Scouting.LogScouting("Scouting::Process() found uncompleted report: id = " + search.searchid);
        float reportReturnTime = (float) Scouting.GetScoutReportReturnTime(Facilities.GetFacilityLevel(Facility.Scouting));
        DateTime date = search.datestart.AddDays((double) reportReturnTime).Date;
        Scouting.LogScouting($"Scouting::Process() report {search.searchid} should take {reportReturnTime.ToString()} days and be completed on {date.ToString("dd-MM-yy")}");
        if (DateTime.Compare(date, Game.instance.CurrentDate) <= 0 | scoutReportId == search.searchid)
        {
          Scouting.LogScouting($"Scouting::Process() report {search.searchid} has completed");
          Scout scout;
          if (Game.instance.g_scoutManager.g_Scouts.TryGetValue(search.staffid, out scout))
          {
            scout.ProcessAssignment(scoutReportId != null);
            flag = true;
          }
          else
            Scouting.LogScouting($"Scouting::Process() report {search.searchid} Error scout no longer exists");
        }
      }
    }
    return flag;
  }

  private static void LogScouting(string scoutingProcess)
  {
  }

  private static bool IsUnprocessedAssignment(ScoutSearch search)
  {
    return search.dateend == DateTime.MaxValue && search.type != 4;
  }

  public static void ProcessExpiredScoutReports()
  {
    for (int index = Game.instance.g_scoutManager.g_ScoutingSearch.Count - 1; index >= 0; --index)
    {
      ScoutSearch scoutSearch = Game.instance.g_scoutManager.g_ScoutingSearch[index];
      if ((Game.instance.CurrentDate - scoutSearch.dateend).Days > 180)
      {
        foreach (ScoutSearchPlayer result in scoutSearch.results)
        {
          int playerid = result.playerid;
          if (Scouting.HasPlayerBeenScouted(playerid) && Game.instance.g_scoutManager.g_PlayersScouted[playerid].date == scoutSearch.dateend)
            Game.instance.g_scoutManager.g_PlayersScouted.Remove(playerid);
        }
        Game.instance.g_scoutManager.g_ScoutingSearch.RemoveAt(index);
      }
    }
  }

  public static void CreateStartGameScoutReports()
  {
    List<int> intList = new List<int>();
    ScoutingOptions options = new ScoutingOptions()
    {
      MinAge = 21,
      MaxAge = 33,
      contractLength = 0,
      country = new List<CountryAssociationID>(),
      league = ~eLeagueDataId.NoLeague,
      nationality = CountryAssociationID.NoAssociation,
      transferStatus = 0,
      chemistryStatus = ChemistrySearchStatus.Any,
      MinValue = (int) Game.instance.CurrentManagedClub.Balance / 2,
      MaxValue = (int) Game.instance.CurrentManagedClub.Balance * 2,
      positions = intList,
      attributes = new List<AttributeSearch>()
    };
    intList.Clear();
    intList.Add(8192 /*0x2000*/);
    intList.Add(16384 /*0x4000*/);
    intList.Add(32768 /*0x8000*/);
    intList.Add(1024 /*0x0400*/);
    intList.Add(4096 /*0x1000*/);
    options.positions = intList;
    Scouting.CreateScoutCountryReport(Scouting.GetAvailableScoutId(), options);
    Scouting.ProcessUncompleteScoutReports(Game.instance.g_scoutManager.g_lastScoutSearch.searchid);
    intList.Clear();
    intList.Add(32 /*0x20*/);
    intList.Add(128 /*0x80*/);
    intList.Add(256 /*0x0100*/);
    intList.Add(512 /*0x0200*/);
    intList.Add(2048 /*0x0800*/);
    options.positions = intList;
    Scouting.CreateScoutCountryReport(Scouting.GetAvailableScoutId(), options);
    Scouting.ProcessUncompleteScoutReports(Game.instance.g_scoutManager.g_lastScoutSearch.searchid);
    intList.Clear();
    intList.Add(2);
    intList.Add(4);
    intList.Add(8);
    intList.Add(16 /*0x10*/);
    intList.Add(64 /*0x40*/);
    options.positions = intList;
    Scouting.CreateScoutCountryReport(Scouting.GetAvailableScoutId(), options);
    Scouting.ProcessUncompleteScoutReports(Game.instance.g_scoutManager.g_lastScoutSearch.searchid);
  }
}
