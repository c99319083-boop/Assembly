// Decompiled with JetBrains decompiler
// Type: ConcernNotNeededEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class ConcernNotNeededEvent : PlayerEvent
{
  protected override string EventStringIdentifier => "squadstatusnotneeded";

  public override bool IsConcernEvent { get; } = true;

  private bool PromiseKept => this.Player.SquadStatus != ePlayerSquadStatus.NotNeeded;

  public ConcernNotNeededEvent(int playerID = -1)
  {
    this.EventName = "Concern Not Needed Event";
    this.EventID = 23;
    this.TimeOutDate = Game.instance.CurrentDate.AddDays(2.0);
    this.Player = this.AssignPlayer(new Func<List<PlayerData>>(((PlayerEvent) this).SetTriggerConditions), playerID);
    if (this.Player == null || EventSystemController.PlayerEventAlreadyExists(23, this.Player.Id))
      return;
    this.CreateNodes();
    this.CommenceEvent();
  }

  public ConcernNotNeededEvent(RandomGameEvent randomGameEvent)
  {
    this.RestoreBaseValues(randomGameEvent);
  }

  public override void CreateNodes()
  {
    this.Nodes = new List<Node>()
    {
      (Node) new ConcernNotNeededEvent.EntryNode(this),
      (Node) new ConcernNotNeededEvent.CheckPromiseKeptNode(this)
    };
  }

  public override void CommenceEvent()
  {
    base.CommenceEvent();
    EventsMessageManager.PlayerEventConcernNotNeededEntry(this.Player.Id, (PlayerEvent) this);
  }

  internal enum ConcernNotNeededNode
  {
    Entry,
    CheckPromiseKept,
  }

  internal class EntryNode : OptionsNode
  {
    private ConcernNotNeededEvent Parent { get; }

    public EntryNode(ConcernNotNeededEvent gameEvent)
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
      switch (this.ChosenOption)
      {
        case 0:
          this.PromiseBackUp();
          break;
        case 1:
          this.RefuseRequest(ignoredRequest);
          break;
        case 2:
          this.RefuseRequestAndTransfer();
          break;
      }
    }

    private void PromiseBackUp()
    {
      ModalController.Instance().ShowPlayerProfileModal(this.Parent.Player.Id, PlayerProfileBase.PlayerTabs.Contract);
      this.Parent.AddPlayerInboxResponse(PlayerResponse.Happy, this.GetOptionTextFromChosenOption());
      this.Parent.AlterMorale(2, Game.instance.CurrentDate.AddDays(14.0));
      this.Parent.TimeOutDate = Game.instance.CurrentDate.AddMonths(2);
      this.Parent.ChangeNode(1);
    }

    private void RefuseRequest(bool ignoredRequest = false)
    {
      if (ignoredRequest)
        this.Parent.AddAutomatedResponse();
      else
        this.Parent.AddPlayerInboxResponse(PlayerResponse.Neutral, this.GetOptionTextFromChosenOption());
      this.Parent.IncrementRefusalCount(1);
      this.Parent.AlterMorale(-1, Game.instance.CurrentDate.AddDays(14.0));
      this.Parent.ConcludeEvent();
    }

    private void RefuseRequestAndTransfer()
    {
      this.Parent.Player.AddToTransferList();
      this.Parent.AddPlayerInboxResponse(PlayerResponse.VeryUnhappy, this.GetOptionTextFromChosenOption());
      this.Parent.IncrementRefusalCount(1);
      this.Parent.AlterMorale(-2, Game.instance.CurrentDate.AddDays(14.0));
      this.Parent.ConcludeEvent();
    }

    internal enum OptionEffects
    {
      PromiseBackUp,
      RefuseRequest,
      RefuseRequestTransfer,
    }
  }

  internal class CheckPromiseKeptNode : PromiseNode
  {
    private ConcernNotNeededEvent Parent { get; }

    public CheckPromiseKeptNode(ConcernNotNeededEvent playerEvent)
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
