// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.PlayerRespawnedLogRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class PlayerRespawnedLogRec
{
  [PrimaryKey]
  [AutoIncrement]
  public int Id { get; set; }

  public string Date { get; set; }

  public int PlayerId { get; set; }

  public string PlayerName { get; set; }

  public string Nationality { get; set; }

  public string DateOfBirth { get; set; }

  public int Age { get; set; }

  public int Position { get; set; }

  public int Skill { get; set; }

  public int Potential { get; set; }

  public string ClubName { get; set; }

  public string Reason { get; set; }

  public int OrigPlayerId { get; set; }

  public string OrigPlayerName { get; set; }

  public string OrigNationality { get; set; }

  public string OrigClubName { get; set; }

  public string OrigDateOfBirth { get; set; }

  public int OrigAge { get; set; }

  public int OrigPosition { get; set; }

  public int OrigSkill { get; set; }

  public int OrigPotential { get; set; }
}
