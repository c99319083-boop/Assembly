// Decompiled with JetBrains decompiler
// Type: ES2UserType_LeagueData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_LeagueData : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    LeagueData leagueData = (LeagueData) obj;
    writer.writer.Write((short) leagueData.Id);
    writer.writer.Write(leagueData.Name);
    writer.writer.Write(leagueData.PhotoFilename != null ? leagueData.PhotoFilename : "");
    writer.writer.Write(leagueData.BaseImgURLType);
    writer.Write<CountryAssociationID>(leagueData.AssociationID);
    writer.writer.Write(leagueData.Division);
    writer.writer.Write(leagueData.NumPromoted);
    writer.writer.Write(leagueData.NumRelegated);
    writer.writer.Write(leagueData.NumRounds);
    writer.writer.Write(leagueData.NumClubs);
    writer.writer.Write(leagueData.SeasonOneStart);
    writer.writer.Write(leagueData.SeasonOneEnd);
    writer.Write<short>(leagueData.ClubIdList);
    writer.Write<short, short>(leagueData.Honours);
    writer.writer.Write(leagueData.NumPlayoffPromoted);
    writer.writer.Write(leagueData.NumPlayoffRelegated);
    writer.writer.Write(leagueData.OrigAverageRating);
  }

  public override object Read(ES2Reader reader)
  {
    LeagueData c = new LeagueData();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    LeagueData leagueData = (LeagueData) c;
    leagueData.Id = (eLeagueDataId) reader.reader.ReadInt16();
    leagueData.Name = reader.reader.ReadString();
    leagueData.PhotoFilename = reader.reader.ReadString();
    leagueData.BaseImgURLType = reader.reader.ReadInt16();
    leagueData.AssociationID = (CountryAssociationID) reader.reader.ReadInt32();
    leagueData.Division = reader.reader.ReadByte();
    leagueData.NumPromoted = reader.reader.ReadByte();
    leagueData.NumRelegated = reader.reader.ReadByte();
    leagueData.NumRounds = reader.reader.ReadByte();
    leagueData.NumClubs = reader.reader.ReadByte();
    leagueData.SeasonOneStart = reader.reader.ReadByte();
    leagueData.SeasonOneEnd = reader.reader.ReadByte();
    leagueData.ClubIdList = reader.ReadList<short>();
    leagueData.Honours = reader.ReadDictionary<short, short>();
    leagueData.NumPlayoffPromoted = reader.reader.ReadByte();
    leagueData.NumPlayoffRelegated = reader.reader.ReadByte();
    leagueData.OrigAverageRating = reader.reader.ReadByte();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_LeagueData()
    : base(typeof (LeagueData))
  {
  }
}
