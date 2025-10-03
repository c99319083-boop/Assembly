// Decompiled with JetBrains decompiler
// Type: PlayerSuspensions
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class PlayerSuspensions
{
  public Dictionary<int, int> MatchBan { get; set; } = new Dictionary<int, int>();

  public Dictionary<int, int> YellowCards { get; set; } = new Dictionary<int, int>();

  public PlayerSuspensionsConfig Config { get; set; } = new PlayerSuspensionsConfig();

  public void Configure(PlayerSuspensionsConfig config) => this.Config = config;

  public bool IsPlayerSuspended(int playerId) => this.MatchBan.ContainsKey(playerId);

  public void AddRedCardBan(int playerId)
  {
    this.MatchBan.Add(playerId, this.Config.RedCardBanLength);
  }

  public void AddTwoYellowCardInMatchBan(int playerId)
  {
    this.MatchBan.Add(playerId, this.Config.TwoYellowCardInMatchBanLength);
  }

  public void AddBan(int playerId, int length)
  {
    if (this.MatchBan.ContainsKey(playerId))
      this.MatchBan[playerId] += length;
    else
      this.MatchBan.Add(playerId, length);
  }

  public void AddYellowCard(int playerId)
  {
    if (this.YellowCards.ContainsKey(playerId))
      this.YellowCards[playerId]++;
    else
      this.YellowCards.Add(playerId, 1);
    if (this.YellowCards[playerId] < this.Config.NumYellowCardsForBan)
      return;
    this.MatchBan.Add(playerId, this.Config.YellowCardsBanLength);
    this.YellowCards.Remove(playerId);
  }

  public void ReduceMatchBans(PlayerSquad players)
  {
    for (int key = 0; key < players.Count; ++key)
    {
      int id = players[key].Id;
      if (this.MatchBan.ContainsKey(id))
      {
        if (this.MatchBan[id] > 1)
          this.MatchBan[id]--;
        else
          this.MatchBan.Remove(id);
      }
    }
  }

  public void ReduceMatchBans(int playerID)
  {
    if (!this.MatchBan.ContainsKey(playerID))
      return;
    if (this.MatchBan[playerID] > 1)
      this.MatchBan[playerID]--;
    else
      this.MatchBan.Remove(playerID);
  }

  public int MatchBanCount(int playerID) => this.MatchBan[playerID];

  public void ResetYellowCards() => this.YellowCards.Clear();

  public void ResetYellowCardsAndBans()
  {
    this.YellowCards.Clear();
    this.MatchBan.Clear();
  }
}
