// Decompiled with JetBrains decompiler
// Type: ES2UserType_MessageFixture
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_MessageFixture : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    FixtureMessage fixtureMessage = (FixtureMessage) obj;
    writer.WriteDate(fixtureMessage.Date);
    writer.writer.Write(fixtureMessage.homeClubId);
    writer.writer.Write(fixtureMessage.awayClubId);
    writer.writer.Write((int) fixtureMessage.competitiontype);
    writer.writer.Write((int) fixtureMessage.competitionid);
    writer.writer.Write((int) fixtureMessage.countryid);
    writer.writer.Write(fixtureMessage.stadiumid);
    writer.writer.Write(fixtureMessage.homeScore);
    writer.writer.Write(fixtureMessage.awayScore);
    writer.writer.Write(fixtureMessage.homePenalties);
    writer.writer.Write(fixtureMessage.awayPenalties);
  }

  public override object Read(ES2Reader reader)
  {
    FixtureMessage c = new FixtureMessage();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    FixtureMessage fixtureMessage = (FixtureMessage) c;
    fixtureMessage.Date = reader.ReadDateTime();
    fixtureMessage.homeClubId = reader.reader.ReadInt16();
    fixtureMessage.awayClubId = reader.reader.ReadInt16();
    fixtureMessage.competitiontype = (eCompetitionType) reader.reader.ReadInt32();
    fixtureMessage.competitionid = (CompetitionID) reader.reader.ReadInt32();
    fixtureMessage.countryid = (CountryAssociationID) reader.reader.ReadInt32();
    fixtureMessage.stadiumid = reader.reader.ReadInt32();
    fixtureMessage.homeScore = reader.reader.ReadByte();
    fixtureMessage.awayScore = reader.reader.ReadByte();
    fixtureMessage.homePenalties = reader.reader.ReadInt16();
    fixtureMessage.awayPenalties = reader.reader.ReadInt16();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_MessageFixture()
    : base(typeof (FixtureMessage))
  {
  }
}
