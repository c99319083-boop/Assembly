// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ManagerScreen.Finances.FinancesScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace SMSeries.UI.ManagerScreen.Finances;

public class FinancesScreen : MonoBehaviour
{
  [SerializeField]
  private bool isEndOfSeason;
  [Header("Overview Panels")]
  [SerializeField]
  private SummaryPanel summaryPanel;
  [SerializeField]
  private ProjectionsPanel projectionsPanel;
  [Header("Screens")]
  [SerializeField]
  private ProjectionsScreen projectionsScreen;
  [SerializeField]
  private DetailsScreen detailsScreen;
  [SerializeField]
  private ClubZoneScreen clubZoneScreen;
  [SerializeField]
  private CompetitionsScreen competitionsScreen;
  private FinanceReport financeReport;

  private void OnEnable()
  {
    this.financeReport = !this.isEndOfSeason ? new FinanceReport() : FinanceReport.StoredFinanceReport;
    this.summaryPanel.Populate(this.financeReport.SeasonTotal);
    BalanceSheet balanceSheet = FinanceReport.GetBalanceSheet(this.financeReport);
    this.projectionsPanel.Populate(this.financeReport.SeasonHeader, balanceSheet.Total);
    this.detailsScreen.Populate(this.financeReport);
    this.clubZoneScreen.Populate(this.financeReport);
    this.projectionsScreen.Populate(balanceSheet);
    this.competitionsScreen.Populate(this.financeReport);
  }

  public void OnSelectToggleTab() => global::UI.GetInstance().SetScreenId(96 /*0x60*/);
}
