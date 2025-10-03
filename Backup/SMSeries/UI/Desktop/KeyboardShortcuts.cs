// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Desktop.KeyboardShortcuts
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace SMSeries.UI.Desktop;

public class KeyboardShortcuts : MonoBehaviour
{
  private void Update()
  {
    if (ModalController.Instance().IsModalDisplayed)
      return;
    if (Input.GetKeyDown(KeyCode.Alpha1))
      global::UI.GetInstance().ChangeScreen(4);
    else if (Input.GetKeyDown(KeyCode.Alpha2))
      global::UI.GetInstance().ChangeScreen(9);
    else if (Input.GetKeyDown(KeyCode.Alpha3))
      global::UI.GetInstance().ChangeScreen(14);
    else if (Input.GetKeyDown(KeyCode.Alpha4))
      global::UI.GetInstance().ChangeScreen(45);
    else if (Input.GetKeyDown(KeyCode.Alpha5))
      global::UI.GetInstance().ChangeScreen(95);
    else if (Input.GetKeyDown(KeyCode.Alpha6))
      global::UI.GetInstance().ChangeScreen(15);
    else if (Input.GetKeyDown(KeyCode.Alpha7))
    {
      global::UI.GetInstance().ChangeScreen(77);
    }
    else
    {
      if (!Input.GetKeyDown(KeyCode.Alpha8))
        return;
      global::UI.GetInstance().ChangeScreen(214);
    }
  }
}
