// Decompiled with JetBrains decompiler
// Type: ES2UserType_ClubTransferAI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_ClubTransferAI : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    SquadAnalysis squadAnalysis = ((ClubTransferAI) obj).SquadAnalysis;
    writer.writer.Write(squadAnalysis.FormationID);
    writer.writer.Write(squadAnalysis.PositionCountDiff.Count);
    for (int index = 0; index < squadAnalysis.PositionCountDiff.Count; ++index)
      writer.writer.Write(squadAnalysis.PositionCountDiff[index]);
    writer.writer.Write((int) squadAnalysis.LowRatedFirstTeamPositions);
    writer.writer.Write((int) squadAnalysis.RequiredSquadPositions);
    SquadStats currentStats = squadAnalysis.CurrentStats;
    writer.writer.Write(currentStats.FirstTeamTotalRating);
    writer.writer.Write(currentStats.FirstTeamTotalAge);
    writer.writer.Write(currentStats.FirstTeamNumPlayers);
    writer.writer.Write(currentStats.SquadTotalRating);
    writer.writer.Write(currentStats.SquadTotalAge);
    writer.writer.Write(currentStats.SquadNumPlayers);
    TargetStats targetStats = squadAnalysis.TargetStats;
    writer.writer.Write(targetStats.AverageFirstTeamRating);
    writer.writer.Write(targetStats.AverageFirstTeamAge);
    writer.writer.Write(targetStats.AverageSquadRating);
    writer.writer.Write(targetStats.AverageSquadAge);
  }

  public override object Read(ES2Reader reader)
  {
    ClubTransferAI c = new ClubTransferAI();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    SquadAnalysis squadAnalysis = ((ClubTransferAI) c).SquadAnalysis;
    squadAnalysis.FormationID = reader.reader.ReadInt32();
    int num = reader.reader.ReadInt32();
    for (int index = 0; index < num; ++index)
      squadAnalysis.PositionCountDiff.Add(reader.reader.ReadInt32());
    squadAnalysis.LowRatedFirstTeamPositions = (PlayerPosition) reader.reader.ReadInt32();
    squadAnalysis.RequiredSquadPositions = (PlayerPosition) reader.reader.ReadInt32();
    SquadStats currentStats = squadAnalysis.CurrentStats;
    currentStats.FirstTeamTotalRating = reader.reader.ReadSingle();
    currentStats.FirstTeamTotalAge = reader.reader.ReadSingle();
    currentStats.FirstTeamNumPlayers = reader.reader.ReadInt32();
    currentStats.SquadTotalRating = reader.reader.ReadSingle();
    currentStats.SquadTotalAge = reader.reader.ReadSingle();
    currentStats.SquadNumPlayers = reader.reader.ReadInt32();
    TargetStats targetStats = squadAnalysis.TargetStats;
    targetStats.AverageFirstTeamRating = reader.reader.ReadSingle();
    targetStats.AverageFirstTeamAge = reader.reader.ReadSingle();
    targetStats.AverageSquadRating = reader.reader.ReadSingle();
    targetStats.AverageSquadAge = reader.reader.ReadSingle();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_ClubTransferAI()
    : base(typeof (ClubTransferAI))
  {
  }
}
