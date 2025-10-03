// Decompiled with JetBrains decompiler
// Type: CupScheduleTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

#nullable disable
public class CupScheduleTbl(SQLiteConnection connection) : DataServiceTbl(connection)
{
  private CupScheduleRec cupScheduleRec = new CupScheduleRec();

  public IEnumerable<CupScheduleRec> ReadForCup(int CupDataID)
  {
    return (IEnumerable<CupScheduleRec>) this.dbConnection.Table<CupScheduleRec>().Where((Expression<Func<CupScheduleRec, bool>>) (x => (int) x.cupdataid == CupDataID)).ToList<CupScheduleRec>();
  }

  public string GetTranslatedRoundName(string untranslated)
  {
    int result;
    return int.TryParse(untranslated, out result) ? $"{Helpers.GetOrdinalString(result).FirstLetterToUpperCaseOrConvertNullToEmptyString()} {Translation.GetText("cup-round")}" : Translation.GetText(untranslated);
  }

  public List<RoundData> GetSchedule(int cupDataID, DateTime startDate)
  {
    List<RoundData> schedule = new List<RoundData>();
    IEnumerable<CupScheduleRec> cupScheduleRecs = this.ReadForCup(cupDataID);
    int num = 0;
    foreach (CupScheduleRec cupScheduleRec in cupScheduleRecs)
    {
      RoundData roundData = new RoundData();
      roundData.CompetitionType = eCompetitionType.Cup;
      roundData.CompetitionID = (CompetitionID) cupDataID;
      roundData.RoundName = this.GetTranslatedRoundName(cupScheduleRec.roundname);
      roundData.TurnIndex = num;
      roundData.Dates = new List<DateTime>();
      if (cupScheduleRec.weeknum != null)
      {
        DateTime futureYearDate = Schedule.GetFutureYearDate(DateTime.Parse(cupScheduleRec.weeknum), startDate);
        roundData.Dates.Add(futureYearDate);
        ++num;
      }
      if (cupScheduleRec.weeknum2 != null)
      {
        DateTime futureYearDate = Schedule.GetFutureYearDate(DateTime.Parse(cupScheduleRec.weeknum2), startDate);
        roundData.Dates.Add(futureYearDate);
        ++num;
      }
      schedule.Add(roundData);
    }
    return schedule;
  }

  public IEnumerable<CupScheduleRec> GetItems()
  {
    return (IEnumerable<CupScheduleRec>) this.dbConnection.Table<CupScheduleRec>();
  }
}
