// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.CompetitionScreen.Stages.CompetitionGroupStagesScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI.CompetitionScreen.Tables;
using TMPro;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.CompetitionScreen.Stages;

public class CompetitionGroupStagesScreen : CompetitionStagesSubScreen
{
  [SerializeField]
  private GameObject headerRow;
  [SerializeField]
  private GameObject helperRow;
  [SerializeField]
  private GameObject noDataRow;
  private Transform parent;
  private Competition competition;

  public override void Populate(Competition competition)
  {
    this.gameObject.SetActive(true);
    this.competition = competition;
    bool flag = competition.Groups.Count > 0;
    this.parent = this.helperRow.transform.parent;
    this.parent.DisableAllChildren();
    this.noDataRow.SetActive(!flag);
    this.DrawGroupTables();
  }

  private string GetGroupTextLabel(char groupLetter)
  {
    return $"{Translation.GetText("Group").ToUpper()} {groupLetter.ToString().ToUpper()}";
  }

  private void DrawGroupHeader(char groupLetter)
  {
    Transform transform = Object.Instantiate<GameObject>(this.headerRow, this.parent).transform;
    transform.gameObject.SetActive(true);
    transform.Find("Cell3/Text").GetComponent<TextMeshProUGUI>().SetText(this.GetGroupTextLabel(groupLetter));
  }

  private void DrawTableRow(CupGroup group, int rowIndex, int groupIndex, bool internationalMode)
  {
    Transform transform = Object.Instantiate<GameObject>(this.helperRow, this.parent).transform;
    if (internationalMode)
      transform.GetComponent<CompetitionTablesGroupStageRow>().PopulateInternational(group, rowIndex, groupIndex);
    else
      transform.GetComponent<CompetitionTablesGroupStageRow>().Populate(group, rowIndex, groupIndex);
    transform.gameObject.SetActive(true);
  }

  private void DrawGroupTables()
  {
    for (int index = 0; index < this.competition.Groups.Count; ++index)
      this.DrawGroup(this.competition.Groups[index], Helpers.GetCupGroupLetter(index));
  }

  private void DrawGroup(CupGroup group, char groupLetter)
  {
    this.DrawGroupHeader(groupLetter);
    int rowIndex = 0;
    foreach (int groupIndex in group.ClubIndex)
    {
      this.DrawTableRow(group, rowIndex, groupIndex, this.competition.IsInternationalMode);
      ++rowIndex;
    }
  }
}
