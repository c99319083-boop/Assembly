// Decompiled with JetBrains decompiler
// Type: TrainingPerformanceEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class TrainingPerformanceEvent : PlayerEvent
{
  public override int TriggerChance { get; } = 100;

  protected override string EventStringIdentifier { get; } = "trainingperformance";

  public TrainingPerformanceEvent(int playerID = -1)
  {
    if (EventSystemController.EventAlreadyExists(28) || !this.ShouldTrigger(this.TriggerChance))
      return;
    this.EventName = "Training Performance Player Event";
    this.EventID = 28;
    this.TimeOutDate = this.EventStartDate.AddDays(2.0);
    this.Player = this.AssignPlayer(new Func<List<PlayerData>>(((PlayerEvent) this).SetTriggerConditions), playerID);
    if (this.Player == null)
      return;
    this.CreateNodes();
    this.CommenceEvent();
  }

  public TrainingPerformanceEvent(RandomGameEvent randomGameEvent)
  {
    this.RestoreBaseValues(randomGameEvent);
  }

  public override void CreateNodes()
  {
    this.Nodes = new List<Node>()
    {
      (Node) new TrainingPerformanceEvent.EntryNode(this)
    };
  }

  public override void CommenceEvent()
  {
    base.CommenceEvent();
    EventsMessageManager.PlayerEventTrainingPerformanceEntry(this.Player.Id, (PlayerEvent) this, Game.instance.RandomRange(0, 2));
  }

  internal enum TrainingPerformanceNode
  {
    Entry,
  }

  internal class EntryNode : OptionsNode
  {
    private TrainingPerformanceEvent Parent { get; }

    public EntryNode(TrainingPerformanceEvent gameEvent)
    {
      this.NodeID = 0;
      this.Parent = gameEvent;
      this.TriggerType = RandomGameEvent.TriggerPoint.NewDay;
      this.Parent.TimeOutDate = this.Parent.EventStartDate.AddDays(2.0);
    }

    public override void Execute()
    {
      if (this.HasTimedOut(this.Parent.TimeOutDate))
        this.ChosenOption = 3;
      switch (this.ChosenOption)
      {
        case 0:
          this.Response1();
          break;
        case 1:
          this.Response2();
          break;
        case 2:
          this.Response3();
          break;
        case 3:
          this.Ignored();
          break;
      }
    }

    private void Response1()
    {
    }

    private void Response2()
    {
    }

    private void Response3()
    {
    }

    public override void Ignored()
    {
    }
  }
}
