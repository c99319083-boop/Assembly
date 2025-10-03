// Decompiled with JetBrains decompiler
// Type: ES2UserType_ScoutSearch
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_ScoutSearch : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    ScoutSearch scoutSearch = (ScoutSearch) obj;
    writer.writer.Write(scoutSearch.searchid);
    writer.writer.Write(scoutSearch.staffid);
    writer.WriteDate(scoutSearch.datestart);
    writer.WriteDate(scoutSearch.dateend);
    writer.writer.Write(scoutSearch.type);
    writer.Write<int>(scoutSearch.id);
    writer.writer.Write(scoutSearch.positions);
    writer.writer.Write(scoutSearch.roleID);
    writer.Write<bool>(scoutSearch.scoutfor);
    writer.Write<AttributeSearch>(scoutSearch.attributes);
    writer.writer.Write(scoutSearch.minAge);
    writer.writer.Write(scoutSearch.maxAge);
    writer.writer.Write(scoutSearch.minValue);
    writer.writer.Write(scoutSearch.maxValue);
    writer.writer.Write(scoutSearch.contractLength);
    writer.writer.Write(scoutSearch.transferStatus);
    writer.writer.Write((int) scoutSearch.league);
    writer.writer.Write((int) scoutSearch.country);
    writer.writer.Write(scoutSearch.club);
    writer.writer.Write((int) scoutSearch.nationality);
    writer.Write<CountryAssociationID>(scoutSearch.countries);
    writer.Write<ScoutSearchPlayer>(scoutSearch.results);
    writer.writer.Write(scoutSearch.viewed);
    writer.writer.Write(scoutSearch.deleted);
    writer.writer.Write((int) scoutSearch.chemistryStatus);
  }

  public override object Read(ES2Reader reader)
  {
    ScoutSearch c = new ScoutSearch();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    ScoutSearch scoutSearch = (ScoutSearch) c;
    scoutSearch.searchid = reader.reader.ReadString();
    scoutSearch.staffid = reader.reader.ReadInt32();
    scoutSearch.datestart = reader.ReadDateTime();
    scoutSearch.dateend = reader.ReadDateTime();
    scoutSearch.type = reader.reader.ReadInt32();
    scoutSearch.id = reader.ReadArray<int>();
    scoutSearch.positions = reader.reader.ReadInt32();
    scoutSearch.roleID = reader.reader.ReadInt32();
    scoutSearch.scoutfor = reader.ReadArray<bool>();
    scoutSearch.attributes = reader.ReadList<AttributeSearch>();
    scoutSearch.minAge = reader.reader.ReadInt32();
    scoutSearch.maxAge = reader.reader.ReadInt32();
    scoutSearch.minValue = reader.reader.ReadInt32();
    scoutSearch.maxValue = reader.reader.ReadInt32();
    scoutSearch.contractLength = reader.reader.ReadInt32();
    scoutSearch.transferStatus = reader.reader.ReadInt32();
    scoutSearch.league = (eLeagueDataId) reader.reader.ReadInt32();
    scoutSearch.country = (CountryAssociationID) reader.reader.ReadInt32();
    scoutSearch.club = reader.reader.ReadInt32();
    scoutSearch.nationality = (CountryAssociationID) reader.reader.ReadInt32();
    scoutSearch.countries = reader.ReadList<CountryAssociationID>();
    scoutSearch.results = reader.ReadList<ScoutSearchPlayer>();
    scoutSearch.viewed = reader.reader.ReadBoolean();
    scoutSearch.deleted = reader.reader.ReadBoolean();
    if (Save.SaveVersion < Save.SaveVersions.ScoutChemistry)
      return;
    scoutSearch.chemistryStatus = (ChemistrySearchStatus) reader.reader.ReadInt32();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_ScoutSearch()
    : base(typeof (ScoutSearch))
  {
  }
}
