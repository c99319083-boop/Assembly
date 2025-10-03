// Decompiled with JetBrains decompiler
// Type: PlayerList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public class PlayerList
{
  public static void Process()
  {
    Game.instance.g_injuredPlayers.Process();
    Game.CurrentUserClubData.squad.Process();
    Game.instance.g_trainingManager.ProcessDaily();
    if (Game.instance.ManagesInternationalTeam)
      Game.CurrentUserManagedAssociation.Process();
    if (Game.instance.CurrentDate.Day != 1)
      return;
    new PlayerContractManager().ExpireContracts();
  }

  public static List<PlayerData> GetPlayersListForTopLoadedDivisions()
  {
    return Game.clubData(Game.instance.managedClub != null ? Game.instance.CurrentManagedClubId : Game.instance.g_startClubID).Country.ContinentId != Continent.Europe ? PlayerList.GetPlayersListForTopLoadedLeagueDivisions() : PlayerList.GetPlayersListForTopLoadedLeagueDivisions(CountryData.TopEuropeanLeagueCountries);
  }

  public static List<PlayerData> GetPlayersListForTopLoadedLeagueDivisions(
    List<CountryAssociationID> includedCountries = null)
  {
    List<PlayerData> loadedLeagueDivisions = new List<PlayerData>();
    foreach (CountryAssociationID chosenCountry in Game.instance.ChosenCountries)
    {
      if (includedCountries == null || includedCountries.Contains(chosenCountry))
      {
        ChosenLeague leagueFromSeason = LeagueList.GetLeagueFromSeason(Game.instance.g_association[chosenCountry].GetTopDivision().Id);
        loadedLeagueDivisions.AddRange((IEnumerable<PlayerData>) leagueFromSeason.BuildAllPlayersList());
      }
    }
    return loadedLeagueDivisions;
  }

  public static List<PlayerData> GetPlayersListForManagedLeague()
  {
    return LeagueList.GetLeagueFromSeason(Club.GetLeagueDataId(Game.instance.managedClub != null ? Game.instance.CurrentManagedClubId : Game.instance.g_startClubID)).BuildAllPlayersList();
  }

  public static void NewSeasonProcess() => PlayerList.RefreshPlayerCachedRatings();

  public static List<PlayerData> AvailablePlayersForAssoc(
    CountryAssociationID associationId,
    Fixture nextFixture,
    bool ignoreAvailability = false)
  {
    CompetitionID competitionID = CompetitionID.None;
    eCompetitionType competitionType = eCompetitionType.None;
    if (nextFixture != (Fixture) null)
    {
      competitionID = nextFixture.CompetitionID;
      competitionType = nextFixture.competitiontype;
    }
    List<PlayerData> source = new List<PlayerData>();
    foreach (PlayerData playerData in Game.instance.g_PlayerData.Values)
    {
      if (playerData.CountryDataId == associationId && !playerData.IsRetired && !playerData.IsRetiring | ignoreAvailability && !playerData.IsInjured | ignoreAvailability && !playerData.IsSuspendedInternational(competitionType, competitionID) | ignoreAvailability && !InternationalController.Instance.PlayerController.IsRetired(playerData.Id))
        source.Add(playerData);
    }
    return source.OrderByDescending<PlayerData, byte>((Func<PlayerData, byte>) (x => x.RatingQuick)).ThenByDescending<PlayerData, byte>((Func<PlayerData, byte>) (x => x.SupposedPotential)).ToList<PlayerData>();
  }

  public static void InitRGYBCodes()
  {
    foreach (PlayerData playerData in Game.instance.g_PlayerData.Values)
    {
      short parentClubId = playerData.ParentClubId;
      if (parentClubId != (short) -1)
      {
        RGYBCode rgybCode = Game.clubData(parentClubId).RGYBCode;
        playerData.RGYBCode = RGYBCodeHelpers.GetRandomWeightedRGYBCode(rgybCode);
        if (playerData.RGYBCode == RGYBCodeHelpers.GetOppositeCode(rgybCode) && PlayerSquadStatus.Compare(playerData.SquadStatus, ePlayerSquadStatus.FirstTeam) >= 0 && (Game.instance.CurrentDate - playerData.LastTransferDate).TotalDays > 730.0)
          playerData.RGYBCode = RGYBCodeHelpers.GetNextCodeClockwise(playerData.RGYBCode);
      }
      else
        playerData.RGYBCode = RGYBCodeHelpers.GetRandomRGYBCode();
    }
  }

  public static void RefreshPlayerCachedRatings()
  {
    Game.instance.g_PlayerData.RefreshPlayerCachedRatings();
  }
}
