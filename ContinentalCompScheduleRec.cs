// Decompiled with JetBrains decompiler
// Type: ContinentalCompScheduleRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System;
using System.Collections.Generic;

#nullable disable
public class ContinentalCompScheduleRec
{
  private const int NoWeek = -2;

  [PrimaryKey]
  [AutoIncrement]
  public int Id { get; set; }

  public CompetitionID compId { get; set; }

  public string compStage { get; set; }

  public int numTeams { get; set; }

  public int groupSize { get; set; }

  public int legs { get; set; }

  public string weekNum1 { get; set; }

  public string weekNum2 { get; set; }

  public string weekNum3 { get; set; }

  public string weekNum4 { get; set; }

  public string weekNum5 { get; set; }

  public string weekNum6 { get; set; }

  public string roundName { get; set; }

  public int numNewTeams { get; set; }

  public List<DateTime> BuildWeekList()
  {
    List<DateTime> dateTimeList = new List<DateTime>();
    if (this.weekNum1 != null)
      dateTimeList.Add(DateTime.Parse(this.weekNum1));
    if (this.weekNum2 != null)
      dateTimeList.Add(DateTime.Parse(this.weekNum2));
    if (this.weekNum3 != null)
      dateTimeList.Add(DateTime.Parse(this.weekNum3));
    if (this.weekNum4 != null)
      dateTimeList.Add(DateTime.Parse(this.weekNum4));
    if (this.weekNum5 != null)
      dateTimeList.Add(DateTime.Parse(this.weekNum5));
    if (this.weekNum6 != null)
      dateTimeList.Add(DateTime.Parse(this.weekNum6));
    return dateTimeList;
  }
}
