// Decompiled with JetBrains decompiler
// Type: ES2UserType_PlayerCareerStats
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class ES2UserType_PlayerCareerStats : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    PlayerCareerStats playerCareerStats = (PlayerCareerStats) obj;
    writer.writer.Write(playerCareerStats.RecentMatchRatings.list.Count);
    foreach (int num in (Queue<int>) playerCareerStats.RecentMatchRatings.list)
      writer.writer.Write(num);
    writer.writer.Write(playerCareerStats.SeasonStats.AllStats.Count);
    foreach (StatContainer allStat in playerCareerStats.SeasonStats.AllStats)
      writer.Write<StatContainer>(allStat);
    writer.writer.Write(playerCareerStats.LatestMonthStats.AllStats.Count);
    foreach (StatContainer allStat in playerCareerStats.LatestMonthStats.AllStats)
      writer.Write<StatContainer>(allStat);
  }

  public override object Read(ES2Reader reader)
  {
    PlayerCareerStats c = new PlayerCareerStats();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    PlayerCareerStats playerCareerStats = (PlayerCareerStats) c;
    int num1 = reader.reader.ReadInt32();
    for (int index = 0; index < num1; ++index)
      playerCareerStats.RecentMatchRatings.list.Enqueue(reader.reader.ReadInt32());
    int num2 = reader.reader.ReadInt32();
    playerCareerStats.SeasonStats.AllStats.Capacity = num2;
    for (int index = 0; index < num2; ++index)
      playerCareerStats.SeasonStats.AllStats.Add(reader.Read<StatContainer>());
    int num3 = reader.reader.ReadInt32();
    playerCareerStats.LatestMonthStats.AllStats.Capacity = num3;
    for (int index = 0; index < num3; ++index)
      playerCareerStats.LatestMonthStats.AllStats.Add(reader.Read<StatContainer>());
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_PlayerCareerStats()
    : base(typeof (PlayerCareerStats))
  {
  }
}
