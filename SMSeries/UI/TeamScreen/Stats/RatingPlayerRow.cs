// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TeamScreen.Stats.RatingPlayerRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.TeamScreen.Stats;

public class RatingPlayerRow : StatsPlayerRow
{
  [SerializeField]
  private TMP_Text rating;

  public override void Populate(PlayerData playerData, StatContainer stats)
  {
    base.Populate(playerData, stats);
    this.rating.text = stats.GetAveragePerformance().ToString("F2");
  }
}
