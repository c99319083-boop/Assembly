// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.RenderTextureImage
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

[RequireComponent(typeof (RawImage))]
public class RenderTextureImage : MonoBehaviour
{
  [SerializeField]
  private string renderTextureId;

  public string RenderTextureId => this.renderTextureId;

  public void SetTextureId(string textureId) => this.renderTextureId = textureId;

  public void Populate(string textureId, RenderTexture renderTexture)
  {
    if (!(this.renderTextureId == textureId))
      return;
    this.GetComponent<RawImage>().texture = (Texture) renderTexture;
  }
}
