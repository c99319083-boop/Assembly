// Decompiled with JetBrains decompiler
// Type: ConcernsTriggerColourCode
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class ConcernsTriggerColourCode : ConcernsTrigger
{
  private const int RunEveryNDays = 365;

  public override ConcernType PlayerConcernType => ConcernType.ColourCode;

  protected override bool IsTriggerPoint
  {
    get => (Game.instance.CurrentDate - this.dateLastTriggered).Days >= 365;
  }

  protected override void ProcessTriggerPoint()
  {
    PlayerConcernsDebugger.Log((IPlayerConcernDebug) this, "ProcessTriggerPoint() add all leagues to queue");
    List<short> playableClubList = ClubList.GetGlobalPlayableClubList();
    if (this.dateLastTriggered == DateTime.MinValue)
      this.AddToQueue(playableClubList, 0);
    else
      this.AddToQueue(playableClubList, 365);
  }

  public override void RunConcernChecks(short clubId)
  {
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) Game.clubData(clubId).squad.Players)
      player.Concerns.ColourCode.Process(player);
  }
}
