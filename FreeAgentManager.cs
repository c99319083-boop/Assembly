// Decompiled with JetBrains decompiler
// Type: FreeAgentManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using System.Linq;

#nullable disable
public class FreeAgentManager
{
  internal const int PercentChanceTrySign = 90;
  internal const int RatingForGlobalTransfer = 87;

  internal Dictionary<int, FreeAgent> allFreeAgentsList { get; set; } = new Dictionary<int, FreeAgent>();

  internal PlayerIdList AvailablePlayersList { get; } = new PlayerIdList();

  private List<int> suitablePlayersForClub { get; } = new List<int>();

  internal bool IsFreeAgent(int playerId)
  {
    return this.allFreeAgentsList.TryGetValue(playerId, out FreeAgent _);
  }

  internal void Add(PlayerData playerData, short clubId = -1)
  {
    if (this.allFreeAgentsList.ContainsKey(playerData.Id))
      return;
    this.allFreeAgentsList.Add(playerData.Id, new FreeAgent(playerData));
  }

  internal void Remove(int playerId)
  {
    if (!this.allFreeAgentsList.ContainsKey(playerId))
      return;
    this.allFreeAgentsList.Remove(playerId);
  }

  internal void RebuildLists()
  {
    foreach (PlayerData playerData in Game.instance.g_PlayerData.Values)
    {
      if (!playerData.IsRetired && playerData.IsFreeAgent)
        this.Add(playerData);
    }
  }

  internal List<int> SuitablePlayersForClub(Club clubData, PlayerPosition playerPosition = PlayerPosition.Any)
  {
    bool flag = Game.Rand.Next() % 40 == 0;
    this.suitablePlayersForClub.Clear();
    foreach (FreeAgent freeAgent in this.allFreeAgentsList.Values)
    {
      PlayerData playerData = freeAgent.playerData;
      if ((playerPosition & (PlayerPosition) playerData.Position) != PlayerPosition.None && !playerData.PreviousClubs.Contains(clubData.ID) && (flag || playerData.CacheRating >= (byte) 87 || playerData.IsFromOrInSameCountryAs(clubData)) && (playerData.CacheRating >= (byte) 87 || playerData.IsFromOrInSameContinent(clubData.Country.ContinentId)) && !TransfersController.instance.TransferBidManager.PlayerHasTransferBid(playerData.Id) && clubData.TransferAI.IsPlayerSuitable(playerData) == PlayerTransferSuitability.Success && (int) clubData.AverageRating >= (int) playerData.CacheRating - 4)
        this.suitablePlayersForClub.Add(playerData.Id);
    }
    return this.suitablePlayersForClub;
  }

  public void RebuildList()
  {
    foreach (PlayerData playerData in Game.instance.g_PlayerData.Values)
    {
      if (playerData.IsFreeAgent)
        this.Add(playerData);
    }
  }

  public void CheckForPlayersToRetire()
  {
    List<int> list = this.allFreeAgentsList.Keys.ToList<int>();
    for (int index = list.Count - 1; index >= 0; --index)
      this.allFreeAgentsList[list[index]].playerData.ConsiderRetiring();
  }

  internal void GivePlayersToSmallSquads(Club clubData)
  {
    EmergencyPlayerSigning.TrySignPlayer(clubData);
    List<int> list = this.SuitablePlayersForClub(clubData);
    if (list.Count > 0)
      this.TrySignFromList(list, clubData);
    int numPlayers = clubData.NumPlayers;
  }

  internal int TrySignPlayer(Club clubData, PlayerPosition playerPosition = PlayerPosition.AnyOutField)
  {
    int num = -1;
    foreach (int playerId in this.SuitablePlayersForClub(clubData, playerPosition))
    {
      if (!TransfersController.instance.HasPlayerTransfersInProgress(playerId))
      {
        PlayerData playerData = Game.playerData(playerId);
        int age = playerData.Age;
        if (age >= 22)
        {
          if (age > 32 /*0x20*/)
          {
            if (clubData.AssociationId == playerData.CountryDataId)
            {
              int associationId1 = (int) clubData.AssociationId;
              CountryAssociationID? associationId2 = playerData.PreviousClub?.AssociationId;
              int valueOrDefault = (int) associationId2.GetValueOrDefault();
              if (!(associationId1 == valueOrDefault & associationId2.HasValue))
                continue;
            }
            else
              continue;
          }
        }
        else if (clubData.AssociationId != playerData.CountryDataId)
          continue;
        this.SignFreeAgentForClub(playerData.Id, clubData);
        num = playerId;
        break;
      }
    }
    return num;
  }

  private void SignFreeAgentForClub(int playerId, Club clubData)
  {
    TransferPlayer transferPlayer = new TransferPlayer();
    transferPlayer.Type = eType.FreeAgent;
    transferPlayer.ClubBidFromId = clubData.ID;
    transferPlayer.MakeUnmanagedClubOfferForFreeAgent(playerId);
  }

  internal void TrySignFromList(List<int> list, Club clubData, PlayerPosition playerPosition = PlayerPosition.AnyOutField)
  {
    for (int index = 0; index < list.Count; ++index)
    {
      PlayerData playerData = Game.playerData(list[index]);
      if ((playerPosition & (PlayerPosition) playerData.Position) != PlayerPosition.None && !playerData.HasPlayedForClub(clubData.ID) && !TransfersController.instance.HasPlayerTransfersInProgress(playerData.Id))
      {
        this.SignFreeAgentForClub(playerData.Id, clubData);
        if (clubData.NumPlayers > 22)
          break;
      }
    }
  }
}
