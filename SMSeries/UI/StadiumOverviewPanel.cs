// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.StadiumOverviewPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;

#nullable disable
namespace SMSeries.UI;

public class StadiumOverviewPanel : MonoBehaviour
{
  [SerializeField]
  private TMP_Text stadiumName;
  [SerializeField]
  private TMP_Text capacity;
  [SerializeField]
  private TMP_Text fanbase;

  public void Populate(StadiumData stadiumData, int fanbaseSize = -1)
  {
    this.stadiumName.SetText(stadiumData.Name);
    this.capacity.SetText(Util.NumberFormatter((float) stadiumData.Size));
    this.fanbase.SetText(fanbaseSize > 0 ? Util.NumberFormatter((float) fanbaseSize) : "-");
  }
}
