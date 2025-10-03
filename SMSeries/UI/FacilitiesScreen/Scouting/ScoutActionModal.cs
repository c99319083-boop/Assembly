// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.FacilitiesScreen.Scouting.ScoutActionModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.FacilitiesScreen.Scouting;

public class ScoutActionModal : MonoBehaviour
{
  private const int ScoutReportDurationReduction = -7;
  private const int MaxDisplayedSearchParameters = 6;
  private const int MaxScoutAmount = 6;
  [SerializeField]
  private List<Toggle> scoutReportToggles;
  [SerializeField]
  private GameObject ActiveScoutPanel;
  [SerializeField]
  private GameObject LockedScoutPanel;
  [SerializeField]
  private GameObject AssignScoutPanel;
  [SerializeField]
  private FacilitySummaryPanel summaryPanel;
  [Header("Cheat Buttons")]
  [SerializeField]
  private PurchaseButton finishNowButton;
  [SerializeField]
  private Button watchAdButton;
  [Header("Modal")]
  [SerializeField]
  private GameObject scoutAssignmentModal;
  private string finishNowSearchID = "";
  private ScoutSearch watchAdSearch;
  private int selectedSlot;
  private int unlockedScouts;

  private void Awake()
  {
    this.unlockedScouts = global::Scouting.GetNoOfScouts(Facilities.GetFacilityLevel(Facility.Scouting));
    global::Scouting.Process();
    Scout.CreateAnyMissingScouts();
    this.PopulateReportSelection();
    this.DrawScout(this.selectedSlot);
    this.summaryPanel.Populate();
    this.DrawHeaders();
    AnalyticsController.LogEvent("visitScoutAction");
  }

  private void OnEnable()
  {
    AdMobController.OnScoutReportAdWatched += new System.Action(this.GiveScoutReportReward);
  }

  private void OnDisable()
  {
    AdMobController.OnScoutReportAdWatched -= new System.Action(this.GiveScoutReportReward);
  }

  private void DrawHeaders()
  {
    string text = Translation.GetText("scouting-assignment");
    for (int index = 0; index < this.scoutReportToggles.Count; ++index)
      this.scoutReportToggles[index].transform.Find("Text").GetComponent<TMP_Text>().SetText(text + " {0}", (float) (index + 1));
  }

  private void DrawScout(int slot)
  {
    this.selectedSlot = slot;
    if (slot < this.unlockedScouts)
    {
      if (Game.instance.g_scoutManager.GetScoutAtIndex(slot).GetCurrentAssignmentIndex() != -1)
        this.DrawInProgressScoutAssignment();
      else
        this.DrawAvailableScout();
    }
    else
      this.DrawLockedScout();
  }

  private void PopulateReportSelection()
  {
    for (int index = 0; index < this.scoutReportToggles.Count; ++index)
      this.PopulateReportToggle(this.scoutReportToggles[index], index);
  }

  private void PopulateReportToggle(Toggle toggle, int i)
  {
    toggle.onValueChanged.AddListener((UnityAction<bool>) (enable =>
    {
      if (!enable)
        return;
      this.DrawScout(i);
    }));
    this.ToggleButtonInProgressIcon(i);
    toggle.transform.Find("locked").gameObject.SetActive(i >= this.unlockedScouts);
  }

  private void ToggleButtonInProgressIcon(int scoutIndex)
  {
    Scout scoutAtIndex = Game.instance.g_scoutManager.GetScoutAtIndex(scoutIndex);
    this.scoutReportToggles[scoutIndex].transform.Find("InProgress").gameObject.SetActive(scoutAtIndex != null && scoutAtIndex.GetCurrentAssignmentIndex() != -1);
  }

  public void DrawInProgressScoutAssignment()
  {
    this.ActiveScoutPanel.SetActive(true);
    this.LockedScoutPanel.SetActive(false);
    this.AssignScoutPanel.SetActive(false);
    ScoutSearch currentSearch = Game.instance.g_scoutManager.GetScoutAtIndex(this.selectedSlot).GetCurrentSearch();
    switch (currentSearch.type)
    {
      case 0:
        this.DrawPlayerScoutInProgress(currentSearch);
        break;
      case 2:
        this.DrawCountryScoutInProgress(currentSearch);
        break;
    }
    this.finishNowButton.Populate(this.GetScoutFinishCost(currentSearch));
    this.watchAdButton.GetComponentInChildren<TextMeshProUGUI>().text = $"{Translation.GetText("get-free")}\n1 {Translation.GetText("gn-Week")}";
    this.ToggleButtonInProgressIcon(this.selectedSlot);
  }

  private int GetScoutFinishCost(ScoutSearch search)
  {
    int scoutFinishCost = search.type == 2 ? FacilitiesConfig.SCOUTING_CREDITS_AMOUNT : FacilitiesConfig.SCOUTING_PLAYER_CREDITS_AMOUNTS;
    if ((search.datestart.AddDays((double) global::Scouting.GetScoutReportReturnTime(Facilities.GetFacilityLevel(Facility.Scouting))) - Game.instance.CurrentDate).Days <= 7)
      scoutFinishCost /= 2;
    return scoutFinishCost;
  }

  private void DrawPlayerScoutInProgress(ScoutSearch search)
  {
    this.ActiveScoutPanel.transform.Find("Header/Cell0/Text").GetComponent<TextMeshProUGUI>().text = $"{Translation.GetText("scouting-assignment")} {(this.selectedSlot + 1).ToString()}";
    this.ActiveScoutPanel.transform.Find("ScoutAttributesPanel/Item1/Text").GetComponent<TextMeshProUGUI>().text = Translation.GetText("player-name");
    this.ActiveScoutPanel.transform.Find("ScoutAttributesPanel/Item1/Value").GetComponent<TextMeshProUGUI>().text = Game.playerData(search.id[0]).ShortName;
    this.ActiveScoutPanel.transform.Find("CheatButtonsPanel/ButtonText").GetComponent<TextMeshProUGUI>().text = $"{Translation.GetText("complete")}: {search.datestart.AddDays((double) global::Scouting.GetScoutReportReturnTime(Facilities.GetFacilityLevel(Facility.Scouting))).DateMonthAbbrvYear()}";
    this.watchAdButton.onClick.RemoveAllListeners();
    this.watchAdButton.onClick.AddListener((UnityAction) (() => this.WatchRewardAd(search)));
    int cost = this.GetScoutFinishCost(search);
    this.finishNowButton.onClick.RemoveAllListeners();
    this.finishNowButton.onClick.AddListener((UnityAction) (() => this.BuyScoutFinish(search.searchid, cost)));
    this.DisableUnusedScoutAttributes(this.ActiveScoutPanel, 1);
  }

  private void DrawCountryScoutInProgress(ScoutSearch search)
  {
    this.ActiveScoutPanel.transform.Find("Header/Cell0/Text").GetComponent<TextMeshProUGUI>().text = $"{Translation.GetText("scouting-assignment")} {(this.selectedSlot + 1).ToString()}";
    int num = 0;
    if (search.positions != 0 && this.IsRowValid(num))
    {
      ++num;
      this.ActiveScoutPanel.transform.Find("ScoutAttributesPanel/Item" + num.ToString()).gameObject.SetActive(true);
      this.ActiveScoutPanel.transform.Find($"ScoutAttributesPanel/Item{num.ToString()}/Text").GetComponent<TextMeshProUGUI>().text = Translation.GetText("positions");
      this.ActiveScoutPanel.transform.Find($"ScoutAttributesPanel/Item{num.ToString()}/Value").GetComponent<TextMeshProUGUI>().text = Helpers.GetPlayerPositionString(search.positions);
    }
    if (search.roleID != 0 && this.IsRowValid(num))
    {
      ++num;
      this.ActiveScoutPanel.transform.Find("ScoutAttributesPanel/Item" + num.ToString()).gameObject.SetActive(true);
      this.ActiveScoutPanel.transform.Find($"ScoutAttributesPanel/Item{num.ToString()}/Text").GetComponent<TextMeshProUGUI>().text = Translation.GetText("player-role");
      this.ActiveScoutPanel.transform.Find($"ScoutAttributesPanel/Item{num.ToString()}/Value").GetComponent<TextMeshProUGUI>().text = Helpers.GetPlayerDescriptionString(search.roleID);
    }
    if (search.attributes.Count > 0 && this.IsRowValid(num))
    {
      ++num;
      this.ActiveScoutPanel.transform.Find("ScoutAttributesPanel/Item" + num.ToString()).gameObject.SetActive(true);
      this.ActiveScoutPanel.transform.Find($"ScoutAttributesPanel/Item{num.ToString()}/Text").GetComponent<TextMeshProUGUI>().text = Translation.GetText("player-attribues");
      this.ActiveScoutPanel.transform.Find($"ScoutAttributesPanel/Item{num.ToString()}/Value").GetComponent<TextMeshProUGUI>().text = search.attributes.Count.ToString();
    }
    if (search.minAge != 0 && this.IsRowValid(num))
    {
      ++num;
      this.ActiveScoutPanel.transform.Find("ScoutAttributesPanel/Item" + num.ToString()).gameObject.SetActive(true);
      this.ActiveScoutPanel.transform.Find($"ScoutAttributesPanel/Item{num.ToString()}/Text").GetComponent<TextMeshProUGUI>().text = Translation.GetText("age");
      this.ActiveScoutPanel.transform.Find($"ScoutAttributesPanel/Item{num.ToString()}/Value").GetComponent<TextMeshProUGUI>().SetText("{0} - {1}", (float) search.minAge, (float) search.maxAge);
    }
    if (search.maxValue != 0 && this.IsRowValid(num))
    {
      ++num;
      this.ActiveScoutPanel.transform.Find("ScoutAttributesPanel/Item" + num.ToString()).gameObject.SetActive(true);
      this.ActiveScoutPanel.transform.Find($"ScoutAttributesPanel/Item{num.ToString()}/Text").GetComponent<TextMeshProUGUI>().text = Translation.GetText("Squad-Value");
      this.ActiveScoutPanel.transform.Find($"ScoutAttributesPanel/Item{num.ToString()}/Value").GetComponent<TextMeshProUGUI>().SetText($"{MonetaryHelpers.GetValueText((double) search.minValue)} - {MonetaryHelpers.GetValueText((double) search.maxValue)}");
    }
    if (search.contractLength != 0 && this.IsRowValid(num))
    {
      ++num;
      this.ActiveScoutPanel.transform.Find("ScoutAttributesPanel/Item" + num.ToString()).gameObject.SetActive(true);
      this.ActiveScoutPanel.transform.Find($"ScoutAttributesPanel/Item{num.ToString()}/Text").GetComponent<TextMeshProUGUI>().text = Translation.GetText("contract-expiry");
      this.ActiveScoutPanel.transform.Find($"ScoutAttributesPanel/Item{num.ToString()}/Value").GetComponent<TextMeshProUGUI>().text = ContractLengthSearch.GetContractSearchStringFromMonths(search.contractLength);
    }
    if (search.transferStatus != 0 && this.IsRowValid(num))
    {
      string translation = ((eTransferSearchStatus) search.transferStatus).GetTranslation();
      if (translation != Translation.GetText("any"))
      {
        ++num;
        this.ActiveScoutPanel.transform.Find("ScoutAttributesPanel/Item" + num.ToString()).gameObject.SetActive(true);
        this.ActiveScoutPanel.transform.Find($"ScoutAttributesPanel/Item{num.ToString()}/Text").GetComponent<TextMeshProUGUI>().text = Translation.GetText("transfer-status");
        this.ActiveScoutPanel.transform.Find($"ScoutAttributesPanel/Item{num.ToString()}/Value").GetComponent<TextMeshProUGUI>().text = translation;
      }
    }
    if (search.countries.Count > 0 && this.IsRowValid(num))
    {
      if (search.league != eLeagueDataId.NoLeague)
      {
        ++num;
        this.ActiveScoutPanel.transform.Find("ScoutAttributesPanel/Item" + num.ToString()).gameObject.SetActive(true);
        this.ActiveScoutPanel.transform.Find($"ScoutAttributesPanel/Item{num.ToString()}/Text").GetComponent<TextMeshProUGUI>().text = Translation.GetText("league");
        this.ActiveScoutPanel.transform.Find($"ScoutAttributesPanel/Item{num.ToString()}/Value").GetComponent<TextMeshProUGUI>().text = LeagueData.GetName(search.league);
      }
      else
      {
        ++num;
        this.ActiveScoutPanel.transform.Find("ScoutAttributesPanel/Item" + num.ToString()).gameObject.SetActive(true);
        this.ActiveScoutPanel.transform.Find($"ScoutAttributesPanel/Item{num.ToString()}/Text").GetComponent<TextMeshProUGUI>().text = Translation.GetText("country");
        string str = "";
        for (int index = 0; index < search.countries.Count; ++index)
          str = $"{str}{Game.instance.g_CountryData[(int) search.countries[index]].Name} ";
        this.ActiveScoutPanel.transform.Find($"ScoutAttributesPanel/Item{num.ToString()}/Value").GetComponent<TextMeshProUGUI>().text = str;
      }
    }
    if (search.nationality != CountryAssociationID.NoAssociation && this.IsRowValid(num))
    {
      ++num;
      this.ActiveScoutPanel.transform.Find("ScoutAttributesPanel/Item" + num.ToString()).gameObject.SetActive(true);
      this.ActiveScoutPanel.transform.Find($"ScoutAttributesPanel/Item{num.ToString()}/Text").GetComponent<TextMeshProUGUI>().text = Translation.GetText("nationality");
      this.ActiveScoutPanel.transform.Find($"ScoutAttributesPanel/Item{num.ToString()}/Value").GetComponent<TextMeshProUGUI>().text = Game.instance.g_CountryData[(int) search.nationality].Nationality;
    }
    if (num < 6)
      this.DisableUnusedScoutAttributes(this.ActiveScoutPanel, num);
    this.ActiveScoutPanel.transform.Find("CheatButtonsPanel/ButtonText").GetComponent<TextMeshProUGUI>().text = $"{Translation.GetText("complete")}: {search.datestart.AddDays((double) global::Scouting.GetScoutReportReturnTime(Facilities.GetFacilityLevel(Facility.Scouting))).DateMonthAbbrvYear()}";
    this.watchAdButton.onClick.RemoveAllListeners();
    this.watchAdButton.onClick.AddListener((UnityAction) (() => this.WatchRewardAd(search)));
    int cost = this.GetScoutFinishCost(search);
    this.finishNowButton.GetComponent<Button>().onClick.RemoveAllListeners();
    this.finishNowButton.GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.BuyScoutFinish(search.searchid, cost)));
  }

  private bool IsRowValid(int row) => row < 6;

  private void DisableUnusedScoutAttributes(GameObject scoutBox, int start)
  {
    for (int index = start; index < 6; ++index)
      scoutBox.transform.Find("ScoutAttributesPanel/Item" + (index + 1).ToString()).gameObject.SetActive(false);
  }

  private void DrawAvailableScout()
  {
    this.ActiveScoutPanel.SetActive(false);
    this.LockedScoutPanel.SetActive(false);
    this.AssignScoutPanel.SetActive(true);
    this.AssignScoutPanel.transform.Find("Header/Cell0/Text").GetComponent<TextMeshProUGUI>().text = $"{Translation.GetText("scouting-assignment")} {(this.selectedSlot + 1).ToString()}";
    Button component = this.AssignScoutPanel.transform.Find("Button_Primary").GetComponent<Button>();
    component.gameObject.SetActive(true);
    component.onClick.RemoveAllListeners();
    component.onClick.AddListener(new UnityAction(this.OnClickAssignScout));
  }

  private void OnClickAssignScout()
  {
    Scout scoutAtIndex = Game.instance.g_scoutManager.GetScoutAtIndex(this.selectedSlot);
    ScoutAssignmentModal component = ModalController.Instance().DisplayModal(this.scoutAssignmentModal).GetComponent<ScoutAssignmentModal>();
    component.Populate(scoutAtIndex);
    component.OnScoutReportCreated += new System.Action(this.DrawInProgressScoutAssignment);
  }

  private void DrawLockedScout()
  {
    this.LockedScoutPanel.SetActive(true);
    this.ActiveScoutPanel.SetActive(false);
    this.AssignScoutPanel.SetActive(false);
    this.LockedScoutPanel.transform.Find("Locked/DarkPanel/Text").GetComponent<TextMeshProUGUI>().text = $"{Translation.GetText("facility-level")} {this.GetNextUnlockLevel(this.selectedSlot).ToString()}";
    this.LockedScoutPanel.transform.Find("Header/Cell0/Text").GetComponent<TextMeshProUGUI>().text = $"{Translation.GetText("scouting-assignment")} {(this.selectedSlot + 1).ToString()}";
  }

  private int GetNextUnlockLevel(int slot)
  {
    int nextUnlockLevel;
    switch (slot)
    {
      case 1:
        nextUnlockLevel = (int) FacilitiesConfig.SCOUT_NUMBER_LEVEL_BENEFIT_1;
        break;
      case 2:
        nextUnlockLevel = (int) FacilitiesConfig.SCOUT_NUMBER_LEVEL_BENEFIT_2;
        break;
      case 3:
        nextUnlockLevel = (int) FacilitiesConfig.SCOUT_NUMBER_LEVEL_BENEFIT_3;
        break;
      case 4:
        nextUnlockLevel = (int) FacilitiesConfig.SCOUT_NUMBER_LEVEL_BENEFIT_4;
        break;
      case 5:
        nextUnlockLevel = (int) FacilitiesConfig.SCOUT_NUMBER_LEVEL_BENEFIT_5;
        break;
      default:
        nextUnlockLevel = 0;
        break;
    }
    return nextUnlockLevel;
  }

  private void BuyScoutFinish(string searchID, int cost)
  {
    this.finishNowSearchID = searchID;
    if (!Helpers.HasInternetConnection())
      Helpers.ShowToast(Translation.GetText("error-server"));
    else if (CustomerDataController.Instance.HasEnoughCredits(cost))
    {
      global::UI.GetInstance().ShowGenericLoading();
      Dictionary<string, object> callBackedVars = new Dictionary<string, object>()
      {
        {
          "clubid",
          (object) Club.GetClubWikiID(Game.instance.CurrentManagedClubId).ToString()
        }
      };
      CustomerDataController.Instance.ConsumeItem(0, cost, new AjaxRequestUnityWebRequestCallback(this.ScoutFinishCallback), callBackedVars);
      AnalyticsController.LogEvent("scoutFindPlayersGold", "creditsSpent", cost.ToString());
    }
    else
    {
      ModalController.Instance().CloseModal();
      ModalController.Instance().ShowInsufficientInGameCurrencyModal(CurrencyType.Gold);
    }
  }

  private void ScoutFinishCallback(UnityWebRequest response)
  {
    JObject data = JObject.Parse(response.downloadHandler.text);
    JObject.Parse(data["callback"].ToString());
    int num = CustomerDataController.JsonDataGetSuccess(data) ? 1 : 0;
    global::UI.GetInstance().HideGenericLoading();
    if (num != 0)
    {
      int creditAmount = (int) data["updatedvalues"][(object) "Credits"];
      CustomerDataController.Instance.SetCreditAmount(creditAmount, "finishScout");
      this.ScoutReportFinished(this.finishNowSearchID);
    }
    else
      ModalController.Instance().ShowConfirmModal(Translation.GetText("not-enough-credits"), Translation.GetText("not-enough-credits"), (System.Action) (() =>
      {
        ModalController.Instance().CloseAllModals();
        ModalController.Instance().ShowShopModal(ShopModalController.ScreenTypes.Gold);
      }), Translation.GetText("go-to-shop"));
  }

  private void WatchRewardAd(ScoutSearch search)
  {
    this.watchAdSearch = search;
    AdMobController.Instance.ShowAd(RewardVideoType.ScoutReport);
    AnalyticsController.LogEvent("scoutFindPlayersAd");
  }

  public void GiveScoutReportReward()
  {
    ScoutSearch watchAdSearch = this.watchAdSearch;
    watchAdSearch.datestart = watchAdSearch.datestart.AddDays(-7.0);
    if (watchAdSearch.datestart.AddDays((double) global::Scouting.GetScoutReportReturnTime(Facilities.GetFacilityLevel(Facility.Scouting))) <= Game.instance.CurrentDate)
      this.ScoutReportFinished(watchAdSearch.searchid);
    this.DrawScout(this.selectedSlot);
  }

  private void ScoutReportFinished(string scoutReportId)
  {
    global::Scouting.ProcessUncompleteScoutReports(scoutReportId);
    ModalController.Instance().CloseModal();
    System.Action purchasedScoutReport = global::Scouting.OnPurchasedScoutReport;
    if (purchasedScoutReport == null)
      return;
    purchasedScoutReport();
  }
}
