// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TeamScreen.Tactics.InstructionsScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.TeamScreen.Tactics;

public abstract class InstructionsScreen : MonoBehaviour
{
  [Header("Pitch")]
  [SerializeField]
  private FormationGrid formationGrid;

  protected void PopulatePitch()
  {
    this.PopulateFormation();
    this.SetPlayerColour(Helpers.HexToColour(Game.CurrentUserClubData.HomeColour1));
  }

  private void PopulateFormation()
  {
    int formationid = (int) TacticsController.GetInstance().GetTacticsReference().inst.formationid;
    this.formationGrid.Populate(FormationData.Formations[formationid]);
  }

  private void SetPlayerColour(Color color)
  {
    List<Transform> players = this.formationGrid.Players;
    players[0].GetComponent<Image>().color = FixtureKitHelper.GetHomeKeeperColor(color, color);
    for (int index = 1; index < players.Count; ++index)
      players[index].GetComponent<Image>().color = color;
  }
}
