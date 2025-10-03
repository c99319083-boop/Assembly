// Decompiled with JetBrains decompiler
// Type: ES2UserType_TeamStatistic
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_TeamStatistic : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    TeamStatistic teamStatistic = (TeamStatistic) obj;
    writer.writer.Write(teamStatistic.TeamID);
    writer.writer.Write(teamStatistic.GamesPlayed);
    writer.writer.Write(teamStatistic.GamesWon);
    writer.writer.Write(teamStatistic.GamesLost);
    writer.writer.Write(teamStatistic.GamesDrawn);
    writer.writer.Write(teamStatistic.GoalsFor);
    writer.writer.Write(teamStatistic.GoalsAgainst);
    writer.writer.Write(teamStatistic.Points);
  }

  public override object Read(ES2Reader reader)
  {
    TeamStatistic c = new TeamStatistic();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    TeamStatistic teamStatistic = (TeamStatistic) c;
    teamStatistic.TeamID = reader.reader.ReadInt16();
    teamStatistic.GamesPlayed = reader.reader.ReadInt16();
    teamStatistic.GamesWon = reader.reader.ReadInt16();
    teamStatistic.GamesLost = reader.reader.ReadInt16();
    teamStatistic.GamesDrawn = reader.reader.ReadInt16();
    teamStatistic.GoalsFor = reader.reader.ReadInt16();
    teamStatistic.GoalsAgainst = reader.reader.ReadInt16();
    teamStatistic.Points = reader.reader.ReadInt16();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_TeamStatistic()
    : base(typeof (TeamStatistic))
  {
  }
}
