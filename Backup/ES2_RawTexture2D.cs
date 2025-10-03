// Decompiled with JetBrains decompiler
// Type: ES2_RawTexture2D
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
public sealed class ES2_RawTexture2D : ES2Type
{
  public ES2_RawTexture2D()
    : base(typeof (Texture2D))
  {
    this.key = (byte) 17;
  }

  public override void Write(object data, ES2Writer writer)
  {
    Texture2D texture2D = (Texture2D) data;
    writer.writer.Write((byte) 6);
    byte[] rawTextureData = texture2D.GetRawTextureData();
    writer.writer.Write(rawTextureData.Length);
    writer.writer.Write(rawTextureData);
    writer.writer.Write((int) texture2D.filterMode);
    writer.writer.Write(texture2D.anisoLevel);
    writer.writer.Write((int) texture2D.wrapMode);
    writer.writer.Write(texture2D.mipMapBias);
  }

  public override object Read(ES2Reader reader)
  {
    Texture2D c = new Texture2D(0, 0);
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object obj)
  {
    Texture2D texture2D = (Texture2D) obj;
    int num = (int) reader.reader.ReadByte();
    for (int index = 0; index < num; ++index)
    {
      switch (index)
      {
        case 0:
          texture2D.LoadRawTextureData(reader.reader.ReadBytes(reader.reader.ReadInt32()));
          texture2D.Apply();
          break;
        case 1:
          texture2D.filterMode = (FilterMode) reader.reader.ReadInt32();
          break;
        case 2:
          texture2D.anisoLevel = reader.reader.ReadInt32();
          break;
        case 3:
          texture2D.wrapMode = (TextureWrapMode) reader.reader.ReadInt32();
          break;
        case 4:
          texture2D.mipMapBias = reader.reader.ReadSingle();
          break;
        default:
          return;
      }
    }
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();
}
