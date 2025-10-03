// Decompiled with JetBrains decompiler
// Type: PlayerProfileReportScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class PlayerProfileReportScreen : MonoBehaviour
{
  [Header("Start Report")]
  [SerializeField]
  private Transform startReportPanel;
  [SerializeField]
  private Button requestReportButton;
  [Header("In Progress Report")]
  [SerializeField]
  private GameObject inProgressPanel;
  [SerializeField]
  private TMP_Text inProgressText;
  [SerializeField]
  private PurchaseButton finishNowButton;
  [SerializeField]
  private Button watchAdButton;
  [Header("Completed Report")]
  [SerializeField]
  private ProgressionBar scoutFacilityLevel;
  [SerializeField]
  private Transform completedReportPanel;
  [SerializeField]
  private GameObject keyPointHelperRow;
  [Header("Chemistry")]
  [SerializeField]
  private TMP_Text chemistryRange;
  [SerializeField]
  private TMP_Text chemistryDescription;
  [Header("Squad Status")]
  [SerializeField]
  private GameObject transferPanel;
  [SerializeField]
  private TMP_Text transferInfo1;
  [SerializeField]
  private TMP_Text transferInfo2;
  [Header("Potential")]
  [SerializeField]
  private GameObject potentialRow;
  [SerializeField]
  private TMP_Text developingText;
  [SerializeField]
  private Image developingIcon;
  [SerializeField]
  private PlayerPotential playerPotential;
  private PlayerData playerData;
  private short managedClubID;

  private void OnEnable()
  {
    AdMobController.OnScoutReportAdWatched += new System.Action(this.OnScoutReportAdWatched);
    Scouting.OnPurchasedScoutReport += new System.Action(this.OnPurchasedScoutReport);
  }

  private void OnDisable()
  {
    AdMobController.OnScoutReportAdWatched -= new System.Action(this.OnScoutReportAdWatched);
    Scouting.OnPurchasedScoutReport -= new System.Action(this.OnPurchasedScoutReport);
  }

  public void DrawReportTab(PlayerData data)
  {
    if ((int) data.ClubId == (int) Game.GetCurrentUserClubID())
      return;
    this.playerData = data;
    this.managedClubID = Game.GetCurrentUserClubID();
    this.DrawRelevantScoutReportPanel();
  }

  private void OnPurchasedScoutReport() => this.DrawReportTab(this.playerData);

  private void OnScoutReportAdWatched()
  {
    int index = Scouting.IsPlayerBeingScouted(this.playerData.Id);
    ScoutSearch scoutSearch = Game.instance.g_scoutManager.g_ScoutingSearch[index];
    scoutSearch.datestart = scoutSearch.datestart.AddDays(-7.0);
    if (scoutSearch.datestart.AddDays((double) Scouting.GetScoutReportReturnTime(Facilities.GetFacilityLevel(Facility.Scouting))) <= Game.instance.CurrentDate)
      Scouting.ProcessUncompleteScoutReports();
    this.DrawReportTab(this.playerData);
  }

  public void DrawRelevantScoutReportPanel()
  {
    if (Scouting.HasPlayerBeenScouted(this.playerData.Id))
      this.DrawCompletedReport();
    else if (Scouting.IsPlayerBeingScouted(this.playerData.Id) > -1)
      this.DrawReportInProgress();
    else
      this.DrawInitiateReport();
  }

  private void DrawInitiateReport()
  {
    this.ClearReportTab();
    this.startReportPanel.gameObject.SetActive(true);
    this.requestReportButton.interactable = !Game.instance.CurrentManagedClub.sacked;
    this.requestReportButton.onClick.RemoveAllListeners();
    this.requestReportButton.onClick.AddListener((UnityAction) (() =>
    {
      this.ScoutPlayer();
      this.DrawReportInProgress();
    }));
  }

  private void DrawReportInProgress()
  {
    int num1 = Scouting.IsPlayerBeingScouted(this.playerData.Id);
    if (num1 <= -1)
      return;
    this.ClearReportTab();
    this.inProgressPanel.SetActive(true);
    ScoutSearch scoutSearch = Game.instance.g_scoutManager.g_ScoutingSearch[num1];
    int num2 = Scouting.GetScoutReportReturnTime(Facilities.GetFacilityLevel(Facility.Scouting)) - (Game.instance.CurrentDate - scoutSearch.datestart).Days;
    string str = Translation.GetText("number-of-days").Replace("{number}", num2.ToString());
    this.inProgressText.GetComponent<TextMeshProUGUI>().text = $"{Translation.GetText("scout-report-in-progress")} - {str}";
    this.SetupCompleteReportButton(num1);
  }

  private void SetupCompleteReportButton(int scoutingIndex)
  {
    ScoutSearch scoutSearch = Game.instance.g_scoutManager.g_ScoutingSearch[scoutingIndex];
    int instantReportCost = this.GetScoutFinishCost(scoutSearch);
    this.finishNowButton.Populate(instantReportCost);
    this.finishNowButton.onClick.RemoveAllListeners();
    this.finishNowButton.onClick.AddListener((UnityAction) (() => Scouting.BuyFinishReport(scoutSearch.searchid, instantReportCost, this.playerData.Id)));
    this.watchAdButton.interactable = true;
    this.watchAdButton.transform.GetComponentInChildren<TextMeshProUGUI>().SetText($"{Translation.GetText("get-free")}\n1 {Translation.GetText("gn-Week")}");
    this.watchAdButton.onClick.RemoveAllListeners();
    this.watchAdButton.onClick.AddListener((UnityAction) (() =>
    {
      this.watchAdButton.interactable = false;
      AdMobController.Instance.ShowAd(RewardVideoType.ProfileScoutReport);
      AnalyticsController.LogEvent("scoutFindPlayersAd");
    }));
  }

  private int GetScoutFinishCost(ScoutSearch search)
  {
    int scoutFinishCost = search.type == 2 ? FacilitiesConfig.SCOUTING_CREDITS_AMOUNT : FacilitiesConfig.SCOUTING_PLAYER_CREDITS_AMOUNTS;
    if ((search.datestart.AddDays((double) Scouting.GetScoutReportReturnTime(Facilities.GetFacilityLevel(Facility.Scouting))) - Game.instance.CurrentDate).Days <= 7)
      scoutFinishCost /= 2;
    return scoutFinishCost;
  }

  private void DrawCompletedReport()
  {
    this.ClearReportTab();
    this.completedReportPanel.gameObject.SetActive(true);
    this.DrawKeyPoints();
    this.DrawRightPanels();
  }

  private void ScoutPlayer()
  {
    if (Scouting.CreateScoutPlayerReport(this.playerData.Id))
    {
      if (TasklistManager.ContainsType(TaskType.ScoutAvailable))
        TasklistManager.RemoveTask(TaskType.ScoutAvailable);
      if (TasklistManager.ContainsType(TaskType.ScoutReturned))
        TasklistManager.RemoveTask(TaskType.ScoutReturned);
      this.playerData.AddToShortList();
      AnalyticsController.LogEvent("scoutingPlayer");
    }
    if (!((UnityEngine.Object) global::UI.GetInstance().facilities3DPrefab != (UnityEngine.Object) null))
      return;
    global::UI.GetInstance().facilities3DPrefab.SetActive(false);
  }

  private void DrawKeyPoints()
  {
    this.DrawLoyaltyText();
    this.DrawHandlingPressureText();
    this.DrawAmbitionText();
    this.DrawContractRelatedText();
    this.DrawWageText();
  }

  private void DrawLoyaltyText()
  {
    switch (this.playerData.Loyalty)
    {
      case AttributeDiscreteValue.Low:
        this.CreateTextElement("low-loyalty");
        break;
      case AttributeDiscreteValue.Medium:
        this.CreateTextElement("medium-loyalty");
        break;
      case AttributeDiscreteValue.High:
        this.CreateTextElement("high-loyalty");
        break;
    }
  }

  private void DrawHandlingPressureText()
  {
    switch (this.playerData.HandlingPressure)
    {
      case AttributeDiscreteValue.Low:
        this.CreateTextElement("low-pressure");
        break;
      case AttributeDiscreteValue.Medium:
        this.CreateTextElement("medium-pressure");
        break;
      case AttributeDiscreteValue.High:
        this.CreateTextElement("high-pressure");
        break;
    }
  }

  private void DrawAmbitionText()
  {
    switch (this.playerData.Ambition)
    {
      case AttributeDiscreteValue.Low:
        this.CreateTextElement("low-ambition");
        break;
      case AttributeDiscreteValue.Medium:
        this.CreateTextElement("medium-ambition");
        break;
      case AttributeDiscreteValue.High:
        this.CreateTextElement("high-ambition");
        break;
    }
  }

  private void DrawContractRelatedText()
  {
    int remainingDays = (int) this.playerData.Contract.RemainingDays;
    if (remainingDays < 0)
      return;
    if ((int) this.playerData.ClubId != (int) this.managedClubID)
    {
      if (this.playerData.IsTransferBanned)
        this.CreateTextElement("tranreport-recently-moved");
      else if (remainingDays >= 1460)
        this.CreateTextElement("tranreport-long-contract");
      else if (remainingDays <= 365)
        this.CreateTextElement("tranreport-low-contract");
      else
        this.CreateTextElement("tranreport-contract");
    }
    else
      this.CreateTextElement("tranreport-contract");
  }

  private void DrawWageText() => this.CreateTextElement("tranreport-wage");

  private void CreateTextElement(string textKey)
  {
    int totalSigningFee = (int) this.playerData.CalculateTotalSigningFee(this.managedClubID);
    int newContractWages = this.playerData.GenerateNewContractWages((byte) 3);
    GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.keyPointHelperRow, this.keyPointHelperRow.transform.parent, false);
    gameObject.SetActive(true);
    gameObject.GetComponent<TextMeshProUGUI>().text = Translation.TemplateReplace(Translation.GetText(textKey), new Dictionary<string, string>()
    {
      {
        "Player Name",
        this.playerData.ShortName
      },
      {
        "Club Name",
        Club.GetName(this.playerData.ClubId)
      },
      {
        "Contract Remaining",
        Helpers.GetTimeRemaining(Game.instance.CurrentDate, this.playerData.Contract.ExpiryDate)
      },
      {
        "Wage",
        MonetaryHelpers.GetLongValueText((double) newContractWages)
      },
      {
        "Fee",
        MonetaryHelpers.GetLongValueText((double) totalSigningFee)
      }
    });
  }

  private void DrawRightPanels()
  {
    this.scoutFacilityLevel.Populate(0.0f, (float) Facilities.GetFacilityLevel(Facility.Scouting), 10f);
    this.DrawRatingStatePanel();
    this.DrawSquadChemistryPanel();
    this.DrawTransferPanel();
  }

  private void DrawRatingStatePanel()
  {
    switch (this.playerData.RatingState)
    {
      case PlayerRatingState.INCREASING:
        this.DrawDevelopmentContent(Translation.GetText("development-improving"), 13);
        this.DrawPotentialRatingContent();
        break;
      case PlayerRatingState.PEAK:
        this.DrawDevelopmentContent(Translation.GetText("development-peak"), 14);
        break;
      case PlayerRatingState.DECLINING:
        this.DrawDevelopmentContent(Translation.GetText("development-declining"), 12);
        break;
    }
    this.potentialRow.SetActive(this.playerData.RatingState == PlayerRatingState.INCREASING);
  }

  private void DrawDevelopmentContent(string ratingText, int moralSpriteIndex)
  {
    this.developingText.text = Translation.TemplateReplace(ratingText, new Dictionary<string, string>()
    {
      {
        "Player Name",
        this.playerData.ShortName
      }
    });
    this.developingIcon.sprite = global::UI.GetInstance().GetMoralSprite(moralSpriteIndex);
  }

  private void DrawPotentialRatingContent()
  {
    ScoutSearchPlayer withinScoutReports = Scouting.FindPlayerReportWithinScoutReports(this.playerData.Id);
    if (withinScoutReports != null)
      this.playerPotential.Populate(this.playerData, withinScoutReports.predictedPotential);
    this.potentialRow.SetActive(withinScoutReports != null);
  }

  private void DrawSquadChemistryPanel()
  {
    string originalString = "";
    switch (RGYBCodeHelpers.GetCodeCompatibility(Game.CurrentUserClubData.RGYBCode, this.playerData.RGYBCode))
    {
      case RGYBCompatibility.Low:
        this.chemistryRange.text = "40-80";
        originalString = $"{Translation.GetText("low-squad-chemistry")} {Translation.GetText("low-squad-chemistry-2")}";
        break;
      case RGYBCompatibility.Medium:
        this.chemistryRange.text = "50-90";
        originalString = $"{Translation.GetText("medium-squad-chemistry")} {Translation.GetText("medium-squad-chemistry-2")}";
        break;
      case RGYBCompatibility.High:
        this.chemistryRange.text = "60-100";
        originalString = $"{Translation.GetText("high-squad-chemistry")} {Translation.GetText("high-squad-chemistry-2")}";
        break;
    }
    this.chemistryDescription.text = Translation.TemplateReplace(originalString, new Dictionary<string, string>()
    {
      {
        "Player Name",
        this.playerData.ShortName
      },
      {
        "Club Name",
        Club.GetName(this.managedClubID)
      }
    });
  }

  private void DrawTransferPanel()
  {
    if (this.playerData.HasClub)
      this.DrawRivalryText();
    else
      this.transferInfo1.text = Translation.GetText("free-agent");
    this.DrawTransferAmountText();
    if ((int) this.playerData.ClubId != (int) this.managedClubID)
      return;
    this.transferPanel.SetActive(false);
  }

  private void DrawRivalryText()
  {
    string text = Translation.GetText("tranreport-notinterested");
    if (Game.clubData(this.playerData.ClubId).AreBitterRivals(this.managedClubID))
      text = Translation.GetText("tranreport-rivals");
    else if (this.playerData.WillTalkToClub(this.managedClubID))
      text = Translation.GetText("tranreport-keen");
    this.transferInfo1.text = Translation.TemplateReplace(text, new Dictionary<string, string>()
    {
      {
        "Player Name",
        this.playerData.ShortName
      },
      {
        "Club Name 1",
        Club.GetName(this.playerData.ClubId)
      },
      {
        "Club Name 2",
        Club.GetName(this.managedClubID)
      }
    });
  }

  private void DrawTransferAmountText()
  {
    if (!this.playerData.IsFreeAgent)
    {
      float num = (float) this.playerData.RequiredTransferBidAmount();
      this.transferInfo2.SetText($"{Translation.GetText("expected-transfer-amount")} {MonetaryHelpers.GetValueText((double) num * 0.949999988079071)} - {MonetaryHelpers.GetValueText((double) num * 1.1499999761581421)}");
    }
    else
      this.transferInfo2.gameObject.SetActive(false);
  }

  private void ClearReportTab()
  {
    this.startReportPanel.gameObject.SetActive(false);
    this.inProgressPanel.SetActive(false);
    this.completedReportPanel.gameObject.SetActive(false);
  }
}
