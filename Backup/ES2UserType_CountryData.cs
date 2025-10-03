// Decompiled with JetBrains decompiler
// Type: ES2UserType_CountryData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_CountryData : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    CountryData countryData = (CountryData) obj;
    writer.writer.Write((int) countryData.ID);
    writer.writer.Write(countryData.Code);
    writer.writer.Write(countryData.Name);
    writer.writer.Write(countryData.Nationality);
    writer.writer.Write((int) countryData.ContinentId);
    writer.writer.Write(countryData.Economy);
    writer.writer.Write(countryData.Latitude);
    writer.writer.Write(countryData.Longitude);
    writer.writer.Write(countryData.Popular);
    writer.writer.Write(countryData.FlagID);
    writer.writer.Write(countryData.HomeColour1);
  }

  public override object Read(ES2Reader reader)
  {
    CountryData c = new CountryData();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    CountryData countryData = (CountryData) c;
    countryData.ID = (CountryAssociationID) reader.reader.ReadInt32();
    countryData.Code = reader.reader.ReadString();
    countryData.Name = reader.reader.ReadString();
    countryData.Nationality = reader.reader.ReadString();
    countryData.ContinentId = (Continent) reader.reader.ReadInt32();
    countryData.Economy = reader.reader.ReadInt32();
    countryData.Latitude = reader.reader.ReadSingle();
    countryData.Longitude = reader.reader.ReadSingle();
    countryData.Popular = reader.reader.ReadBoolean();
    countryData.FlagID = reader.reader.ReadInt32();
    countryData.HomeColour1 = reader.reader.ReadString();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_CountryData()
    : base(typeof (CountryData))
  {
  }
}
