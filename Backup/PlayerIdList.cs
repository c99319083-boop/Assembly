// Decompiled with JetBrains decompiler
// Type: PlayerIdList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public class PlayerIdList
{
  internal System.Collections.Generic.List<int> List { get; set; } = new System.Collections.Generic.List<int>();

  public int this[int i] => this.List[i];

  internal bool Contains(int playerId) => this.List.Contains(playerId);

  internal void Clear() => this.List.Clear();

  internal int Count => this.List.Count;

  internal void Shuffle() => this.List.Shuffle<int>();

  internal global::PlayerData PlayerData(int idx) => Game.playerData(this.List[idx]);

  internal System.Collections.Generic.List<int> ByValue()
  {
    return this.List.OrderByDescending<int, int>((Func<int, int>) (id => Game.playerData(id).Value)).ToList<int>();
  }

  internal void AddRange(IEnumerable<int> playerIds, bool allowRecentlySignedPlayers = false)
  {
    foreach (int playerId in playerIds)
      this.Add(playerId, allowRecentlySignedPlayers);
  }

  internal bool Add(int playerId, bool allowRecentlySignedPlayers = false)
  {
    bool flag = false;
    global::PlayerData playerData = Game.playerData(playerId);
    if (!this.List.Contains(playerId) && !playerData.IsRetiring && (allowRecentlySignedPlayers || !playerData.HasBeenTransferedRecently))
    {
      this.List.Add(playerId);
      flag = true;
    }
    return flag;
  }

  internal PlayerIdList ForGDMA(ePlayerPosition position)
  {
    PlayerIdList playerIdList = new PlayerIdList();
    for (int index = 0; index < this.List.Count; ++index)
    {
      if (this.PlayerData(index).PrimaryRole == position)
        playerIdList.Add(index);
    }
    return playerIdList;
  }

  internal PlayerIdList ForAssociationPositionRatingRange(
    CountryAssociationID associationId,
    PlayerPosition position,
    byte minRating,
    byte maxRating,
    bool addManagedClubPlayers = false)
  {
    PlayerIdList playerIdList = new PlayerIdList();
    for (int index = 0; index < this.List.Count; ++index)
    {
      global::PlayerData playerData = this.PlayerData(index);
      if (playerData.HasClub && playerData.ClubData.AssociationId == associationId && playerData.PositionMask == position && playerData.CacheRating.WithinRange(minRating, maxRating) && (addManagedClubPlayers || !playerData.ClubData.IsUserManaged))
        playerIdList.Add(this.List[index]);
    }
    return playerIdList;
  }

  internal PlayerIdList ForPosition(PlayerPosition position)
  {
    PlayerIdList playerIdList = new PlayerIdList();
    for (int index = 0; index < this.List.Count; ++index)
    {
      if (this.PlayerData(index).PositionMask == position)
        playerIdList.Add(index);
    }
    return playerIdList;
  }

  internal PlayerIdList ForAssociation(CountryAssociationID associationId)
  {
    PlayerIdList playerIdList = new PlayerIdList();
    for (int index = 0; index < this.List.Count; ++index)
    {
      if (this.PlayerData(index).ClubData.AssociationId == associationId)
        playerIdList.Add(this.List[index]);
    }
    return playerIdList;
  }

  internal PlayerIdList ForLeague(eLeagueDataId leagueId)
  {
    PlayerIdList playerIdList = new PlayerIdList();
    for (int index = 0; index < this.List.Count; ++index)
    {
      if (this.PlayerData(index).ClubData.LeagueID == leagueId)
        playerIdList.Add(this.List[index]);
    }
    return playerIdList;
  }

  internal PlayerIdList RatingRange(byte minRating, byte maxRating)
  {
    PlayerIdList playerIdList = new PlayerIdList();
    for (int index = 0; index < this.List.Count; ++index)
    {
      if (this.PlayerData(index).CacheRating.WithinRange(minRating, maxRating))
        playerIdList.Add(this.List[index]);
    }
    return playerIdList;
  }

  internal PlayerIdList AgeRange(int minAge, int maxAge)
  {
    PlayerIdList playerIdList = new PlayerIdList();
    for (int index = 0; index < this.List.Count; ++index)
    {
      if (this.PlayerData(index).Age.WithinRange(minAge, maxAge))
        playerIdList.Add(this.List[index]);
    }
    return playerIdList;
  }

  internal bool Remove(int playerId)
  {
    if (!this.List.Contains(playerId))
      return false;
    this.List.Remove(playerId);
    return true;
  }

  public void RemoveClubPlayers(PlayerSquad squadPlayers)
  {
    foreach (PersonData player in (ReadOnlyList<global::PlayerData>) squadPlayers.Players)
      this.Remove(player.Id);
  }
}
