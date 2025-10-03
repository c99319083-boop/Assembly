// Decompiled with JetBrains decompiler
// Type: ES2UserType_Association
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_Association : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    Association association = (Association) obj;
    writer.writer.Write((int) association.ID);
    writer.Write<int, int>(association.MatchBan);
  }

  public override object Read(ES2Reader reader)
  {
    Association c = new Association();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    Association association = (Association) c;
    association.ID = (CountryAssociationID) reader.reader.ReadInt32();
    association.MatchBan = reader.ReadDictionary<int, int>();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_Association()
    : base(typeof (Association))
  {
  }
}
