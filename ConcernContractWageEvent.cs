// Decompiled with JetBrains decompiler
// Type: ConcernContractWageEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class ConcernContractWageEvent : PlayerEvent
{
  protected override string EventStringIdentifier => "contractwage";

  public override bool IsConcernEvent { get; } = true;

  public int PreviousWage
  {
    get => this.Int2;
    set => this.Int2 = value;
  }

  private bool CanMakeContractRequest
  {
    get => this.Player.WillPlayerRenewContract() && this.Player.CanExtendContract;
  }

  public ConcernContractWageEvent(int playerID = -1)
  {
    this.EventName = "Concern Contract Wage Event";
    this.EventID = 22;
    this.TimeOutDate = Game.instance.CurrentDate.AddDays(2.0);
    this.Player = this.AssignPlayer(new Func<List<PlayerData>>(((PlayerEvent) this).SetTriggerConditions), playerID);
    if (this.Player == null || !this.CanMakeContractRequest || EventSystemController.PlayerEventAlreadyExists(22, this.Player.Id))
      return;
    this.PreviousWage = this.Player.Contract.Wage;
    this.CreateNodes();
    this.CommenceEvent();
  }

  public ConcernContractWageEvent(RandomGameEvent randomGameEvent)
  {
    this.RestoreBaseValues(randomGameEvent);
  }

  public override void CreateNodes()
  {
    this.Nodes = new List<Node>()
    {
      (Node) new ConcernContractWageEvent.EntryNode(this),
      (Node) new ConcernContractWageEvent.CheckPromiseKeptNode(this)
    };
  }

  public override void CommenceEvent()
  {
    base.CommenceEvent();
    EventsMessageManager.PlayerEventConcernContractWageEntry(this.Player.Id, (PlayerEvent) this, (int) ContractInfo.GetDefaultNewContractDemands(this.Player).GetNegotiationWageForUserManager(this.Player));
  }

  internal enum ConcernContractWageNode
  {
    Entry,
    CheckPromiseKept,
  }

  internal class EntryNode : OptionsNode
  {
    private ConcernContractWageEvent Parent { get; }

    public EntryNode(ConcernContractWageEvent gameEvent)
    {
      this.NodeID = 0;
      this.Parent = gameEvent;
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
          this.PromiseIncreaseNow();
          break;
        case 1:
          this.PromiseIncreaseWithinYear();
          break;
        case 2:
          this.RefuseRequest(ignoredRequest);
          break;
      }
    }

    private void PromiseIncreaseNow()
    {
      DateTime currentDate = Game.instance.CurrentDate;
      DateTime moraleDuration = currentDate.AddDays(14.0);
      currentDate = Game.instance.CurrentDate;
      DateTime timeoutDate = currentDate.AddDays(14.0);
      this.PlayerAcceptsPromise(2, moraleDuration, PlayerResponse.VeryHappy, timeoutDate);
      ModalController.Instance().ShowPlayerProfileModal(this.Parent.Player.Id, PlayerProfileBase.PlayerTabs.Contract);
      PlayerProfileHelpers.OfferContract(this.Parent.Player);
    }

    private void PromiseIncreaseWithinYear()
    {
      if (Game.Rand.NextDouble() <= 0.6)
      {
        DateTime currentDate = Game.instance.CurrentDate;
        DateTime moraleDuration = currentDate.AddMonths(6);
        currentDate = Game.instance.CurrentDate;
        DateTime timeoutDate = currentDate.AddYears(1);
        this.PlayerAcceptsPromise(1, moraleDuration, PlayerResponse.Happy, timeoutDate);
      }
      else
        this.PlayerRefusesPromise(-1, Game.instance.CurrentDate.AddDays(14.0), PlayerResponse.Unhappy);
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
      this.Parent.Player.Concerns.ContractWage.PauseConcernUntil(this.Parent.Player, timeoutDate);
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
      PromiseIncreaseNow,
      PromiseIncreaseWithinYear,
      RefuseRequest,
    }
  }

  internal class CheckPromiseKeptNode : PromiseNode
  {
    private ConcernContractWageEvent Parent { get; }

    public CheckPromiseKeptNode(ConcernContractWageEvent playerEvent)
    {
      this.Parent = playerEvent;
      this.NodeID = 1;
      this.TriggerType = RandomGameEvent.TriggerPoint.NewDay;
    }

    public override void Execute() => this.EvaluatePromise();

    public override void EvaluatePromise()
    {
      bool flag = Game.instance.CurrentDate >= this.Parent.TimeOutDate;
      if (this.Parent.Player.Contract.Wage != this.Parent.PreviousWage)
      {
        this.Parent.AddPlayerInboxResponse(PlayerResponse.KeptPromise);
        this.Parent.AlterMorale(1, Game.instance.CurrentDate.AddDays(14.0));
        this.Parent.ConcludeEvent();
      }
      else
      {
        if (!flag)
          return;
        this.Parent.AddPlayerInboxResponse(PlayerResponse.BrokePromise);
        this.Parent.AlterMorale(-2, Game.instance.CurrentDate.AddMonths(1));
        this.Parent.IncrementBrokenPromiseCount(1);
        this.Parent.ConcludeEvent();
      }
    }
  }
}
