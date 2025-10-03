// Decompiled with JetBrains decompiler
// Type: ES2UserType_FirstFixtureDetails
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_FirstFixtureDetails : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    FirstFixtureDetails firstFixtureDetails = (FirstFixtureDetails) obj;
    writer.WriteDate(firstFixtureDetails.Date);
    writer.writer.Write(firstFixtureDetails.Opponent);
    writer.writer.Write(firstFixtureDetails.Venue);
    writer.writer.Write((int) firstFixtureDetails.CompetitionID);
    writer.writer.Write((int) firstFixtureDetails.CompetitionType);
  }

  public override object Read(ES2Reader reader)
  {
    FirstFixtureDetails c = new FirstFixtureDetails();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    FirstFixtureDetails firstFixtureDetails = (FirstFixtureDetails) c;
    firstFixtureDetails.Date = reader.ReadDateTime();
    firstFixtureDetails.Opponent = reader.reader.ReadInt16();
    firstFixtureDetails.Venue = reader.reader.ReadString();
    firstFixtureDetails.CompetitionID = (CompetitionID) reader.reader.ReadInt32();
    firstFixtureDetails.CompetitionType = (eCompetitionType) reader.reader.ReadInt32();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_FirstFixtureDetails()
    : base(typeof (FirstFixtureDetails))
  {
  }
}
