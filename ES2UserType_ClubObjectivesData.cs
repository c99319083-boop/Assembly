// Decompiled with JetBrains decompiler
// Type: ES2UserType_ClubObjectivesData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_ClubObjectivesData : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    ClubObjectivesData data = (ClubObjectivesData) obj;
    ES2Type es2Type = ES2TypeManager.GetES2Type(data.GetType());
    writer.writer.Write(es2Type.hash);
    es2Type.Write((object) data, writer);
  }

  public override object Read(ES2Reader reader)
  {
    return ES2TypeManager.GetES2Type(reader.reader.ReadInt32()).Read(reader);
  }

  public override void Read(ES2Reader reader, object c)
  {
    ES2TypeManager.GetES2Type(reader.reader.ReadInt32()).Read(reader, c);
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_ClubObjectivesData()
    : base(typeof (ClubObjectivesData))
  {
  }
}
