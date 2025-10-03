// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.NotificationCountIcon
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;

#nullable disable
namespace SMSeries.UI;

public class NotificationCountIcon : MonoBehaviour
{
  [SerializeField]
  private CanvasGroup canvasGroup;
  [SerializeField]
  private TMP_Text countText;

  public void Populate(int count)
  {
    this.canvasGroup.alpha = count > 0 ? 1f : 0.0f;
    this.countText.SetText("{0}", (float) count);
  }

  public void Populate(string text)
  {
    this.canvasGroup.alpha = 1f;
    this.countText.SetText(text);
  }

  public void Disable() => this.canvasGroup.alpha = 0.0f;
}
