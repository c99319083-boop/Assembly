// Decompiled with JetBrains decompiler
// Type: CameraFrameCapture
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
[RequireComponent(typeof (Camera))]
public class CameraFrameCapture : MonoBehaviour
{
  public static CameraFrameCapture AddToCamera(Camera c)
  {
    return (bool) (Object) c.gameObject.GetComponent<CameraFrameCapture>() ? c.gameObject.GetComponent<CameraFrameCapture>() : c.gameObject.AddComponent<CameraFrameCapture>();
  }

  private void Update()
  {
    if (!((Object) ScreenRecorder.Instance.currentCamera != (Object) MatchCameraController.instance.ActiveCamera))
      return;
    CameraFrameCapture.AddToCamera(MatchCameraController.instance.ActiveCamera);
    ScreenRecorder.Instance.currentCamera = MatchCameraController.instance.ActiveCamera;
    Object.Destroy((Object) this);
  }

  private void OnRenderImage(RenderTexture source, RenderTexture destination)
  {
    ScreenRecorder.Instance.OnRenderImage(source, destination);
  }
}
