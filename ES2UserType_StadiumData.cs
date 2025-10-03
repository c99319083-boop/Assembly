// Decompiled with JetBrains decompiler
// Type: ES2UserType_StadiumData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_StadiumData : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    StadiumData stadiumData = (StadiumData) obj;
    writer.writer.Write(stadiumData.Name);
    writer.writer.Write(stadiumData.Size);
    writer.writer.Write((int) stadiumData.CountryDataID);
    writer.writer.Write(stadiumData.StadiumDataID);
  }

  public override object Read(ES2Reader reader)
  {
    StadiumData c = new StadiumData();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    StadiumData stadiumData = (StadiumData) c;
    stadiumData.Name = reader.reader.ReadString();
    stadiumData.Size = reader.reader.ReadInt32();
    stadiumData.CountryDataID = (CountryAssociationID) reader.reader.ReadInt32();
    stadiumData.StadiumDataID = reader.reader.ReadInt32();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_StadiumData()
    : base(typeof (StadiumData))
  {
  }
}
