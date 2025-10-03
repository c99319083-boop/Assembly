// Decompiled with JetBrains decompiler
// Type: ES2UserType_PlayerPerformanceItem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_PlayerPerformanceItem : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    PlayerPerformanceItem playerPerformanceItem = (PlayerPerformanceItem) obj;
    writer.writer.Write(playerPerformanceItem.MinutesPlayed);
    writer.writer.Write(playerPerformanceItem.Performance);
    writer.writer.Write(playerPerformanceItem.GoalsScored);
    writer.WriteDate(playerPerformanceItem.Date);
    writer.writer.Write((int) playerPerformanceItem.CompetitionType);
  }

  public override object Read(ES2Reader reader)
  {
    PlayerPerformanceItem c = new PlayerPerformanceItem();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    PlayerPerformanceItem playerPerformanceItem = (PlayerPerformanceItem) c;
    playerPerformanceItem.MinutesPlayed = reader.reader.ReadInt32();
    playerPerformanceItem.Performance = reader.reader.ReadInt32();
    playerPerformanceItem.GoalsScored = reader.reader.ReadInt32();
    playerPerformanceItem.Date = reader.ReadDateTime();
    playerPerformanceItem.CompetitionType = (eCompetitionType) reader.reader.ReadInt32();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_PlayerPerformanceItem()
    : base(typeof (PlayerPerformanceItem))
  {
  }
}
