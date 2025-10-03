// Decompiled with JetBrains decompiler
// Type: SMSeries.CreateClub.UI.BadgeScreenshot
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.IO;
using UnityEngine;

#nullable disable
namespace SMSeries.CreateClub.UI;

public class BadgeScreenshot : MonoBehaviour
{
  private const int ImageWidthResolution = 512 /*0x0200*/;
  private const int ImageHeightResolution = 512 /*0x0200*/;
  public static Action<Sprite> OnBadgeScreenshot;
  [SerializeField]
  private RenderTexture renderTexture;

  private void OnEnable() => CustomiseBadgeModal.OnConfirmBadge += new System.Action(this.Screenshot);

  private void OnDisable() => CustomiseBadgeModal.OnConfirmBadge -= new System.Action(this.Screenshot);

  private void Screenshot()
  {
    Texture2D renderResult = this.GetRenderResult(this.renderTexture);
    this.SaveImageToFile(renderResult);
    Sprite sprite = Sprite.Create(renderResult, new Rect(0.0f, 0.0f, (float) renderResult.width, (float) renderResult.height), Vector2.zero);
    sprite.name = "CaCBadgeTemp";
    Action<Sprite> onBadgeScreenshot = BadgeScreenshot.OnBadgeScreenshot;
    if (onBadgeScreenshot != null)
      onBadgeScreenshot(sprite);
    ModalController.Instance().CloseModal();
  }

  private Texture2D GetRenderResult(RenderTexture renderTexture)
  {
    Texture2D renderResult = new Texture2D(512 /*0x0200*/, 512 /*0x0200*/, SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGB32) ? TextureFormat.ARGB32 : TextureFormat.BGRA32, false, true);
    RenderTexture.active = renderTexture;
    renderResult.ReadPixels(new Rect(0.0f, 0.0f, (float) renderTexture.width, (float) renderTexture.height), 0, 0);
    renderResult.Apply();
    return renderResult;
  }

  private void SaveImageToFile(Texture2D renderResult)
  {
    byte[] png = renderResult.EncodeToPNG();
    File.WriteAllBytes(BadgeScreenshot.GetCaCBadgesDirectory() + "/CaC_TEMP.png", png);
  }

  public static string GetCaCBadgesDirectory()
  {
    string path = Application.persistentDataPath + "/CaCBadges";
    if (!Directory.Exists(path))
      Directory.CreateDirectory(path);
    return path;
  }
}
