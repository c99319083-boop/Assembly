// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.TranslatableText
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;

#nullable disable
namespace UnityEngine.UI;

public class TranslatableText : MonoBehaviour
{
  [SerializeField]
  private string translationKey;

  protected void Awake()
  {
    if (!Application.isPlaying || string.IsNullOrEmpty(this.translationKey))
      return;
    this.GetComponent<TextMeshProUGUI>().text = Translation.GetText(this.translationKey);
  }

  public void SetText(string translationKey)
  {
    this.GetComponent<TextMeshProUGUI>().text = Translation.GetText(translationKey);
  }
}
