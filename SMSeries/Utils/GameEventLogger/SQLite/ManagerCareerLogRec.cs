// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.ManagerCareerLogRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class ManagerCareerLogRec
{
  public string StartDate { get; set; }

  public string EndDate { get; set; }

  public int WeeksAtClub { get; set; }

  public string ManagerName { get; set; }

  public int Age { get; set; }

  public string ManagerNationality { get; set; }

  public string ClubName { get; set; }

  public int ManagerRating { get; set; }

  public int ClubTransferTier { get; set; }

  public int ClubManagerTier { get; set; }

  public string AssociationName { get; set; }

  public string LeagueName { get; set; }

  public ManagerCareerLogRec(ManagerData managerData)
  {
    Club club = Game.instance.g_ClubData[(int) managerData.ClubId];
    this.StartDate = managerData.StartDate.ToString("yy-MM-dd");
    this.EndDate = Game.instance.CurrentDate.ToString("yy-MM-dd");
    this.WeeksAtClub = managerData.WeeksAtClub;
    this.ManagerName = managerData.Name;
    this.Age = managerData.Age;
    this.ClubName = club.Name;
    this.ClubTransferTier = (int) club.transferTier;
    this.ClubManagerTier = club.TransferTierData.ClubManagerTier.MinManagerRating;
    this.ManagerRating = (int) managerData.Rating;
    this.AssociationName = club.Association.Name;
    this.LeagueName = LeagueData.GetName(club.LeagueID);
  }

  public void AddItem(SQLiteCommand command)
  {
    command.AddRow((object) this.StartDate, (object) this.EndDate, (object) this.WeeksAtClub, (object) this.ManagerName, (object) this.Age, (object) this.ManagerNationality, (object) this.ClubName, (object) this.ManagerRating, (object) this.ClubTransferTier, (object) this.ClubManagerTier, (object) this.AssociationName, (object) this.LeagueName);
  }
}
