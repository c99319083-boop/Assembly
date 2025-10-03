// Decompiled with JetBrains decompiler
// Type: ES2UserType_PlayerHiddenAttributes
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_PlayerHiddenAttributes : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    PlayerHiddenAttributes hiddenAttributes = (PlayerHiddenAttributes) obj;
    writer.writer.Write(hiddenAttributes.AmbitionValue);
    writer.writer.Write(hiddenAttributes._loyaltyValue);
    writer.writer.Write(hiddenAttributes.HandlingPressureValue);
  }

  public override object Read(ES2Reader reader)
  {
    PlayerHiddenAttributes c = new PlayerHiddenAttributes();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    PlayerHiddenAttributes hiddenAttributes = (PlayerHiddenAttributes) c;
    hiddenAttributes.AmbitionValue = reader.reader.ReadByte();
    hiddenAttributes._loyaltyValue = reader.reader.ReadByte();
    hiddenAttributes.HandlingPressureValue = reader.reader.ReadByte();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_PlayerHiddenAttributes()
    : base(typeof (PlayerHiddenAttributes))
  {
  }
}
