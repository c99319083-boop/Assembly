// Decompiled with JetBrains decompiler
// Type: ConcernsTrigger
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

#nullable disable
public abstract class ConcernsTrigger : IPlayerConcernDebug
{
  public DateTime dateLastTriggered;
  public int queueDailyProcessNum;
  public List<short> clubIdQueue = new List<short>();
  public List<ConcernsQueueJob> clubIdPriorityQueue = new List<ConcernsQueueJob>();

  public abstract ConcernType PlayerConcernType { get; }

  protected abstract bool IsTriggerPoint { get; }

  protected abstract void ProcessTriggerPoint();

  public abstract void RunConcernChecks(short clubID);

  public virtual void RunConcernCheckForPlayer(int playerId)
  {
    Debug.LogError((object) "RunConcernCheckForPlayer not implemented for this concern type");
  }

  public virtual void IfTriggerPointThenProcess()
  {
    if (!this.IsTriggerPoint)
      return;
    this.ProcessTriggerPoint();
    this.dateLastTriggered = Game.instance.CurrentDate;
  }

  public void ForceConcernsCheck()
  {
    this.ProcessTriggerPoint();
    this.dateLastTriggered = Game.instance.CurrentDate;
    this.queueDailyProcessNum = this.clubIdQueue.Count;
    this.ProcessQueue();
  }

  public void AddToPriorityQueue(short clubID, DateTime runDate)
  {
    if (this.clubIdPriorityQueue.Any<ConcernsQueueJob>((Func<ConcernsQueueJob, bool>) (x => (int) x.ClubID == (int) clubID && x.RunDate.Date == runDate.Date)))
      return;
    this.clubIdPriorityQueue.Add(new ConcernsQueueJob()
    {
      ClubID = clubID,
      RunDate = runDate.Date
    });
    this.clubIdQueue.Remove(clubID);
  }

  public void ProcessPriorityQueue()
  {
    for (int index = this.clubIdPriorityQueue.Count - 1; index >= 0; --index)
    {
      if (this.clubIdPriorityQueue[index].RunDate <= Game.instance.CurrentDate.Date)
      {
        this.RunConcernChecks(this.clubIdPriorityQueue[index].ClubID);
        this.clubIdPriorityQueue.RemoveAt(index);
      }
    }
  }

  [Conditional("DEBUG_CONCERNS")]
  private void DebugPriorityQueue()
  {
    PlayerConcernsDebugger.Log((IPlayerConcernDebug) this, $"ProcessPriorityQueue() - Total Size: {this.clubIdPriorityQueue.Count} - processing all: {JsonConvert.SerializeObject((object) this.clubIdPriorityQueue)}");
  }

  protected void AddToQueue(List<short> clubIDs, int daysToProcess, bool shuffle = true)
  {
    foreach (short clubId in clubIDs)
    {
      if (!this.clubIdQueue.Contains(clubId))
        this.clubIdQueue.Add(clubId);
    }
    if (shuffle)
      this.clubIdQueue.Shuffle<short>();
    if (daysToProcess == 0)
      this.queueDailyProcessNum = this.clubIdQueue.Count;
    else
      this.queueDailyProcessNum = (int) Math.Ceiling((double) this.clubIdQueue.Count / (double) daysToProcess);
  }

  public void ProcessQueue()
  {
    List<short> list = this.clubIdQueue.Take<short>(this.queueDailyProcessNum).ToList<short>();
    for (int index = 0; index < list.Count; ++index)
    {
      this.RunConcernChecks(list[index]);
      this.clubIdQueue.Remove(list[index]);
    }
  }

  [Conditional("DEBUG_CONCERNS")]
  private void DebugQueue(List<short> clubIdsToProcess)
  {
    PlayerConcernsDebugger.Log((IPlayerConcernDebug) this, $"ProcessQueue() - Total Size: {this.clubIdQueue.Count} - processing next {this.queueDailyProcessNum}: {JsonConvert.SerializeObject((object) clubIdsToProcess)}");
  }
}
