// Decompiled with JetBrains decompiler
// Type: ClubList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class ClubList
{
  private static List<short> GlobalPlayableClubList = new List<short>();

  public static void Init()
  {
    foreach (LeagueData leagueData in Game.instance.g_LeagueData.Values)
    {
      foreach (int clubId in leagueData.ClubIdList)
      {
        bool initUserClub = clubId == (int) Game.instance.g_startClubID;
        Game.clubData((short) clubId).Init(initUserClub);
      }
    }
  }

  public static void InitRGYBCodes()
  {
    foreach (Club club in Game.instance.g_ClubData.Values)
      club.RGYBCode = RGYBCodeHelpers.GetRandomRGYBCode();
  }

  internal static void InitTransferAI()
  {
    foreach (Club club in Game.instance.g_ClubData.Values)
    {
      club.TransferAI.Setup(club.squad, FormationHelperFactory.GetFormationHelper(club.TeamFormation));
      club.TransferAI.Init();
    }
  }

  internal static void NewSeasonProcess()
  {
    foreach (Club club in Game.instance.g_ClubData.Values)
      club.squad.Sort();
    foreach (LeagueData leagueData in Game.instance.g_LeagueData.Values)
    {
      foreach (short clubId in leagueData.ClubIdList)
      {
        Club club = Game.clubData(clubId);
        club.RefreshAfterSquadChange();
        club.NewSeason();
      }
    }
  }

  public static Dictionary<short, short> GetClubInGameAndWikiIDs()
  {
    Dictionary<short, short> inGameAndWikiIds = new Dictionary<short, short>();
    foreach (Club club in Game.instance.g_ClubData.Values)
      inGameAndWikiIds.Add(club.WikiId, club.ID);
    return inGameAndWikiIds;
  }

  public static List<short> BuildSelectedCountriesClubList()
  {
    List<short> shortList = new List<short>();
    foreach (LeagueData leagueData in Game.instance.g_LeagueData.Values)
    {
      if (Game.instance.ChosenCountries.Contains(leagueData.AssociationID))
      {
        foreach (short clubId in leagueData.ClubIdList)
          shortList.Add(clubId);
      }
    }
    return shortList;
  }

  public static List<short> GetGlobalPlayableClubList()
  {
    ClubList.GlobalPlayableClubList.Clear();
    foreach (LeagueData leagueData in Game.instance.g_LeagueData.Values)
    {
      foreach (short clubId in leagueData.ClubIdList)
        ClubList.GlobalPlayableClubList.Add(clubId);
    }
    return ClubList.GlobalPlayableClubList;
  }

  public static List<short> GetAllPlayableClubsForContinent(Continent continent)
  {
    List<short> clubsForContinent = new List<short>();
    foreach (LeagueData leagueData in Game.instance.g_LeagueData.Values)
    {
      if (leagueData.Country.ContinentId == continent)
      {
        foreach (short clubId in leagueData.ClubIdList)
          clubsForContinent.Add(clubId);
      }
    }
    return clubsForContinent;
  }

  public static List<short> GetAllPlayableClubsFromUKAndIreland()
  {
    List<short> fromUkAndIreland = new List<short>();
    foreach (LeagueData leagueData in Game.instance.g_LeagueData.Values)
    {
      if (CountryData.UkAndIreland.Contains(leagueData.AssociationID))
      {
        foreach (short clubId in leagueData.ClubIdList)
          fromUkAndIreland.Add(clubId);
      }
    }
    return fromUkAndIreland;
  }

  public static List<short> GetAllUnPlayableClubsForAssoc(CountryAssociationID associd)
  {
    List<short> playableClubsForAssoc = new List<short>();
    Dictionary<eLeagueDataId, LeagueData> unplayableLeagueData = Game.instance.g_UnplayableLeagueData;
    foreach (Club club in Game.instance.g_ClubData.Values)
    {
      if (club.AssociationId == associd && (club.LeagueID == eLeagueDataId.NoLeague || unplayableLeagueData.ContainsKey(club.LeagueID)))
        playableClubsForAssoc.Add(club.ID);
    }
    return playableClubsForAssoc;
  }

  public static List<int> BuildNonManagedClubsTransferList(int maxRating = 90)
  {
    List<int> intList = new List<int>();
    foreach (Club club in Game.instance.g_ClubData.Values)
    {
      if (!club.IsUserManaged)
      {
        foreach (int transfer in club.TransferList)
        {
          PlayerData playerData = Game.playerData(transfer);
          if (!intList.Contains(transfer) && (int) playerData.GetRating() < maxRating && !int.TryParse(playerData.ShortName, out int _))
            intList.Add(transfer);
        }
      }
    }
    return intList;
  }

  internal static void InitProfileLists(bool createOriginalProfile = false)
  {
    foreach (Club clubData in Game.instance.g_ClubData.Values)
      clubData.profile.Update(clubData, createOriginalProfile);
  }

  public static void PrepareForFirstSeason()
  {
    foreach (LeagueData leagueData in Game.instance.g_LeagueData.Values)
    {
      foreach (Club club in leagueData.Clubs)
      {
        club.SquadHealthCheck(emergencySigningType: Club.EmergencySigningType.Respawn);
        club.FirstSeason();
      }
    }
  }
}
