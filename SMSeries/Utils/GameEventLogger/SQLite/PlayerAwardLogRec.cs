// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.PlayerAwardLogRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class PlayerAwardLogRec
{
  public string date { get; set; }

  public string SeasonId { get; set; }

  public int AwardType { get; set; }

  public string Association { get; set; }

  public int Month { get; set; }

  public int CompetitionType { get; set; }

  public int CompetitionId { get; set; }

  public int PlayerId { get; set; }

  public string PlayerName { get; set; }

  public int PlayerAge { get; set; }

  public short ClubId { get; set; }

  public string ClubName { get; set; }

  public int Games { get; set; }

  public float AverageRating { get; set; }

  public short Goals { get; set; }

  public short CleanSheets { get; set; }

  public void AddItem(SQLiteCommand command)
  {
    command.AddRow((object) this.date, (object) this.SeasonId, (object) this.AwardType, (object) this.Association, (object) this.Month, (object) this.CompetitionType, (object) this.CompetitionId, (object) this.PlayerId, (object) this.PlayerName, (object) this.PlayerAge, (object) this.ClubId, (object) this.ClubName, (object) this.Games, (object) this.AverageRating, (object) this.Goals, (object) this.CleanSheets);
  }
}
