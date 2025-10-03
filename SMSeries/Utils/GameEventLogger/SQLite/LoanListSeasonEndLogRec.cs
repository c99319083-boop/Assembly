// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.LoanListSeasonEndLogRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class LoanListSeasonEndLogRec
{
  [PrimaryKey]
  [AutoIncrement]
  public int Id { get; set; }

  public string ListedDate { get; set; }

  public int PlayerId { get; set; }

  public string Player { get; set; }

  public int Rating { get; set; }

  public int Age { get; set; }

  public string ClubName { get; set; }

  public string LeagueName { get; set; }

  public string AssociationName { get; set; }

  internal void Add(PlayerData playerData)
  {
    Club clubData = playerData.ClubData;
    this.PlayerId = playerData.Id;
    this.Player = playerData.Name;
    this.Age = playerData.Age;
    this.Rating = (int) playerData.CacheRating;
    this.ClubName = clubData.Name;
    this.LeagueName = Game.instance.g_LeagueData[clubData.LeagueID].Name;
    this.AssociationName = Game.instance.g_CountryData[(int) clubData.AssociationId].Name;
    this.ListedDate = Game.instance.CurrentDate.ToString("yy-MM-dd");
  }
}
