// Decompiled with JetBrains decompiler
// Type: RemoteTexture
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

#nullable disable
public static class RemoteTexture
{
  public static async Task<Texture2D> GetRemoteTexture(string url)
  {
    Texture2D content;
    using (UnityWebRequest webRequest = UnityWebRequestTexture.GetTexture(url))
    {
      UnityWebRequestAsyncOperation asyncOp = webRequest.SendWebRequest();
      while (!asyncOp.isDone)
        await Task.Delay(33);
      content = webRequest.result == UnityWebRequest.Result.Success ? DownloadHandlerTexture.GetContent(webRequest) : (Texture2D) null;
    }
    return content;
  }

  public static async Task CreateSpriteFromFilePath(string filePath, Image image, string imageName)
  {
    if (string.IsNullOrEmpty(filePath))
      return;
    Texture2D remoteTexture = await RemoteTexture.GetRemoteTexture(filePath);
    if (!((Object) remoteTexture != (Object) null))
      return;
    remoteTexture.name = imageName;
    image.sprite = RemoteTexture.CreateSprite(remoteTexture);
  }

  public static async Task<Sprite> CreateSpriteFromFilePath(string filePath, string imageName)
  {
    if (!string.IsNullOrEmpty(filePath))
    {
      Texture2D remoteTexture = await RemoteTexture.GetRemoteTexture(filePath);
      if ((Object) remoteTexture != (Object) null)
      {
        remoteTexture.name = imageName;
        remoteTexture.Apply(true, true);
        return RemoteTexture.CreateSprite(remoteTexture);
      }
    }
    CrashReportLogging.Log("Unable to create Sprite from file path. File Path: " + filePath);
    return (Sprite) null;
  }

  public static Sprite CreateSprite(Texture2D texture2D)
  {
    return Sprite.Create(texture2D, new Rect(0.0f, 0.0f, (float) texture2D.width, (float) texture2D.height), new Vector2(0.5f, 0.5f), 100f);
  }
}
