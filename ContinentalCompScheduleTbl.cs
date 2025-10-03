// Decompiled with JetBrains decompiler
// Type: ContinentalCompScheduleTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

#nullable disable
public class ContinentalCompScheduleTbl(SQLiteConnection connection) : DataServiceTbl(connection)
{
  private ContinentalCompScheduleRec continentalCompScheduleRec = new ContinentalCompScheduleRec();

  public IEnumerable<ContinentalCompScheduleRec> GetCompetitionScheduleData(
    CompetitionID competitionID)
  {
    return (IEnumerable<ContinentalCompScheduleRec>) this.dbConnection.Table<ContinentalCompScheduleRec>().Where((Expression<Func<ContinentalCompScheduleRec, bool>>) (continentalCompScheduleRec => (int) continentalCompScheduleRec.compId == (int) competitionID)).ToList<ContinentalCompScheduleRec>();
  }

  public List<RoundData> GetSchedule(CompetitionID competitionID, DateTime startDate)
  {
    List<RoundData> schedule = new List<RoundData>();
    foreach (ContinentalCompScheduleRec continentalCompScheduleRec in this.GetCompetitionScheduleData(competitionID))
    {
      RoundData roundData = new RoundData();
      roundData.CompetitionType = eCompetitionType.Continental;
      roundData.CompetitionID = competitionID;
      roundData.RoundName = continentalCompScheduleRec.roundName;
      List<DateTime> dateTimeList = continentalCompScheduleRec.BuildWeekList();
      roundData.Dates = new List<DateTime>();
      foreach (DateTime date in dateTimeList)
        roundData.Dates.Add(Schedule.GetFutureYearDate(date, startDate));
      schedule.Add(roundData);
    }
    return schedule;
  }

  public List<DateTime> GetCompetitionDates(CompetitionID competitionId)
  {
    List<ContinentalCompScheduleRec> list = this.dbConnection.Table<ContinentalCompScheduleRec>().Where((Expression<Func<ContinentalCompScheduleRec, bool>>) (continentalCompScheduleRec => (int) continentalCompScheduleRec.compId == (int) competitionId)).ToList<ContinentalCompScheduleRec>();
    List<DateTime> competitionDates = new List<DateTime>();
    foreach (ContinentalCompScheduleRec continentalCompScheduleRec in (IEnumerable<ContinentalCompScheduleRec>) list)
      competitionDates.AddRange((IEnumerable<DateTime>) continentalCompScheduleRec.BuildWeekList());
    return competitionDates;
  }
}
