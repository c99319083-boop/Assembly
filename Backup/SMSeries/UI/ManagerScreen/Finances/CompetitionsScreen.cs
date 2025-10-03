// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ManagerScreen.Finances.CompetitionsScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace SMSeries.UI.ManagerScreen.Finances;

public class CompetitionsScreen : MonoBehaviour
{
  [SerializeField]
  private CompetitionRow helperRow;
  [SerializeField]
  private CompetitionRow leagueRow;
  [SerializeField]
  private CompetitionRow continentalRow;
  [SerializeField]
  private CompetitionRow domesticFirstRow;
  [SerializeField]
  private CompetitionRow domesticSecondRow;
  [SerializeField]
  private CompetitionRow superCupRow;
  [SerializeField]
  private CompetitionRow clubWorldCupRow;
  [SerializeField]
  private GameObject noData;

  public void Populate(FinanceReport financeReport)
  {
    this.leagueRow.Populate(financeReport.PrizeMoneyDetail.LeagueBox.CompetitionProgress);
    this.continentalRow.Populate(financeReport.PrizeMoneyDetail.ContinentalCompetitionProgress);
    this.domesticFirstRow.Populate(financeReport.PrizeMoneyDetail.DomesticCupBox.CompetitionProgressOne);
    this.domesticSecondRow.Populate(financeReport.PrizeMoneyDetail.DomesticCupBox.CompetitionProgressTwo);
    this.superCupRow.Populate(financeReport.PrizeMoneyDetail.SuperCupProgress);
    this.clubWorldCupRow.Populate(financeReport.PrizeMoneyDetail.ClubWorldCupProgress);
  }
}
