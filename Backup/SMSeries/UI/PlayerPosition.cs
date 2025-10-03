// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.PlayerPosition
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class PlayerPosition : MonoBehaviour
{
  [SerializeField]
  private TMP_Text text;
  [SerializeField]
  private Image image;

  public void Populate(int position)
  {
    this.text.text = Helpers.GetPlayerPositionString(position);
    this.image.color = Helpers.GetPositionColour(position);
  }
}
