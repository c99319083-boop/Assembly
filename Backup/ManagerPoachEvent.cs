// Decompiled with JetBrains decompiler
// Type: ManagerPoachEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class ManagerPoachEvent : ClubEvent
{
  public int ManagerRatingCriteria { get; } = 80 /*0x50*/;

  public ManagerPoachEvent()
  {
    if (!this.EventCriteria())
      return;
    this.EventName = "Manager Poach Rumour Event";
    this.EventID = 6;
    this.TimeOutDate = this.EventStartDate.AddDays(7.0);
    this.CreateNodes();
    this.CommenceEvent();
  }

  public ManagerPoachEvent(RandomGameEvent randomGameEvent)
  {
    this.RestoreBaseValues(randomGameEvent);
  }

  public override bool EventCriteria()
  {
    return !EventSystemController.EventAlreadyExists(6) && Game.instance.ManagedClubProfile.ManagerRating > (double) this.ManagerRatingCriteria;
  }

  public override void CreateNodes()
  {
    this.Nodes = new List<Node>()
    {
      (Node) new ManagerPoachEvent.EntryNode(this)
    };
  }

  public override void CommenceEvent()
  {
    base.CommenceEvent();
    EventsMessageManager.ClubEventManagerPoachRumourEntry((ClubEvent) this);
  }

  internal enum ManagerPoachNode
  {
    Entry,
  }

  internal class EntryNode : OptionsNode
  {
    public ManagerPoachEvent Parent { get; }

    public EntryNode(ManagerPoachEvent gameEvent)
    {
      this.Parent = gameEvent;
      this.NodeID = 0;
      this.TriggerType = RandomGameEvent.TriggerPoint.NewDay;
    }

    public override void Execute()
    {
      if (Game.instance.CurrentDate >= this.Parent.TimeOutDate)
        this.Parent.ConcludeEvent();
      switch (this.ChosenOption)
      {
        case 0:
          this.Parent.ConcludeEvent();
          break;
        case 1:
          this.Parent.ConcludeEvent();
          break;
        case 2:
          this.Ignored();
          break;
      }
    }

    public override void Ignored() => throw new NotImplementedException();
  }
}
