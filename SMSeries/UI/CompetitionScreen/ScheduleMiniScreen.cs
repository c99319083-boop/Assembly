// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.CompetitionScreen.ScheduleMiniScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI.CompetitionScreen.Schedule;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.CompetitionScreen;

public class ScheduleMiniScreen : MonoBehaviour
{
  [SerializeField]
  private GameObject turnRow;
  [SerializeField]
  private GameObject fixtureRow;

  public void Populate(List<Fixture> fixtures)
  {
    DateTime dateTime = DateTime.MinValue;
    foreach (Fixture fixture in fixtures)
    {
      if (dateTime != fixture.Time.Date)
      {
        dateTime = fixture.Time.Date;
        this.DrawTurnRow(fixture.Time.Date);
      }
      this.DrawScheduleRow(fixture);
    }
    this.turnRow.SetActive(false);
    this.fixtureRow.SetActive(false);
  }

  private void DrawTurnRow(DateTime date)
  {
    UnityEngine.Object.Instantiate<GameObject>(this.turnRow, this.turnRow.transform.parent).transform.GetComponent<CompetitionScheduleTurnRow>().Populate(date);
  }

  private void DrawScheduleRow(Fixture fixture)
  {
    UnityEngine.Object.Instantiate<GameObject>(this.fixtureRow, this.fixtureRow.transform.parent).transform.GetComponent<CompetitionScheduleRow>().Populate(fixture);
  }
}
