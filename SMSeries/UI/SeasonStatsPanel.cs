// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.SeasonStatsPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;

#nullable disable
namespace SMSeries.UI;

public class SeasonStatsPanel : MonoBehaviour
{
  [SerializeField]
  private TMP_Text leaguePosition;
  [SerializeField]
  private TMP_Text matchesPlayed;
  [SerializeField]
  private TMP_Text matchesWon;
  [SerializeField]
  private TMP_Text goalsScored;
  [SerializeField]
  private TMP_Text goalsConceded;
  [SerializeField]
  private TMP_Text cleanSheets;
  [SerializeField]
  private TMP_Text averageAttendance;
  [SerializeField]
  private TMP_Text trophiesWon;

  public void Populate(EndOfSeasonData data)
  {
    this.leaguePosition.SetText("{0}", (float) data.LeaguePosition);
    this.matchesPlayed.SetText("{0}", (float) data.GamesPlayed);
    this.matchesWon.SetText("{0}", (float) data.GamesWon);
    this.goalsScored.SetText("{0}", (float) data.GoalsScored);
    this.goalsConceded.SetText("{0}", (float) data.GoalsConceded);
    this.cleanSheets.SetText("{0}", (float) data.CleanSheets);
    this.averageAttendance.SetText("{0}", (float) data.AverageAttendance);
    this.trophiesWon.SetText("{0}", (float) data.TrophyCount);
  }
}
