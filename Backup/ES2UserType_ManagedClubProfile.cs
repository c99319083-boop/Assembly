// Decompiled with JetBrains decompiler
// Type: ES2UserType_ManagedClubProfile
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_ManagedClubProfile : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    ManagedClubProfile managedClubProfile = (ManagedClubProfile) obj;
    writer.writer.Write(managedClubProfile.CurrentClubID);
    writer.Write<ClubConfidence>(managedClubProfile.CurrentClubConfidence);
    writer.Write<short, CareerEntry>(managedClubProfile.CareerHistory);
    writer.Write<short, TrophyList>(managedClubProfile.WonTrophies);
    writer.Write<int, CustomFormation>(managedClubProfile.CustomFormations);
    writer.writer.Write((int) managedClubProfile.SeasonObjective);
    writer.Write<ClubObjectivesList>(managedClubProfile.ObjectivesList);
    writer.Write<InvestorObjective>(managedClubProfile.CurInvestorObjective);
    writer.writer.Write(managedClubProfile.RecordSigningAmount);
    writer.writer.Write(managedClubProfile.RecordSigningPlayerId);
    writer.writer.Write(managedClubProfile.RecordSigningReceivedAmount);
    writer.writer.Write(managedClubProfile.RecordSigningReceivedPlayerId);
    writer.writer.Write(managedClubProfile.RecordAttendance);
    writer.writer.Write(managedClubProfile.RecordAttendanceID);
    writer.writer.Write(managedClubProfile.RecordWinOppositionID);
    writer.Write<int>(managedClubProfile.RecordWinScore);
    writer.writer.Write(managedClubProfile.RecordLossOppositionID);
    writer.Write<int>(managedClubProfile.RecordLossScore);
    writer.writer.Write(managedClubProfile.CurrentUnbeatenStreak);
    writer.writer.Write(managedClubProfile.HighestUnbeatenStreak);
    writer.writer.Write(managedClubProfile.CurrentWinStreak);
    writer.writer.Write(managedClubProfile.HighestWinStreak);
    writer.writer.Write(managedClubProfile.GoalsScoredSeason);
    writer.writer.Write(managedClubProfile.GoalsConcededSeason);
    writer.writer.Write(managedClubProfile.CleanSheetsSeason);
    writer.writer.Write(managedClubProfile.AverageAttendanceSeason);
    writer.writer.Write(managedClubProfile.HomeMatchesSeason);
  }

  public override object Read(ES2Reader reader)
  {
    ManagedClubProfile c = new ManagedClubProfile();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    ManagedClubProfile managedClubProfile = (ManagedClubProfile) c;
    managedClubProfile.CurrentClubID = reader.reader.ReadInt16();
    managedClubProfile.CurrentClubConfidence = reader.Read<ClubConfidence>();
    managedClubProfile.CareerHistory = reader.ReadDictionary<short, CareerEntry>();
    managedClubProfile.WonTrophies = reader.ReadDictionary<short, TrophyList>();
    managedClubProfile.CustomFormations = reader.ReadDictionary<int, CustomFormation>();
    managedClubProfile.SeasonObjective = (OverallObjective) reader.reader.ReadInt32();
    managedClubProfile.ObjectivesList = reader.Read<ClubObjectivesList>();
    managedClubProfile.CurInvestorObjective = reader.Read<InvestorObjective>();
    managedClubProfile.RecordSigningAmount = reader.reader.ReadInt32();
    managedClubProfile.RecordSigningPlayerId = reader.reader.ReadInt32();
    managedClubProfile.RecordSigningReceivedAmount = reader.reader.ReadInt32();
    managedClubProfile.RecordSigningReceivedPlayerId = reader.reader.ReadInt32();
    managedClubProfile.RecordAttendance = reader.reader.ReadInt32();
    managedClubProfile.RecordAttendanceID = reader.reader.ReadInt32();
    managedClubProfile.RecordWinOppositionID = reader.reader.ReadInt16();
    managedClubProfile.RecordWinScore = reader.ReadArray<int>();
    managedClubProfile.RecordLossOppositionID = reader.reader.ReadInt16();
    managedClubProfile.RecordLossScore = reader.ReadArray<int>();
    managedClubProfile.CurrentUnbeatenStreak = reader.reader.ReadInt32();
    managedClubProfile.HighestUnbeatenStreak = reader.reader.ReadInt32();
    managedClubProfile.CurrentWinStreak = reader.reader.ReadInt32();
    managedClubProfile.HighestWinStreak = reader.reader.ReadInt32();
    managedClubProfile.GoalsScoredSeason = reader.reader.ReadInt16();
    managedClubProfile.GoalsConcededSeason = reader.reader.ReadInt16();
    managedClubProfile.CleanSheetsSeason = reader.reader.ReadInt16();
    managedClubProfile.AverageAttendanceSeason = reader.reader.ReadInt16();
    managedClubProfile.HomeMatchesSeason = reader.reader.ReadInt16();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_ManagedClubProfile()
    : base(typeof (ManagedClubProfile))
  {
  }
}
