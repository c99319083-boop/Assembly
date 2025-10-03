// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.FacilitiesScreen.ClubZoneScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.FacilitiesScreen;

public class ClubZoneScreen : FacilityScreenBase
{
  [Header("Upgrade Values")]
  [SerializeField]
  private TMP_Text upgradedTicketPrice;
  [SerializeField]
  private TMP_Text upgradedHospitality;
  [SerializeField]
  private TMP_Text upgradedMerchandise;
  [SerializeField]
  private TMP_Text upgradedTVRevenue;
  [SerializeField]
  private TMP_Text upgradedInjuryPrevention;
  [SerializeField]
  private TMP_Text upgradedInjuryRecovery;
  [Header("Trait Values")]
  [SerializeField]
  private TMP_Text bonusTrait;
  [Header("Modals")]
  [SerializeField]
  private GameObject clubZoneSponsorsModal;
  [SerializeField]
  private GameObject clubZoneReportsModal;

  protected override void OnScreenChange(int screenID, object optionalScreenData = null)
  {
    if (screenID != 74)
    {
      if (screenID != 75)
        return;
      this.OnClickReports();
    }
    else
      this.OnClickSponsors();
  }

  protected override void PopulateUpgrade()
  {
    this.upgradedTicketPrice.text = $"+{MonetaryHelpers.GetValueTextPrecise((double) Economy.CalcNextLevelTicketIncome())} {Translation.GetText("per-season")}";
    this.upgradedHospitality.text = $"+{MonetaryHelpers.GetValueTextPrecise((double) Economy.GetNextLevelHospitalityIncome())} {Translation.GetText("per-season")}";
    this.upgradedMerchandise.text = $"+{MonetaryHelpers.GetValueTextPrecise((double) Economy.GetNextLevelMerchIncome())} {Translation.GetText("per-season")}";
    this.upgradedTVRevenue.text = $"+{MonetaryHelpers.GetValueTextPrecise((double) Economy.CalcNextLevelTVIncome())} {Translation.GetText("per-season")}";
    this.upgradedInjuryPrevention.text = $"+{FacilitiesConfig.CLUB_INJURY_PREVENTION_EFFECT.ToString()}%";
    this.upgradedInjuryRecovery.text = $"+{FacilitiesConfig.CLUB_INJURY_RECOVERY_EFFECT.ToString()}%";
  }

  protected override void PopulateTraits()
  {
    this.bonusTrait.text = MonetaryHelpers.GetValueTextPrecise(Facilities.CalcTotalClubzoneBonus()).ToUpper();
  }

  protected override void OnClickUpgrade()
  {
    base.OnClickUpgrade();
    AnalyticsController.LogEvent("visitClubZoneUpgrade");
  }

  public void OnClickSponsors()
  {
    ModalController.Instance().DisplayModal(this.clubZoneSponsorsModal);
  }

  public void OnClickReports()
  {
    ModalController.Instance().DisplayModal(this.clubZoneReportsModal);
  }
}
