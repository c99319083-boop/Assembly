// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.CompetitionScreen.Schedule.CompetitionStagesRoundInfoRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using TMPro;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.CompetitionScreen.Schedule;

public class CompetitionStagesRoundInfoRow : MonoBehaviour
{
  [SerializeField]
  private TMP_Text roundText;
  [SerializeField]
  private TMP_Text dateRangeText;

  public void Populate(ContinentalRound round, DateTime competitionStartDate)
  {
    DateTime futureYearDate1 = global::Schedule.GetFutureYearDate(round.FixtureWeekNums[0], competitionStartDate);
    DateTime futureYearDate2 = global::Schedule.GetFutureYearDate(round.FixtureWeekNums[round.FixtureWeekNums.Count - 1], competitionStartDate);
    string sourceText = futureYearDate1 == futureYearDate2 ? futureYearDate1.ToString("M") : $"{futureYearDate1.ToString("M")} - {futureYearDate2.ToString("M")}";
    this.roundText.SetText(Translation.GetText(round.RoundName));
    this.dateRangeText.SetText(sourceText);
    this.gameObject.SetActive(true);
  }

  public void Populate(Turn turn)
  {
    string sourceText = turn.Date.ToString("M");
    this.roundText.SetText(turn.RoundName);
    this.dateRangeText.SetText(sourceText);
    this.gameObject.SetActive(true);
  }
}
