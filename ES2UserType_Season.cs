// Decompiled with JetBrains decompiler
// Type: ES2UserType_Season
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_Season : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    Season season = (Season) obj;
    writer.writer.Write(season.SeasonID);
    writer.Write<ChosenLeague>(season.Leagues);
    writer.Write<Cup>(season.Cups);
    writer.writer.Write(season.Finished);
    writer.Write<Schedule>(season.Schedule);
    writer.writer.Write(season.CountriesBetweenSeasons.Count);
    foreach (CountryAssociationID countriesBetweenSeason in season.CountriesBetweenSeasons)
      writer.writer.Write((int) countriesBetweenSeason);
    writer.writer.Write(season.CountriesLeaguesComplete.Count);
    foreach (CountryAssociationID countryAssociationId in season.CountriesLeaguesComplete)
      writer.writer.Write((int) countryAssociationId);
    writer.writer.Write(season.seasonIdStringManager.seasonIdIndex.Count);
    foreach (string str in season.seasonIdStringManager.seasonIdIndex)
      writer.writer.Write(str);
  }

  public override object Read(ES2Reader reader)
  {
    Season c = new Season();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    Season season = (Season) c;
    season.SeasonID = reader.reader.ReadString();
    season.Leagues = reader.ReadList<ChosenLeague>();
    season.Cups = reader.ReadList<Cup>();
    season.Finished = reader.reader.ReadBoolean();
    season.Schedule = reader.Read<Schedule>();
    int num1 = reader.reader.ReadInt32();
    season.CountriesBetweenSeasons.Capacity = num1;
    for (int index = 0; index < num1; ++index)
      season.CountriesBetweenSeasons.Add((CountryAssociationID) reader.reader.ReadInt32());
    int num2 = reader.reader.ReadInt32();
    season.CountriesLeaguesComplete.Capacity = num2;
    for (int index = 0; index < num2; ++index)
      season.CountriesLeaguesComplete.Add((CountryAssociationID) reader.reader.ReadInt32());
    int num3 = reader.reader.ReadInt32();
    season.seasonIdStringManager.seasonIdIndex.Capacity = num3;
    for (int index = 0; index < num3; ++index)
      season.seasonIdStringManager.seasonIdIndex.Add(reader.reader.ReadString());
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_Season()
    : base(typeof (Season))
  {
  }
}
