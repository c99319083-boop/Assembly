// Decompiled with JetBrains decompiler
// Type: BackgroundCanvas
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class BackgroundCanvas : MonoBehaviour
{
  [SerializeField]
  private GameObject mobileBackground;
  [SerializeField]
  private GameObject desktopBackground;

  public GameObject BackgroundImage => this.desktopBackground;

  private void Start()
  {
    this.GetComponent<CanvasScaler>().SetCanvasReferenceSize();
    this.mobileBackground.SetActive(false);
    this.desktopBackground.SetActive(true);
  }
}
