// Decompiled with JetBrains decompiler
// Type: InternationalPlayerController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class InternationalPlayerController
{
  public Dictionary<int, InternationalPlayer> InternationalPlayers { get; set; } = new Dictionary<int, InternationalPlayer>();

  public List<int> InternationalRetiree { get; set; } = new List<int>();

  public InternationalPlayer Get(PlayerData player)
  {
    InternationalPlayer internationalPlayer;
    return this.InternationalPlayers.TryGetValue(player.Id, out internationalPlayer) ? internationalPlayer : (InternationalPlayer) null;
  }

  public bool TryGet(PlayerData player, out InternationalPlayer internationalPlayer)
  {
    return this.InternationalPlayers.TryGetValue(player.Id, out internationalPlayer);
  }

  public bool CreatePlayerIfNeeded(int playerId)
  {
    if (this.InternationalPlayers.ContainsKey(playerId))
      return false;
    this.CreatePlayer(Game.playerData(playerId));
    return true;
  }

  public InternationalPlayer CreateOrGetPlayer(PlayerData player)
  {
    InternationalPlayer player1;
    if (!this.InternationalPlayers.TryGetValue(player.Id, out player1))
      player1 = this.CreatePlayer(player);
    return player1;
  }

  public void RemovePlayer(PlayerData player)
  {
    this.InternationalPlayers.Remove(player.Id);
    this.InternationalRetiree.Remove(player.Id);
  }

  public bool IsRetired(int playerId) => this.InternationalRetiree.Contains(playerId);

  private InternationalPlayer CreatePlayer(PlayerData player)
  {
    InternationalPlayer player1 = new InternationalPlayer()
    {
      ID = player.Id
    };
    this.InternationalPlayers[player.Id] = player1;
    return player1;
  }
}
