// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.PlayerTransferLogTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System.Diagnostics;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class PlayerTransferLogTbl : DataServiceTbl
{
  public PlayerTransferLogTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.dbConnection.CreateTable<PlayerTransferLogRec>();
    this.Command.CreateInsertCommand("PlayerTransferLogRec (Date, Fee, FromCompetitionId, FromClubId, FromClubName,\r\n\t\t\t\t\t\t\t\t\tToCompetitionId, ToClubId, ToClubName, PlayerId, PlayerName, Age, Position, Skill,\r\n\t\t\t\t\t\t\t\t\tPotentialSkill, Potential");
  }

  [Conditional("LOG_PLAYER")]
  public void AddItem(Transfer transfer)
  {
    PlayerData playerData = Game.playerData(transfer.PlayerId);
    this.Command.AddRow((object) transfer.Date.ToString("yy-MM-dd"), (object) transfer.Amount, (object) (int) transfer.ClubBidFromData.LeagueID, (object) transfer.ClubBidFromId, (object) transfer.ClubBidFromData.Name, (object) (int) transfer.ClubBidFromData.LeagueID, (object) transfer.ClubBidToId, (object) transfer.ClubBidToData.Name, (object) transfer.PlayerId, (object) playerData.ShortName, (object) Player.GetGenericPositionMask(transfer.PlayerId), (object) playerData.Age, (object) playerData.RatingQuick, (object) playerData.PotentialAge, (object) playerData.SupposedPotential);
  }
}
