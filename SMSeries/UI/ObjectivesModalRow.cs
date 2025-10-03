// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ObjectivesModalRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class ObjectivesModalRow : MonoBehaviour
{
  [SerializeField]
  private Image icon;
  [SerializeField]
  private Image iconGold;
  [SerializeField]
  private Image iconBoosts;
  [SerializeField]
  private Image iconTokens;
  [SerializeField]
  private Image iconXP;
  [SerializeField]
  public TMP_Text iconText;
  [SerializeField]
  private TMP_Text description;
  [SerializeField]
  private ProgressionBar progressionBar;
  [SerializeField]
  private TMP_Text progressBarText;
  [SerializeField]
  private TMP_Text noProgressBarText;
  [SerializeField]
  private Button claimButton;
  [SerializeField]
  private TMP_Text rewardText;
  [SerializeField]
  private GameObject completeContainer;
  [SerializeField]
  private GameObject failedContainer;
  [SerializeField]
  private ObjectivesModalPanel parentPanel;
  [SerializeField]
  private ObjectivesSpriteData objectivesSpriteData;
  private ClubObjectivesData objectiveData;

  public void Awake()
  {
    this.claimButton.onClick.AddListener(new UnityAction(this.ClaimButtonClick));
  }

  private void OnEnable()
  {
    EventManager.Instance.Subscribe<SMSeries.UI.OnDailyClaimedThresholdReached>(new Action<SMSeries.UI.OnDailyClaimedThresholdReached>(this.OnDailyClaimedThresholdReached));
    this.UpdateClaimButtonInteractableState();
  }

  private void OnDisable()
  {
    EventManager.Instance.Unsubscribe<SMSeries.UI.OnDailyClaimedThresholdReached>(new Action<SMSeries.UI.OnDailyClaimedThresholdReached>(this.OnDailyClaimedThresholdReached));
  }

  private void OnDailyClaimedThresholdReached(SMSeries.UI.OnDailyClaimedThresholdReached eventArgs)
  {
    this.UpdateClaimButtonInteractableState();
  }

  private void UpdateClaimButtonInteractableState()
  {
    this.claimButton.interactable = ObjectivesController.Instance.BeneathClaimThreshold;
  }

  private void DrawProgression()
  {
    switch (this.objectiveData.SubType)
    {
      case ClubObjectiveSubType.WinLeagueShort:
      case ClubObjectiveSubType.WinLeagueLong:
      case ClubObjectiveSubType.FinishTopPercent:
      case ClubObjectiveSubType.WinContComp:
      case ClubObjectiveSubType.AvoidRelegation:
      case ClubObjectiveSubType.MaintainLeagueStatus:
      case ClubObjectiveSubType.ClubZoneUpgrade:
      case ClubObjectiveSubType.YouthUpgrade:
      case ClubObjectiveSubType.TrainingUpgrade:
      case ClubObjectiveSubType.ScoutingUpgrade:
      case ClubObjectiveSubType.SeasonGoalDifferencePlus10:
      case ClubObjectiveSubType.CupWinner:
      case ClubObjectiveSubType.ConcedeLeagueGoals:
        this.progressionBar.gameObject.SetActive(false);
        this.progressBarText.gameObject.SetActive(false);
        this.noProgressBarText.gameObject.SetActive(true);
        this.noProgressBarText.SetText(this.objectiveData.GetCurrentAmountDisplayText());
        break;
      default:
        this.progressionBar.gameObject.SetActive(true);
        this.noProgressBarText.gameObject.SetActive(false);
        this.progressBarText.gameObject.SetActive(true);
        this.progressBarText.SetText(this.objectiveData.GetCurrentAmountDisplayText());
        this.progressionBar.Populate(this.progressionBar.CurrentValue, (float) (int) this.objectiveData.GetCurrentAmount(), (float) (int) this.objectiveData.GetRequiredAmount());
        break;
    }
  }

  private void ClaimButtonClick()
  {
    this.InsertNewMilestoneObjectiveIfRequired();
    CustomerDataController.Instance.ClaimObjectiveReward(this.objectiveData.SubType);
    this.DrawClaimedState();
    this.parentPanel.OnChildTaskClaimed();
  }

  private void InsertNewMilestoneObjectiveIfRequired()
  {
    ClubObjectivesData datum = ClubObjectives.InsertNextMilestoneForClaimedObjective(this.objectiveData);
    if (datum == null)
      return;
    int index = this.transform.GetSiblingIndex() + 1;
    GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.gameObject, this.transform.parent);
    gameObject.transform.SetSiblingIndex(index);
    gameObject.GetComponent<ObjectivesModalRow>().Populate(datum);
    Save.SaveData();
  }

  private void DrawClaimedState()
  {
    this.progressionBar.gameObject.SetActive(false);
    this.progressBarText.gameObject.SetActive(false);
    this.claimButton.transform.parent.gameObject.SetActive(false);
    this.completeContainer.SetActive(true);
  }

  private void DrawState()
  {
    if (this.objectiveData.Failed)
    {
      this.failedContainer.SetActive(true);
      this.progressionBar.gameObject.SetActive(false);
      this.progressBarText.gameObject.SetActive(false);
    }
    else if (this.objectiveData.Completed && !this.objectiveData.Claimable)
      this.DrawClaimedState();
    this.claimButton.transform.parent.gameObject.SetActive(this.objectiveData.Claimable);
    this.claimButton.interactable = ObjectivesController.Instance.BeneathClaimThreshold;
  }

  private void DrawRewardInfo()
  {
    Dictionary<string, RewardEntry> rewards = CustomerDataController.Instance.CustomerDataHolder.Metadata.ObjectiveRewards.rewards;
    if (rewards.ContainsKey(this.objectiveData.SubType.ToString()))
    {
      RewardEntry rewardEntry = rewards[this.objectiveData.SubType.ToString()];
      this.iconGold.gameObject.SetActive(rewardEntry.ProductId == "Credits");
      this.iconBoosts.gameObject.SetActive(rewardEntry.ProductId == "Boosts");
      this.iconTokens.gameObject.SetActive(rewardEntry.ProductId == "CashTokens");
      this.iconXP.gameObject.SetActive(rewardEntry.ProductId == "XP");
      this.rewardText.SetText("x" + rewardEntry.Quantity.ToString());
    }
    else
    {
      this.iconGold.gameObject.SetActive(false);
      this.iconBoosts.gameObject.SetActive(false);
      this.iconTokens.gameObject.SetActive(false);
      this.iconXP.gameObject.SetActive(false);
      this.rewardText.gameObject.SetActive(false);
      this.claimButton.transform.parent.gameObject.SetActive(false);
    }
  }

  public virtual void Populate(ClubObjectivesData datum)
  {
    this.objectiveData = datum;
    Sprite icon = this.objectivesSpriteData.GetIcon(datum.SubType);
    this.icon.sprite = (UnityEngine.Object) icon != (UnityEngine.Object) null ? icon : this.icon.sprite;
    this.description.SetText(datum.GetTitle());
    this.iconText.transform.parent.gameObject.SetActive(false);
    this.DrawProgression();
    this.DrawState();
    this.DrawRewardInfo();
  }
}
