// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.MatchScreens.MatchReport.GoalEventRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.MatchScreens.MatchReport;

public class GoalEventRow : MonoBehaviour
{
  [SerializeField]
  private TMP_Text playerName;

  public int PlayerId { get; private set; } = -1;

  public void Populate(PlayerData playerData, int time)
  {
    this.PlayerId = playerData.Id;
    this.playerName.SetText(playerData.ShortName + " ({0})", (float) time);
    this.gameObject.SetActive(true);
  }

  public void AppendGoal(int time)
  {
    this.playerName.SetText(this.playerName.text.Replace(")", ""));
    this.playerName.text += $", {time})";
  }
}
