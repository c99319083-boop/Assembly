// Decompiled with JetBrains decompiler
// Type: InternationalTransferLeaguePartners
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class InternationalTransferLeaguePartners
{
  private List<short> LeaguePartnersLevel1 { get; } = new List<short>();

  private List<short> LeaguePartnersLevel2 { get; } = new List<short>();

  private List<LeagueData> LeaguePartnersDataLevel1 => this.LeagueDatas(this.LeaguePartnersLevel1);

  private List<LeagueData> LeaguePartnersDataLevel2 => this.LeagueDatas(this.LeaguePartnersLevel2);

  public int Count => this.LeaguePartnersLevel1.Count + this.LeaguePartnersLevel2.Count;

  private List<LeagueData> LeagueDatas(List<short> leagueIds)
  {
    List<LeagueData> leagueDataList = new List<LeagueData>();
    foreach (short leagueId in leagueIds)
      leagueDataList.Add(Game.instance.g_LeagueData[(eLeagueDataId) leagueId]);
    return leagueDataList;
  }

  public List<LeagueData> Leagues
  {
    get
    {
      List<LeagueData> partnersDataLevel1 = this.LeaguePartnersDataLevel1;
      if (Game.instance.Random.GetRand(100) > 60)
        partnersDataLevel1.AddRange((IEnumerable<LeagueData>) this.LeaguePartnersDataLevel2);
      return partnersDataLevel1;
    }
  }

  public List<LeagueData> AllLeagues
  {
    get
    {
      List<LeagueData> partnersDataLevel1 = this.LeaguePartnersDataLevel1;
      partnersDataLevel1.AddRange((IEnumerable<LeagueData>) this.LeaguePartnersDataLevel2);
      return partnersDataLevel1;
    }
  }

  public List<Club> Clubs
  {
    get
    {
      List<Club> clubs = new List<Club>();
      foreach (LeagueData league in this.Leagues)
        clubs.AddRange((IEnumerable<Club>) league.Clubs);
      return clubs;
    }
  }

  public List<short> ClubIds
  {
    get
    {
      List<short> clubIds = new List<short>();
      foreach (LeagueData league in this.Leagues)
        clubIds.AddRange((IEnumerable<short>) league.ClubIdList);
      return clubIds;
    }
  }

  public List<short> AllClubIds
  {
    get
    {
      List<short> allClubIds = new List<short>();
      foreach (LeagueData allLeague in this.AllLeagues)
        allClubIds.AddRange((IEnumerable<short>) allLeague.ClubIdList);
      return allClubIds;
    }
  }

  public List<Club> AllClubs
  {
    get
    {
      List<Club> allClubs = new List<Club>();
      foreach (LeagueData allLeague in this.AllLeagues)
        allClubs.AddRange((IEnumerable<Club>) allLeague.Clubs);
      return allClubs;
    }
  }

  public bool Contains(short leagueId)
  {
    return this.LeaguePartnersLevel1.Contains(leagueId) || this.LeaguePartnersLevel2.Contains(leagueId);
  }

  public void AddPartner(int level, byte partnerLeagueId)
  {
    if (level != 0)
    {
      if (level != 1)
        return;
      this.LeaguePartnersLevel2.Add((short) partnerLeagueId);
    }
    else
      this.LeaguePartnersLevel1.Add((short) partnerLeagueId);
  }

  public List<short> ClubsWithMinRating(int minAverageRating)
  {
    List<short> shortList = new List<short>();
    foreach (Club allClub in this.AllClubs)
    {
      if ((int) allClub.AverageRating > minAverageRating)
        shortList.Add(allClub.ID);
    }
    return shortList;
  }
}
