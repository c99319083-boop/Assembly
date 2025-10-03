// Decompiled with JetBrains decompiler
// Type: ES2UserType_Fixture
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_Fixture : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    Fixture fixture = (Fixture) obj;
    writer.WriteDate(fixture.Time);
    writer.writer.Write(fixture.dateoffset);
    writer.writer.Write(fixture.FixtureDbRecordId);
    writer.writer.Write(fixture.isPlayed);
    writer.writer.Write((int) fixture.countryid);
    writer.writer.Write((int) fixture.competitiontype);
    writer.writer.Write((int) fixture.CompetitionID);
    writer.writer.Write(fixture.MatchType);
    writer.writer.Write(fixture.finalCompetitionFixture);
    for (int index = 0; index < 2; ++index)
    {
      writer.writer.Write(fixture.TeamIDs[index]);
      writer.writer.Write(fixture.leg1Score[index]);
      writer.writer.Write(fixture.score[index]);
      writer.writer.Write(fixture.penalty[index]);
    }
    writer.writer.Write(fixture.stadiumid);
    writer.writer.Write(fixture.attendance);
    writer.writer.Write(fixture.manofmatch);
    writer.writer.Write(fixture.InternationalFixturePlayedAndProcessed);
    writer.writer.Write(fixture.Group);
    writer.writer.Write(fixture.StageName);
  }

  public override object Read(ES2Reader reader)
  {
    Fixture c = new Fixture();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    Fixture fixture = (Fixture) c;
    fixture.Time = reader.ReadDateTime();
    fixture.dateoffset = reader.reader.ReadInt32();
    fixture.FixtureDbRecordId = reader.reader.ReadInt32();
    fixture.isPlayed = reader.reader.ReadBoolean();
    fixture.countryid = (CountryAssociationID) reader.reader.ReadInt32();
    fixture.competitiontype = (eCompetitionType) reader.reader.ReadInt32();
    fixture.CompetitionID = (CompetitionID) reader.reader.ReadInt32();
    fixture.MatchType = reader.reader.ReadInt32();
    fixture.finalCompetitionFixture = reader.reader.ReadBoolean();
    for (int index = 0; index < 2; ++index)
    {
      fixture.TeamIDs[index] = reader.reader.ReadInt16();
      fixture.leg1Score[index] = reader.reader.ReadSByte();
      fixture.score[index] = reader.reader.ReadByte();
      fixture.penalty[index] = reader.reader.ReadSByte();
    }
    fixture.stadiumid = reader.reader.ReadInt32();
    fixture.attendance = reader.reader.ReadInt32();
    fixture.manofmatch = reader.reader.ReadInt32();
    fixture.InternationalFixturePlayedAndProcessed = reader.reader.ReadBoolean();
    fixture.Group = reader.reader.ReadInt32();
    fixture.StageName = reader.reader.ReadString();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_Fixture()
    : base(typeof (Fixture))
  {
  }
}
