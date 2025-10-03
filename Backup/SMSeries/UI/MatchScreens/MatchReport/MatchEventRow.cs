// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.MatchScreens.MatchReport.MatchEventRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.MatchScreens.MatchReport;

public class MatchEventRow : MonoBehaviour
{
  [SerializeField]
  private TMP_Text eventTime;
  [Header("Home")]
  [SerializeField]
  private TMP_Text homePlayerName;
  [SerializeField]
  private Image homeEventImage;
  [Header("Home")]
  [SerializeField]
  private TMP_Text awayPlayerName;
  [SerializeField]
  private Image awayEventImage;

  public float Time { get; private set; }

  public void Populate(PlayerData playerData, bool homeEvent, float time, Sprite sprite)
  {
    this.Time = time;
    if (homeEvent)
    {
      this.homePlayerName.SetText(playerData.ShortName);
      this.awayPlayerName.SetText(string.Empty);
      this.homeEventImage.sprite = sprite;
    }
    else
    {
      this.awayPlayerName.SetText(playerData.ShortName);
      this.homePlayerName.SetText(string.Empty);
      this.awayEventImage.sprite = sprite;
    }
    this.eventTime.text = time.ToString("00");
    this.homeEventImage.enabled = homeEvent;
    this.awayEventImage.enabled = !homeEvent;
  }
}
