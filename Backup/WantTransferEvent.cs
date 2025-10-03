// Decompiled with JetBrains decompiler
// Type: WantTransferEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class WantTransferEvent : PlayerEvent
{
  public DateTime PromiseDeadline
  {
    get => this.DateTime3;
    set => this.DateTime3 = value;
  }

  protected override string EventStringIdentifier { get; } = "transferrequest";

  public WantTransferEvent(int playerID = -1)
  {
    if (!this.ShouldTrigger(this.TriggerChance))
      return;
    this.EventName = "Wants Transfer Event";
    this.EventID = 4;
    this.TimeOutDate = this.EventStartDate.AddDays(2.0);
    this.Player = this.AssignPlayer(new Func<List<PlayerData>>(((PlayerEvent) this).SetTriggerConditions), playerID);
    if (this.Player == null)
      return;
    this.CreateNodes();
    this.CommenceEvent();
  }

  public WantTransferEvent(RandomGameEvent randomGameEvent)
  {
    this.RestoreBaseValues(randomGameEvent);
    this.PromiseDeadline = randomGameEvent.DateTime3;
  }

  protected override List<PlayerData> SetTriggerConditions()
  {
    List<PlayerData> playerDataList = new List<PlayerData>();
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) Game.CurrentUserClubData.squad.Players)
    {
      if (!PlayerEvent.AlreadyHasThisEvent(EventTypes.WantsTransfer, player.Id) && !player.IsOnTransferList && !player.IsOnLoan && player.Age > 18)
        playerDataList.Add(player);
    }
    return playerDataList;
  }

  public override void CreateNodes()
  {
    this.Nodes = new List<Node>()
    {
      (Node) new WantTransferEvent.EntryNode(this),
      (Node) new WantTransferEvent.CheckPromiseKeptNode(this)
    };
  }

  public override void CommenceEvent()
  {
    base.CommenceEvent();
    EventsMessageManager.PlayerEventWantsTransferEntry(this.Player.Id, (PlayerEvent) this, Game.instance.RandomRange(0, 2));
  }

  internal enum WantsTransferNode
  {
    Entry,
    CheckPromiseKept,
  }

  internal class EntryNode : OptionsNode
  {
    private WantTransferEvent Parent { get; }

    public EntryNode(WantTransferEvent playerEvent)
    {
      this.Parent = playerEvent;
      this.NodeID = 0;
      this.TriggerType = RandomGameEvent.TriggerPoint.NewDay;
    }

    public override void Execute()
    {
      bool ignoredRequest = this.HasTimedOut(this.Parent.TimeOutDate);
      if (ignoredRequest)
        this.ChosenOption = 2;
      switch (this.ChosenOption)
      {
        case 0:
          this.TransferImmediately();
          break;
        case 1:
          this.TransferInYear();
          break;
        case 2:
          this.RefuseRequest(ignoredRequest);
          break;
      }
    }

    private void TransferImmediately()
    {
      this.Parent.AddPlayerInboxResponse(PlayerResponse.VeryHappy, this.GetOptionTextFromChosenOption());
      this.Parent.Player.AddToTransferList();
      this.Parent.ChangeNode(1);
    }

    private void TransferInYear()
    {
      this.Parent.AddPlayerInboxResponse(PlayerResponse.Happy, this.GetOptionTextFromChosenOption());
      this.Parent.PromiseDeadline = Season.NextSeasonStartDate;
      this.Parent.ChangeNode(1);
    }

    private void RefuseRequest(bool ignoredRequest = false)
    {
      if (ignoredRequest)
        this.Parent.AddAutomatedResponse();
      else
        this.Parent.AddPlayerInboxResponse(PlayerResponse.Unhappy, this.GetOptionTextFromChosenOption());
      this.Parent.AlterMorale(-2, Game.instance.CurrentDate.AddMonths(2));
      this.Parent.IncrementRefusalCount(1);
      this.Parent.ConcludeEvent();
    }
  }

  internal class CheckPromiseKeptNode : PromiseNode
  {
    private WantTransferEvent Parent { get; }

    public CheckPromiseKeptNode(WantTransferEvent playerEvent)
    {
      this.Parent = playerEvent;
      this.NodeID = 1;
      this.TriggerType = RandomGameEvent.TriggerPoint.NewDay;
    }

    public override void Execute()
    {
      if (!(Game.instance.CurrentDate >= this.Parent.PromiseDeadline))
        return;
      this.EvaluatePromise();
      this.Parent.ConcludeEvent();
    }

    public override void EvaluatePromise()
    {
      if (this.Parent.Player.IsTransferListed)
        return;
      this.Parent.IncrementBrokenPromiseCount(1);
    }
  }
}
