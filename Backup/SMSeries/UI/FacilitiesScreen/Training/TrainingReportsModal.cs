// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.FacilitiesScreen.Training.TrainingReportsModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.FacilitiesScreen.Training;

public class TrainingReportsModal : MonoBehaviour
{
  private const int MaxYouthAge = 23;
  [Header("Tabs")]
  [SerializeField]
  private Toggle firstTeamTab;
  [SerializeField]
  private Toggle reserveTeamTab;
  [SerializeField]
  private Toggle youthPlayersTab;
  [Header("Components")]
  [SerializeField]
  private ChemistryIcon teamChemistryIcon;
  [SerializeField]
  private Transform listParent;
  [SerializeField]
  private TrainingReportRow helperRow;
  [SerializeField]
  private GameObject noData;
  [SerializeField]
  private GameObject drillsPanel;
  [SerializeField]
  private ReportSummaryPanel summaryPanel;
  [Header("Run Training Animation")]
  [SerializeField]
  private Animation animationPanel;
  [SerializeField]
  private AnimationClip animationClip;
  [Header("Buttons")]
  [SerializeField]
  private PurchaseButton goldButton;
  [SerializeField]
  private Button watchAdButton;
  [SerializeField]
  private Button startTrainingButton;
  private List<PlayerData> players = new List<PlayerData>();
  private TrainingReportsModal.TrainingReportTab currentTab;
  private List<TrainingReportRow> reportRows = new List<TrainingReportRow>();
  private List<int> playersSetToLevelUp = new List<int>();

  private void Awake()
  {
    this.startTrainingButton.onClick.AddListener(new UnityAction(this.OnClickRunTrainingButton));
    this.goldButton.onClick.AddListener(new UnityAction(this.OnClickGoldTrainingButton));
    this.watchAdButton.onClick.AddListener(new UnityAction(this.OnClickWatchAdButton));
    this.Populate();
    AnalyticsController.LogEvent("visitTrainingReport");
    if (!ManagerTraitsController.Instance.UserHasTrait(TraitId.EfficientTraining) || Game.instance.g_trainingManager.ManagerTraitSession != global::Training.TrainingSession.LOCKED)
      return;
    Game.instance.g_trainingManager.ManagerTraitSession = global::Training.TrainingSession.AVAILABLE;
  }

  private void Populate()
  {
    this.teamChemistryIcon.Populate((int) Game.instance.CurrentManagedClub.TeamCohesion.StartingLineUpCohesion);
    TrainingManager.CalcTotalGameTime();
    TrainingManager.CalcCapacityPen();
    this.SetTabButtons();
    this.PopulatePlayers();
    this.UpdateTrainingButtons();
    this.SortPlayers();
  }

  private void SetTabButtons()
  {
    this.firstTeamTab.onValueChanged.AddListener((UnityAction<bool>) (enable =>
    {
      if (!enable)
        return;
      this.SwitchTab(TrainingReportsModal.TrainingReportTab.FirstTeam);
    }));
    this.reserveTeamTab.onValueChanged.AddListener((UnityAction<bool>) (enable =>
    {
      if (!enable)
        return;
      this.SwitchTab(TrainingReportsModal.TrainingReportTab.ReserveTeam);
    }));
    this.youthPlayersTab.onValueChanged.AddListener((UnityAction<bool>) (enable =>
    {
      if (!enable)
        return;
      this.SwitchTab(TrainingReportsModal.TrainingReportTab.YouthPlayers);
    }));
  }

  private void SwitchTab(TrainingReportsModal.TrainingReportTab tab)
  {
    this.currentTab = tab;
    this.TogglePlayersForTab();
  }

  public void PopulatePlayers()
  {
    this.reportRows.Clear();
    this.players.Clear();
    this.listParent.DisableAllChildren();
    for (int i = 0; i < Game.CurrentUserClubData.squad.Players.Count; ++i)
      this.PopulatePlayer(i);
    this.SortPlayers();
    this.TogglePlayersForTab();
  }

  private void CheckForLevelledUpPlayers()
  {
    List<PlayerData> levelledUpPlayers = new List<PlayerData>();
    for (int index = 0; index < this.players.Count; ++index)
    {
      PlayerData player = this.players[index];
      foreach (TrainingReportRow reportRow in this.reportRows)
      {
        if (reportRow.PlayerData.Id == player.Id && this.HasPlayerLevelledUp(player))
        {
          this.playersSetToLevelUp.Remove(player.Id);
          levelledUpPlayers.Add(player);
          reportRow.SetPlayerLevelledUp();
        }
      }
    }
    if (levelledUpPlayers.Count <= 0)
      return;
    ModalController.Instance().ShowTrainingLevelUpModal(levelledUpPlayers);
  }

  private void PopulatePlayer(int i)
  {
    PlayerData player = Game.CurrentUserClubData.squad.Players[i];
    if (!Game.instance.g_trainingManager.TrainingPlayer.ContainsKey(player.Id))
      global::Training.AddTrainingPlayer(player);
    TrainingReportRow trainingReportRow;
    if (i >= this.listParent.transform.childCount)
    {
      trainingReportRow = this.CreatePlayerRow(player);
    }
    else
    {
      TrainingReportRow component;
      if (this.listParent.GetChild(i).TryGetComponent<TrainingReportRow>(out component))
      {
        trainingReportRow = component;
        trainingReportRow.Populate(player);
      }
      else
        trainingReportRow = this.CreatePlayerRow(player);
    }
    if (player.WillLevelUpNextTraining)
      this.playersSetToLevelUp.Add(player.Id);
    this.reportRows.Add(trainingReportRow);
    this.players.Add(player);
  }

  private TrainingReportRow CreatePlayerRow(PlayerData playerData)
  {
    TrainingReportRow playerRow = UnityEngine.Object.Instantiate<TrainingReportRow>(this.helperRow, this.listParent);
    playerRow.Populate(playerData);
    return playerRow;
  }

  private void TogglePlayersForTab()
  {
    bool flag1 = false;
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) Game.CurrentUserClubData.squad.Players)
    {
      foreach (TrainingReportRow reportRow in this.reportRows)
      {
        if (reportRow.PlayerData.Id == player.Id)
        {
          bool flag2;
          switch (this.currentTab)
          {
            case TrainingReportsModal.TrainingReportTab.FirstTeam:
              flag2 = Game.instance.g_PlayerData[player.Id].IsFirstTeam;
              break;
            case TrainingReportsModal.TrainingReportTab.ReserveTeam:
              flag2 = !Game.instance.g_PlayerData[player.Id].IsFirstTeam;
              break;
            case TrainingReportsModal.TrainingReportTab.YouthPlayers:
              flag2 = Game.instance.g_PlayerData[player.Id].Age <= 23;
              break;
            default:
              flag2 = false;
              break;
          }
          bool flag3 = flag2;
          reportRow.gameObject.SetActive(flag3);
          if (flag3)
            flag1 = true;
        }
      }
    }
    this.noData.SetActive(!flag1);
  }

  private void OnClickRunTrainingButton()
  {
    if (Game.instance.g_trainingManager.HasDrillBeenSelected())
      this.StartCoroutine(this.ProcessTraining());
    else
      Helpers.ShowToast(Translation.GetText("select-training-drills"));
  }

  public IEnumerator ProcessTraining()
  {
    global::Training.Process();
    this.animationPanel.gameObject.SetActive(true);
    this.animationPanel.Play();
    this.startTrainingButton.interactable = false;
    yield return (object) new WaitForSeconds(this.animationClip.length);
    if (Game.instance.g_trainingManager.IsTrainingAvailable())
      Game.instance.g_trainingManager.LastSessionDate = Game.instance.CurrentDate;
    yield return (object) new WaitForEndOfFrame();
    this.UpdateTrainingButtons();
    this.PopulatePlayers();
    this.CheckForLevelledUpPlayers();
    ObjectivesController.Instance.UpdateObjectivesPostTraining();
    EventManager.Instance.Trigger<OnTrainingRanEvent>(new OnTrainingRanEvent());
  }

  private void UpdateTrainingButtons()
  {
    bool flag = Game.instance.g_trainingManager.IsTrainingAvailable();
    if (Game.instance.g_trainingManager.IsTrainingAvailable())
    {
      TrainingManager.SetUsedRewardAd(false);
      Game.instance.g_trainingManager.TrainingCreditCost = TrainingManager.TrainingCreditStartCost;
    }
    this.drillsPanel.gameObject.SetActive(flag);
    this.summaryPanel.gameObject.SetActive(!flag);
    this.goldButton.Populate(Game.instance.g_trainingManager.TrainingCreditCost);
    this.goldButton.transform.parent.gameObject.SetActive(!flag);
    this.goldButton.gameObject.SetActive(!flag);
    this.watchAdButton.gameObject.SetActive(!flag && !TrainingManager.HasUsedRewardAd());
    this.startTrainingButton.gameObject.SetActive(flag);
  }

  private void OnClickGoldTrainingButton()
  {
    if (CustomerDataController.Instance.HasEnoughCredits(Game.instance.g_trainingManager.TrainingCreditCost))
    {
      global::UI.GetInstance().ShowGenericLoading();
      Dictionary<string, object> callBackedVars = new Dictionary<string, object>()
      {
        {
          "clubdataid",
          (object) Club.GetClubWikiID(Game.instance.CurrentManagedClubId).ToString()
        }
      };
      CustomerDataController.Instance.ConsumeItem(0, Game.instance.g_trainingManager.TrainingCreditCost, new AjaxRequestUnityWebRequestCallback(this.PurchaseTrainingForGoldCallback), callBackedVars);
    }
    else
      ModalController.Instance().ShowInsufficientInGameCurrencyModal(CurrencyType.Gold);
  }

  private void PurchaseTrainingForGoldCallback(UnityWebRequest response)
  {
    JObject data = JObject.Parse(response.downloadHandler.text);
    int num = CustomerDataController.JsonDataGetSuccess(data) ? 1 : 0;
    global::UI.GetInstance().HideGenericLoading();
    if (num != 0)
    {
      int creditAmount = (int) data["updatedvalues"][(object) "Credits"];
      CustomerDataController.Instance.SetCreditAmount(creditAmount, "purchaseTrainingDrill");
      Game.instance.g_trainingManager.TrainingCreditCost *= 2;
      this.StartCoroutine(this.ProcessTraining());
      Save.SaveData();
    }
    else
      ModalController.Instance().ShowInsufficientInGameCurrencyModal(CurrencyType.Gold);
  }

  private void OnClickWatchAdButton() => AdMobController.Instance.ShowAd(RewardVideoType.Training);

  private void SortPlayers()
  {
    this.players.Sort((Comparison<PlayerData>) ((a, b) =>
    {
      int num = this.HasPlayerLevelledUp(b).CompareTo(this.HasPlayerLevelledUp(a));
      if (num == 0)
      {
        num = a.RatingState.CompareTo((object) b.RatingState);
        if (num == 0)
        {
          num = b.WillLevelUpNextTraining.CompareTo(a.WillLevelUpNextTraining);
          if (num == 0)
            num = (b.DisplayRatingAfterTraining - Math.Truncate(b.DisplayRatingAfterTraining)).CompareTo(a.DisplayRatingAfterTraining - Math.Truncate(a.DisplayRatingAfterTraining));
        }
      }
      return num;
    }));
    for (int index = 0; index < this.players.Count; ++index)
    {
      PlayerData player = this.players[index];
      foreach (TrainingReportRow reportRow in this.reportRows)
      {
        if (reportRow.PlayerData.Id == player.Id)
          reportRow.transform.SetSiblingIndex(index);
      }
    }
  }

  private bool HasPlayerLevelledUp(PlayerData playerData)
  {
    return this.playersSetToLevelUp.Contains(playerData.Id) && !playerData.WillLevelUpNextTraining;
  }

  public enum TrainingReportTab
  {
    FirstTeam,
    ReserveTeam,
    YouthPlayers,
  }
}
