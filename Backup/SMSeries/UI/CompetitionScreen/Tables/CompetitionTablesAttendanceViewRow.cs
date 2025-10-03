// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.CompetitionScreen.Tables.CompetitionTablesAttendanceViewRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.CompetitionScreen.Tables;

public class CompetitionTablesAttendanceViewRow : CompetitionTablesRow
{
  [SerializeField]
  private TMP_Text totalAttendanceText;
  [SerializeField]
  private TMP_Text averageAttendanceText;
  [SerializeField]
  private TMP_Text capacityText;
  private const string CapacityStringFormat = "{0:#,###0}";

  public override void Populate(ChosenLeague chosenLeague, int rowIndex)
  {
    base.Populate(chosenLeague, rowIndex);
    LeagueTableItem leagueTableItem = chosenLeague.LeagueTable.HomeItemForClub(this.TeamID);
    this.totalAttendanceText.SetText(string.Format("{0:#,###0}", (object) leagueTableItem.AttendanceTotal));
    this.averageAttendanceText.SetText(string.Format("{0:#,###0}", (object) leagueTableItem.AttendanceAverage));
    this.capacityText.SetText(string.Format("{0:#,###0}", (object) leagueTableItem.Capacity));
  }

  public override void SetPositionColour(int rowIndex)
  {
    this.positionHighlightImage.gameObject.SetActive(false);
  }
}
