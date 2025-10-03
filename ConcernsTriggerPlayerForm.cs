// Decompiled with JetBrains decompiler
// Type: ConcernsTriggerPlayerForm
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class ConcernsTriggerPlayerForm : ConcernsTrigger
{
  public override ConcernType PlayerConcernType => ConcernType.PlayerForm;

  protected override bool IsTriggerPoint => false;

  protected override void ProcessTriggerPoint()
  {
    PlayerConcernsDebugger.Log((IPlayerConcernDebug) this, "ProcessTriggerPoint() adding all selected countries leagues (except user club) to the queue");
    List<short> clubIDs = ClubList.BuildSelectedCountriesClubList();
    clubIDs.Remove(Game.GetCurrentUserClubID());
    this.AddToQueue(clubIDs, 0);
  }

  public override void RunConcernChecks(short clubId)
  {
    if ((int) clubId == (int) Game.instance.CurrentManagedClubId)
    {
      foreach (PlayerData player in (ReadOnlyList<PlayerData>) Game.clubData(clubId).squad.Players)
        player.ConcernsManagedClub.PlayerFormExtra.Process(player);
    }
    else
    {
      foreach (PlayerData player in (ReadOnlyList<PlayerData>) Game.clubData(clubId).squad.Players)
        player.Concerns.PlayerForm.Process(player);
    }
  }
}
