// Decompiled with JetBrains decompiler
// Type: StatsDisplayModalController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class StatsDisplayModalController : MonoBehaviour
{
  private const int RowsRequired = 30;
  public static StatsDisplayModalController Instance;
  private Transform container;
  public Dictionary<int, StatContainer> PlayerStats = new Dictionary<int, StatContainer>();
  public StatsViews StatType;

  private void Awake()
  {
    if ((Object) StatsDisplayModalController.Instance == (Object) null)
      StatsDisplayModalController.Instance = this;
    this.container = this.transform.Find("ModalContentWhite/StatsTable/ScrollView/StatsPanel/OptionsPanel");
  }

  public void InitModal()
  {
    this.DrawTitle();
    Helpers.PopulateStatsView(this.container, this.PlayerStats, this.StatType, 30);
  }

  public void DrawTitle()
  {
    Transform transform = this.transform.Find("TopPanel/Text");
    switch (this.StatType)
    {
      case StatsViews.Goals:
        transform.GetComponent<Text>().text = Translation.GetText("goals").ToUpper();
        break;
      case StatsViews.AvgPerform:
        transform.GetComponent<Text>().text = Translation.GetText("top-players").ToUpper();
        break;
      case StatsViews.Assists:
        transform.GetComponent<Text>().text = Translation.GetText("assists").ToUpper();
        break;
      case StatsViews.MoM:
        transform.GetComponent<Text>().text = Translation.GetText("playerinfo-manofmatch").ToUpper();
        break;
      case StatsViews.Yellows:
        transform.GetComponent<Text>().text = Translation.GetText("yellow-cards").ToUpper();
        break;
      case StatsViews.Reds:
        transform.GetComponent<Text>().text = Translation.GetText("red-cards").ToUpper();
        break;
    }
  }
}
