// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.CompetitionScreen.Tables.CompetitionTablesFormViewRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.CompetitionScreen.Tables;

public class CompetitionTablesFormViewRow : CompetitionTablesRow
{
  [SerializeField]
  private Transform formImageContainer;
  [SerializeField]
  private TMP_Text formPointsText;

  public override void Populate(ChosenLeague chosenLeague, int rowIndex)
  {
    base.Populate(chosenLeague, rowIndex);
    ChosenLeague chosenLeague1 = ChosenLeague.GetOrCreateChosenLeague(Club.GetLeagueDataId(this.TeamID));
    this.formPointsText.SetText("{0}", (float) chosenLeague1.PointsFromLast6Games(this.TeamID));
    Helpers.DrawForm(this.formImageContainer, chosenLeague1.LastSixFormData(this.TeamID));
  }

  public override void SetPositionColour(int rowIndex)
  {
    this.positionHighlightImage.gameObject.SetActive(false);
  }
}
