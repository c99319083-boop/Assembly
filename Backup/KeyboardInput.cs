// Decompiled with JetBrains decompiler
// Type: KeyboardInput
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
public class KeyboardInput : MonoBehaviour
{
  public Action<KeyCode> OnKeyPressed;

  private void Update()
  {
    if (Input.GetKeyDown(KeyCode.Alpha0) || Input.GetKeyDown(KeyCode.Keypad0))
    {
      Action<KeyCode> onKeyPressed = this.OnKeyPressed;
      if (onKeyPressed == null)
        return;
      onKeyPressed(KeyCode.Alpha0);
    }
    else if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Keypad1))
    {
      Action<KeyCode> onKeyPressed = this.OnKeyPressed;
      if (onKeyPressed == null)
        return;
      onKeyPressed(KeyCode.Alpha1);
    }
    else if (Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Keypad2))
    {
      Action<KeyCode> onKeyPressed = this.OnKeyPressed;
      if (onKeyPressed == null)
        return;
      onKeyPressed(KeyCode.Alpha2);
    }
    else if (Input.GetKeyDown(KeyCode.Alpha3) || Input.GetKeyDown(KeyCode.Keypad3))
    {
      Action<KeyCode> onKeyPressed = this.OnKeyPressed;
      if (onKeyPressed == null)
        return;
      onKeyPressed(KeyCode.Alpha3);
    }
    else if (Input.GetKeyDown(KeyCode.Alpha4) || Input.GetKeyDown(KeyCode.Keypad4))
    {
      Action<KeyCode> onKeyPressed = this.OnKeyPressed;
      if (onKeyPressed == null)
        return;
      onKeyPressed(KeyCode.Alpha4);
    }
    else if (Input.GetKeyDown(KeyCode.Alpha5) || Input.GetKeyDown(KeyCode.Keypad5))
    {
      Action<KeyCode> onKeyPressed = this.OnKeyPressed;
      if (onKeyPressed == null)
        return;
      onKeyPressed(KeyCode.Alpha5);
    }
    else if (Input.GetKeyDown(KeyCode.Alpha6) || Input.GetKeyDown(KeyCode.Keypad6))
    {
      Action<KeyCode> onKeyPressed = this.OnKeyPressed;
      if (onKeyPressed == null)
        return;
      onKeyPressed(KeyCode.Alpha6);
    }
    else if (Input.GetKeyDown(KeyCode.Alpha7) || Input.GetKeyDown(KeyCode.Keypad7))
    {
      Action<KeyCode> onKeyPressed = this.OnKeyPressed;
      if (onKeyPressed == null)
        return;
      onKeyPressed(KeyCode.Alpha7);
    }
    else if (Input.GetKeyDown(KeyCode.Alpha8) || Input.GetKeyDown(KeyCode.Keypad8))
    {
      Action<KeyCode> onKeyPressed = this.OnKeyPressed;
      if (onKeyPressed == null)
        return;
      onKeyPressed(KeyCode.Alpha8);
    }
    else if (Input.GetKeyDown(KeyCode.Alpha9) || Input.GetKeyDown(KeyCode.Keypad9))
    {
      Action<KeyCode> onKeyPressed = this.OnKeyPressed;
      if (onKeyPressed == null)
        return;
      onKeyPressed(KeyCode.Alpha9);
    }
    else if (Input.GetKeyDown(KeyCode.Backspace))
    {
      Action<KeyCode> onKeyPressed = this.OnKeyPressed;
      if (onKeyPressed == null)
        return;
      onKeyPressed(KeyCode.Backspace);
    }
    else
    {
      if (!Input.GetKeyDown(KeyCode.Delete))
        return;
      Action<KeyCode> onKeyPressed = this.OnKeyPressed;
      if (onKeyPressed == null)
        return;
      onKeyPressed(KeyCode.Delete);
    }
  }
}
