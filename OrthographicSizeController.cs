// Decompiled with JetBrains decompiler
// Type: OrthographicSizeController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class OrthographicSizeController : MonoBehaviour
{
  private int screenWidth;
  private int screenHeight;
  private Camera gameCamera;

  private void Awake()
  {
    this.gameCamera = this.GetComponent<Camera>();
    this.SetOrthographicSize();
  }

  private void Start() => UI.GetInstance().SetupUI();

  private void Update()
  {
    if (this.screenHeight == Screen.height && this.screenWidth == Screen.width)
      return;
    this.SetOrthographicSize();
  }

  private void SetOrthographicSize()
  {
    this.screenWidth = Screen.width;
    this.screenHeight = Screen.height;
    this.gameCamera.orthographicSize = (float) (20.0 / (double) this.screenWidth * (double) this.screenHeight / 2.0);
  }
}
