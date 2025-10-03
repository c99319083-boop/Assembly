// Decompiled with JetBrains decompiler
// Type: ES2UserType_InternationalTeam
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_InternationalTeam : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    InternationalTeam internationalTeam = (InternationalTeam) obj;
    writer.writer.Write((int) internationalTeam.AssociationID);
    writer.writer.Write(internationalTeam.ShortName);
    writer.writer.Write(internationalTeam.FormationID);
    writer.writer.Write(internationalTeam.ManagerID);
    writer.writer.Write(internationalTeam.HomeColour1);
    writer.writer.Write(internationalTeam.HomeColour2);
    writer.writer.Write(internationalTeam.AwayColour2);
    writer.writer.Write(internationalTeam.AwayColour1);
    writer.writer.Write(internationalTeam.KitID);
    writer.writer.Write(internationalTeam.AwayKitID);
    writer.writer.Write(internationalTeam.StadiumID);
    writer.Write<PhotoFileURL>(internationalTeam.photoFile);
    writer.Write<PlayerSquad>(internationalTeam.Squad);
    writer.writer.Write((int) internationalTeam.CurrentExpectation);
    writer.WriteDate(internationalTeam.SquadSelectionLockedEnd);
    writer.WriteDate(internationalTeam.InternationalDutyEnd);
  }

  public override object Read(ES2Reader reader)
  {
    InternationalTeam c = new InternationalTeam();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    InternationalTeam internationalTeam = (InternationalTeam) c;
    internationalTeam.AssociationID = (CountryAssociationID) reader.reader.ReadInt32();
    internationalTeam.ShortName = reader.reader.ReadString();
    internationalTeam.FormationID = reader.reader.ReadInt32();
    internationalTeam.ManagerID = reader.reader.ReadInt32();
    internationalTeam.HomeColour1 = reader.reader.ReadString();
    internationalTeam.HomeColour2 = reader.reader.ReadString();
    internationalTeam.AwayColour2 = reader.reader.ReadString();
    internationalTeam.AwayColour1 = reader.reader.ReadString();
    internationalTeam.KitID = reader.reader.ReadInt32();
    internationalTeam.AwayKitID = reader.reader.ReadInt32();
    internationalTeam.StadiumID = reader.reader.ReadInt32();
    internationalTeam.photoFile = reader.Read<PhotoFileURL>();
    internationalTeam.Squad = reader.Read<PlayerSquad>();
    internationalTeam.Squad.SquadMode = GameMode.International;
    internationalTeam.CurrentExpectation = (InternationalTeam.CompetitionResult) reader.reader.ReadInt32();
    internationalTeam.SquadSelectionLockedEnd = reader.ReadDateTime();
    internationalTeam.InternationalDutyEnd = reader.ReadDateTime();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_InternationalTeam()
    : base(typeof (InternationalTeam))
  {
  }
}
