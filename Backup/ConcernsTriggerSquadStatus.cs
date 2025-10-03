// Decompiled with JetBrains decompiler
// Type: ConcernsTriggerSquadStatus
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ConcernsTriggerSquadStatus : ConcernsTrigger
{
  private const int RunEveryNDays = 30;
  private const int DaysBeforeManagedClubValid = 21;
  private const int MaxManagedClubIncreases = 2;

  public override ConcernType PlayerConcernType => ConcernType.SquadStatus;

  protected override bool IsTriggerPoint
  {
    get
    {
      return Season.IsFirstDayOfNewSeason() || (Game.instance.CurrentDate - this.dateLastTriggered).Days >= 30 || this.dateLastTriggered == DateTime.MinValue;
    }
  }

  protected override void ProcessTriggerPoint()
  {
    PlayerConcernsDebugger.Log((IPlayerConcernDebug) this, "ProcessTriggerPoint() add all leagues to queue and process now");
    this.AddToQueue(ClubList.GetGlobalPlayableClubList(), 0);
  }

  public override void RunConcernChecks(short clubId)
  {
    if ((int) clubId == (int) Game.GetCurrentUserClubID())
      this.RunConcernChecksUserManagedClub(clubId);
    else
      this.RunConcernChecksAIClub(clubId);
  }

  private void RunConcernChecksUserManagedClub(short clubId)
  {
    if (!this.CanManagedClubHaveConcerns())
      return;
    int num = 0;
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) Game.clubData(clubId).squad.Players)
    {
      if (!player.IsOnLoan)
      {
        PlayerConcernSquadStatusExtra squadStatusExtra = player.ConcernsManagedClub.ContractSquadStatusExtra;
        int concern = (int) squadStatusExtra.GetConcern();
        squadStatusExtra.Process(player);
        if ((int) squadStatusExtra.GetConcern() > concern)
          ++num;
        if (num >= 2)
          break;
      }
    }
  }

  private void RunConcernChecksAIClub(short clubId)
  {
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) Game.clubData(clubId).squad.Players)
    {
      if (!player.IsOnLoan)
        player.Concerns.ContractSquadStatus.Process(player);
    }
  }

  private bool CanManagedClubHaveConcerns()
  {
    return Game.instance.CurrentDate >= Game.instance.StartDate.AddDays(21.0);
  }
}
