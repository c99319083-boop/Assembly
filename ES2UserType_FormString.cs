// Decompiled with JetBrains decompiler
// Type: ES2UserType_FormString
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
internal class ES2UserType_FormString : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    FormString formString = (FormString) obj;
    for (int index = 0; index < 6; ++index)
      writer.writer.Write((byte) formString.Form[index]);
  }

  public override object Read(ES2Reader reader)
  {
    FormString c = new FormString();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    FormString formString = (FormString) c;
    for (int index = 0; index < 6; ++index)
      formString.Form[index] = (MatchResult) reader.reader.ReadByte();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_FormString()
    : base(typeof (FormString))
  {
  }
}
