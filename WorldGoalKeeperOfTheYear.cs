// Decompiled with JetBrains decompiler
// Type: WorldGoalKeeperOfTheYear
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public class WorldGoalKeeperOfTheYear
{
  internal static void Calculate()
  {
    List<int> intList = new List<int>();
    Dictionary<int, float> source = new Dictionary<int, float>();
    int id;
    if (Game.instance.SelectedContinent == Continent.Europe)
    {
      Competition gCompetition = Game.instance.g_competitions[CompetitionID.UefaChampionsLeague];
      int minRating = 92;
      List<PlayerData> playerDataList;
      do
      {
        --minRating;
        playerDataList = gCompetition.BuildAllGoalkeepersList(minRating);
        source.Clear();
        foreach (PlayerData playerData in playerDataList)
        {
          StatContainer continentalStats = playerData.CareerStats.GetCurrentContinentalStats(gCompetition.ID);
          playerData.CareerStats.CurrentLeagueStats();
          int leagueGamesPlayed = (int) playerData.ClubData.NumberOfLeagueGamesPlayed;
          if (continentalStats != null && continentalStats.TotalAppearances > 4)
            source.Add(playerData.Id, continentalStats.GetAveragePerformance(ePlayerPosition.Goalkeeper));
        }
      }
      while (source.Count < 3 && minRating >= 60);
      int index = 0;
      while (source.Count < 3)
      {
        if (!source.ContainsKey(playerDataList[index].Id))
          source.Add(playerDataList[index].Id, 0.0f);
        ++index;
      }
      List<int> list = source.OrderByDescending<KeyValuePair<int, float>, float>((Func<KeyValuePair<int, float>, float>) (x => x.Value)).Select<KeyValuePair<int, float>, int>((Func<KeyValuePair<int, float>, int>) (x => x.Key)).ToList<int>();
      id = list[0];
      intList.Add(list[1]);
      intList.Add(list[2]);
    }
    else
    {
      List<CountryAssociationID> euCountriesOnly = ChosenCountriesManager.eu_countries_only;
      List<PlayerData> playerDataList = new List<PlayerData>();
      int num = 91;
      do
      {
        foreach (CountryAssociationID key in euCountriesOnly)
        {
          foreach (short topDivisionClub in Game.instance.g_association[key].GetTopDivisionClubs())
          {
            foreach (PlayerData player in (ReadOnlyList<PlayerData>) Game.clubData(topDivisionClub).squad.Players)
            {
              if ((int) player.GetRating() >= num && player.Position == 1)
                playerDataList.Add(player);
            }
          }
        }
        --num;
      }
      while (playerDataList.Count < 6);
      int rand1 = Game.instance.Random.GetRand(playerDataList.Count - 1);
      id = playerDataList[rand1].Id;
      playerDataList.RemoveAt(rand1);
      int rand2 = Game.instance.Random.GetRand(playerDataList.Count - 1);
      intList.Add(playerDataList[rand2].Id);
      playerDataList.RemoveAt(rand2);
      int rand3 = Game.instance.Random.GetRand(playerDataList.Count - 1);
      intList.Add(playerDataList[rand3].Id);
    }
    Game.playerData(id).AddAward(AwardType.WorldGKYear);
    Game.playerData(intList[0]).AddAward(AwardType.WorldGKYearRunnerUp);
    if (intList.Count <= 1)
      return;
    Game.playerData(intList[1]).AddAward(AwardType.WorldGKYearRunnerUp);
  }
}
