// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.PlayerRespawnEmergencyForClubLogRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Diagnostics;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class PlayerRespawnEmergencyForClubLogRec
{
  public string Date { get; set; }

  public string AssociationName { get; set; }

  public int ClubId { get; set; }

  public string ClubName { get; set; }

  public int Squad { get; set; }

  public string LeagueName { get; set; }

  public int PlayerId { get; set; }

  public string PlayerName { get; set; }

  public string Nationality { get; set; }

  public string DateOfBirth { get; set; }

  public int Age { get; set; }

  public int Position { get; set; }

  public int Skill { get; set; }

  public int Potential { get; set; }

  public int Reason { get; set; }

  [Conditional("LOG_PLAYER_RESPAWN")]
  internal void SetClubInformation()
  {
    int clubId = this.ClubId;
  }
}
