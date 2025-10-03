// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.FacilitiesScreen.ClubZone.ReportPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.FacilitiesScreen.ClubZone;

public class ReportPanel : MonoBehaviour
{
  [SerializeField]
  private TMP_Text value1;
  [SerializeField]
  private TMP_Text value2;
  [SerializeField]
  private ProgressionBar rating;

  public void Populate(string value1, string value2, int rating)
  {
    this.value1.SetText(value1);
    this.value2.SetText(value2);
    this.rating.Populate(0.0f, (float) rating, 10f);
  }

  public void Populate(string value1, int rating)
  {
    this.value1.SetText(value1);
    this.rating.Populate(0.0f, (float) rating, 10f);
  }
}
