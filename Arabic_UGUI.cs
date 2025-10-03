// Decompiled with JetBrains decompiler
// Type: Arabic_UGUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using EasyAlphabetArabic;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class Arabic_UGUI : MonoBehaviour
{
  private Text textComponent;

  private void Start()
  {
    this.textComponent = this.GetComponent<Text>();
    this.GetComponent<Text>().text = EasyArabicCore.CorrectWithLineWrapping(this.textComponent.text, this.textComponent, 1);
  }
}
