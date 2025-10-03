// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.CreateClub.InvestorPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.CreateClub;

public class InvestorPanel : MonoBehaviour
{
  public static Action<int> OnInvestorSelected;
  [SerializeField]
  private TMP_Text investorName;
  [SerializeField]
  private Image investorImage;
  [SerializeField]
  private TMP_Text initialInvestment;
  [SerializeField]
  private TMP_Text duration;
  [Header("Bonus")]
  [SerializeField]
  private TMP_Text bonusTitle;
  [SerializeField]
  private TMP_Text bonusDuration;
  [SerializeField]
  private TMP_Text bonusValue;
  [Header("Progress")]
  [SerializeField]
  private ProgressionBar currentProgress;
  [SerializeField]
  private TMP_Text currentProgressValue;
  private int investorID;

  private void Awake()
  {
    this.GetComponent<Toggle>().onValueChanged.AddListener(new UnityAction<bool>(this.OnToggleInvestorPanel));
  }

  public void Populate(InvestorObjective objective, int investorID)
  {
    this.investorID = investorID;
    this.PopulateObjectiveDetails(objective);
  }

  public void PopulateUserInvestor(InvestorObjective objective)
  {
    objective.Objective.CheckObjectiveComplete();
    this.PopulateObjectiveDetails(objective);
    this.PopulateCurrentProgress(objective);
  }

  private void PopulateObjectiveDetails(InvestorObjective objective)
  {
    this.investorName.SetText(objective.InvestorName);
    this.investorImage.sprite = UnityEngine.Resources.Load<Sprite>(objective.InvestorImage);
    this.initialInvestment.SetText(MonetaryHelpers.GetValueText((double) objective.InitialInvestment));
    this.duration.SetText($"{1.ToString()} {Translation.GetText("gn-Season")}");
    this.bonusTitle.SetText(objective.Objective.GetTitle());
    this.bonusDuration.SetText($"{((Season.GetSeasonEndDate() - Game.instance.CurrentDate).Days / 7).ToString()} {Translation.GetText("weeks")}");
    this.bonusValue.SetText(MonetaryHelpers.GetValueText((double) objective.CompletionReward));
  }

  private void PopulateCurrentProgress(InvestorObjective objective)
  {
    this.currentProgressValue.SetText(objective.Objective.GetCurrentAmountDisplayText());
    this.currentProgress.Populate(0.0f, objective.Objective.GetPercentageCompletion(), 100f);
  }

  private void OnToggleInvestorPanel(bool enable)
  {
    if (!enable)
      return;
    Action<int> investorSelected = InvestorPanel.OnInvestorSelected;
    if (investorSelected == null)
      return;
    investorSelected(this.investorID);
  }
}
