// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.SquadRoleLogRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System.Diagnostics;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class SquadRoleLogRec
{
  public string Season { get; set; }

  public string AssociationName { get; set; }

  public string CompetitionName { get; set; }

  public string ClubName { get; set; }

  public int TransferTier { get; set; }

  public string Role { get; set; }

  public int NumPlayers { get; set; }

  public int AverageRating { get; set; }

  public int Value { get; set; }

  public int OriginalAverageAge { get; set; }

  public int AverageAge { get; set; }

  public int YoungestAge { get; set; } = 75;

  public int OldestAge { get; set; }

  public int NumPlayersU23 { get; set; }

  public int AverageRatingU23 { get; set; }

  public int ValueU23 { get; set; }

  public int NumPlayersO30 { get; set; }

  public int AverageRatingO30 { get; set; }

  public int ValueO30 { get; set; }

  public int KeyPlayer { get; set; }

  public int FirstTeam { get; set; }

  public int Rotation { get; set; }

  public int Backup { get; set; }

  public int HotProspect { get; set; }

  public int Youngster { get; set; }

  public int NotNeeded { get; set; }

  public int None { get; set; }

  [Conditional("LOG_CLUB")]
  internal void Update(PlayerData playerData)
  {
    int age = playerData.Age;
    this.AverageAge += age;
    this.Value += playerData.Value;
    this.AverageRating += (int) playerData.Rating;
    ++this.NumPlayers;
    if (age < 23)
    {
      this.ValueU23 += playerData.Value;
      this.AverageRatingU23 += (int) playerData.Rating;
      ++this.NumPlayersU23;
    }
    if (age > 30)
    {
      this.ValueO30 += playerData.Value;
      this.AverageRatingO30 += (int) playerData.Rating;
      ++this.NumPlayersO30;
    }
    if (age < this.YoungestAge)
      this.YoungestAge = age;
    if (age > this.OldestAge)
      this.OldestAge = age;
    switch (playerData.SquadStatus)
    {
      case ePlayerSquadStatus.KeyPlayer:
        ++this.KeyPlayer;
        break;
      case ePlayerSquadStatus.FirstTeam:
        ++this.FirstTeam;
        break;
      case ePlayerSquadStatus.Rotation:
        ++this.Rotation;
        break;
      case ePlayerSquadStatus.Backup:
        ++this.Backup;
        break;
      case ePlayerSquadStatus.HotProspect:
        ++this.HotProspect;
        break;
      case ePlayerSquadStatus.Youngster:
        ++this.Youngster;
        break;
    }
  }

  [Conditional("LOG_CLUB")]
  internal void CalculateAverages()
  {
    if (this.NumPlayers <= 0)
      return;
    this.AverageAge /= this.NumPlayers;
    this.AverageRating /= this.NumPlayers;
    if (this.NumPlayersU23 > 0)
      this.AverageRatingU23 /= this.NumPlayersU23;
    if (this.NumPlayersO30 <= 0)
      return;
    this.AverageRatingO30 /= this.NumPlayersO30;
  }

  public void AddRow(SQLiteCommand command)
  {
    command.AddRow((object) this.Season, (object) this.AssociationName, (object) this.CompetitionName, (object) this.ClubName, (object) this.TransferTier, (object) this.Role, (object) this.NumPlayers, (object) this.AverageRating, (object) this.Value, (object) this.OriginalAverageAge, (object) this.AverageAge, (object) this.YoungestAge, (object) this.OldestAge, (object) this.NumPlayersU23, (object) this.AverageRatingU23, (object) this.ValueU23, (object) this.NumPlayersO30, (object) this.AverageRatingO30, (object) this.ValueO30, (object) this.KeyPlayer, (object) this.FirstTeam, (object) this.Rotation, (object) this.Backup, (object) this.HotProspect, (object) this.Youngster, (object) this.NotNeeded, (object) this.None);
  }
}
