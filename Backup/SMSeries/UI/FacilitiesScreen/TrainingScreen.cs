// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.FacilitiesScreen.TrainingScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using TMPro;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.FacilitiesScreen;

public class TrainingScreen : FacilityScreenBase
{
  [Header("Upgrade Values")]
  [SerializeField]
  private TMP_Text upgradedCapacity;
  [SerializeField]
  private TMP_Text upgradedDrills;
  [SerializeField]
  private TMP_Text upgradedDefence;
  [SerializeField]
  private TMP_Text upgradedTechnical;
  [SerializeField]
  private TMP_Text upgradedPhysical;
  [Header("Trait Values")]
  [SerializeField]
  private TMP_Text drillTrait;
  [SerializeField]
  private TMP_Text capacityTrait;
  [SerializeField]
  private TMP_Text nextTraining;
  [Header("Modals")]
  [SerializeField]
  private GameObject trainingReportsModal;

  protected override void OnEnable()
  {
    base.OnEnable();
    this.PopulateTraits();
    EventManager.Instance.Subscribe<OnTrainingRanEvent>(new Action<OnTrainingRanEvent>(this.OnTrainingRan));
  }

  protected override void OnDisable()
  {
    base.OnDisable();
    EventManager.Instance.Unsubscribe<OnTrainingRanEvent>(new Action<OnTrainingRanEvent>(this.OnTrainingRan));
  }

  protected override void OnScreenChange(int screenID, object optionalScreenData = null)
  {
    if (screenID != 67 && screenID != 69)
      return;
    this.OnClickTrainingReports();
  }

  private void OnTrainingRan(OnTrainingRanEvent eventArgs) => this.PopulateTraits();

  protected override void PopulateUpgrade()
  {
    this.upgradedCapacity.SetText("+{0}", (float) (Facilities.GetTrainingCapacity((int) this.nextLevel.Level) - Facilities.GetTrainingCapacity((int) this.nextLevel.Level - 1)));
    this.upgradedDrills.SetText("+{0}", (float) (Facilities.GetTrainingDrillsAmount((int) this.nextLevel.Level) - Facilities.GetTrainingDrillsAmount((int) this.nextLevel.Level - 1)));
    this.upgradedDefence.SetText("+{0}%", FacilitiesConfig.TRAINING_DRILL_EFFECT);
    this.upgradedTechnical.SetText("+{0}%", FacilitiesConfig.TRAINING_DRILL_EFFECT);
    this.upgradedPhysical.SetText("+{0}%", FacilitiesConfig.TRAINING_DRILL_EFFECT);
  }

  protected override void PopulateTraits()
  {
    int trainingDrillsAmount = Facilities.GetTrainingDrillsAmount(this.currentLevel);
    this.drillTrait.SetText("{0} " + Translation.GetText("perweek"), (float) trainingDrillsAmount);
    bool flag = Game.CurrentUserClubData.NumPlayers > Facilities.GetTrainingCapacity(this.currentLevel);
    this.capacityTrait.SetText("{0}/{1} " + Translation.GetText("search-Players"), (float) Game.CurrentUserClubData.NumPlayers, (float) Facilities.GetTrainingCapacity(this.currentLevel));
    this.capacityTrait.color = flag ? (Color) Constants.red : Color.white;
    int untilNextTraining = Game.instance.g_trainingManager.DaysUntilNextTraining;
    this.nextTraining.SetText(Translation.SingularReplace("number-of-days", untilNextTraining > 0 ? untilNextTraining.ToString() : "0"));
  }

  protected override void OnClickUpgrade()
  {
    base.OnClickUpgrade();
    AnalyticsController.LogEvent("visitTrainingUpgrade");
  }

  public void OnClickTrainingReports()
  {
    ModalController.Instance().DisplayModal(this.trainingReportsModal);
  }
}
