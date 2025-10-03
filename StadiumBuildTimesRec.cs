// Decompiled with JetBrains decompiler
// Type: StadiumBuildTimesRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable disable
public class StadiumBuildTimesRec
{
  [PrimaryKey]
  [AutoIncrement]
  public int Id { get; set; }

  public short level { get; set; }

  public int cornerDays { get; set; }

  public int goalDays { get; set; }

  public int standDays { get; set; }

  public void Add(short Level, StadiumBuildTimes stadiumBuildTimes)
  {
    this.level = Level;
    this.cornerDays = stadiumBuildTimes.cornerDays;
    this.goalDays = stadiumBuildTimes.goalDays;
    this.standDays = stadiumBuildTimes.standDays;
  }
}
