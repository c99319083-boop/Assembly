// Decompiled with JetBrains decompiler
// Type: ES2UserType_LeaguePhase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_LeaguePhase : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    LeaguePhase leaguePhase = (LeaguePhase) obj;
    writer.Write<short>(leaguePhase.Teams);
    writer.Write<DateTime, Turn>(leaguePhase.Turns);
    writer.writer.Write(leaguePhase.TotalFixturesPlayed);
    writer.writer.Write(leaguePhase.TotalFixturesNeededToFinish);
    writer.Write<short, TeamStatistic>(leaguePhase.TeamStatistics);
  }

  public override object Read(ES2Reader reader)
  {
    LeaguePhase c = new LeaguePhase();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    LeaguePhase leaguePhase = (LeaguePhase) c;
    leaguePhase.Teams = reader.ReadList<short>();
    leaguePhase.Turns = reader.ReadDictionary<DateTime, Turn>();
    leaguePhase.TotalFixturesPlayed = reader.reader.ReadInt32();
    leaguePhase.TotalFixturesNeededToFinish = reader.reader.ReadInt32();
    leaguePhase.TeamStatistics = reader.ReadDictionary<short, TeamStatistic>();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_LeaguePhase()
    : base(typeof (LeaguePhase))
  {
  }
}
