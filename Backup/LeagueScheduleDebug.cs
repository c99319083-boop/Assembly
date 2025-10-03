// Decompiled with JetBrains decompiler
// Type: LeagueScheduleDebug
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public static class LeagueScheduleDebug
{
  public static void RunSeasonFixtureListTests(CountryAssociationID assocId, bool showExtraDebug)
  {
    Dictionary<CountryAssociationID, Association> gAssociation = Game.instance.g_association;
    Dictionary<eLeagueDataId, LeagueData> gLeagueData = Game.instance.g_LeagueData;
    int key1 = (int) assocId;
    Association association = gAssociation[(CountryAssociationID) key1];
    List<string> seasonIdsForDate = association.GetAllSeasonIDsForDate(Game.instance.CurrentDate);
    string nextSeasonId = Season.GetNextSeasonID(seasonIdsForDate[seasonIdsForDate.Count - 1]);
    DateTime seasonStartDate = association.GetSeasonStartDate(nextSeasonId);
    int month1 = seasonStartDate.Month;
    int year1 = seasonStartDate.Year;
    DateTime matchDateForCountry = Game.instance.g_season.Schedule.GetLastMatchDateForCountry(assocId);
    int month2 = matchDateForCountry.Month;
    int year2 = matchDateForCountry.Year;
    bool flag = month2 < month1 && year2 <= year1 || year2 < year1;
    Debug.LogError((object) $"{association.Name}{(flag ? " - SEASON OK" : " - SEASON NOT OK!!")} - currentSeason = {association.GetCurrentSeasonID()} - nextSeason = {nextSeasonId} - nextSeasonStartDate = {seasonStartDate.ToString()} - nextSeasonStartMonth = {month1.ToString()} - nextSeasonStartYear = {year1.ToString()} - lastFixtureOfSeason = {matchDateForCountry.ToString()} - lastFixtureMonth = {month2.ToString()} - lastFixtureYear = {year2.ToString()}");
    if (!showExtraDebug)
      return;
    Dictionary<int, int> dictionary1 = new Dictionary<int, int>()
    {
      {
        1,
        int.MaxValue
      },
      {
        2,
        int.MaxValue
      },
      {
        3,
        int.MaxValue
      }
    };
    Dictionary<int, int> dictionary2 = new Dictionary<int, int>()
    {
      {
        1,
        0
      },
      {
        2,
        0
      },
      {
        3,
        0
      }
    };
    foreach (LeagueData leagueData in gLeagueData.Values)
    {
      int num1 = ((int) leagueData.NumClubs - 1) * (int) leagueData.NumRounds + 3;
      int key2 = 2;
      if (leagueData.NumClubs > (byte) 20)
        key2 = 3;
      else if (leagueData.NumClubs < (byte) 18)
        key2 = 1;
      if (num1 < dictionary1[key2])
        dictionary1[key2] = num1;
      if (num1 > dictionary2[key2])
        dictionary2[key2] = num1;
      int num2 = 1;
      if (num1 >= 47)
        num2 = 3;
      else if (num1 >= 41)
        num2 = 2;
      Debug.LogError((object) $"{leagueData.Association.Name} division = {leagueData.Division.ToString()} - numTeams = {leagueData.NumClubs.ToString()} - numRounds = {leagueData.NumRounds.ToString()} - numTurns = {num1.ToString()} - current midweekStart = {key2.ToString()} - current newMidWeekStartLevel = {num2.ToString()}");
    }
    Debug.LogError((object) $"short season: minNumTurns = {dictionary1[1].ToString()} maxNumTurns = {dictionary2[1].ToString()}");
    int num = dictionary1[2];
    string str1 = num.ToString();
    num = dictionary2[2];
    string str2 = num.ToString();
    Debug.LogError((object) $"medium season: minNumTurns = {str1} maxNumTurns = {str2}");
    num = dictionary1[3];
    string str3 = num.ToString();
    num = dictionary2[3];
    string str4 = num.ToString();
    Debug.LogError((object) $"long season: minNumTurns = {str3} maxNumTurns = {str4}");
  }
}
