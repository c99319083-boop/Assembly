// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.ManagerSeasonLogRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class ManagerSeasonLogRec
{
  public string Date { get; set; }

  public string Name { get; set; }

  public string DoB { get; set; }

  public int Age { get; set; }

  public int Rating { get; set; }

  public string Status { get; set; }

  public string ClubName { get; set; }

  public int ClubTransferTier { get; set; }

  public int ClubManagerTier { get; set; }

  public string LeagueName { get; set; }

  public string AssociationName { get; set; }

  public ManagerSeasonLogRec(ManagerData manager)
  {
    if (manager.ClubId != (short) -1)
    {
      Club club = Game.instance.g_ClubData[(int) manager.ClubId];
      this.ClubManagerTier = club.TransferTierData.ClubManagerTier.MinManagerRating;
      this.ClubName = club.Name;
      this.ClubTransferTier = (int) club.transferTier;
      this.LeagueName = LeagueData.GetName(club.LeagueID);
      this.AssociationName = club.Association.Name;
    }
    this.Date = Game.instance.CurrentDate.ToString("yy-MM-dd");
    this.DoB = manager.DateOfBirth.ToString("yy-MM-dd");
    this.Name = manager.Name;
    this.Age = manager.Age;
    this.Rating = (int) manager.Rating;
    string str;
    switch (manager.Status)
    {
      case ManagerStatus.Unemployed:
        str = "Unemployed";
        break;
      case ManagerStatus.EmployedSafe:
        str = "EmployedSafe";
        break;
      case ManagerStatus.EmployedTrouble:
        str = "EmployedTrouble";
        break;
      case ManagerStatus.Retired:
        str = "Retired";
        break;
      default:
        str = "Unknown";
        break;
    }
    this.Status = str;
  }

  public void AddItem(SQLiteCommand command)
  {
    command.AddRow((object) this.Date, (object) this.Name, (object) this.DoB, (object) this.Age, (object) this.Rating, (object) this.Status, (object) this.ClubName, (object) this.ClubTransferTier, (object) this.ClubManagerTier, (object) this.LeagueName, (object) this.AssociationName);
  }
}
