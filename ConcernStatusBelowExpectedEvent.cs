// Decompiled with JetBrains decompiler
// Type: ConcernStatusBelowExpectedEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class ConcernStatusBelowExpectedEvent : PlayerEvent
{
  protected override string EventStringIdentifier => "squadstatusbelowexpected";

  public override bool IsConcernEvent { get; } = true;

  public ePlayerSquadStatus PromisedStatus
  {
    get => (ePlayerSquadStatus) this.Int2;
    set => this.Int2 = (int) value;
  }

  public ePlayerSquadStatus RequestedStatus
  {
    get => (ePlayerSquadStatus) this.Int3;
    set => this.Int3 = (int) value;
  }

  public ePlayerSquadStatus CompromiseStatus
  {
    get => PlayerSquadStatus.GetNextWorstSquadStatus(this.RequestedStatus);
  }

  private bool PromiseKept
  {
    get => PlayerSquadStatus.Compare(this.Player.SquadStatus, this.PromisedStatus) >= 0;
  }

  public ConcernStatusBelowExpectedEvent(int playerID = -1)
  {
    this.EventName = "Concern Status Below Expected Event";
    this.EventID = 25;
    this.TimeOutDate = Game.instance.CurrentDate.AddDays(2.0);
    this.Player = this.AssignPlayer(new Func<List<PlayerData>>(((PlayerEvent) this).SetTriggerConditions), playerID);
    if (this.Player == null || EventSystemController.PlayerEventAlreadyExists(25, this.Player.Id))
      return;
    this.CreateNodes();
    this.CommenceEvent();
  }

  public ConcernStatusBelowExpectedEvent(RandomGameEvent randomGameEvent)
  {
    this.RestoreBaseValues(randomGameEvent);
  }

  public override void CreateNodes()
  {
    this.Nodes = new List<Node>()
    {
      (Node) new ConcernStatusBelowExpectedEvent.EntryNode(this),
      (Node) new ConcernStatusBelowExpectedEvent.CheckPromiseKeptNode(this)
    };
  }

  public override void CommenceEvent()
  {
    base.CommenceEvent();
    ((ConcernStatusBelowExpectedEvent.EntryNode) this.CurrentNode).CreateInboxMessage();
  }

  internal enum ConcernStatusBelowExpectedNode
  {
    Entry,
    CheckPromiseKept,
  }

  internal class EntryNode : OptionsNode
  {
    private ConcernStatusBelowExpectedEvent Parent { get; }

    public EntryNode(ConcernStatusBelowExpectedEvent gameEvent)
    {
      this.NodeID = 0;
      this.Parent = gameEvent;
      this.TriggerType = RandomGameEvent.TriggerPoint.NewDay;
    }

    public void CreateInboxMessage()
    {
      this.Parent.RequestedStatus = this.Parent.Player.GetExpectedSquadStatusForClub(this.Parent.Player.ClubId);
      if (this.IsCompromiseAvailable())
        EventsMessageManager.PlayerEventConcernSquadStatusBelowExpectedEntry(this.Parent.Player.Id, (PlayerEvent) this.Parent, this.Parent.RequestedStatus, this.Parent.CompromiseStatus);
      else
        EventsMessageManager.PlayerEventConcernSquadStatusBelowExpectedNoCompromiseEntry(this.Parent.Player.Id, (PlayerEvent) this.Parent, this.Parent.RequestedStatus);
    }

    private bool IsCompromiseAvailable()
    {
      ePlayerSquadStatus compromiseStatus = this.Parent.CompromiseStatus;
      return compromiseStatus != this.Parent.Player.SquadStatus && compromiseStatus != ePlayerSquadStatus.NotNeeded && compromiseStatus != this.Parent.RequestedStatus && !this.Parent.Player.IsGoalKeeper;
    }

    public override void Execute()
    {
      bool ignoredRequest = this.HasTimedOut(this.Parent.TimeOutDate);
      if (ignoredRequest)
        this.ChosenOption = 2;
      switch (this.ChosenOption)
      {
        case 0:
          this.GiveExpectedStatus();
          break;
        case 1:
          this.GiveCompromiseStatus();
          break;
        case 2:
          this.RefuseRequest(ignoredRequest);
          break;
      }
    }

    private void GiveExpectedStatus()
    {
      this.Parent.PromisedStatus = this.Parent.RequestedStatus;
      this.Parent.Player.SetSquadStatus(this.Parent.PromisedStatus);
      DateTime currentDate = Game.instance.CurrentDate;
      DateTime moraleDuration = currentDate.AddDays(14.0);
      currentDate = Game.instance.CurrentDate;
      DateTime timeoutDate = currentDate.AddMonths(2);
      this.PlayerAcceptsPromise(2, moraleDuration, PlayerResponse.VeryHappy, timeoutDate);
    }

    private void GiveCompromiseStatus()
    {
      this.Parent.PromisedStatus = this.Parent.CompromiseStatus;
      this.Parent.Player.SetSquadStatus(this.Parent.PromisedStatus);
      if (this.Parent.Player.ConcernsManagedClub.ContractSquadStatusExtra.IsConcerned)
      {
        this.PlayerRefusesPromise(-1, Game.instance.CurrentDate.AddDays(14.0), PlayerResponse.Unhappy);
      }
      else
      {
        DateTime currentDate = Game.instance.CurrentDate;
        DateTime moraleDuration = currentDate.AddDays(14.0);
        currentDate = Game.instance.CurrentDate;
        DateTime timeoutDate = currentDate.AddMonths(2);
        this.PlayerAcceptsPromise(1, moraleDuration, PlayerResponse.Happy, timeoutDate);
      }
    }

    private void PlayerAcceptsPromise(
      int moraleChange,
      DateTime moraleDuration,
      PlayerResponse playerResponse,
      DateTime timeoutDate)
    {
      this.Parent.AddPlayerInboxResponse(playerResponse, this.GetOptionTextFromChosenOption());
      this.Parent.AlterMorale(moraleChange, moraleDuration);
      this.Parent.TimeOutDate = timeoutDate;
      this.Parent.ChangeNode(1);
    }

    private void PlayerRefusesPromise(
      int moraleChange,
      DateTime moraleDuration,
      PlayerResponse playerResponse)
    {
      this.Parent.AddPlayerInboxResponse(playerResponse, this.GetOptionTextFromChosenOption());
      this.Parent.AlterMorale(moraleChange, moraleDuration);
      this.Parent.ConcludeEvent();
    }

    private void RefuseRequest(bool ignoredRequest = false)
    {
      if (ignoredRequest)
        this.Parent.AddAutomatedResponse();
      else
        this.Parent.AddPlayerInboxResponse(PlayerResponse.Unhappy, this.GetOptionTextFromChosenOption());
      this.Parent.IncrementRefusalCount(1);
      this.Parent.AlterMorale(-1, Game.instance.CurrentDate.AddDays(14.0));
      this.Parent.ConcludeEvent();
    }

    internal enum OptionEffects
    {
      GiveExpected,
      GiveCompromise,
      RefuseRequest,
    }
  }

  internal class CheckPromiseKeptNode : PromiseNode
  {
    private ConcernStatusBelowExpectedEvent Parent { get; }

    public CheckPromiseKeptNode(ConcernStatusBelowExpectedEvent playerEvent)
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
