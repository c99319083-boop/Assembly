// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.FreeAgentSignedLogTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class FreeAgentSignedLogTbl : DataServiceTbl
{
  public FreeAgentSignedLogTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.dbConnection.CreateTable<FreeAgentSignedLogRec>();
    this.Command.CreateInsertCommand("FreeAgentSignedLogRec (SeasonId, Date, Association, Competition, LeagueId,\r\n\t\t\t\t\t\t\t\t\tTransferTier, ClubId, ClubName, Budget, PlayersAgeGroup, PlayerId, PlayerName,\r\n\t\t\t\t\t\t\t\t\tDateOfBirth, Age, Position, Skill, Potential");
  }

  [Conditional("LOG_PLAYER")]
  public void AddItem(PlayerData playerData, short clubId = 0, bool OnList = true)
  {
    if (clubId == (short) -1)
      return;
    Club club = Game.instance.g_ClubData[(int) clubId];
    string name1 = LeagueData.GetName(club.LeagueID);
    string name2 = club.Name;
    string name3 = CountryData.GetName(club.AssociationId);
    int num = club.squad.CountAgeGroup(playerData.Age);
    int transferBudget = club.TransferBudget;
    this.Command.AddRow((object) Game.instance.g_season.SeasonID, (object) Game.instance.CurrentDate.ToString("yy-MM-dd"), (object) name3, (object) name1, (object) (int) club.LeagueID, (object) club.transferTier, (object) clubId, (object) name2, (object) transferBudget, (object) num, (object) playerData.Id, (object) playerData.ShortName, (object) playerData.DateOfBirth.ToString("yy-MM-dd"), (object) Player.GetGenericPositionMask(playerData.Id), (object) playerData.Age, (object) playerData.RatingQuick, (object) playerData.SupposedPotential);
    ++SqlGameEventLoggerBackEnd.Instance.StatsController.TransferTotals.FreeSigned;
  }

  public List<FreeAgentSignedLogRec> AllForLeague(eLeagueDataId leagueId)
  {
    return this.dbConnection.Table<FreeAgentSignedLogRec>().Where((Expression<Func<FreeAgentSignedLogRec, bool>>) (freeAgentSignedLogRec => freeAgentSignedLogRec.LeagueId == (int) leagueId)).ToList<FreeAgentSignedLogRec>();
  }

  public List<FreeAgentSignedLogRec> AllForClub(short clubId)
  {
    return this.dbConnection.Table<FreeAgentSignedLogRec>().Where((Expression<Func<FreeAgentSignedLogRec, bool>>) (freeAgentSignedLogRec => freeAgentSignedLogRec.ClubId == (int) clubId)).ToList<FreeAgentSignedLogRec>();
  }

  public List<FreeAgentSignedLogRec> AllForTransferTier(int tierId)
  {
    return this.dbConnection.Table<FreeAgentSignedLogRec>().Where((Expression<Func<FreeAgentSignedLogRec, bool>>) (freeAgentSignedLogRec => freeAgentSignedLogRec.TransferTier == tierId)).ToList<FreeAgentSignedLogRec>();
  }
}
