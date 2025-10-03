// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.ClubSqlLogging
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class ClubSqlLogging
{
  private ClubTbl ClubTbl { get; set; }

  internal ClubBudgetTbl ClubBudgetTbl { get; set; }

  internal SquadLogTbl SquadLogTbl { get; set; }

  internal void Open(SQLiteConnection dbConnection)
  {
    this.SquadLogTbl = new SquadLogTbl(dbConnection);
    this.ClubTbl = new ClubTbl(dbConnection);
    this.ClubBudgetTbl = new ClubBudgetTbl(dbConnection);
  }

  public void EndSeasonForLeague(ChosenLeague league)
  {
    RatingBandingGroup ratingBandingGroup = new RatingBandingGroup();
    foreach (short clubId in league.ClubIdList)
    {
      if (clubId != (short) -1)
      {
        this.ClubTbl.AddItem(clubId);
        foreach (PlayerData player in (ReadOnlyList<PlayerData>) Game.clubData(clubId).squad.Players)
          ratingBandingGroup.addPlayer(player);
      }
    }
  }

  public void EndSeason()
  {
    foreach (ChosenLeague league in Game.instance.g_season.Leagues)
      this.EndSeasonForLeague(league);
  }
}
