// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ManagerScreen.Finances.ClubZoneScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.ManagerScreen.Finances;

public class ClubZoneScreen : MonoBehaviour
{
  [SerializeField]
  private SponsorPanel sponsorPanel;
  [SerializeField]
  private ClubZoneRow tvRevenue;
  [SerializeField]
  private ClubZoneRow matchDay;
  [SerializeField]
  private ClubZoneRow merchandise;
  [SerializeField]
  private ClubZoneRow hospitality;
  [SerializeField]
  private TMP_Text total;

  public void Populate(FinanceReport financeReport)
  {
    this.sponsorPanel.Populate(financeReport.SponsorDetail);
    ClubZoneDetail clubZoneDetail = financeReport.ClubZoneDetail;
    this.tvRevenue.Populate(clubZoneDetail.TvBonus, clubZoneDetail.TV);
    this.matchDay.Populate(clubZoneDetail.MatchdayBonus, clubZoneDetail.Matchday);
    this.merchandise.Populate(clubZoneDetail.MerchBonus, clubZoneDetail.Merch);
    this.hospitality.Populate(clubZoneDetail.HospitalityBonus, clubZoneDetail.Hospitality);
    this.total.text = MonetaryHelpers.GetValueText(clubZoneDetail.Total);
  }
}
