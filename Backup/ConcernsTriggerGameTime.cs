// Decompiled with JetBrains decompiler
// Type: ConcernsTriggerGameTime
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class ConcernsTriggerGameTime : ConcernsTrigger
{
  public const int MaxClubIncreases = 2;

  public override ConcernType PlayerConcernType => ConcernType.GameTime;

  protected override bool IsTriggerPoint => false;

  protected override void ProcessTriggerPoint()
  {
    PlayerConcernsDebugger.Log((IPlayerConcernDebug) this, "ProcessTriggerPoint() running checks for user club and process now");
    this.AddToQueue(new List<short>()
    {
      Game.GetCurrentUserClubID()
    }, 0);
  }

  public override void RunConcernChecks(short clubId)
  {
    if ((int) clubId != (int) Game.instance.CurrentManagedClubId)
      return;
    int num = 0;
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) Game.CurrentUserClubData.squad.Players)
    {
      if (!player.IsOnLoan && !player.IsInjured)
      {
        PlayerConcernGameTime playerGameTime = player.ConcernsManagedClub.PlayerGameTime;
        int concern = (int) playerGameTime.GetConcern();
        playerGameTime.Process(player);
        if ((int) playerGameTime.GetConcern() > concern)
          ++num;
        if (num >= 2)
          break;
      }
    }
  }
}
