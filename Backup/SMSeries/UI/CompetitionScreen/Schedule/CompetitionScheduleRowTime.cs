// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.CompetitionScreen.Schedule.CompetitionScheduleRowTime
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using TMPro;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.CompetitionScreen.Schedule;

public class CompetitionScheduleRowTime : MonoBehaviour
{
  [SerializeField]
  private TMP_Text timeText;

  public void Populate(Fixture fixture)
  {
    this.gameObject.SetActive(!fixture.IsPlayed);
    if (fixture.IsPlayed)
      return;
    DateTime time = fixture.Time;
    string sourceText;
    if (time.Hour != 0)
    {
      time = fixture.Time;
      sourceText = time.ToString("HH:mm");
    }
    else
      sourceText = "-";
    this.timeText.SetText(sourceText);
  }
}
