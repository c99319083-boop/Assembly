// Decompiled with JetBrains decompiler
// Type: EmergencyPlayerSigning
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class EmergencyPlayerSigning
{
  public static int TrySignPlayer(Club club, PlayerPosition position = PlayerPosition.AnyOutField)
  {
    int num = -1;
    List<int> list = TransfersController.instance.FreeAgentManager.SuitablePlayersForClub(club);
    if (list.Count > 0)
    {
      list.Shuffle<int>();
      foreach (int playerId in list)
      {
        PlayerData playerData = Game.playerData(playerId);
        if (!TransfersController.instance.HasPlayerTransfersInProgress(playerId) && !playerData.IsOnShortList && (position & (PlayerPosition) playerData.PreferredPosition) > PlayerPosition.None)
        {
          TransferPlayer transferPlayer = new TransferPlayer();
          transferPlayer.Type = eType.FreeAgent;
          transferPlayer.ClubBidFromId = club.ID;
          transferPlayer.MakeUnmanagedClubOfferForFreeAgent(playerId);
          num = playerId;
          break;
        }
      }
    }
    if (num == -1)
      num = TransfersController.instance.TryBuyAPlayer(club, position);
    if (num == -1)
      num = EmergencyPlayerSigning.GenerateRespawn(club, position);
    return num;
  }

  public static int GenerateRespawn(Club club, PlayerPosition position = PlayerPosition.AnyOutField)
  {
    return !club.IsUserManaged ? PlayerRespawnController.GiveRespawnToClub(club.ID, (int) position, club.RandomRespawnPotential) : PlayerRespawnController.GiveRespawnToClub(club.ID, (int) position, (byte) 60);
  }
}
