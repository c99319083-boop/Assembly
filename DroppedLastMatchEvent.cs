// Decompiled with JetBrains decompiler
// Type: DroppedLastMatchEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class DroppedLastMatchEvent : PlayerEvent
{
  public override int TriggerChance { get; } = 100;

  protected override string EventStringIdentifier { get; } = "droppedlastmatch";

  public override List<EventTypes> IncompatibleEventTypes { get; } = new List<EventTypes>()
  {
    EventTypes.PaternityLeave,
    EventTypes.SquadIllness,
    EventTypes.NeedRest
  };

  public DroppedLastMatchEvent(int playerID = -1)
  {
    if (!this.ShouldTrigger(this.TriggerChance) || Game.CurrentUserClubData.LastFixture == (Fixture) null)
      return;
    this.EventName = "Dropped Last Match Event";
    this.EventID = 11;
    this.TimeOutDate = this.EventStartDate.AddDays(2.0);
    this.Player = this.AssignPlayer(new Func<List<PlayerData>>(((PlayerEvent) this).SetTriggerConditions), playerID);
    if (this.Player == null || !Game.CurrentUserClubData.LastFixture.IsPlayed)
      return;
    this.CreateNodes();
    this.CommenceEvent();
  }

  public DroppedLastMatchEvent(RandomGameEvent randomGameEvent)
  {
    this.RestoreBaseValues(randomGameEvent);
  }

  protected override List<PlayerData> SetTriggerConditions()
  {
    List<PlayerData> playerDataList = new List<PlayerData>();
    Club currentUserClubData = Game.CurrentUserClubData;
    Fixture lastFixture = currentUserClubData.LastFixture;
    if (!Fixture.IsBigMatch(lastFixture))
      return playerDataList;
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) currentUserClubData.squad.Players)
    {
      if (!PlayerEvent.AlreadyHasThisEvent(EventTypes.DroppedLastMatch, player.Id) && !this.HasHadEventRecently(this.IncompatibleEventTypes, player.Id) && player.Fitness >= (byte) 95 && !player.IsInjured && !player.IsSuspended(currentUserClubData.AssociationId, lastFixture.competitiontype, lastFixture.CompetitionID) && player.LastMatchGameTime <= 0 && PlayerSquadStatus.Compare(player.SquadStatus, ePlayerSquadStatus.FirstTeam) >= 0 && (player.Compatibility == RGYBCompatibility.Low || player.ConcernsManagedClub.PlayerFormExtra.IsConcerned || player.Concerns.ClubResults.IsConcerned || PlayerConcernsManager.HasSeriousConcern(player) || player.Loyalty == AttributeDiscreteValue.Low && player.Ambition >= AttributeDiscreteValue.Medium))
        playerDataList.Add(player);
    }
    return playerDataList;
  }

  public override void CreateNodes()
  {
    this.Nodes = new List<Node>()
    {
      (Node) new DroppedLastMatchEvent.EntryNode(this),
      (Node) new DroppedLastMatchEvent.CheckPromiseKeptNode(this),
      (Node) new DroppedLastMatchEvent.FollowUpNode(this)
    };
  }

  public override void CommenceEvent()
  {
    base.CommenceEvent();
    EventsMessageManager.PlayerEventDroppedLastMatchEntry(this.Player.Id, (PlayerEvent) this);
  }

  internal enum DroppedLastMatchNode
  {
    Entry,
    CheckPromiseKept,
    FollowUp,
  }

  internal class EntryNode : OptionsNode
  {
    private DroppedLastMatchEvent Parent { get; }

    public EntryNode(DroppedLastMatchEvent gameEvent)
    {
      this.NodeID = 0;
      this.Parent = gameEvent;
      this.TriggerType = RandomGameEvent.TriggerPoint.PostMatch;
    }

    public override void Execute()
    {
      if (this.HasTimedOut(this.Parent.TimeOutDate))
        this.ChosenOption = 3;
      switch (this.ChosenOption)
      {
        case 0:
          this.PlayNextGame();
          break;
        case 1:
          this.GetFit();
          break;
        case 2:
          this.StandByDecision();
          break;
        case 3:
          this.Ignored();
          break;
      }
    }

    private void PlayNextGame()
    {
      this.Parent.AddPlayerInboxResponse(PlayerResponse.VeryHappy, this.GetOptionTextFromChosenOption());
      this.Parent.ChangeNode(1);
    }

    private void GetFit()
    {
      this.Parent.AddPlayerInboxResponse(PlayerResponse.Unhappy, this.GetOptionTextFromChosenOption());
      this.Parent.AlterMorale(-3, Game.instance.CurrentDate.AddDays(14.0));
      this.Parent.ConcludeEvent();
    }

    private void StandByDecision(bool ignoredRequest = false)
    {
      if (ignoredRequest)
        this.Parent.AddAutomatedResponse();
      else
        this.Parent.AddPlayerInboxResponse(PlayerResponse.Unhappy, this.GetOptionTextFromChosenOption());
      this.Parent.AlterMorale(-4, Game.instance.CurrentDate.AddDays(14.0));
      this.Parent.ConcludeEvent();
    }

    public override void Ignored() => this.StandByDecision(true);
  }

  internal class CheckPromiseKeptNode : PromiseNode
  {
    private DroppedLastMatchEvent Parent { get; }

    public CheckPromiseKeptNode(DroppedLastMatchEvent playerEvent)
    {
      this.Parent = playerEvent;
      this.NodeID = 1;
      this.TriggerType = RandomGameEvent.TriggerPoint.PostMatch;
    }

    public override void Execute()
    {
      int count = Game.CurrentUserClubData.GetPlayedFixturesSince(this.Parent.EventStartDate).Count;
      if ((count >= 1 ? 1 : (!this.Parent.Player.NotPlayedInLastXMatches(count) ? 1 : 0)) == 0)
        return;
      this.EvaluatePromise();
      this.Parent.ChangeNode(2);
    }

    public override void EvaluatePromise()
    {
      if (!this.Parent.Player.NotPlayedInLastXMatches(1))
      {
        this.Parent.AddPlayerInboxResponse(PlayerResponse.KeptPromise);
        this.Parent.AlterMorale(2, Game.instance.CurrentDate.AddDays(14.0));
      }
      else
      {
        this.Parent.IncrementBrokenPromiseCount(1);
        this.Parent.AddPlayerInboxResponse(PlayerResponse.BrokePromise);
        this.Parent.AlterMorale(-2, Game.instance.CurrentDate.AddDays(14.0));
      }
    }
  }

  internal class FollowUpNode : PromiseNode
  {
    private DroppedLastMatchEvent Parent { get; }

    public FollowUpNode(DroppedLastMatchEvent playerEvent)
    {
      this.Parent = playerEvent;
      this.NodeID = 2;
      this.TriggerType = RandomGameEvent.TriggerPoint.PostMatch;
    }

    public override void Execute()
    {
      if (Game.CurrentUserClubData.GetPlayedFixturesSince(this.Parent.EventStartDate).Count < 3)
        return;
      this.EvaluatePromise();
      this.Parent.ConcludeEvent();
    }

    public override void EvaluatePromise()
    {
      if (Game.instance.CurrentManagedClub.PerformanceManager.RecentMinutesPlayed(this.Parent.PlayerID, this.Parent.EventStartDate, false) >= 60)
        return;
      this.Parent.AlterMorale(-2, Game.instance.CurrentDate.AddDays(14.0));
      this.Parent.IncrementBrokenPromiseCount(1);
    }
  }
}
