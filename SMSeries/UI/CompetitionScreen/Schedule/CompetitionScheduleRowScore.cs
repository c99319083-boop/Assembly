// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.CompetitionScreen.Schedule.CompetitionScheduleRowScore
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.CompetitionScreen.Schedule;

public class CompetitionScheduleRowScore : MonoBehaviour
{
  [SerializeField]
  private TMP_Text homeScoreText;
  [SerializeField]
  private TMP_Text awayScoreText;
  [SerializeField]
  private Button reportButton;

  public void Populate(Fixture fixture)
  {
    this.gameObject.SetActive(fixture.IsPlayed);
    if (!fixture.IsPlayed)
      return;
    this.homeScoreText.SetText("{0}", (float) fixture.homeScore);
    this.awayScoreText.SetText("{0}", (float) fixture.awayScore);
    this.reportButton.onClick.AddListener((UnityAction) (() => ModalController.Instance().ShowMatchReportModal(fixture)));
  }
}
