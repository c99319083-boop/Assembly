// Decompiled with JetBrains decompiler
// Type: PlayerConcernEventFactory
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public static class PlayerConcernEventFactory
{
  public static PlayerEvent CreateConcernEvent(PlayerConcern playerConcern, int playerID)
  {
    if (playerConcern.GetType() == typeof (PlayerConcernGameTime))
      return playerConcern.IsMaxLevelConcern ? (PlayerEvent) new ConcernTransferRequestEvent(playerID) : (PlayerEvent) new ConcernGameTimeEvent(playerID);
    if (playerConcern.GetType() == typeof (PlayerConcernContractWage))
      return (PlayerEvent) new ConcernContractWageEvent(playerID);
    if (playerConcern.GetType() == typeof (PlayerConcernManagerRelationship))
      return (PlayerEvent) new ConcernTransferRequestEvent(playerID);
    if (playerConcern.GetType() == typeof (PlayerConcernClubStatus))
      return playerConcern.IsMaxLevelConcern ? (PlayerEvent) new ConcernTransferRequestEvent(playerID) : (PlayerEvent) new ConcernClubStatusEvent(playerID);
    if (playerConcern.GetType() == typeof (PlayerConcernSquadStatusExtra))
    {
      switch (((PlayerConcernSquadStatusExtra) playerConcern).ConcernReason)
      {
        case ConcernReasonType.SquadStatusNotNeeded:
          return (PlayerEvent) new ConcernNotNeededEvent(playerID);
        case ConcernReasonType.SquadStatusLowForAge:
          return (PlayerEvent) new ConcernSquadStatusTooLowEvent(playerID);
        case ConcernReasonType.GameTimeHighForSquadStatus:
          return (PlayerEvent) new ConcernGameTimeTooHighEvent(playerID);
      }
    }
    return (PlayerEvent) null;
  }
}
