// Decompiled with JetBrains decompiler
// Type: ConcernsTriggerManagerRelationship
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class ConcernsTriggerManagerRelationship : ConcernsTrigger
{
  public override ConcernType PlayerConcernType => ConcernType.ManagerRelationship;

  protected override bool IsTriggerPoint => true;

  protected override void ProcessTriggerPoint()
  {
    PlayerConcernsDebugger.Log((IPlayerConcernDebug) this, "ProcessTriggerPoint() running checks for user club and process now");
    this.AddToPriorityQueue(Game.GetCurrentUserClubID(), Game.instance.CurrentDate);
  }

  public override void RunConcernChecks(short clubId)
  {
    if ((int) clubId != (int) Game.instance.CurrentManagedClubId)
      return;
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) Game.CurrentUserClubData.squad.Players)
    {
      if (!player.IsOnLoan)
        player.ConcernsManagedClub.ManagerRelationship.Process(player);
    }
  }
}
