// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.CompetitionScreen.Tables.CompetitionTablesSubScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace SMSeries.UI.CompetitionScreen.Tables;

public class CompetitionTablesSubScreen : MonoBehaviour
{
  [SerializeField]
  private CompetitionTablesSubScreen.TableType tableType;
  [SerializeField]
  private GameObject helperRow;
  [SerializeField]
  private GameObject noDataRow;
  private Transform parent;
  private LeagueData leagueDataToShow;
  private ChosenLeague chosenLeague;

  public CompetitionTablesSubScreen.TableType TableViewType => this.tableType;

  public void Populate(ChosenLeague chosenLeague)
  {
    this.chosenLeague = chosenLeague;
    this.leagueDataToShow = Game.instance.g_LeagueData[chosenLeague.LeagueDataID];
    bool flag = chosenLeague.LeagueTable.LeagueTableItems.Count > 0;
    this.parent = this.helperRow.transform.parent;
    this.parent.DisableAllChildren();
    this.noDataRow.SetActive(!flag);
    for (int rowIndex = 0; rowIndex < this.chosenLeague.LeagueTable.LeagueTableItems.Count; ++rowIndex)
      this.DrawTableRow(rowIndex);
  }

  private void DrawTableRow(int rowIndex)
  {
    Transform transform = this.parent.Find(rowIndex.ToString());
    if ((Object) transform == (Object) null)
      transform = Object.Instantiate<GameObject>(this.helperRow, this.parent).transform;
    transform.GetComponent<CompetitionTablesRow>().Populate(this.chosenLeague, rowIndex);
    transform.gameObject.SetActive(true);
  }

  public enum TableType
  {
    Normal,
    HomeView,
    AwayView,
    DetailedView,
    AttendanceView,
    FormView,
    QualifiedTeamsView,
  }
}
