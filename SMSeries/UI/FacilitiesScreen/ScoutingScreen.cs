// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.FacilitiesScreen.ScoutingScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.FacilitiesScreen;

public class ScoutingScreen : FacilityScreenBase
{
  [Header("Upgrade Values")]
  [SerializeField]
  private TMP_Text upgradedReturnTime;
  [SerializeField]
  private TMP_Text upgradedScoutCount;
  [SerializeField]
  private TMP_Text upgradedSelecatableNations;
  [SerializeField]
  private TMP_Text upgradedPotentialAccuracy;
  [SerializeField]
  private TMP_Text upgradedResultsCount;
  [Header("Trait Values")]
  [SerializeField]
  private TMP_Text scoutCountTrait;
  [SerializeField]
  private TMP_Text returnTimeTrait;
  [SerializeField]
  private TMP_Text resultsReturnedTrait;
  [Header("Modals")]
  [SerializeField]
  private GameObject scoutAssignmentModal;
  [SerializeField]
  private GameObject scoutReportsModal;
  [Header("Buttons")]
  [SerializeField]
  private Button scoutReportsButton;
  [SerializeField]
  private Button scoutAssignmentsButton;

  protected override void Awake()
  {
    base.Awake();
    this.scoutReportsButton.onClick.AddListener(new UnityAction(this.ShowScoutReports));
    this.scoutAssignmentsButton.onClick.AddListener(new UnityAction(this.OnClickScoutAssignment));
  }

  protected override void OnEnable()
  {
    base.OnEnable();
    Scouting.OnPurchasedScoutReport += new System.Action(this.OnScoutReportPurchased);
    EventManager.Instance.Subscribe<OnCreateScoutAssignmentEvent>(new Action<OnCreateScoutAssignmentEvent>(this.OnScoutAssigned));
  }

  protected override void OnDisable()
  {
    base.OnDisable();
    Scouting.OnPurchasedScoutReport -= new System.Action(this.OnScoutReportPurchased);
    EventManager.Instance.Unsubscribe<OnCreateScoutAssignmentEvent>(new Action<OnCreateScoutAssignmentEvent>(this.OnScoutAssigned));
  }

  protected override void OnScreenChange(int screenID, object optionalScreenData = null)
  {
    if (screenID != 64 /*0x40*/)
    {
      if (screenID != 66)
        return;
      this.ShowScoutReports();
    }
    else
      this.OnClickScoutAssignment();
  }

  protected override void PopulateUpgrade()
  {
    int num = Scouting.GetScoutReportReturnTime((int) this.nextLevel.Level) - Scouting.GetScoutReportReturnTime((int) this.nextLevel.Level - 1);
    this.upgradedReturnTime.text = Translation.TemplateReplace(Translation.GetText("number-of-days"), new Dictionary<string, string>()
    {
      {
        "number",
        num.ToString()
      }
    });
    this.upgradedScoutCount.SetText("+{0}", (float) (Scouting.GetNoOfScouts((int) this.nextLevel.Level) - Scouting.GetNoOfScouts((int) this.nextLevel.Level - 1)));
    this.upgradedSelecatableNations.SetText("+{0}", (float) (Scouting.GetNationsSelectable((int) this.nextLevel.Level) - Scouting.GetNationsSelectable((int) this.nextLevel.Level - 1)));
    this.upgradedPotentialAccuracy.SetText("+5%");
    this.upgradedResultsCount.SetText("+{0}", (float) (Scouting.GetResultsAmount((int) this.nextLevel.Level) - Scouting.GetResultsAmount((int) this.nextLevel.Level - 1)));
  }

  protected override void PopulateTraits()
  {
    int noOfScouts = Scouting.GetNoOfScouts(this.currentLevel);
    this.scoutCountTrait.SetText("{0} / {1}", (float) Scouting.GetAvailableScoutAmounts(), (float) noOfScouts);
    this.returnTimeTrait.text = Translation.TemplateReplace(Translation.GetText("number-of-days"), new Dictionary<string, string>()
    {
      {
        "number",
        Scouting.GetScoutReportReturnTime(this.currentLevel).ToString()
      }
    });
    this.resultsReturnedTrait.SetText("{0}", (float) Scouting.GetResultsAmount(this.currentLevel));
  }

  protected override void OnClickUpgrade()
  {
    base.OnClickUpgrade();
    AnalyticsController.LogEvent("visitScoutUpgrade");
  }

  public void OnClickScoutAssignment()
  {
    ModalController.Instance().DisplayModal(this.scoutAssignmentModal);
  }

  public void OnScoutReportPurchased()
  {
    this.PopulateTraits();
    this.ShowScoutReports();
    this.StartCoroutine(this.SaveAfterDelay());
  }

  private void OnScoutAssigned(OnCreateScoutAssignmentEvent eventArgs) => this.PopulateTraits();

  public void ShowScoutReports() => ModalController.Instance().DisplayModal(this.scoutReportsModal);

  private IEnumerator SaveAfterDelay()
  {
    yield return (object) new WaitForSeconds(1f);
    Save.SaveData();
  }
}
