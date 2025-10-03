// Decompiled with JetBrains decompiler
// Type: ConcernGameTimeEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class ConcernGameTimeEvent : PlayerEvent
{
  protected override string EventStringIdentifier => "gametimelow";

  public override bool IsConcernEvent { get; } = true;

  public ConcernGameTimeEvent(int playerID = -1)
  {
    this.EventName = "Concern App Time Event";
    this.EventID = 20;
    this.TimeOutDate = Game.instance.CurrentDate.AddDays(2.0);
    this.Player = this.AssignPlayer(new Func<List<PlayerData>>(((PlayerEvent) this).SetTriggerConditions), playerID);
    if (this.Player == null || EventSystemController.PlayerEventAlreadyExists(20, this.Player.Id))
      return;
    this.CreateNodes();
    this.CommenceEvent();
  }

  public ConcernGameTimeEvent(RandomGameEvent randomGameEvent)
  {
    this.RestoreBaseValues(randomGameEvent);
  }

  public override void CreateNodes()
  {
    this.Nodes = new List<Node>()
    {
      (Node) new ConcernGameTimeEvent.EntryNode(this),
      (Node) new ConcernGameTimeEvent.CheckPromiseKeptNode(this)
    };
  }

  public override void CommenceEvent()
  {
    base.CommenceEvent();
    ((ConcernGameTimeEvent.EntryNode) this.CurrentNode).CreateInboxMessage();
  }

  internal enum ConcernGameTimeNode
  {
    Entry,
    CheckPromiseKept,
  }

  internal class EntryNode : OptionsNode
  {
    private ConcernGameTimeEvent Parent { get; }

    public EntryNode(ConcernGameTimeEvent gameEvent)
    {
      this.NodeID = 0;
      this.Parent = gameEvent;
      this.TriggerType = RandomGameEvent.TriggerPoint.NewDay;
    }

    internal void CreateInboxMessage()
    {
      if ((this.Parent.Player.ClubData.LastMatchOfSeason.Date - Game.instance.CurrentDate).Days >= 60)
        EventsMessageManager.PlayerEventConcernGameTimeEntry(this.Parent.Player.Id, (PlayerEvent) this.Parent);
      else
        EventsMessageManager.PlayerEventConcernGameTimeNextSeasonEntry(this.Parent.Player.Id, (PlayerEvent) this.Parent);
    }

    public override void Execute()
    {
      bool ignoredRequest = this.HasTimedOut(this.Parent.TimeOutDate);
      if (ignoredRequest)
        this.ChosenOption = 3;
      switch (this.ChosenOption)
      {
        case 0:
          this.PromiseTwoMonths();
          break;
        case 1:
          this.PromiseEndOfSeason();
          break;
        case 2:
          this.PromiseNextSeason();
          break;
        case 3:
          this.RefuseRequest(ignoredRequest);
          break;
      }
    }

    private void PromiseTwoMonths()
    {
      DateTime currentDate = Game.instance.CurrentDate;
      DateTime moraleDuration = currentDate.AddDays(30.0);
      currentDate = Game.instance.CurrentDate;
      DateTime timeoutDate = currentDate.AddMonths(2);
      this.PlayerAcceptsPromise(2, moraleDuration, PlayerResponse.VeryHappy, timeoutDate);
    }

    private void PromiseEndOfSeason()
    {
      if (Game.Rand.NextDouble() <= 0.5)
        this.PlayerAcceptsPromise(2, Game.instance.CurrentDate.AddDays(30.0), PlayerResponse.Happy, this.Parent.Player.ClubData.LastMatchOfSeason.Date);
      else
        this.PlayerRefusesPromise(-1, Game.instance.CurrentDate.AddDays(14.0), PlayerResponse.Unhappy);
    }

    private void PromiseNextSeason()
    {
      if (Game.Rand.NextDouble() <= 0.5)
      {
        DateTime dateTime = Game.instance.CurrentDate;
        DateTime moraleDuration = dateTime.AddDays(30.0);
        dateTime = Season.NextSeasonStartDate;
        DateTime timeoutDate = dateTime.AddMonths(4);
        this.PlayerAcceptsPromise(2, moraleDuration, PlayerResponse.Happy, timeoutDate);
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
      this.Parent.Player.ConcernsManagedClub.PlayerGameTime.UpdateLastLevelChange(timeoutDate);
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
      FixIn2Months,
      FixThisSeason,
      FixNextSeason,
      RefuseRequest,
    }
  }

  internal class CheckPromiseKeptNode : PromiseNode
  {
    private ConcernGameTimeEvent Parent { get; }

    public CheckPromiseKeptNode(ConcernGameTimeEvent playerEvent)
    {
      this.Parent = playerEvent;
      this.NodeID = 1;
      this.TriggerType = RandomGameEvent.TriggerPoint.NewDay;
    }

    public override void Execute()
    {
      if (!(Game.instance.CurrentDate >= this.Parent.TimeOutDate))
        return;
      this.EvaluatePromise();
      this.Parent.ConcludeEvent();
    }

    public override void EvaluatePromise()
    {
      if (!this.Parent.Player.ConcernsManagedClub.PlayerGameTime.IsConcerned)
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
