// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.CompetitionSqlLogging
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System.Diagnostics;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class CompetitionSqlLogging
{
  public TrophyEventLogTbl TrophyEventLogTbl { get; set; }

  public InternationalTrophyEventLogTbl InternationalTrophyEventLogTbl { get; set; }

  internal CupDrawLogTbl CupDrawLogTbl { get; set; }

  [Conditional("LOG_COMPETITION")]
  internal void Open(SQLiteConnection dbConnection)
  {
    this.TrophyEventLogTbl = new TrophyEventLogTbl(dbConnection);
    this.InternationalTrophyEventLogTbl = new InternationalTrophyEventLogTbl(dbConnection);
    this.CupDrawLogTbl = new CupDrawLogTbl(dbConnection);
  }
}
