// Decompiled with JetBrains decompiler
// Type: LeagueList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class LeagueList
{
  internal static void PostStaticLoad()
  {
    LeagueList.LoadStaticSQLiteData();
    foreach (LeagueData leagueData in Game.instance.g_LeagueData.Values)
    {
      for (short index = 0; (int) index < leagueData.ClubIdList.Count; ++index)
        Game.clubData(leagueData.ClubIdList[(int) index]).InitLeagueData(leagueData);
    }
    foreach (LeagueData leagueData in Game.instance.g_UnplayableLeagueData.Values)
    {
      for (short index = 0; (int) index < leagueData.ClubIdList.Count; ++index)
        Game.clubData(leagueData.ClubIdList[(int) index]).InitLeagueData(leagueData);
    }
  }

  internal static void LoadStaticSQLiteData()
  {
    try
    {
      List<LeagueToLeagueTransfer> items = Game.instance.sqLiteDataService.LeagueToLeagueTransferTbl.GetItems();
      foreach (LeagueData leagueData in Game.instance.g_LeagueData.Values)
        leagueData.LoadStaticSQLiteData((IEnumerable<LeagueToLeagueTransfer>) items);
    }
    catch (Exception ex)
    {
    }
  }

  public static void RecalcFanbaseSize()
  {
    List<CountryAssociationID> chosenCountries = Game.instance.ChosenCountries;
    foreach (KeyValuePair<eLeagueDataId, LeagueData> keyValuePair in Game.instance.g_LeagueData)
    {
      eLeagueDataId key = keyValuePair.Key;
      LeagueData leagueData = keyValuePair.Value;
      if (chosenCountries.Contains(LeagueData.GetAssocID(key)))
      {
        foreach (short clubId in leagueData.ClubIdList)
          Game.clubData(clubId).RecalcFanbaseSize();
      }
    }
  }

  public static void DailyTasks()
  {
    PlayerContractHelper playerContractHelper = new PlayerContractHelper();
    foreach (LeagueData leagueData in LeagueData.GetAllPlayableAndUnplayableLeagueData())
      leagueData.ProcessUnmanagedClubsPlayerContracts(playerContractHelper);
  }

  public static void GeneratePlayerContracts()
  {
    PlayerContractHelper playerContractHelper = new PlayerContractHelper();
    foreach (LeagueData leagueData in LeagueData.GetAllPlayableAndUnplayableLeagueData())
      leagueData.GeneratePlayerContracts(playerContractHelper);
  }

  public static int GetLeaguePosition(short clubId)
  {
    return Game.clubData(clubId).ChosenLeague.LeaguePositionOfClub(clubId);
  }

  public static void InitLeagueTablesForNewSeason()
  {
    foreach (ChosenLeague league in Game.instance.g_season.Leagues)
      league.InitLeagueTablesForNewSeason();
  }

  public static void InitAssociationLeagueTablesForNewSeason(CountryAssociationID associd)
  {
    foreach (ChosenLeague league in Game.instance.g_season.Leagues)
    {
      if (Game.instance.g_LeagueData[league.LeagueDataID].AssociationID == associd)
        league.InitLeagueTablesForNewSeason();
    }
  }

  public static ChosenLeague FindCurrentLeague(eLeagueDataId leagueID = eLeagueDataId.NoLeague)
  {
    List<ChosenLeague> leagues = Game.instance.g_season.Leagues;
    int count = leagues.Count;
    if (leagueID == eLeagueDataId.NoLeague)
    {
      short currentUserClubId = Game.GetCurrentUserClubID();
      CountryAssociationID clubAssociationId = Game.CurrentUserClubAssociationID;
      for (int index = 0; index < count; ++index)
      {
        if (clubAssociationId == leagues[index].AssocID && leagues[index].ClubIdList.IndexOf(currentUserClubId) >= 0)
          return leagues[index];
      }
    }
    else
    {
      CountryAssociationID assocId = LeagueData.GetAssocID(leagueID);
      for (int index = 0; index < count; ++index)
      {
        if (assocId == leagues[index].AssocID && leagues[index].LeagueDataID == leagueID)
          return leagues[index];
      }
    }
    return (ChosenLeague) null;
  }

  public static ChosenLeague GetLeagueFromSeason(eLeagueDataId leagueID)
  {
    ChosenLeague leagueFromSeason = (ChosenLeague) null;
    foreach (ChosenLeague league in Game.instance.g_season.Leagues)
    {
      if (league.LeagueDataID == leagueID)
      {
        leagueFromSeason = league;
        break;
      }
    }
    return leagueFromSeason;
  }
}
