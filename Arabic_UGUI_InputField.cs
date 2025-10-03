// Decompiled with JetBrains decompiler
// Type: Arabic_UGUI_InputField
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using EasyAlphabetArabic;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class Arabic_UGUI_InputField : MonoBehaviour
{
  private string text = "";

  public void CopyText() => this.text = this.GetComponent<InputField>().text;

  public void CorrectText()
  {
    this.GetComponent<InputField>().text = EasyArabicCore.CorrectString(this.text, 1);
  }
}
