// Decompiled with JetBrains decompiler
// Type: ConcernsTriggerContractWage
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ConcernsTriggerContractWage : ConcernsTrigger
{
  private const int RunEveryNDays = 365;

  public override ConcernType PlayerConcernType => ConcernType.ContractWage;

  protected override bool IsTriggerPoint
  {
    get => (Game.instance.CurrentDate - this.dateLastTriggered).Days >= 365;
  }

  public override void IfTriggerPointThenProcess()
  {
    base.IfTriggerPointThenProcess();
    if (Game.instance.CurrentDate.Day != 1)
      return;
    this.ScheduleMonthlyCheckForManagedClub();
  }

  protected override void ProcessTriggerPoint()
  {
    PlayerConcernsDebugger.Log((IPlayerConcernDebug) this, "ProcessTriggerPoint() add all leagues to queue");
    this.AddToQueue(ClubList.GetGlobalPlayableClubList(), 365);
  }

  public override void RunConcernChecks(short clubId)
  {
    if ((int) clubId == (int) Game.GetCurrentUserClubID())
      this.RunConcernsChecksUserManagedClub(clubId);
    else
      this.RunConcernsChecksAIClub(clubId);
  }

  public override void RunConcernCheckForPlayer(int playerId)
  {
    PlayerData playerData = Game.playerData(playerId);
    if (playerData.IsOnLoan)
      return;
    playerData.Concerns.ContractWage.Process(playerData);
  }

  private void RunConcernsChecksUserManagedClub(short clubId)
  {
    int num = 0;
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) Game.clubData(clubId).squad.Players)
    {
      if (!player.IsOnLoan)
      {
        PlayerConcernContractWage contractWage = player.Concerns.ContractWage;
        int concern = (int) contractWage.Concern;
        contractWage.Process(player);
        if (contractWage.IsConcerned && (int) contractWage.Concern > concern)
          ++num;
        if (num >= 1)
          break;
      }
    }
  }

  private void RunConcernsChecksAIClub(short clubId)
  {
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) Game.clubData(clubId).squad.Players)
    {
      if (!player.IsOnLoan)
        player.Concerns.ContractWage.Concern = (sbyte) 0;
    }
  }

  private void ScheduleMonthlyCheckForManagedClub()
  {
    DateTime currentDate = Game.instance.CurrentDate;
    int day = Game.instance.RandomRange(1, DateTime.DaysInMonth(currentDate.Year, currentDate.Month));
    this.AddToPriorityQueue(Game.GetCurrentUserClubID(), new DateTime(currentDate.Year, currentDate.Month, day));
  }
}
