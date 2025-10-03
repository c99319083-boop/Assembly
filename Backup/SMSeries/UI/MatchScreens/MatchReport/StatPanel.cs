// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.MatchScreens.MatchReport.StatPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.MatchScreens.MatchReport;

public class StatPanel : MonoBehaviour
{
  private const int DefaultMaxValue = 2;
  private const int DefaultTargetValue = 1;
  [SerializeField]
  private TMP_Text homeValue;
  [SerializeField]
  private TMP_Text awayValue;
  [SerializeField]
  private ProgressionBar homeProgressBar;
  [SerializeField]
  private ProgressionBar awayProgressBar;

  public void Populate(byte homeValue, byte awayValue, Color homeColor, Color awayColor)
  {
    int maxValue = (int) homeValue + (int) awayValue;
    this.homeValue.SetText("{0}", (float) homeValue);
    this.homeProgressBar.SetBarColour(homeColor);
    this.awayValue.SetText("{0}", (float) awayValue);
    this.awayProgressBar.SetBarColour(awayColor);
    if (maxValue > 0)
    {
      this.homeProgressBar.Populate(0.0f, (float) homeValue, (float) maxValue);
      this.awayProgressBar.Populate(0.0f, (float) awayValue, (float) maxValue);
    }
    else
    {
      this.homeProgressBar.Populate(0.0f, 1f, 2f);
      this.awayProgressBar.Populate(0.0f, 1f, 2f);
    }
  }

  public void PopulateInstant(float homeValue, float awayValue)
  {
    this.homeValue.SetText("{0}", homeValue);
    this.awayValue.SetText("{0}", awayValue);
    this.homeProgressBar.PopulateInstant(homeValue, homeValue + awayValue);
    this.awayProgressBar.PopulateInstant(awayValue, homeValue + awayValue);
  }
}
