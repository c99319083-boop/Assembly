// Decompiled with JetBrains decompiler
// Type: PlayerDataList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class PlayerDataList
{
  internal List<PlayerData> Values { get; set; } = new List<PlayerData>();

  internal int Count => this.Values.Count;

  public PlayerData RandomPlayer => this.Values.RandomElement<PlayerData>();

  public PlayerData this[int id] => this.Values[id];

  public void SetSize(int capacity)
  {
    if (this.Values == null)
      this.Values = new List<PlayerData>(capacity);
    else
      this.Values.Clear();
    for (int index = 0; index < capacity; ++index)
      this.Values.Add((PlayerData) null);
  }

  internal int Add(PlayerData playerData)
  {
    this.Values.Add(playerData);
    this.Values[this.Count - 1].Id = this.Count - 1;
    return this.Count - 1;
  }

  internal bool TryGetValue(int playerId, out PlayerData playerData)
  {
    if (this.Values[playerId] != null)
    {
      playerData = this.Values[playerId];
      return true;
    }
    playerData = (PlayerData) null;
    return false;
  }

  public void AddList(List<PlayerData> squadPlayerData)
  {
    foreach (PlayerData playerData in squadPlayerData)
      this.Values.Add(playerData);
  }

  public void RemoveAt(int loopCount) => this.Values.RemoveAt(loopCount);

  public bool ContainsKey(int playerId)
  {
    return playerId >= 0 && playerId < this.Count && this.Values[playerId] != null;
  }

  public void RefreshPlayerCachedRatings()
  {
    int year = Game.instance.CurrentDate.Year;
    int seed = Game.instance.Random.GetSeed();
    foreach (PlayerData playerData in this.Values)
    {
      if (!playerData.IsRetired)
      {
        playerData.RefreshCachedRating();
        Game.instance.Random.SetSeed((Game.instance.Seed + playerData.Id + year) * 1234 % 32768 /*0x8000*/);
      }
    }
    Game.instance.Random.SetSeed(seed);
  }

  public void InitHiddenAttributes()
  {
    foreach (PlayerData playerData in this.Values)
      playerData.HiddenAttributes.Init(playerData);
  }

  public void PostLoad()
  {
    this.InitNationalityCounts();
    Game.instance.WikiIDToPlayerID = (Dictionary<int, int>) null;
  }

  public void InitNationalityCounts()
  {
    foreach (PlayerData playerData in Game.instance.g_PlayerData.Values)
      playerData.CountryData().PlayerRespawned(playerData);
  }
}
