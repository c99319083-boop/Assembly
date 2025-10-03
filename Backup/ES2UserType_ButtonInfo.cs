// Decompiled with JetBrains decompiler
// Type: ES2UserType_ButtonInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_ButtonInfo : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    ButtonInfo buttonInfo = (ButtonInfo) obj;
    writer.writer.Write(buttonInfo.TextKey);
    writer.writer.Write((int) buttonInfo.Type);
  }

  public override object Read(ES2Reader reader)
  {
    return (object) new ButtonInfo()
    {
      TextKey = reader.reader.ReadString(),
      Type = (MessageButtonType) reader.reader.ReadInt32()
    };
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_ButtonInfo()
    : base(typeof (ButtonInfo))
  {
  }
}
