// Decompiled with JetBrains decompiler
// Type: ConcernClubStatusEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class ConcernClubStatusEvent : PlayerEvent
{
  private const float BigAverageRatingIncrease = 1f;
  private const float ModerateAverageRatingIncrease = 0.5f;

  protected override string EventStringIdentifier => "clubstatus";

  public override bool IsConcernEvent { get; } = true;

  public float PromisedRating
  {
    get => (float) this.Int2 / 100f;
    set => this.Int2 = (int) ((double) value * 100.0);
  }

  public ConcernClubStatusEvent(int playerID = -1)
  {
    this.EventName = "Concern Club Status Event";
    this.EventID = 21;
    this.TimeOutDate = Game.instance.CurrentDate.AddDays(2.0);
    this.Player = this.AssignPlayer(new Func<List<PlayerData>>(((PlayerEvent) this).SetTriggerConditions), playerID);
    if (this.Player == null || EventSystemController.PlayerEventAlreadyExists(21, this.Player.Id))
      return;
    this.CreateNodes();
    this.CommenceEvent();
  }

  public ConcernClubStatusEvent(RandomGameEvent randomGameEvent)
  {
    this.RestoreBaseValues(randomGameEvent);
  }

  public override void CreateNodes()
  {
    this.Nodes = new List<Node>()
    {
      (Node) new ConcernClubStatusEvent.EntryNode(this),
      (Node) new ConcernClubStatusEvent.CheckPromiseKeptNode(this)
    };
  }

  public override void CommenceEvent()
  {
    base.CommenceEvent();
    EventsMessageManager.PlayerEventConcernClubStatusEntry(this.Player.Id, (PlayerEvent) this);
  }

  internal enum ConcernClubStatusNode
  {
    Entry,
    CheckPromiseKept,
  }

  internal class EntryNode : OptionsNode
  {
    private ConcernClubStatusEvent Parent { get; }

    public EntryNode(ConcernClubStatusEvent gameEvent)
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
          this.PromiseBigIncrease();
          break;
        case 1:
          this.PromiseModerateIncrease();
          break;
        case 2:
          this.RefuseRequest(ignoredRequest);
          break;
      }
    }

    private void PromiseBigIncrease()
    {
      this.Parent.PromisedRating = this.CalculatePromisedRating(1f);
      DateTime currentDate = Game.instance.CurrentDate;
      DateTime moraleDuration = currentDate.AddMonths(4);
      currentDate = Game.instance.CurrentDate;
      DateTime timeoutDate = currentDate.AddMonths(13);
      this.PlayerAcceptsPromise(3, moraleDuration, PlayerResponse.VeryHappy, timeoutDate);
    }

    private void PromiseModerateIncrease()
    {
      this.Parent.PromisedRating = this.CalculatePromisedRating(0.5f);
      if (Game.Rand.NextDouble() <= 0.6)
      {
        DateTime currentDate = Game.instance.CurrentDate;
        DateTime moraleDuration = currentDate.AddMonths(4);
        currentDate = Game.instance.CurrentDate;
        DateTime timeoutDate = currentDate.AddMonths(13);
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

    private float CalculatePromisedRating(float improvement)
    {
      return Math.Min(this.Parent.Player.ClubData.AverageRatingPrecise + improvement, 93f);
    }

    internal enum OptionEffects
    {
      PromiseBigIncrease,
      PromiseModerateIncrease,
      RefuseRequest,
    }
  }

  internal class CheckPromiseKeptNode : PromiseNode
  {
    private ConcernClubStatusEvent Parent { get; }

    public CheckPromiseKeptNode(ConcernClubStatusEvent playerEvent)
    {
      this.Parent = playerEvent;
      this.NodeID = 1;
      this.TriggerType = RandomGameEvent.TriggerPoint.NewDay;
    }

    public override void Execute() => this.EvaluatePromise();

    public override void EvaluatePromise()
    {
      bool flag = Game.instance.CurrentDate >= this.Parent.TimeOutDate;
      DateTime dateTime1;
      int num;
      if (this.Parent.Player.Concerns.ClubStatus.IsConcerned)
      {
        DateTime currentDate = Game.instance.CurrentDate;
        dateTime1 = this.Parent.EventStartDate;
        DateTime dateTime2 = dateTime1.AddMonths(3);
        num = !(currentDate >= dateTime2) ? 0 : ((double) this.Parent.Player.ClubData.AverageRatingPrecise >= (double) this.Parent.PromisedRating ? 1 : 0);
      }
      else
        num = 1;
      if (num != 0)
      {
        this.Parent.AddPlayerInboxResponse(PlayerResponse.KeptPromise);
        ConcernClubStatusEvent parent = this.Parent;
        dateTime1 = Game.instance.CurrentDate;
        DateTime expiryDate = dateTime1.AddDays(14.0);
        parent.AlterMorale(1, expiryDate);
        this.Parent.ConcludeEvent();
      }
      else
      {
        if (!flag)
          return;
        this.Parent.AddPlayerInboxResponse(PlayerResponse.BrokePromise);
        ConcernClubStatusEvent parent = this.Parent;
        dateTime1 = Game.instance.CurrentDate;
        DateTime expiryDate = dateTime1.AddMonths(1);
        parent.AlterMorale(-2, expiryDate);
        this.Parent.IncrementBrokenPromiseCount(1);
        this.Parent.ConcludeEvent();
      }
    }
  }
}
