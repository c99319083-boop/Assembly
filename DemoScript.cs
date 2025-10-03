// Decompiled with JetBrains decompiler
// Type: DemoScript
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class DemoScript : MonoBehaviour
{
  [SerializeField]
  private GameObject _newWindow;
  [SerializeField]
  private Window _window1;
  [SerializeField]
  private Window _window2;
  [SerializeField]
  private Window _window3;

  public void ToggleWindow1()
  {
    if (this._window1.gameObject.activeSelf)
      this._window1.CloseWindow();
    else
      this._window1.OpenWindow();
  }

  public void ToggleWindow2()
  {
    if (this._window2.gameObject.activeSelf)
      this._window2.CloseWindow();
    else
      this._window2.OpenWindow();
  }

  public void ToggleWindow3()
  {
    if (this._window3.gameObject.activeSelf)
      this._window3.CloseWindow();
    else
      this._window3.OpenWindow();
  }

  public void ToggleNewWindow()
  {
    Object.Instantiate<GameObject>(this._newWindow).transform.SetParent(this._window1.transform.parent, false);
  }
}
