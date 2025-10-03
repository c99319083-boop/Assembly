// Decompiled with JetBrains decompiler
// Type: BitmapEncoder
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.IO;

#nullable disable
internal class BitmapEncoder
{
  public static void WriteBitmap(Stream stream, int width, int height, byte[] imageData)
  {
    using (BinaryWriter binaryWriter = new BinaryWriter(stream))
    {
      binaryWriter.Write((ushort) 19778);
      binaryWriter.Write((uint) (54 + width * height * 4));
      binaryWriter.Write((ushort) 0);
      binaryWriter.Write((ushort) 0);
      binaryWriter.Write(54U);
      binaryWriter.Write(40U);
      binaryWriter.Write(width);
      binaryWriter.Write(height);
      binaryWriter.Write((ushort) 1);
      binaryWriter.Write((ushort) 32 /*0x20*/);
      binaryWriter.Write(0U);
      binaryWriter.Write((uint) (width * height * 4));
      binaryWriter.Write(0);
      binaryWriter.Write(0);
      binaryWriter.Write(0U);
      binaryWriter.Write(0U);
      for (int index = 0; index < imageData.Length; index += 3)
      {
        binaryWriter.Write(imageData[index + 2]);
        binaryWriter.Write(imageData[index + 1]);
        binaryWriter.Write(imageData[index]);
        binaryWriter.Write(byte.MaxValue);
      }
    }
  }
}
