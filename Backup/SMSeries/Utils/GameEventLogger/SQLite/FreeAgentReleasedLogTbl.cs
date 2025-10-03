// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.FreeAgentReleasedLogTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class FreeAgentReleasedLogTbl : DataServiceTbl
{
  public FreeAgentReleasedLogTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.dbConnection.CreateTable<FreeAgentReleasedLogRec>();
    this.Command.CreateInsertCommand("FreeAgentReleasedLogRec (SeasonId, Date, Association, Competition, LeagueId,\r\n\t\t                            TransferTier, ClubId, ClubName, PlayerId, PlayerName, DateOfBirth, Age, Position, Skill,\r\n\t\t\t\t\t\t\t\t\tPotential, Concerns, IsConcerned, Value");
  }

  public void AddItem(PlayerData playerData, short clubId)
  {
    if (clubId == (short) -1)
      return;
    Club club = Game.instance.g_ClubData[(int) clubId];
    this.Command.AddRow((object) Game.instance.g_season.SeasonID, (object) Game.instance.CurrentDate.ToString("yy-MM-dd"), (object) CountryData.GetName(club.AssociationId), (object) LeagueData.GetName(club.LeagueID), (object) club.LeagueID, (object) club.transferTier, (object) club.ID, (object) club.Name, (object) playerData.Id, (object) playerData.ShortName, (object) playerData.DateOfBirth.ToString("yy-MM-dd"), (object) playerData.Age, (object) Player.GetGenericPositionMask(playerData.Id), (object) playerData.RatingQuick, (object) playerData.SupposedPotential, (object) playerData.Concerns.ClubStatus.Concern, (object) playerData.Concerns.ContractSquadStatus.IsConcerned, (object) playerData.Value);
    ++SqlGameEventLoggerBackEnd.Instance.StatsController.TransferTotals.FreeAgents;
  }

  public List<FreeAgentReleasedLogRec> AllForLeague(eLeagueDataId leagueId)
  {
    return this.dbConnection.Table<FreeAgentReleasedLogRec>().Where((Expression<Func<FreeAgentReleasedLogRec, bool>>) (freeAgentReleasedLogRec => freeAgentReleasedLogRec.LeagueId == (int) leagueId)).ToList<FreeAgentReleasedLogRec>();
  }

  public List<FreeAgentReleasedLogRec> AllForClub(short clubId)
  {
    return this.dbConnection.Table<FreeAgentReleasedLogRec>().Where((Expression<Func<FreeAgentReleasedLogRec, bool>>) (freeAgentReleasedLogRec => freeAgentReleasedLogRec.ClubId == (int) clubId)).ToList<FreeAgentReleasedLogRec>();
  }

  public List<FreeAgentReleasedLogRec> AllForTransferTier(int tierId)
  {
    return this.dbConnection.Table<FreeAgentReleasedLogRec>().Where((Expression<Func<FreeAgentReleasedLogRec, bool>>) (freeAgentReleasedLogRec => freeAgentReleasedLogRec.TransferTier == tierId)).ToList<FreeAgentReleasedLogRec>();
  }
}
