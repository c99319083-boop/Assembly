// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.SquadStatusLogTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class SquadStatusLogTbl : DataServiceTbl
{
  public SquadStatusLogTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.dbConnection.CreateTable<SquadStatusLogRec>();
    this.Command.CreateInsertCommand("SquadStatusLogRec (Date, ClubDataId, ClubName, PlayerDataId, PlayerName, Age,\r\n\t\t\t\t\t\t\t\t\tRating, Potential, SquadStatus");
  }

  public void AddItem(short clubId, PlayerSquad playerSquad)
  {
    short clubWikiId = Club.GetClubWikiID(clubId);
    string name = Club.GetName(clubId);
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) playerSquad.Players)
      this.Command.AddRow((object) Game.instance.CurrentDate.ToString("yy-MM-dd"), (object) clubWikiId, (object) name, (object) player.Id, (object) player.ShortName, (object) player.Age, (object) player.RatingQuick, (object) player.SupposedPotential, (object) player.SquadStatus.ToString());
  }

  public void AddItem(int ownedPlayerID)
  {
    PlayerData playerData = Game.playerData(ownedPlayerID);
    short clubId = playerData.ClubId;
    this.dbConnection.Insert((object) new SquadStatusLogRec()
    {
      Date = Game.instance.CurrentDate.ToString("yy-MM-dd"),
      ClubDataId = (int) Club.GetClubWikiID(clubId),
      ClubName = Club.GetName(clubId),
      PlayerDataId = playerData.WikiId,
      PlayerName = playerData.ShortName,
      Age = playerData.Age,
      Rating = (int) playerData.RatingQuick,
      Potential = (int) playerData.SupposedPotential,
      SquadStatus = Game.CurrentUserClub.PlayerStatus[ownedPlayerID].ExpectedSquadStatus.ToString()
    });
  }
}
