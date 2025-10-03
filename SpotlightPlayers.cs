// Decompiled with JetBrains decompiler
// Type: SpotlightPlayers
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
public class SpotlightPlayers
{
  public const string SpotlightSeed = "spotlightseed";
  public const string SpotlightSeedYouth = "spotlightseedYouth";
  public const string SpotlightSave = "spotlightsave";
  public const string SpotlightSaveYouth = "spotlightsaveYouth";
  public const string SpotlightPlayerSpecial = "spotlightspecial";
  public const string SpotlightPlayer1 = "spotlight1";
  public const string SpotlightPlayer2 = "spotlight2";
  public const string SpotlightPlayer3 = "spotlight3";
  public const string SpotlightYouthPlayerSpecial = "spotlightspecialYouth";
  public const string SpotlightYouthPlayer1 = "spotlight1Youth";
  public const string SpotlightYouthPlayer2 = "spotlight2Youth";
  public const string SpotlightYouthPlayer3 = "spotlight3Youth";
  public const int NumberOfSpotlightPlayers = 4;
  private const int SpotlightSpecialPlayerMinRating = 90;
  private const int MinSpotlightPoolSize = 40;

  public static List<int> Generate(int rating, int minAge, int maxAge)
  {
    HashSet<int> source = new HashSet<int>();
    int playerForSpotlight = SpotlightPlayers.GenerateSpecialPlayerForSpotlight(minAge, maxAge);
    if (playerForSpotlight != 0)
      source.Add(playerForSpotlight);
    List<int> suitablePlayersList = SpotlightPlayers.GetSuitablePlayersList(rating, minAge, maxAge);
    while (source.Count < 4)
    {
      int num = suitablePlayersList[Game.Rand.Next() % suitablePlayersList.Count];
      source.Add(num);
    }
    List<int> list = source.ToList<int>();
    list.Sort((Comparison<int>) ((a, b) =>
    {
      int creditPlayerValue = Player.GetCreditPlayerValue(Game.playerData(a).ValueForShop);
      return Player.GetCreditPlayerValue(Game.playerData(b).ValueForShop).CompareTo(creditPlayerValue);
    }));
    return list;
  }

  public static List<int> GetCurrentSpotlightPlayerIDs()
  {
    List<int> spotlightPlayerIds = new List<int>()
    {
      PlayerPrefs.GetInt("spotlightspecial"),
      PlayerPrefs.GetInt("spotlight1"),
      PlayerPrefs.GetInt("spotlight2"),
      PlayerPrefs.GetInt("spotlight3")
    };
    if (!spotlightPlayerIds.Contains(0))
      return spotlightPlayerIds;
    SpotlightController.Instance.RefreshAllMainSpotlight();
    return SpotlightPlayers.GetCurrentSpotlightPlayerIDs();
  }

  public static List<PlayerData> GetCurrentSpotlightPlayers()
  {
    List<int> spotlightPlayerIds = SpotlightPlayers.GetCurrentSpotlightPlayerIDs();
    List<PlayerData> spotlightPlayers = new List<PlayerData>();
    spotlightPlayers.Add(Game.playerData(spotlightPlayerIds[0]));
    spotlightPlayers.Add(Game.playerData(spotlightPlayerIds[1]));
    spotlightPlayers.Add(Game.playerData(spotlightPlayerIds[2]));
    spotlightPlayers.Add(Game.playerData(spotlightPlayerIds[3]));
    spotlightPlayers.Sort((Comparison<PlayerData>) ((a, b) =>
    {
      int playerValueSpotlight = Player.GetCreditPlayerValueSpotlight(a.ValueForShop);
      return Player.GetCreditPlayerValueSpotlight(b.ValueForShop).CompareTo(playerValueSpotlight);
    }));
    return spotlightPlayers;
  }

  public static List<int> GetCurrentYouthSpotlightPlayerIDs()
  {
    List<int> spotlightPlayerIds = new List<int>();
    spotlightPlayerIds.Add(PlayerPrefs.GetInt("spotlightspecialYouth"));
    spotlightPlayerIds.Add(PlayerPrefs.GetInt("spotlight1Youth"));
    spotlightPlayerIds.Add(PlayerPrefs.GetInt("spotlight2Youth"));
    spotlightPlayerIds.Add(PlayerPrefs.GetInt("spotlight3Youth"));
    if (!spotlightPlayerIds.Contains(0))
      return spotlightPlayerIds;
    SpotlightController.Instance.RefreshAllYouthSpotlight();
    return spotlightPlayerIds;
  }

  public static List<PlayerData> GetCurrentYouthSpotlightPlayers()
  {
    List<int> spotlightPlayerIds = SpotlightPlayers.GetCurrentYouthSpotlightPlayerIDs();
    List<PlayerData> spotlightPlayers = new List<PlayerData>();
    spotlightPlayers.Add(Game.playerData(spotlightPlayerIds[0]));
    spotlightPlayers.Add(Game.playerData(spotlightPlayerIds[1]));
    spotlightPlayers.Add(Game.playerData(spotlightPlayerIds[2]));
    spotlightPlayers.Add(Game.playerData(spotlightPlayerIds[3]));
    spotlightPlayers.Sort((Comparison<PlayerData>) ((a, b) =>
    {
      int playerValueSpotlight = Player.GetCreditPlayerValueSpotlight(a.ValueForShop);
      return Player.GetCreditPlayerValueSpotlight(b.ValueForShop).CompareTo(playerValueSpotlight);
    }));
    return spotlightPlayers;
  }

  private static int GenerateSpecialPlayerForSpotlight(int minAge, int maxAge)
  {
    List<int> list = TransfersController.instance.BigPlayers.PlayersList.AgeRange(minAge, maxAge).List;
    list.Shuffle<int>();
    for (int index = 0; index < list.Count; ++index)
    {
      PlayerData playerData = Game.playerData(list[index]);
      int age = playerData.Age;
      if (age >= minAge && age <= maxAge && playerData.IsPlayerSuitableForSpotlight(90))
        return playerData.Id;
    }
    return 0;
  }

  private static List<int> GetSuitablePlayersList(int averageRating, int minAge, int maxAge)
  {
    List<CountryAssociationID> chosenCountries = Game.instance.ChosenCountries;
    List<short> continentalClubs = SpotlightPlayers.GetContinentalClubs();
    List<int> suitablePlayersList = new List<int>();
    int minRating = averageRating;
    do
    {
      foreach (Club club in Game.instance.g_ClubData.Values)
      {
        if ((chosenCountries.Contains(club.AssociationId) || continentalClubs.Contains(club.ID)) && !club.IsUserManaged)
        {
          foreach (PlayerData player in (ReadOnlyList<PlayerData>) club.squad.Players)
          {
            if (!suitablePlayersList.Contains(player.Id))
            {
              int age = player.Age;
              if (age >= minAge && age <= maxAge && player.IsPlayerSuitableForSpotlight(minRating))
                suitablePlayersList.Add(player.Id);
            }
          }
        }
      }
      --minRating;
    }
    while (suitablePlayersList.Count < 40);
    return suitablePlayersList;
  }

  private static List<short> GetContinentalClubs()
  {
    List<short> continentalClubs = new List<short>();
    foreach (Competition competition in Game.instance.g_competitions.Values)
    {
      if (competition != null)
        continentalClubs.AddRange((IEnumerable<short>) competition.ClubIDs);
    }
    return continentalClubs;
  }
}
