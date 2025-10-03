// Decompiled with JetBrains decompiler
// Type: LeagueTable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class LeagueTable
{
  public LeagueTableList OverallLeagueTableList { get; } = new LeagueTableList();

  public LeagueTableList HomeLeagueTableList { get; } = new LeagueTableList();

  public LeagueTableList AwayLeagueTableList { get; } = new LeagueTableList();

  public List<LeagueTableItem> LeagueTableItems => this.OverallLeagueTableList.LeagueTableItems;

  public LeagueTable()
  {
  }

  public LeagueTable(List<short> clubIds)
  {
    this.OverallLeagueTableList = new LeagueTableList(clubIds);
    this.HomeLeagueTableList = new LeagueTableList(clubIds);
    this.AwayLeagueTableList = new LeagueTableList(clubIds);
  }

  public void SortLeagueTables()
  {
    this.OverallLeagueTableList.SortLeagueTables();
    this.HomeLeagueTableList.SortLeagueTables();
    this.AwayLeagueTableList.SortLeagueTables();
  }

  public LeagueTableItem ItemForClub(short fixtureHomeTeamID)
  {
    return this.OverallLeagueTableList.ItemForClub(fixtureHomeTeamID);
  }

  public MatchResult[] ClubForm(short clubId)
  {
    return this.OverallLeagueTableList.ItemForClub(clubId).Form;
  }

  public short PointsFromLast6Games(short clubId)
  {
    return this.OverallLeagueTableList.ItemForClub(clubId).PointsFromLast6Games;
  }

  public float RecentPointsPerGame(short clubId)
  {
    return this.OverallLeagueTableList.ItemForClub(clubId).RecentPointsPerGame;
  }

  public short GamesPlayed(short clubId)
  {
    return (short) this.OverallLeagueTableList.ItemForClub(clubId).GamesPld;
  }

  public int LeaguePositionOfClub(short clubId)
  {
    return this.OverallLeagueTableList.LeaguePositionOfClub(clubId);
  }

  public LeagueTableItem ItemForClubAtLeaguePosition(int pos)
  {
    return this.OverallLeagueTableList.ItemForClubAtLeaguePosition(pos);
  }

  public short ClubIdAtLeaguePosition(int pos)
  {
    return this.OverallLeagueTableList.ClubIdAtLeaguePosition(pos);
  }

  public LeagueTableItem AwayItemForClub(short clubId)
  {
    return this.AwayLeagueTableList.ItemForClub(clubId);
  }

  public LeagueTableItem HomeItemForClub(short clubId)
  {
    return this.HomeLeagueTableList.ItemForClub(clubId);
  }

  public void UpdateForFixture(Fixture fixture)
  {
    this.OverallLeagueTableList.ItemForClub(fixture.HomeTeamID).AddResult(fixture.homeScore, fixture.awayScore);
    this.HomeLeagueTableList.ItemForClub(fixture.HomeTeamID).AddResult(fixture.homeScore, fixture.awayScore, fixture.attendance);
    this.OverallLeagueTableList.ItemForClub(fixture.AwayTeamID).AddResult(fixture.awayScore, fixture.homeScore);
    this.AwayLeagueTableList.ItemForClub(fixture.AwayTeamID).AddResult(fixture.awayScore, fixture.homeScore);
  }

  public void InitLeagueTablesForNewSeason(List<short> clubIdList)
  {
    this.OverallLeagueTableList.InitForNewSeason(clubIdList);
    this.HomeLeagueTableList.InitForNewSeason(clubIdList);
    this.AwayLeagueTableList.InitForNewSeason(clubIdList);
  }

  public global::CurrentFormTable CurrentFormTable()
  {
    return this.OverallLeagueTableList.CurrentFormTable();
  }
}
