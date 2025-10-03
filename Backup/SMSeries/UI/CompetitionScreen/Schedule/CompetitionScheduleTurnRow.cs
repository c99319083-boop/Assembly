// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.CompetitionScreen.Schedule.CompetitionScheduleTurnRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using TMPro;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.CompetitionScreen.Schedule;

public class CompetitionScheduleTurnRow : MonoBehaviour
{
  [SerializeField]
  private TMP_Text dateText;
  [SerializeField]
  private TMP_Text roundNameText;

  public void Populate(Turn turn)
  {
    this.dateText.SetText(TimeDateHelpers.FormatShortDateForVersion(turn.Date).ToUpper());
    this.roundNameText.SetText(turn.RoundName);
    this.gameObject.SetActive(true);
  }

  public void Populate(DateTime date)
  {
    this.dateText.SetText(TimeDateHelpers.FormatShortDateForVersion(date).ToUpper());
    this.roundNameText.SetText(string.Empty);
    this.gameObject.SetActive(true);
  }
}
