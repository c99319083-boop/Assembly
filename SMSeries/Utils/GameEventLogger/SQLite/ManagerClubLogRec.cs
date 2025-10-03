// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.ManagerClubLogRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class ManagerClubLogRec
{
  public string Date { get; set; }

  public int ManagerId { get; set; }

  public string ManagerName { get; set; }

  public int ManagerRating { get; set; }

  public int ClubId { get; set; }

  public string ClubName { get; set; }

  public int ClubTransferTier { get; set; }

  public int ClubManagerTier { get; set; }

  public int ClubLeaguePosAtSacking { get; set; }

  public ManagerClubLogRec(int managerId, short clubId)
  {
    Club club = Game.instance.g_ClubData[(int) clubId];
    this.Date = Game.instance.CurrentDate.ToString("yy-MM-dd");
    this.ManagerId = managerId;
    this.ManagerName = ManagerList.GetName(managerId);
    this.ManagerRating = ManagerList.GetRating(managerId);
    this.ClubId = (int) clubId;
    this.ClubName = club.GetName();
    this.ClubTransferTier = (int) club.transferTier;
    this.ClubManagerTier = club.TransferTierData.ClubManagerTier.MinManagerRating;
    this.ClubLeaguePosAtSacking = LeagueList.GetLeagueFromSeason(club.LeagueID).LeaguePositionOfClub(clubId);
  }
}
