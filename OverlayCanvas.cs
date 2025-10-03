// Decompiled with JetBrains decompiler
// Type: OverlayCanvas
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class OverlayCanvas : MonoBehaviour
{
  private void Start()
  {
    this.GetComponent<Canvas>().worldCamera = DontDestroySingleton<SceneController>.Instance.MainCamera;
    global::UI.screens[101] = this.transform.Find("DebugTools").gameObject;
    this.GetComponent<CanvasScaler>().SetCanvasReferenceSize();
  }
}
