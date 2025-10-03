// Decompiled with JetBrains decompiler
// Type: ES2UserType_ManagedInternationalTeamProfile
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_ManagedInternationalTeamProfile : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    ManagedInternationalTeamProfile internationalTeamProfile = (ManagedInternationalTeamProfile) obj;
    writer.Write<short, CareerEntry>(internationalTeamProfile.CareerHistory);
    writer.Write<short, TrophyList>(internationalTeamProfile.WonTrophies);
    writer.writer.Write(internationalTeamProfile.RecordAttendance);
    writer.writer.Write(internationalTeamProfile.RecordAttendanceID);
    writer.Write<int>(internationalTeamProfile.RecordWinScore);
    writer.writer.Write(internationalTeamProfile.RecordWinOppositionID);
    writer.writer.Write(internationalTeamProfile.HighestWinStreak);
    writer.writer.Write(internationalTeamProfile.HighestUnbeatenStreak);
    writer.Write<int>(internationalTeamProfile.RecordLossScore);
    writer.writer.Write(internationalTeamProfile.RecordLossOppositionID);
    writer.writer.Write(internationalTeamProfile.CurrentUnbeatenStreak);
    writer.writer.Write(internationalTeamProfile.CurrentWinStreak);
  }

  public override object Read(ES2Reader reader)
  {
    ManagedInternationalTeamProfile c = new ManagedInternationalTeamProfile();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    ManagedInternationalTeamProfile internationalTeamProfile = (ManagedInternationalTeamProfile) c;
    internationalTeamProfile.CareerHistory = reader.ReadDictionary<short, CareerEntry>();
    internationalTeamProfile.WonTrophies = reader.ReadDictionary<short, TrophyList>();
    internationalTeamProfile.RecordAttendance = reader.reader.ReadInt32();
    internationalTeamProfile.RecordAttendanceID = reader.reader.ReadInt32();
    internationalTeamProfile.RecordWinScore = reader.ReadArray<int>();
    internationalTeamProfile.RecordWinOppositionID = reader.reader.ReadInt16();
    internationalTeamProfile.HighestWinStreak = reader.reader.ReadInt32();
    internationalTeamProfile.HighestUnbeatenStreak = reader.reader.ReadInt32();
    internationalTeamProfile.RecordLossScore = reader.ReadArray<int>();
    internationalTeamProfile.RecordLossOppositionID = reader.reader.ReadInt16();
    internationalTeamProfile.CurrentUnbeatenStreak = reader.reader.ReadInt32();
    internationalTeamProfile.CurrentWinStreak = reader.reader.ReadInt32();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_ManagedInternationalTeamProfile()
    : base(typeof (ManagedInternationalTeamProfile))
  {
  }
}
