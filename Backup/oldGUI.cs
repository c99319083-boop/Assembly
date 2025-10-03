// Decompiled with JetBrains decompiler
// Type: oldGUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using EasyAlphabetArabic;
using UnityEngine;

#nullable disable
public class oldGUI : MonoBehaviour
{
  public string textFieldString;

  private void OnGUI()
  {
    GUI.Box(new Rect(10f, 10f, 100f, 90f), EasyArabicCore.CorrectString("القائمة الرئيسية"));
    GUI.Button(new Rect(20f, 40f, 80f, 20f), EasyArabicCore.CorrectString("ابدأ"));
    GUI.Button(new Rect(20f, 70f, 80f, 20f), EasyArabicCore.CorrectString("الخروج"));
    GUI.TextField(new Rect(150f, 10f, 180f, 70f), EasyArabicCore.CorrectString(this.textFieldString));
  }
}
