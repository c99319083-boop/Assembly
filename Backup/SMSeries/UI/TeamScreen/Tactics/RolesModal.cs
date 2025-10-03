// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TeamScreen.Tactics.RolesModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace SMSeries.UI.TeamScreen.Tactics;

public class RolesModal : MonoBehaviour
{
  [SerializeField]
  private GameObject helperRow;

  private void OnEnable() => this.Populate();

  private void CleanupCheck()
  {
    if (this.helperRow.transform.parent.childCount <= 1)
      return;
    for (int index = 1; index < this.helperRow.transform.parent.childCount; ++index)
      Object.Destroy((Object) this.helperRow.transform.parent.GetChild(index).gameObject);
  }

  private void Populate()
  {
    int[] numArray = (int[]) null;
    if (!TacticsController.IsMatchTactics)
    {
      TacticsScreen.Instance.UpdateTacticsScreen();
      TacticsScreen.Instance.RefreshTacticsVisuals();
    }
    else
    {
      this.CleanupCheck();
      numArray = !TacticsController.Instance.MatchLineUpChanged() ? TacticsController.Instance.GetTacticsReference().lineUp : TacticsController.Instance.GetTacticsReference().lineUp;
    }
    if (!TacticsController.IsMatchTactics)
    {
      for (int lineupIndex = 0; lineupIndex < TacticsController.GetInstance().TacticsPlayers.Count && lineupIndex < 11; ++lineupIndex)
      {
        int index = !TacticsController.IsMatchTactics ? lineupIndex : numArray[lineupIndex];
        TacticsPlayer tacticsPlayer = TacticsController.GetInstance().TacticsPlayers[index];
        Object.Instantiate<GameObject>(this.helperRow, this.helperRow.transform.parent).GetComponent<PlayerRolesRow>().Populate(tacticsPlayer, lineupIndex);
      }
    }
    else
    {
      for (int index1 = 0; index1 < TacticsController.GetInstance().TacticsPlayers.Count; ++index1)
      {
        int index2 = numArray[index1];
        TacticsPlayer tacticsPlayer = TacticsController.GetInstance().TacticsPlayers[index2];
        string name = Game.playerData(tacticsPlayer.PlayerID).Name;
        if (tacticsPlayer.TacticsArea == TacticsController.TacticsUsage.LINEUP)
        {
          GameObject gameObject = Object.Instantiate<GameObject>(this.helperRow, this.helperRow.transform.parent);
          gameObject.GetComponent<PlayerRolesRow>().Populate(tacticsPlayer, tacticsPlayer.LineupIndex);
          gameObject.SetActive(true);
        }
      }
    }
    this.helperRow.SetActive(false);
  }
}
