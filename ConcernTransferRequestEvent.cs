// Decompiled with JetBrains decompiler
// Type: ConcernTransferRequestEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class ConcernTransferRequestEvent : PlayerEvent
{
  protected override string EventStringIdentifier => "transferrequest";

  public override bool IsConcernEvent { get; } = true;

  public ConcernTransferRequestEvent(int playerID = -1)
  {
    this.EventName = "Concern App Time Transfer Request Event";
    this.EventID = 27;
    this.TimeOutDate = Game.instance.CurrentDate.AddDays(2.0);
    this.Player = this.AssignPlayer(new Func<List<PlayerData>>(((PlayerEvent) this).SetTriggerConditions), playerID);
    if (this.Player == null || EventSystemController.PlayerEventAlreadyExists(27, this.Player.Id))
      return;
    this.CreateNodes();
    this.CommenceEvent();
  }

  public ConcernTransferRequestEvent(RandomGameEvent randomGameEvent)
  {
    this.RestoreBaseValues(randomGameEvent);
  }

  public override void CreateNodes()
  {
    this.Nodes = new List<Node>()
    {
      (Node) new ConcernTransferRequestEvent.EntryNode(this),
      (Node) new ConcernTransferRequestEvent.CheckPromiseKeptNode(this)
    };
  }

  public override void CommenceEvent()
  {
    base.CommenceEvent();
    ((ConcernTransferRequestEvent.EntryNode) this.CurrentNode).CreateInboxMessage();
  }

  internal enum EventNode
  {
    Entry,
    CheckPromiseKept,
  }

  internal class EntryNode : OptionsNode
  {
    private ConcernTransferRequestEvent Parent { get; }

    public EntryNode(ConcernTransferRequestEvent gameEvent)
    {
      this.NodeID = 0;
      this.Parent = gameEvent;
      this.TriggerType = RandomGameEvent.TriggerPoint.NewDay;
    }

    internal void CreateInboxMessage()
    {
      switch (this.Parent.Player.TransferWantedReason)
      {
        case ePlayerWantsTransferReason.MoreGameTime:
          EventsMessageManager.PlayerEventConcernGameTimeTransferRequestEntry(this.Parent.Player.Id, (PlayerEvent) this.Parent);
          break;
        case ePlayerWantsTransferReason.BiggerClub:
          EventsMessageManager.PlayerEventConcernClubStatusTransferRequestEntry(this.Parent.Player.Id, (PlayerEvent) this.Parent);
          break;
        case ePlayerWantsTransferReason.ManagerFallOut:
          EventsMessageManager.PlayerEventManagerFallOutEntry(this.Parent.Player.Id, (PlayerEvent) this.Parent);
          break;
      }
    }

    public override void Execute()
    {
      bool ignoredRequest = this.HasTimedOut(this.Parent.TimeOutDate);
      if (ignoredRequest)
        this.ChosenOption = 1;
      switch ((ConcernTransferRequestEvent.EntryNode.OptionEffects) this.ChosenOption)
      {
        case ConcernTransferRequestEvent.EntryNode.OptionEffects.AgreeTransferRequest:
          this.AgreeTransferRequest();
          break;
        case ConcernTransferRequestEvent.EntryNode.OptionEffects.RefuseTransferRequest:
          this.RefuseRequest(ignoredRequest);
          break;
      }
    }

    private void AgreeTransferRequest()
    {
      this.Parent.AddPlayerInboxResponse(PlayerResponse.Happy, this.GetOptionTextFromChosenOption());
      this.Parent.AlterMorale(3, Game.instance.CurrentDate.AddDays(30.0));
      this.Parent.TimeOutDate = Game.instance.CurrentDate.AddMonths(8);
      this.Parent.ChangeNode(1);
      this.Parent.Player.AddToTransferList();
    }

    private void RefuseRequest(bool ignoredRequest = false)
    {
      if (ignoredRequest)
        this.Parent.AddAutomatedResponse();
      else
        this.Parent.AddPlayerInboxResponse(PlayerResponse.Unhappy, this.GetOptionTextFromChosenOption());
      this.Parent.IncrementRefusalCount(1);
      this.Parent.AlterMorale(-1, Game.instance.CurrentDate.AddDays(14.0));
      this.Parent.TimeOutDate = DateTime.MaxValue;
      this.Parent.ChangeNode(1);
    }

    public enum OptionEffects
    {
      AgreeTransferRequest,
      RefuseTransferRequest,
    }
  }

  internal class CheckPromiseKeptNode : PromiseNode
  {
    private ConcernTransferRequestEvent Parent { get; }

    public CheckPromiseKeptNode(ConcernTransferRequestEvent playerEvent)
    {
      this.Parent = playerEvent;
      this.NodeID = 1;
      this.TriggerType = RandomGameEvent.TriggerPoint.NewDay;
    }

    public override void Execute()
    {
      if (!this.Parent.Player.IsTransferWanted)
      {
        this.Parent.AddPlayerInboxResponse(Translation.TemplateReplace(Translation.GetText("msg-event-transferrequest-wantstostay"), this.Parent.EventStringReplacements));
        this.Parent.ConcludeEvent();
      }
      else
      {
        if (!(Game.instance.CurrentDate >= this.Parent.TimeOutDate))
          return;
        this.EvaluatePromise();
        this.Parent.TimeOutDate = DateTime.MaxValue;
      }
    }

    public override void EvaluatePromise()
    {
      this.Parent.AddPlayerInboxResponse(PlayerResponse.BrokePromise);
      this.Parent.AlterMorale(-2, Game.instance.CurrentDate.AddMonths(1));
      this.Parent.IncrementBrokenPromiseCount(1);
    }
  }
}
