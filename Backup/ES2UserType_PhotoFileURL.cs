// Decompiled with JetBrains decompiler
// Type: ES2UserType_PhotoFileURL
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_PhotoFileURL : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    PhotoFileURL photoFileUrl = (PhotoFileURL) obj;
    if (string.IsNullOrEmpty(photoFileUrl.FileName))
      photoFileUrl.FileName = "";
    writer.writer.Write(photoFileUrl.FileName);
    writer.writer.Write(photoFileUrl.UrlId);
  }

  public override object Read(ES2Reader reader)
  {
    return (object) new PhotoFileURL()
    {
      FileName = reader.reader.ReadString(),
      UrlId = reader.reader.ReadInt32()
    };
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_PhotoFileURL()
    : base(typeof (PhotoFileURL))
  {
  }
}
