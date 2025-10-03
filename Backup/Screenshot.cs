// Decompiled with JetBrains decompiler
// Type: Screenshot
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
public class Screenshot : MonoBehaviour
{
  public void Update()
  {
    if (!Input.GetKey(KeyCode.S))
      return;
    ScreenCapture.CaptureScreenshot($"{Application.persistentDataPath}/screenshot_time_{DateTime.UtcNow.ToString("HH_mm_ss")}.png");
  }
}
