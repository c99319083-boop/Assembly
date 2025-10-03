// Decompiled with JetBrains decompiler
// Type: ConcernsTriggerClubStatus
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class ConcernsTriggerClubStatus : ConcernsTrigger
{
  private const int RunEveryNDays = 30;
  public ClubStatusConcernData concernData = new ClubStatusConcernData();

  public override ConcernType PlayerConcernType => ConcernType.ClubStatus;

  protected override bool IsTriggerPoint
  {
    get => (Game.instance.CurrentDate - this.dateLastTriggered).Days >= 30;
  }

  protected override void ProcessTriggerPoint()
  {
    PlayerConcernsDebugger.Log((IPlayerConcernDebug) this, "ProcessTriggerPoint() add all leagues to queue");
    List<short> playableClubList = ClubList.GetGlobalPlayableClubList();
    if (this.dateLastTriggered == DateTime.MinValue)
      this.AddToQueue(playableClubList, 0);
    else
      this.AddToQueue(playableClubList, 30);
  }

  public override void RunConcernChecks(short clubId)
  {
    this.concernData.Populate(clubId);
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) Game.clubData(clubId).squad.Players)
    {
      if (!player.IsOnLoan)
        player.Concerns.ClubStatus.Process(player, this.concernData);
    }
  }
}
