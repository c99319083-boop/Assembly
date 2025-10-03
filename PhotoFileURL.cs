// Decompiled with JetBrains decompiler
// Type: PhotoFileURL
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
internal class PhotoFileURL
{
  public string FileName { get; set; }

  public int UrlId { get; set; }

  public string PhotoFileName
  {
    get
    {
      return (UnityEngine.Object) Game.instance != (UnityEngine.Object) null && this.UrlId >= 0 ? Game.instance.photoFileManager.Url(this.UrlId) + this.FileName : "";
    }
    set
    {
      if ((UnityEngine.Object) Game.instance != (UnityEngine.Object) null && !string.IsNullOrEmpty(value))
      {
        Uri uri = new Uri(value);
        this.FileName = uri.Segments[uri.Segments.Length - 1];
        this.UrlId = Game.instance.photoFileManager.Add(value.Substring(0, value.Length - this.FileName.Length));
      }
      else
      {
        this.FileName = "";
        this.UrlId = -1;
      }
    }
  }
}
