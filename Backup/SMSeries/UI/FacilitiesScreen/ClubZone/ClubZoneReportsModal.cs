// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.FacilitiesScreen.ClubZone.ClubZoneReportsModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace SMSeries.UI.FacilitiesScreen.ClubZone;

public class ClubZoneReportsModal : MonoBehaviour
{
  [SerializeField]
  private ReportPanel matchDay;
  [SerializeField]
  private ReportPanel tvRevenue;
  [SerializeField]
  private ReportPanel injuryPrevention;
  [SerializeField]
  private ReportPanel merchandise;
  [SerializeField]
  private ReportPanel hospitality;
  [SerializeField]
  private ReportPanel injuryRecovery;
  private int homeGamesAmount;
  private Club clubData;

  private void Awake()
  {
    this.clubData = Game.CurrentUserClubData;
    ChosenLeague leagueFromSeason = LeagueList.GetLeagueFromSeason(Club.GetLeagueDataId(Game.GetCurrentUserClubID()));
    this.homeGamesAmount = (int) leagueFromSeason.NumRounds * ((int) leagueFromSeason.NumClubs - 1) / 2;
    this.PopulateMatchDay();
    this.PopulateTV();
    this.PopulateInjuryPrevention();
    this.PopulateMerchandise();
    this.PopulateHospitality();
    this.PopulateInjuryRecovery();
    AnalyticsController.LogEvent("visitClubZoneReport");
  }

  private void PopulateMatchDay()
  {
    int num1 = Economy.CalcClubAttendance(this.clubData, false);
    double num2 = (double) Economy.CalcClubTicketPricePrecise(this.clubData, false) * (double) num1;
    double num3 = (double) Economy.CalcClubTicketPricePrecise(this.clubData) * (double) num1;
    this.matchDay.Populate(MonetaryHelpers.GetValueTextPrecise((num3 - num2) * (double) this.homeGamesAmount), MonetaryHelpers.GetValueTextPrecise(num3 * (double) this.homeGamesAmount), Facilities.GetUpgradeLevel(28));
  }

  private void PopulateTV()
  {
    double num1 = (double) Economy.CalcWeeklyTvMoney(this.clubData, false);
    double num2 = (double) Economy.CalcWeeklyTvMoney(this.clubData);
    this.tvRevenue.Populate(MonetaryHelpers.GetValueTextPrecise((num2 - num1) * (double) (this.homeGamesAmount * 2)), MonetaryHelpers.GetValueTextPrecise(num2 * (double) (this.homeGamesAmount * 2)), Facilities.GetUpgradeLevel(29));
  }

  private void PopulateInjuryPrevention()
  {
    this.injuryPrevention.Populate(Facilities.GetClubzoneInjuryPrevention().ToString() + "%", Facilities.GetUpgradeLevel(34));
  }

  private void PopulateMerchandise()
  {
    double merchEstimate1 = (double) Economy.GetMerchEstimate(this.clubData, false);
    double merchEstimate2 = (double) Economy.GetMerchEstimate(this.clubData);
    this.merchandise.Populate(MonetaryHelpers.GetValueTextPrecise((merchEstimate2 - merchEstimate1) * (double) this.homeGamesAmount), MonetaryHelpers.GetValueTextPrecise(merchEstimate2 * (double) this.homeGamesAmount), Facilities.GetUpgradeLevel(30));
  }

  private void PopulateHospitality()
  {
    double hospitalityEstimate1 = (double) Economy.GetHospitalityEstimate(this.clubData, false);
    double hospitalityEstimate2 = (double) Economy.GetHospitalityEstimate(this.clubData);
    this.hospitality.Populate(MonetaryHelpers.GetValueTextPrecise((hospitalityEstimate2 - hospitalityEstimate1) * (double) (this.homeGamesAmount * 2)), MonetaryHelpers.GetValueTextPrecise(hospitalityEstimate2 * (double) this.homeGamesAmount), Facilities.GetUpgradeLevel(32 /*0x20*/));
  }

  private void PopulateInjuryRecovery()
  {
    this.injuryRecovery.Populate(Facilities.GetClubzoneInjuryRecovery().ToString() + "%", Facilities.GetUpgradeLevel(35));
  }
}
