// Decompiled with JetBrains decompiler
// Type: StadiumBuildTimes
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class StadiumBuildTimes
{
  public int cornerDays { get; set; }

  public int goalDays { get; set; }

  public int standDays { get; set; }

  public StadiumBuildTimes(StadiumBuildTimesRec stadiumBuildTimesRec)
  {
    this.cornerDays = stadiumBuildTimesRec.cornerDays;
    this.goalDays = stadiumBuildTimesRec.goalDays;
    this.standDays = stadiumBuildTimesRec.standDays;
  }
}
