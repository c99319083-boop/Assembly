// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.ManagerActivityLogRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class ManagerActivityLogRec
{
  public string Date { get; set; }

  public string Reason { get; set; }

  public string Name { get; set; }

  public int Age { get; set; }

  public int Rating { get; set; }

  public int WeeksAtClub { get; set; }

  public string ClubName { get; set; }

  public int ClubTransferTier { get; set; }

  public int ManagerTier { get; set; }

  public int LeaguePosition { get; set; }

  public string LeagueName { get; set; }

  public string AssociationName { get; set; }

  public ManagerActivityLogRec(ManagerData managerData, string reason)
  {
    this.Name = managerData.Name;
    this.Age = managerData.Age;
    this.Rating = (int) managerData.Rating;
    this.Reason = reason;
    if (managerData.ClubId == (short) -1)
      return;
    Club club = Game.instance.g_ClubData[(int) managerData.ClubId];
    this.ClubName = club.Name;
    this.WeeksAtClub = managerData.WeeksAtClub;
    this.Date = Game.instance.CurrentDate.ToString("yy-MM-dd");
    this.ManagerTier = club.TransferTierData.ClubManagerTier.MinManagerRating;
    this.ClubTransferTier = (int) club.transferTier;
    this.AssociationName = club.Association.Name;
    if (!club.IsActive)
      return;
    this.LeagueName = LeagueData.GetName(club.LeagueID);
    this.LeaguePosition = LeagueList.GetLeagueFromSeason(club.LeagueID).LeaguePositionOfClub(managerData.ClubId);
  }

  public void AddItem(SQLiteCommand command)
  {
    command.AddRow((object) this.Date, (object) this.Reason, (object) this.Name, (object) this.Age, (object) this.Rating, (object) this.WeeksAtClub, (object) this.ClubName, (object) this.ClubTransferTier, (object) this.ManagerTier, (object) this.LeaguePosition, (object) this.LeagueName, (object) this.AssociationName);
  }
}
