// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.SeasonLeagueOverallLogTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class SeasonLeagueOverallLogTbl : DataServiceTbl
{
  private Dictionary<Club, ClubOverallRec> ClubOverallRecs { get; } = new Dictionary<Club, ClubOverallRec>();

  private SQLiteCommand SeasonCommand { get; set; }

  public SeasonLeagueOverallLogTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.dbConnection.CreateTable<SeasonLeagueOverallLogRec>();
    this.SeasonCommand = new SQLiteCommand(connection);
    this.SeasonCommand.CreateInsertCommand("SeasonLeagueOverallLogRec (Season, LeagueId, LeagueName, TransferTierMin,\r\n\t\t\t\t\t\t\t\t\t\t  TransferTierMax, SquadAgeMin, SquadAgeMax, SquadAgeAvg, SquadCountMin, SquadCountMax,\r\n\t\t\t\t\t\t\t\t\t\t  SquadCountAvg, SquadValueMin, SquadValueMax, SquadValueAvg, WageBillMin, WageBillMax,\r\n\t\t\t\t\t\t\t\t\t\t  WageBillAvg, U23CountGk, U23CountDef, U23CountMid, U23CountAtt, PrimeCountGk,\r\n\t\t\t\t\t\t\t\t\t\t  PrimeCountDef, PrimeCountMid, PrimeCountAtt, O30CountGk, O30CountDef, O30CountMid,\r\n\t\t\t\t\t\t\t\t\t\t  O30CountAtt, LoanOutCount, LoanInCount");
    this.dbConnection.CreateTable<ClubOverallRec>();
    this.Command.CreateInsertCommand("ClubOverallRec (Season, ClubName, Budget, Bought, FreeIn, Respawn, Sold, FreeOut,\r\n\t\t                            Retired, LoanedIn, LoanedOut, Income, Expend, Emergency, LeagueId, ClubId, TransferTierId,\r\n\t\t\t\t\t\t\t\t\tSquadCount, SquadValue, SquadAvgAge, WageBill, Top25AvgRat, Top25Value, Top25AvgAge,\r\n\t\t\t\t\t\t\t\t\tTeamAvgRat, TeamValue, TeamAvgAge, U23CountGk, U23CountDef, U23CountMid, U23CountAtt,\r\n\t\t                            PrimeCountGk, PrimeCountDef, PrimeCountMid, PrimeCountAtt,\r\n\t\t                            O30CountGk, O30CountDef, O30CountMid, O30CountAtt, LoanOutCount, LoanInCount");
  }

  public void AddStats(SeasonTransferTierLogTbl seasonTransferTierLogTbl)
  {
    this.AddClubData();
    this.AddLeagueData(seasonTransferTierLogTbl);
  }

  private void AddClubData()
  {
    this.ClubOverallRecs.Clear();
    foreach (Club club in Game.instance.g_ClubData.Values)
      this.ProcessSquad(club);
  }

  private void ProcessSquad(Club club)
  {
    ClubOverallRec clubOverallRec = new ClubOverallRec()
    {
      Season = Game.instance.g_season.SeasonID
    };
    clubOverallRec.Initialise(club);
    this.ClubOverallRecs.Add(club, clubOverallRec);
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) club.squad.Players)
      clubOverallRec.AddData(player);
    List<PlayerData> list = new List<PlayerData>();
    club.squad.GetTop25Players(list);
    foreach (PlayerData playerData in list)
      clubOverallRec.AddTop25Data(playerData);
  }

  private void AddLeagueData(SeasonTransferTierLogTbl seasonTransferTierLogTbl)
  {
    SeasonLeagueOverallLogRec leagueOverallLogRec = new SeasonLeagueOverallLogRec();
    foreach (LeagueData leagueData1 in Game.instance.g_LeagueData.Values)
    {
      LeagueData leagueData = leagueData1;
      List<KeyValuePair<Club, ClubOverallRec>> list = this.ClubOverallRecs.Where<KeyValuePair<Club, ClubOverallRec>>((Func<KeyValuePair<Club, ClubOverallRec>, bool>) (x => x.Key.LeagueID == leagueData.Id)).ToList<KeyValuePair<Club, ClubOverallRec>>();
      leagueOverallLogRec.AddLeague(this.SeasonCommand, this.Command, leagueData, list);
      seasonTransferTierLogTbl.AddClubs(list);
    }
  }
}
