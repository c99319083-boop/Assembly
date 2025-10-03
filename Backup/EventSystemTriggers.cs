// Decompiled with JetBrains decompiler
// Type: EventSystemTriggers
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class EventSystemTriggers
{
  public static event Action<int> OnTransferListPlayer;

  public static void TransferListedPlayer(int playerID)
  {
    Action<int> transferListPlayer = EventSystemTriggers.OnTransferListPlayer;
    if (transferListPlayer == null)
      return;
    transferListPlayer(playerID);
  }

  public static event Action<int, ePlayerSquadStatus> OnUpdateSquadStatus;

  public static void UpdatedSquadStatus(int playerID, ePlayerSquadStatus newStatus)
  {
    Action<int, ePlayerSquadStatus> updateSquadStatus = EventSystemTriggers.OnUpdateSquadStatus;
    if (updateSquadStatus == null)
      return;
    updateSquadStatus(playerID, newStatus);
  }
}
