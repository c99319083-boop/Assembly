// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.TrophyEventLogRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class TrophyEventLogRec
{
  private string[] trophyEvents = new string[8]
  {
    "WonDomesticCup",
    "WonLeague",
    "Promoted",
    "Relegated",
    "WonPlayOff",
    "LeagueRunnerUp",
    "WonContinentalCup",
    "ContinentalCupRunnerUp"
  };

  public string Season { get; set; }

  public string Event { get; set; }

  public string Club { get; set; }

  public string Assoc { get; set; }

  public string League { get; set; }

  public int CupId { get; set; }

  public void AddItem(
    SQLiteCommand command,
    TrophyEvent trophyEvent,
    string clubName,
    string assocName,
    string leagueName,
    int cupId = 0)
  {
    command.AddRow((object) Game.instance.CurrentDate.ToString("yy-MM-dd"), (object) this.trophyEvents[(int) trophyEvent], (object) clubName, (object) assocName, (object) leagueName, (object) cupId);
  }
}
