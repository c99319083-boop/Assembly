// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.RenderTextureCamera
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace SMSeries.UI;

[RequireComponent(typeof (Camera))]
public class RenderTextureCamera : MonoBehaviour
{
  public Action<string, RenderTexture> OnCreateRenderTexture;
  [SerializeField]
  private string renderTextureId;
  [SerializeField]
  [Range(32f, 2048f)]
  private int renderWidth = 960;
  [SerializeField]
  [Range(32f, 2048f)]
  private int renderHeight = 540;
  private Camera renderCamera;

  public void Populate()
  {
    this.renderCamera = this.GetComponent<Camera>();
    RenderTexture renderTexture = this.CreateRenderTexture(this.renderTextureId, this.renderWidth, this.renderHeight);
    this.renderCamera.targetTexture = renderTexture;
    Action<string, RenderTexture> createRenderTexture = this.OnCreateRenderTexture;
    if (createRenderTexture == null)
      return;
    createRenderTexture(this.renderTextureId, renderTexture);
  }

  private void OnDestroy()
  {
    UnityEngine.Object.Destroy((UnityEngine.Object) this.renderCamera.targetTexture);
    this.renderCamera.targetTexture = (RenderTexture) null;
  }

  private RenderTexture CreateRenderTexture(string textureId, int width, int height)
  {
    RenderTextureFormat format = SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGB32) ? RenderTextureFormat.ARGB32 : RenderTextureFormat.BGRA32;
    RenderTexture renderTexture = new RenderTexture(width, height, 16 /*0x10*/, format);
    renderTexture.Create();
    renderTexture.name = textureId;
    return renderTexture;
  }
}
