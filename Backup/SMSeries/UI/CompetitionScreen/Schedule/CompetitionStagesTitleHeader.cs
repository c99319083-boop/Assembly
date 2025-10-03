// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.CompetitionScreen.Schedule.CompetitionStagesTitleHeader
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.CompetitionScreen.Schedule;

public class CompetitionStagesTitleHeader : MonoBehaviour
{
  [SerializeField]
  private TMP_Text titleText;

  public void Populate(string text)
  {
    this.titleText.SetText(text);
    this.gameObject.SetActive(true);
  }
}
