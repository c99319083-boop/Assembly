// Decompiled with JetBrains decompiler
// Type: ConcernGameTimeTooHighEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class ConcernGameTimeTooHighEvent : PlayerEvent
{
  protected override string EventStringIdentifier => "gametimehigh";

  public override bool IsConcernEvent { get; } = true;

  public ePlayerSquadStatus RequestedStatus
  {
    get
    {
      ePlayerSquadStatus status1 = GameTimeConcernsCalculator.GetExpectedSquadStatusFromPlayerGameTime(this.Player);
      if (PlayerSquadStatus.Compare(status1, ePlayerSquadStatus.Rotation) > 0)
        status1 = ePlayerSquadStatus.Rotation;
      return status1;
    }
  }

  public ePlayerSquadStatus PromisedStatus
  {
    get => (ePlayerSquadStatus) this.Int2;
    set => this.Int2 = (int) value;
  }

  private bool PromiseKept
  {
    get => PlayerSquadStatus.Compare(this.Player.SquadStatus, this.PromisedStatus) >= 0;
  }

  public ConcernGameTimeTooHighEvent(int playerID = -1)
  {
    this.EventName = "Concern App Time Too High Event";
    this.EventID = 26;
    this.TimeOutDate = Game.instance.CurrentDate.AddDays(2.0);
    this.Player = this.AssignPlayer(new Func<List<PlayerData>>(((PlayerEvent) this).SetTriggerConditions), playerID);
    if (this.Player == null || EventSystemController.PlayerEventAlreadyExists(26, this.Player.Id))
      return;
    this.CreateNodes();
    this.CommenceEvent();
  }

  public ConcernGameTimeTooHighEvent(RandomGameEvent randomGameEvent)
  {
    this.RestoreBaseValues(randomGameEvent);
  }

  public override void CreateNodes()
  {
    this.Nodes = new List<Node>()
    {
      (Node) new ConcernGameTimeTooHighEvent.EntryNode(this),
      (Node) new ConcernGameTimeTooHighEvent.CheckPromiseKeptNode(this)
    };
  }

  public override void CommenceEvent()
  {
    base.CommenceEvent();
    EventsMessageManager.PlayerEventConcernGameTimeTooHighEntry(this.Player.Id, (PlayerEvent) this, this.RequestedStatus);
  }

  internal enum ConcernGameTimeTooHighNode
  {
    Entry,
    CheckPromiseKept,
  }

  internal class EntryNode : OptionsNode
  {
    private ConcernGameTimeTooHighEvent Parent { get; }

    public EntryNode(ConcernGameTimeTooHighEvent gameEvent)
    {
      this.NodeID = 0;
      this.Parent = gameEvent;
      this.TriggerType = RandomGameEvent.TriggerPoint.NewDay;
    }

    public override void Execute()
    {
      bool ignoredRequest = this.HasTimedOut(this.Parent.TimeOutDate);
      if (ignoredRequest)
        this.ChosenOption = 1;
      switch ((ConcernGameTimeTooHighEvent.EntryNode.OptionEffects) this.ChosenOption)
      {
        case ConcernGameTimeTooHighEvent.EntryNode.OptionEffects.GiveExpectedStatus:
          this.GiveExpectedStatus();
          break;
        case ConcernGameTimeTooHighEvent.EntryNode.OptionEffects.RefuseRequest:
          this.RefuseRequest(ignoredRequest);
          break;
      }
    }

    private void GiveExpectedStatus()
    {
      this.Parent.PromisedStatus = this.Parent.RequestedStatus;
      this.Parent.Player.SetSquadStatus(this.Parent.PromisedStatus);
      this.Parent.AddPlayerInboxResponse(PlayerResponse.VeryHappy, this.GetOptionTextFromChosenOption());
      this.Parent.AlterMorale(2, Game.instance.CurrentDate.AddDays(14.0));
      this.Parent.TimeOutDate = Game.instance.CurrentDate.AddMonths(2);
      this.Parent.ChangeNode(1);
    }

    private void RefuseRequest(bool ignoredRequest = false)
    {
      if (ignoredRequest)
        this.Parent.AddAutomatedResponse();
      else
        this.Parent.AddPlayerInboxResponse(PlayerResponse.Unhappy, this.GetOptionTextFromChosenOption());
      this.Parent.IncrementRefusalCount(1);
      this.Parent.AlterMorale(-2, Game.instance.CurrentDate.AddDays(14.0));
      this.Parent.ConcludeEvent();
    }

    internal enum OptionEffects
    {
      GiveExpectedStatus,
      RefuseRequest,
    }
  }

  internal class CheckPromiseKeptNode : PromiseNode
  {
    private ConcernGameTimeTooHighEvent Parent { get; }

    public CheckPromiseKeptNode(ConcernGameTimeTooHighEvent playerEvent)
    {
      this.Parent = playerEvent;
      this.NodeID = 1;
      this.TriggerType = RandomGameEvent.TriggerPoint.NewDay;
    }

    public override void Execute()
    {
      if (!(Game.instance.CurrentDate >= this.Parent.TimeOutDate) && this.Parent.PromiseKept)
        return;
      this.EvaluatePromise();
      this.Parent.ConcludeEvent();
    }

    public override void EvaluatePromise()
    {
      if (this.Parent.PromiseKept)
      {
        this.Parent.AddPlayerInboxResponse(PlayerResponse.KeptPromise);
        this.Parent.AlterMorale(1, Game.instance.CurrentDate.AddDays(14.0));
      }
      else
      {
        this.Parent.AddPlayerInboxResponse(PlayerResponse.BrokePromise);
        this.Parent.AlterMorale(-2, Game.instance.CurrentDate.AddMonths(1));
        this.Parent.IncrementBrokenPromiseCount(1);
      }
    }
  }
}
