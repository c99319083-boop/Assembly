// Decompiled with JetBrains decompiler
// Type: MatchdayStatsBar
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class MatchdayStatsBar : MonoBehaviour
{
  [SerializeField]
  private Text HomeText;
  [SerializeField]
  private Text AwayText;
  [SerializeField]
  private Text StatName;
  [SerializeField]
  private RectTransform HomeBar;
  [SerializeField]
  private RectTransform AwayBar;
  [SerializeField]
  private RectTransform StatBar;
  [SerializeField]
  private bool IsPercentage = true;
  [SerializeField]
  private Image HomeBarImage;
  [SerializeField]
  private Image AwayBarImage;
  private float homeValue;
  private float awayValue;

  private void Start() => this.UpdateBars();

  private float StatContainerWidth => this.StatBar.rect.width;

  private float HomeValue
  {
    get => this.homeValue;
    set => this.homeValue = value;
  }

  private float AwayValue
  {
    get => this.awayValue;
    set => this.awayValue = value;
  }

  private float Total
  {
    get
    {
      return (double) this.HomeValue + (double) this.AwayValue == 0.0 ? 2f : this.HomeValue + this.AwayValue;
    }
  }

  private Vector2 HomeBarSize
  {
    get
    {
      return (double) this.homeValue == 0.0 && (double) this.awayValue == 0.0 ? new Vector2((float) ((double) this.StatContainerWidth * 0.5 - 5.0), this.HomeBar.sizeDelta.y) : new Vector2((float) ((double) this.StatContainerWidth * ((double) this.HomeValue / (double) this.Total) - 5.0), this.HomeBar.sizeDelta.y);
    }
  }

  private Vector2 AwayBarSize
  {
    get
    {
      return (double) this.homeValue == 0.0 && (double) this.awayValue == 0.0 ? new Vector2((float) ((double) this.StatContainerWidth * 0.5 - 5.0), this.HomeBar.sizeDelta.y) : new Vector2((float) ((double) this.StatContainerWidth * ((double) this.AwayValue / (double) this.Total) - 5.0), this.AwayBar.sizeDelta.y);
    }
  }

  private void UpdateBars()
  {
    this.HomeBar.sizeDelta = this.HomeBarSize;
    this.AwayBar.sizeDelta = this.AwayBarSize;
    this.HomeText.text = this.GetHomeValue();
    this.AwayText.text = this.GetAwayValue();
  }

  public void SetPecentage(bool isPerc) => this.IsPercentage = isPerc;

  public string GetHomeValue()
  {
    return this.IsPercentage ? ((float) ((double) this.homeValue / (double) this.Total * 100.0)).ToString("0") + "%" : this.homeValue.ToString("0");
  }

  public string GetAwayValue()
  {
    return this.IsPercentage ? ((float) ((double) this.awayValue / (double) this.Total * 100.0)).ToString("0") + "%" : this.awayValue.ToString("0");
  }

  public void IncHomeValue(float val)
  {
    this.HomeValue += val;
    this.UpdateBars();
  }

  public void IncAwayValue(float val)
  {
    this.AwayValue += val;
    this.UpdateBars();
  }

  public void SetName(string name) => this.StatName.text = name;

  public string GetName() => this.StatName.text;

  public void SetVisuals(Color HomeTeamColour, Color AwayTeamColour)
  {
    this.SetHomeColour(HomeTeamColour);
    this.SetAwayColour(AwayTeamColour);
    this.UpdateBars();
  }

  public void SetHomeColour(Color c)
  {
    if (!((Object) this.HomeBarImage != (Object) null))
      return;
    this.HomeBarImage.color = c;
  }

  public Color GetHomeColour() => this.HomeBarImage.color;

  public void SetAwayColour(Color c)
  {
    if (!((Object) this.HomeBarImage != (Object) null))
      return;
    this.AwayBarImage.color = c;
  }

  public Color GetAwayColour() => this.AwayBarImage.color;
}
