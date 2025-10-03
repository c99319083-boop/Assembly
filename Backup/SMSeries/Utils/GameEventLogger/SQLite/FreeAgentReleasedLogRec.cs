// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.FreeAgentReleasedLogRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class FreeAgentReleasedLogRec
{
  public string SeasonId { get; set; }

  public string Date { get; set; }

  public string Association { get; set; }

  public string Competition { get; set; }

  public int LeagueId { get; set; }

  public int TransferTier { get; set; }

  public int ClubId { get; set; }

  public string ClubName { get; set; }

  public int PlayerId { get; set; }

  public string PlayerName { get; set; }

  public string DateOfBirth { get; set; }

  public int Age { get; set; }

  public int Position { get; set; }

  public int Skill { get; set; }

  public int Potential { get; set; }

  public int Concerns { get; set; }

  public bool IsConcerned { get; set; }

  public int Value { get; set; }
}
