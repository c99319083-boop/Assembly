// Decompiled with JetBrains decompiler
// Type: PlayerRespawnClubManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class PlayerRespawnClubManager
{
  private List<short> clubsForUKAndIrelandRespawns;
  private List<short> clubsForAfricanRespawns;
  private Dictionary<Continent, List<short>> clubsForContinents = new Dictionary<Continent, List<short>>();

  public List<short> SuitableClubsForRespawn(PlayerData player)
  {
    this.InitialiseIfNeeded();
    List<short> shortList = Game.instance.g_association[player.CountryDataId].GetClubIdList();
    if (shortList.Count == 0)
      shortList = this.SuitableClubsOutsideHomeNation(player.CountryDataId);
    return shortList;
  }

  private void InitialiseIfNeeded()
  {
    if (this.clubsForUKAndIrelandRespawns != null)
      return;
    this.SetClubsForUKAndIrelandRespawns();
    this.SetClubsForAfricanRespawns();
    this.SetClubsForContinents();
  }

  private List<short> SuitableClubsOutsideHomeNation(CountryAssociationID countryId)
  {
    CountryData countryData = Game.instance.g_CountryData[(int) countryId];
    return !CountryData.UkAndIreland.Contains(countryId) ? (countryData.ContinentId != Continent.Africa ? this.clubsForContinents[countryData.ContinentId] : this.clubsForAfricanRespawns) : this.clubsForUKAndIrelandRespawns;
  }

  private void SetClubsForUKAndIrelandRespawns()
  {
    this.clubsForUKAndIrelandRespawns = ClubList.GetAllPlayableClubsFromUKAndIreland();
  }

  private void SetClubsForAfricanRespawns()
  {
    this.clubsForAfricanRespawns = ClubList.GetAllPlayableClubsForContinent(Continent.Europe);
    this.clubsForAfricanRespawns.AddRange((IEnumerable<short>) Game.instance.g_association[CountryAssociationID.USA].GetClubIdList());
  }

  private void SetClubsForContinents()
  {
    foreach (Continent continent in Enum.GetValues(typeof (Continent)))
      this.clubsForContinents.Add(continent, ClubList.GetAllPlayableClubsForContinent(continent));
  }
}
