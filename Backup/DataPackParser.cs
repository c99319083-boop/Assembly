// Decompiled with JetBrains decompiler
// Type: DataPackParser
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using DataPackClasses;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

#nullable disable
public class DataPackParser
{
  private static DataPackType dataPackType;

  public static short MaxNamePackClubDataID { get; private set; }

  public static int MaxNamePackPlayerDataID { get; private set; }

  public static void UnloadLoadedDataPack()
  {
    DataPackParser.UnloadPlayerNames();
    DataPackParser.UnloadClubNames();
    DataPackParser.UnloadLeagueNames();
    DataPackParser.UnloadStadiumNames();
    DataPackParser.UnloadManagerNames();
    DataPackParser.UnloadCupNames();
    DataPackParser.UnloadInternationalTeamNames();
    DataPackParser.UnloadInternationalCupNames();
  }

  public static void ProcessNamePackData(Stream s = null, DataPackType type = DataPackType.Normal)
  {
    DataPackParser.dataPackType = type;
    if (DataPackParser.dataPackType == DataPackType.Normal)
    {
      DataPackParser.MaxNamePackClubDataID = (short) 0;
      DataPackParser.MaxNamePackPlayerDataID = 0;
    }
    using (StreamReader reader1 = new StreamReader(s))
    {
      using (JsonReader reader2 = (JsonReader) new JsonTextReader((TextReader) reader1))
      {
        JsonSerializer jsonSerializer = new JsonSerializer();
        try
        {
          Rootobject parsedContent = jsonSerializer.Deserialize<Rootobject>(reader2);
          DataPackParser.ApplyDataPackToPlayers(parsedContent);
          DataPackParser.ApplyDataPackToClubs(parsedContent);
          DataPackParser.ApplyDataPackToLeagues(parsedContent);
          DataPackParser.ApplyDataPackToStadiums(parsedContent);
          DataPackParser.ApplyDataPackToManagers(parsedContent);
          DataPackParser.ApplyDataPackToCups(parsedContent);
          DataPackParser.ApplyDataPackToInternationalTeams(parsedContent);
          DataPackParser.ApplyDataPackToInternationalCups(parsedContent);
        }
        catch (Exception ex)
        {
          throw;
        }
      }
    }
  }

  public static void FillUnsetNames()
  {
    DataPackSection unsetSections = DataPackParser.GetUnsetSections();
    if (unsetSections.HasFlag((Enum) DataPackSection.Players) || unsetSections.HasFlag((Enum) DataPackSection.Clubs) || unsetSections.HasFlag((Enum) DataPackSection.Managers) || unsetSections.HasFlag((Enum) DataPackSection.InternationalTeams))
    {
      using (MemoryStream s = new MemoryStream((Resources.Load("default_datapack") as TextAsset).bytes))
        DataPackParser.FillUnsetNamesFromDefaultPack((Stream) s, unsetSections);
    }
    if (unsetSections.HasFlag((Enum) DataPackSection.Leagues) || unsetSections.HasFlag((Enum) DataPackSection.Stadiums) || unsetSections.HasFlag((Enum) DataPackSection.Cups) || unsetSections.HasFlag((Enum) DataPackSection.InternationalCups))
      DataPackParser.ApplyHardCodedDefaultPackData(true);
    DataPackParser.FillMissingNames();
  }

  public static DataPackSection GetUnsetSections()
  {
    DataPackSection unsetSections = DataPackSection.None;
    if (DataPackParser.HasUnsetPlayerNames())
      unsetSections |= DataPackSection.Players;
    if (DataPackParser.HasUnsetClubNames())
      unsetSections |= DataPackSection.Clubs;
    if (DataPackParser.HasUnsetLeagueNames())
      unsetSections |= DataPackSection.Leagues;
    if (DataPackParser.HasUnsetStadiumNames())
      unsetSections |= DataPackSection.Stadiums;
    if (DataPackParser.HasUnsetManagerNames())
      unsetSections |= DataPackSection.Managers;
    if (DataPackParser.HasUnsetCupNames())
      unsetSections |= DataPackSection.Cups;
    if (DataPackParser.HasUnsetInternationalTeamNames())
      unsetSections |= DataPackSection.InternationalTeams;
    if (DataPackParser.HasUnsetInternationalCupNames())
      unsetSections |= DataPackSection.InternationalCups;
    return unsetSections;
  }

  public static void FillMissingNames()
  {
    foreach (Club club in Game.instance.g_ClubData.Values)
    {
      if (string.IsNullOrEmpty(club.Name))
        club.Name = "Club " + club.ID.ToString();
    }
    foreach (LeagueData leagueData in Game.instance.g_UnplayableLeagueData.Values)
    {
      if (string.IsNullOrEmpty(leagueData.Name))
        leagueData.Name = "League " + leagueData.Id.ToString();
    }
  }

  private static void FillUnsetNamesFromDefaultPack(Stream s, DataPackSection sections)
  {
    DataPackParser.dataPackType = DataPackType.Additive;
    using (StreamReader reader1 = new StreamReader(s))
    {
      using (JsonReader reader2 = (JsonReader) new JsonTextReader((TextReader) reader1))
      {
        Rootobject parsedContent = new JsonSerializer().Deserialize<Rootobject>(reader2);
        if (sections.HasFlag((Enum) DataPackSection.Players))
          DataPackParser.ApplyDataPackToPlayers(parsedContent, true);
        if (sections.HasFlag((Enum) DataPackSection.Clubs))
          DataPackParser.ApplyDataPackToClubs(parsedContent, true);
        if (sections.HasFlag((Enum) DataPackSection.Managers))
          DataPackParser.ApplyDataPackToManagers(parsedContent, true);
        if (!sections.HasFlag((Enum) DataPackSection.InternationalTeams))
          return;
        DataPackParser.ApplyDataPackToInternationalTeams(parsedContent, true);
      }
    }
  }

  private static void ApplyDataPackToPlayers(Rootobject parsedContent, bool unsetNamesOnly = false)
  {
    if (parsedContent == null)
      return;
    foreach (Playerdata playerdata in parsedContent.PlayerData)
    {
      int playerId;
      PlayerData playerData;
      if (Game.instance.WikiIDToPlayerID.TryGetValue(playerdata.ID, out playerId) && Game.instance.g_PlayerData.TryGetValue(playerId, out playerData) && (!unsetNamesOnly || string.IsNullOrEmpty(playerData.Forename) || string.IsNullOrEmpty(playerData.Surname)))
      {
        int id = playerdata.ID;
        string forenameString = playerdata.Forename ?? "";
        string surNameString = playerdata.Surname ?? "";
        string urlString = !DataPackParser.IsLicensedPack ? playerdata.ImageURL ?? "" : $"{DataPackParser.LicensedPackPlayersBaseUrl}/player/{id}.png";
        playerData.LoadNamePack(forenameString, surNameString, urlString);
        if (DataPackParser.dataPackType == DataPackType.Normal && id > DataPackParser.MaxNamePackPlayerDataID)
          DataPackParser.MaxNamePackPlayerDataID = id;
      }
    }
  }

  private static void ApplyDataPackToClubs(Rootobject parsedContent, bool unsetNamesOnly = false)
  {
    if (parsedContent.ClubData == null)
      return;
    foreach (Clubdata clubdata in parsedContent.ClubData)
    {
      short clubId;
      Club club;
      if (Game.instance.WikiIDToClubID.TryGetValue(clubdata.ID, out clubId) && Game.instance.g_ClubData.TryGetValue((int) clubId, out club) && (!unsetNamesOnly || string.IsNullOrEmpty(club.Name)))
      {
        short id = clubdata.ID;
        string nameString = clubdata.Name ?? "";
        string shortNameString = clubdata.ShortName ?? "";
        string fileUrlString = !DataPackParser.IsLicensedPack ? clubdata.ImageURL ?? "" : $"{DataPackParser.LicensedPackBaseUrl}/clubs/{id}.png";
        club.LoadNamePack(nameString, shortNameString, fileUrlString);
        if (DataPackParser.dataPackType == DataPackType.Normal && (int) id > (int) DataPackParser.MaxNamePackClubDataID)
          DataPackParser.MaxNamePackClubDataID = id;
      }
    }
  }

  private static void ApplyDataPackToLeagues(Rootobject parsedContent)
  {
    if (parsedContent.LeagueData == null)
      return;
    foreach (Leaguedata leaguedata in parsedContent.LeagueData)
    {
      LeagueData leagueData;
      if (Game.instance.g_LeagueData.TryGetValue(leaguedata.ID, out leagueData) || Game.instance.g_UnplayableLeagueData.TryGetValue(leaguedata.ID, out leagueData))
      {
        eLeagueDataId id = leaguedata.ID;
        string nameString = leaguedata.Name ?? "";
        string photoURLString = !DataPackParser.IsLicensedPack ? leaguedata.ImageURL ?? "" : $"{DataPackParser.LicensedPackBaseUrl}/leagues/{(int) id}.png";
        leagueData.LoadNamePack(nameString, photoURLString);
      }
    }
  }

  private static void ApplyDataPackToStadiums(Rootobject parsedContent)
  {
    if (parsedContent.StadiumData == null)
      return;
    foreach (Stadiumdata stadiumdata in parsedContent.StadiumData)
    {
      int key;
      StadiumData stadiumData;
      if (Game.instance.g_StadiumDataIDLookup.TryGetValue(stadiumdata.ID, out key) && Game.instance.g_StadiumData.TryGetValue(key, out stadiumData))
      {
        string nameString = stadiumdata.Name ?? "";
        stadiumData.LoadNamePack(nameString);
      }
    }
  }

  private static void ApplyDataPackToManagers(Rootobject parsedContent, bool unsetNamesOnly = false)
  {
    if (parsedContent.ManagerData == null)
      return;
    foreach (Managerdata managerdata in parsedContent.ManagerData)
    {
      int key;
      ManagerData managerData;
      if (Game.instance.ManagerController.ManagerWikiIdLookup.TryGetValue(managerdata.ID, out key) && Game.instance.ManagerController.ManagerDataList.TryGetValue(key, out managerData) && (!unsetNamesOnly || string.IsNullOrEmpty(managerData.Forename) || string.IsNullOrEmpty(managerData.Surname)))
      {
        string forenameString = managerdata.Forename ?? "";
        string surNameString = managerdata.Surname ?? "";
        string photoUrlString = managerdata.ImageURL ?? "";
        managerData.LoadNamePack(forenameString, surNameString, photoUrlString);
      }
    }
  }

  private static void ApplyDataPackToCups(Rootobject parsedContent)
  {
    if (parsedContent.CupData == null)
      return;
    foreach (Cupdata cupdata in parsedContent.CupData)
    {
      int id = cupdata.ID;
      string nameString = cupdata.Name ?? "";
      string logoFileUrl = cupdata.ImageURL ?? "";
      CupData cupData;
      if (Game.instance.g_CupData.TryGetValue(id, out cupData))
      {
        cupData.LoadNamePack(nameString, logoFileUrl);
        if (id == 105)
          Game.instance.g_competitions[CompetitionID.ScottishLeagueCup].LoadNamePack(nameString, logoFileUrl);
      }
      else
      {
        switch ((CupID) id)
        {
          case CupID.FifaWorldCup:
            Game.instance.g_competitions[CompetitionID.FifaWorldCup].LoadNamePack(nameString, logoFileUrl);
            continue;
          case CupID.ClubWorldCup:
            Game.instance.g_competitions[CompetitionID.ClubWorldCup].LoadNamePack(nameString, logoFileUrl);
            continue;
          case CupID.Euros:
            Game.instance.g_competitions[CompetitionID.Euros].LoadNamePack(nameString, logoFileUrl);
            continue;
          case CupID.CopaLibertadores:
            Game.instance.g_competitions[CompetitionID.CopaLibertadores].LoadNamePack(nameString, logoFileUrl);
            continue;
          case CupID.UefaChampionsLeague:
            Game.instance.g_competitions[CompetitionID.UefaChampionsLeague].LoadNamePack(nameString, logoFileUrl);
            continue;
          case CupID.AfcChampionsLeague:
            Game.instance.g_competitions[CompetitionID.AfcChampionsLeague].LoadNamePack(nameString, logoFileUrl);
            continue;
          case CupID.AfcAsianCup:
            Game.instance.g_competitions[CompetitionID.AfcAsianCup].LoadNamePack(nameString, logoFileUrl);
            continue;
          case CupID.CopaAmerica:
            Game.instance.g_competitions[CompetitionID.CopaAmerica].LoadNamePack(nameString, logoFileUrl);
            continue;
          case CupID.AfricaCupOfNations:
            Game.instance.g_competitions[CompetitionID.AfricaCupOfNations].LoadNamePack(nameString, logoFileUrl);
            continue;
          case CupID.CopaSudamerica:
            Game.instance.g_competitions[CompetitionID.CopaSudamerica].LoadNamePack(nameString, logoFileUrl);
            continue;
          case CupID.UefaEuropaLeague:
            Game.instance.g_competitions[CompetitionID.UefaEuropaLeague].LoadNamePack(nameString, logoFileUrl);
            continue;
          case CupID.UefaSuperCup:
            Game.instance.g_competitions[CompetitionID.UefaSuperCup].LoadNamePack(nameString, logoFileUrl);
            continue;
          case CupID.NorthCentralAmerican:
            Game.instance.g_competitions[CompetitionID.NorthCentralAmerican].LoadNamePack(nameString, logoFileUrl);
            continue;
          case CupID.UefaConferenceLeague:
            Game.instance.g_competitions[CompetitionID.UefaConferenceLeague].LoadNamePack(nameString, logoFileUrl);
            continue;
          default:
            continue;
        }
      }
    }
  }

  private static void ApplyDataPackToInternationalTeams(
    Rootobject parsedContent,
    bool unsetNamesOnly = false)
  {
    if (parsedContent.InternationalData == null)
      return;
    foreach (InternationalData internationalData in parsedContent.InternationalData)
    {
      CountryAssociationID countryIdFromCode = CountryData.GetCountryIDFromCode(internationalData.ID);
      InternationalTeam internationalTeam;
      if (Game.instance.g_InternationalTeam.TryGetValue(countryIdFromCode, out internationalTeam))
      {
        string shortName = internationalData.ShortName ?? "";
        string imageUrl = internationalData.ImageURL ?? "";
        internationalTeam.LoadNamePack(shortName, imageUrl);
      }
    }
  }

  private static void ApplyDataPackToInternationalCups(Rootobject parsedContent)
  {
    if (parsedContent.InternationalCupData == null)
      return;
    foreach (InternationalCupData internationalCupData in parsedContent.InternationalCupData)
    {
      CupData cupData;
      if (Game.instance.g_InternationalCupData.TryGetValue(internationalCupData.ID, out cupData))
      {
        string nameString = internationalCupData.Name ?? "";
        cupData.LoadNamePack(nameString, string.Empty);
      }
    }
  }

  private static bool IsLicensedPack => DataPackParser.dataPackType == DataPackType.Dfl;

  private static string LicensedPackPlayersBaseUrl => "https://cdn.soccerwiki.org/images/dfl/sm26";

  private static string LicensedPackBaseUrl => "https://cdn.soccerwiki.org/images/dfl/sm26/logos";

  public static void ApplyHardCodedDefaultPackData(bool unsetNamesOnly = false)
  {
    DataPackParser.ApplyNoDataPackToLeagues(unsetNamesOnly);
    DataPackParser.ApplyNoDataPackToStadiums(unsetNamesOnly);
    DataPackParser.ApplyNoDataPackToCupCompetitions(unsetNamesOnly);
    DataPackParser.ApplyNoDataPackToInternationalCompetitions(unsetNamesOnly);
  }

  private static void ApplyNoDataPackToLeagues(bool unsetNamesOnly = false)
  {
    foreach (KeyValuePair<eLeagueDataId, LeagueData> keyValuePair in Game.instance.g_LeagueData)
    {
      eLeagueDataId key = keyValuePair.Key;
      if (!unsetNamesOnly || string.IsNullOrEmpty(Game.instance.g_LeagueData[key].Name))
      {
        string nationality = Game.instance.g_CountryData[(int) keyValuePair.Value.AssociationID].Nationality;
        Game.instance.g_LeagueData[key].Name = $"{nationality} {Translation.GetText("league")} {keyValuePair.Value.Division.ToString()}";
        Game.instance.g_LeagueData[key].PhotoFilename = "";
      }
    }
  }

  private static void ApplyNoDataPackToStadiums(bool unsetNamesOnly = false)
  {
    foreach (Club club in Game.instance.g_ClubData.Values)
    {
      StadiumData stadiumData;
      if (Game.instance.g_StadiumData.TryGetValue((int) club.StadiumDataId, out stadiumData) && (!unsetNamesOnly || string.IsNullOrEmpty(stadiumData.Name)))
        stadiumData.Name = $"{club.Name} {Translation.GetText("stadium")}";
    }
    foreach (StadiumData stadiumData in Game.instance.g_StadiumData.Values)
    {
      if (string.IsNullOrEmpty(stadiumData.Name))
        stadiumData.Name = $"{Translation.GetText("stadium")} {stadiumData.StadiumID.ToString()}";
    }
  }

  private static void ApplyNoDataPackToCupCompetitions(bool unsetNamesOnly = false)
  {
    DataPackParser.ApplyNoDataPackToDomesticCups(unsetNamesOnly);
    DataPackParser.ApplyNoDataPackToContinentalCups(unsetNamesOnly);
  }

  private static void ApplyNoDataPackToDomesticCups(bool unsetNamesOnly = false)
  {
    foreach (CupData cupData in Game.instance.g_CupData.Values)
    {
      if (!unsetNamesOnly || string.IsNullOrEmpty(cupData.Name))
        cupData.SetDefaultClubCupNamePack();
    }
  }

  private static void ApplyNoDataPackToContinentalCups(bool unsetNamesOnly = false)
  {
    foreach (Competition competition in Game.instance.g_competitions.Values)
    {
      if (!unsetNamesOnly || string.IsNullOrEmpty(competition.Name))
        competition.SetDefaultCompNamePack();
    }
  }

  private static void ApplyNoDataPackToInternationalCompetitions(bool unsetNamesOnly = false)
  {
    foreach (CupData cupData in Game.instance.g_InternationalCupData.Values)
    {
      if (!unsetNamesOnly || string.IsNullOrEmpty(cupData.Name))
        cupData.SetDefaultInternationalCupNamePack();
    }
  }

  private static void UnloadPlayerNames()
  {
    foreach (PlayerData playerData in Game.instance.g_PlayerData.Values)
      playerData.LoadNamePack(string.Empty, string.Empty, string.Empty);
  }

  private static void UnloadClubNames()
  {
    foreach (Club club in Game.instance.g_ClubData.Values)
      club.LoadNamePack(string.Empty, string.Empty, string.Empty);
  }

  private static void UnloadLeagueNames()
  {
    foreach (LeagueData leagueData in Game.instance.g_LeagueData.Values)
      leagueData.LoadNamePack(string.Empty, string.Empty);
    foreach (LeagueData leagueData in Game.instance.g_UnplayableLeagueData.Values)
      leagueData.LoadNamePack(string.Empty, string.Empty);
  }

  private static void UnloadStadiumNames()
  {
    foreach (StadiumData stadiumData in Game.instance.g_StadiumData.Values)
      stadiumData.LoadNamePack(string.Empty);
  }

  private static void UnloadManagerNames()
  {
    foreach (ManagerData managerData in Game.instance.ManagerController.ManagerDataList.Values)
      managerData.LoadNamePack(string.Empty, string.Empty, string.Empty);
  }

  private static void UnloadCupNames()
  {
    foreach (CupData cupData in Game.instance.g_CupData.Values)
      cupData.LoadNamePack(string.Empty, string.Empty);
    foreach (Competition competition in Game.instance.g_competitions.Values)
      competition.LoadNamePack(string.Empty, string.Empty);
  }

  private static void UnloadInternationalTeamNames()
  {
    foreach (InternationalTeam internationalTeam in Game.instance.g_InternationalTeam.Values)
      internationalTeam.LoadNamePack(string.Empty, string.Empty);
  }

  private static void UnloadInternationalCupNames()
  {
    foreach (CupData cupData in Game.instance.g_InternationalCupData.Values)
      cupData.LoadNamePack(string.Empty, string.Empty);
  }

  private static bool HasUnsetPlayerNames()
  {
    foreach (PlayerData playerData in Game.instance.g_PlayerData.Values)
    {
      if (string.IsNullOrEmpty(playerData.Forename) || string.IsNullOrEmpty(playerData.Surname))
        return true;
    }
    return false;
  }

  private static bool HasUnsetClubNames()
  {
    foreach (ClubStaticData clubStaticData in Game.instance.g_ClubData.Values)
    {
      if (string.IsNullOrEmpty(clubStaticData.Name))
        return true;
    }
    return false;
  }

  private static bool HasUnsetLeagueNames()
  {
    foreach (LeagueData leagueData in Game.instance.g_LeagueData.Values)
    {
      if (string.IsNullOrEmpty(leagueData.Name))
        return true;
    }
    foreach (LeagueData leagueData in Game.instance.g_UnplayableLeagueData.Values)
    {
      if (string.IsNullOrEmpty(leagueData.Name))
        return true;
    }
    return false;
  }

  private static bool HasUnsetStadiumNames()
  {
    foreach (StadiumData stadiumData in Game.instance.g_StadiumData.Values)
    {
      if (string.IsNullOrEmpty(stadiumData.Name))
        return true;
    }
    return false;
  }

  private static bool HasUnsetManagerNames()
  {
    foreach (ManagerData managerData in Game.instance.ManagerController.ManagerDataList.Values)
    {
      if (managerData.Id != 0 && (string.IsNullOrEmpty(managerData.Forename) || string.IsNullOrEmpty(managerData.Surname)))
        return true;
    }
    return false;
  }

  private static bool HasUnsetCupNames()
  {
    foreach (CupData cupData in Game.instance.g_CupData.Values)
    {
      if (string.IsNullOrEmpty(cupData.Name))
        return true;
    }
    foreach (Competition competition in Game.instance.g_competitions.Values)
    {
      if (string.IsNullOrEmpty(competition.Name))
        return true;
    }
    return false;
  }

  private static bool HasUnsetInternationalTeamNames()
  {
    foreach (InternationalTeam internationalTeam in Game.instance.g_InternationalTeam.Values)
    {
      if (string.IsNullOrEmpty(internationalTeam.Name))
        return true;
    }
    return false;
  }

  private static bool HasUnsetInternationalCupNames()
  {
    foreach (CupData cupData in Game.instance.g_InternationalCupData.Values)
    {
      if (string.IsNullOrEmpty(cupData.Name))
        return true;
    }
    return false;
  }
}
