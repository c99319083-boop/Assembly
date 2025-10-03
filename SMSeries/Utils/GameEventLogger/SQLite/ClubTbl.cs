// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.ClubTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class ClubTbl : DataServiceTbl
{
  private SquadStats SquadStats = new SquadStats();

  public ClubTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.dbConnection.CreateTable<ClubRec>();
    this.Command.CreateInsertCommand("ClubRec (SeasonId, ClubId, Name, Country, DivId,\r\n\t\t\t\t\t\t\t\tManagerId, ManagerAge, ManagerName,\r\n\t\t\t\t\t\t\t\tSquadSize, AverageAge, U23Count, PrimeCount, O29Count,\r\n\t\t\t\t\t\t\t\tTop15Rating, Top15AverageAge, AvailableFunds, TransferTier");
  }

  public void AddItem(short clubId)
  {
    Club club = Game.instance.g_ClubData[(int) clubId];
    string str = "";
    int num = 0;
    if (club.ManagerId > -1)
    {
      num = Game.instance.ManagerController.ManagerDataList[club.ManagerId].Age;
      str = ManagerList.GetName(club.ManagerId);
    }
    this.Command.AddRow((object) Game.instance.g_season.SeasonID, (object) club.ID, (object) club.Name, (object) Game.instance.g_CountryData[(int) club.AssociationId].Name, (object) (int) club.LeagueID, (object) club.ManagerId, (object) num, (object) str, (object) club.squad.Count, (object) this.SquadStats.AverageAge, (object) this.SquadStats.U23Count, (object) this.SquadStats.PrimeCount, (object) this.SquadStats.O29Count, (object) this.SquadStats.Top15Rating, (object) this.SquadStats.Top15AverageAge, (object) 0, (object) club.transferTier);
  }
}
