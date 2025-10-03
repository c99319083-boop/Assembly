// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.FacilitiesScreen.Youth.YouthScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using TMPro;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.FacilitiesScreen.Youth;

public class YouthScreen : FacilityScreenBase
{
  [Header("Upgrade Values")]
  [SerializeField]
  private TMP_Text upgradedIntakeSize;
  [SerializeField]
  private TMP_Text upgradedIntakeFrequency;
  [SerializeField]
  private TMP_Text upgradedQuality;
  [SerializeField]
  private TMP_Text upgradedPotential;
  [SerializeField]
  private TMP_Text upgradedCompatibility;
  [Header("Trait Values")]
  [SerializeField]
  private TMP_Text intakeDateTrait;
  [SerializeField]
  private TMP_Text capacityTrait;
  [Header("Modals")]
  [SerializeField]
  private GameObject youthActionModal;
  [SerializeField]
  private GameObject youthReportsModal;

  protected override void OnEnable()
  {
    base.OnEnable();
    EventManager.Instance.Subscribe<OnSignYouthPlayerEvent>(new Action<OnSignYouthPlayerEvent>(this.OnSignYouthPlayer));
  }

  protected override void OnDisable()
  {
    base.OnDisable();
    EventManager.Instance.Unsubscribe<OnSignYouthPlayerEvent>(new Action<OnSignYouthPlayerEvent>(this.OnSignYouthPlayer));
  }

  private void OnSignYouthPlayer(OnSignYouthPlayerEvent eventArgs) => this.PopulateTraits();

  protected override void OnScreenChange(int screenID, object optionalScreenData = null)
  {
    if (screenID != 63 /*0x3F*/)
    {
      if (screenID != 72)
        return;
      this.OnClickYouthReports();
    }
    else
      this.OnClickYouthAcademy();
  }

  protected override void PopulateUpgrade()
  {
    this.upgradedIntakeSize.SetText("{0}", (float) YouthAcademy.GetIntakeSize((int) this.nextLevel.Level));
    this.upgradedIntakeFrequency.SetText("{0}", (float) YouthAcademy.GetYouthIntakeWeeks((int) this.nextLevel.Level));
    this.upgradedQuality.SetText("+{0}", (float) FacilitiesConfig.YOUTH_ABILITY_INCREASE);
    this.upgradedPotential.SetText("+{0}%", (float) FacilitiesConfig.YOUTH_POTENTIAL_INCREASE);
    this.upgradedCompatibility.SetText("+{0}%", (float) FacilitiesConfig.YOUTH_COMPATIBLITY_EFFECT);
  }

  protected override void PopulateTraits()
  {
    this.intakeDateTrait.SetText(Game.instance.g_youthManager.NextYouthIntakeDate.DateMonthAbbrvYear());
    this.capacityTrait.SetText("{0}/{1}", (float) Game.instance.g_youthManager.SignedYouthPlayers.Count, (float) YouthAcademy.GetCurrentCapacity());
  }

  protected override void OnClickUpgrade()
  {
    base.OnClickUpgrade();
    AnalyticsController.LogEvent("visitYouthUpgrade");
  }

  public void OnClickYouthAcademy()
  {
    ModalController.Instance().DisplayModal(this.youthActionModal);
  }

  public void OnClickYouthReports()
  {
    ModalController.Instance().DisplayModal(this.youthReportsModal);
  }
}
