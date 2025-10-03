// Decompiled with JetBrains decompiler
// Type: ManagerCreation.ScreenshotCamera
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI.ManagerCreation;
using System.IO;
using UnityEngine;

#nullable disable
namespace ManagerCreation;

public class ScreenshotCamera : MonoBehaviour
{
  public static System.Action OnScreenshotTaken;
  private const int ImageWidthResolution = 256 /*0x0100*/;
  private const int ImageHeightResolution = 256 /*0x0100*/;
  private const int DepthBuffer = 24;
  private Camera screenshotCamera;

  private void Awake() => this.screenshotCamera = this.GetComponent<Camera>();

  private void OnEnable()
  {
    ManagerCreationModal.OnConfirmManager += new System.Action(this.ExecuteScreenshot);
  }

  private void OnDisable()
  {
    ManagerCreationModal.OnConfirmManager -= new System.Action(this.ExecuteScreenshot);
  }

  private void ExecuteScreenshot()
  {
    RenderTexture renderTexture = new RenderTexture(256 /*0x0100*/, 256 /*0x0100*/, 24);
    this.screenshotCamera.targetTexture = renderTexture;
    Texture2D tex = new Texture2D(256 /*0x0100*/, 256 /*0x0100*/, SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGB32) ? TextureFormat.ARGB32 : TextureFormat.BGRA32, false);
    this.screenshotCamera.Render();
    RenderTexture.active = renderTexture;
    tex.ReadPixels(new Rect(0.0f, 0.0f, 256f, 256f), 0, 0);
    this.screenshotCamera.targetTexture = (RenderTexture) null;
    RenderTexture.active = (RenderTexture) null;
    UnityEngine.Object.Destroy((UnityEngine.Object) renderTexture);
    byte[] png = tex.EncodeToPNG();
    File.WriteAllBytes($"{this.GetDirectory()}/{Save.saveUID}.png", png);
    EventManager.Instance.Trigger<OnMangerScreenshotTakenEvent>(new OnMangerScreenshotTakenEvent());
    GameObject gameObject;
    if (global::UI.screens.TryGetValue(208 /*0xD0*/, out gameObject))
      gameObject.GetComponentInChildren<InternationalManagerPanel>().SetManagerImage();
    System.Action onScreenshotTaken = ScreenshotCamera.OnScreenshotTaken;
    if (onScreenshotTaken == null)
      return;
    onScreenshotTaken();
  }

  private string GetDirectory()
  {
    string path = Application.persistentDataPath + "/ManagerCreation";
    if (!Directory.Exists(path))
      Directory.CreateDirectory(path);
    return path;
  }
}
