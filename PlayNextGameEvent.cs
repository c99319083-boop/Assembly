// Decompiled with JetBrains decompiler
// Type: PlayNextGameEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class PlayNextGameEvent : PlayerEvent, IMatchSpecific
{
  protected override string EventStringIdentifier { get; } = "playnextmatch";

  public override int TriggerChance { get; } = 20;

  public override List<EventTypes> IncompatibleEventTypes { get; } = new List<EventTypes>()
  {
    EventTypes.PaternityLeave,
    EventTypes.SquadIllness,
    EventTypes.NeedRest
  };

  public int EventFixtureID
  {
    get => this.Int4;
    set => this.Int4 = value;
  }

  public int MatchesPlayedDeadline
  {
    get => this.Int2;
    set => this.Int2 = value;
  }

  public bool RefusedRequest
  {
    get => this.Bool1;
    set => this.Bool1 = value;
  }

  public PlayNextGameEvent(int playerID = -1)
  {
    NextFixtureInfo nextFixtureForTeam = FixtureListHelpers.GetNextFixtureForTeam(Game.instance.CurrentManagedClubId);
    if (nextFixtureForTeam == null || !this.ShouldTrigger(this.TriggerChance))
      return;
    this.EventName = "Play Next App Event";
    this.EventID = 0;
    this.TimeOutDate = nextFixtureForTeam.date.AddHours(3.0);
    this.Player = this.AssignPlayer(new Func<List<PlayerData>>(((PlayerEvent) this).SetTriggerConditions), playerID);
    this.EventFixtureID = nextFixtureForTeam.fixture.FixtureDbRecordId;
    if (this.Player == null)
      return;
    this.CreateNodes();
    this.CommenceEvent();
  }

  public PlayNextGameEvent(RandomGameEvent randomGameEvent)
  {
    this.RestoreBaseValues(randomGameEvent);
    this.MatchesPlayedDeadline = randomGameEvent.Int2;
  }

  protected override List<PlayerData> SetTriggerConditions()
  {
    List<PlayerData> playerDataList = new List<PlayerData>();
    Club currentUserClubData = Game.CurrentUserClubData;
    Fixture fixture = FixtureListHelpers.GetNextFixtureForTeam(currentUserClubData.ID).fixture;
    bool flag = Fixture.IsBigMatch(fixture);
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) currentUserClubData.squad.Players)
    {
      if (!this.HasHadEventRecently(this.IncompatibleEventTypes, player.Id) && !player.IsGoalKeeper && !player.IsInjured && !player.IsOnInternationalDuty && player.Fitness >= (byte) 95 && !player.IsSuspended(currentUserClubData.AssociationId, fixture.competitiontype, fixture.CompetitionID))
      {
        if (flag)
        {
          if (PlayerSquadStatus.Compare(player.SquadStatus, ePlayerSquadStatus.FirstTeam) >= 0 && (player.Ambition == AttributeDiscreteValue.High && player.HandlingPressure >= AttributeDiscreteValue.Medium || player.Compatibility == RGYBCompatibility.Low))
            playerDataList.Add(player);
        }
        else if (PlayerSquadStatus.Compare(player.SquadStatus, ePlayerSquadStatus.Rotation) >= 0 && player.NotPlayedInLastXMatches(3) && (player.Ambition >= AttributeDiscreteValue.Medium || player.Compatibility == RGYBCompatibility.Low))
          playerDataList.Add(player);
      }
    }
    return playerDataList;
  }

  public override void CreateNodes()
  {
    this.Nodes = new List<Node>()
    {
      (Node) new PlayNextGameEvent.EntryNode(this),
      (Node) new PlayNextGameEvent.CheckPromiseKeptNode(this)
    };
  }

  public override void CommenceEvent()
  {
    base.CommenceEvent();
    EventsMessageManager.PlayerEventPlayNextMatchEntry(this.Player.Id, (PlayerEvent) this, Game.instance.RandomRange(0, 2));
    this.MatchesPlayedDeadline = 1;
  }

  public void UpdateEvent(Fixture fixture)
  {
    if (!fixture.IsPlayed || fixture.FixtureDbRecordId != this.EventFixtureID || !(this.CurrentNode is PlayNextGameEvent.EntryNode currentNode))
      return;
    currentNode.ChosenOption = 3;
    currentNode.Execute();
  }

  internal enum PlayNextGameNode
  {
    Entry,
    CheckPromiseKept,
  }

  internal class EntryNode : OptionsNode
  {
    private PlayNextGameEvent Parent { get; }

    public EntryNode(PlayNextGameEvent gameEvent)
    {
      this.NodeID = 0;
      this.Parent = gameEvent;
      this.TriggerType = RandomGameEvent.TriggerPoint.PreMatch;
    }

    public override void Execute()
    {
      if (this.HasTimedOut(this.Parent.TimeOutDate))
        this.ChosenOption = 3;
      switch (this.ChosenOption)
      {
        case 0:
          this.PromiseNextGame();
          break;
        case 1:
          this.PromisePlaySoon();
          break;
        case 2:
          this.RefuseRequest();
          break;
        case 3:
          this.Ignored();
          break;
      }
    }

    private void PromiseNextGame()
    {
      PlayerData player = this.Parent.Player;
      int num = Game.instance.RandomRange(0, 100);
      string fromChosenOption = this.GetOptionTextFromChosenOption();
      if (num.WithinRange(0, 30))
        this.PositiveOutcome1(player, fromChosenOption);
      else if (num.WithinRange(31 /*0x1F*/, 70))
        this.PositiveOutcome2(player, fromChosenOption);
      else if (num.WithinRange(71, 100))
        this.PositiveOutcome3(player, fromChosenOption);
      this.Parent.ChangeNode(1);
    }

    private void PositiveOutcome1(PlayerData player, string userResponse)
    {
      PlayerResponse playerResponse = PlayerResponse.Happy;
      int modifyAmount = 1;
      if (player.Ambition == AttributeDiscreteValue.High && player.Loyalty == AttributeDiscreteValue.High)
      {
        playerResponse = PlayerResponse.VeryHappy;
        modifyAmount = 3;
      }
      this.Parent.AddPlayerInboxResponse(playerResponse, userResponse);
      this.Parent.AlterMorale(modifyAmount, Game.instance.CurrentDate.AddDays(14.0));
    }

    private void PositiveOutcome2(PlayerData player, string userResponse)
    {
      this.Parent.AddPlayerInboxResponse(PlayerResponse.Happy, userResponse);
      if (player.Loyalty >= AttributeDiscreteValue.Medium && player.HandlingPressure >= AttributeDiscreteValue.Medium && player.SquadStatus == ePlayerSquadStatus.KeyPlayer || player.SquadStatus == ePlayerSquadStatus.FirstTeam)
        this.Parent.AlterMorale(2, Game.instance.CurrentDate.AddMonths(2));
      else
        this.Parent.AlterMorale(1, Game.instance.CurrentDate.AddDays(14.0));
    }

    private void PositiveOutcome3(PlayerData player, string userResponse)
    {
      int modifyAmount = 1;
      DateTime expiryDate = Game.instance.CurrentDate.AddDays(14.0);
      if (player.RatingState == PlayerRatingState.INCREASING && player.Ambition >= AttributeDiscreteValue.Medium)
      {
        modifyAmount = 2;
        expiryDate = Game.instance.CurrentDate.AddMonths(2);
      }
      this.Parent.AddPlayerInboxResponse(PlayerResponse.Happy, userResponse);
      this.Parent.AlterMorale(modifyAmount, expiryDate);
    }

    private void PromisePlaySoon()
    {
      PlayerData player = this.Parent.Player;
      int num = Game.instance.RandomRange(0, 100);
      string fromChosenOption = this.GetOptionTextFromChosenOption();
      this.Parent.MatchesPlayedDeadline = Game.instance.RandomRange(2, 5);
      if (num.WithinRange(0, 30))
        this.NeutralOutcome1(player, fromChosenOption);
      else if (num.WithinRange(31 /*0x1F*/, 70))
        this.NeutralOutcome2(player, fromChosenOption);
      else if (num.WithinRange(71, 100))
        this.NeutralOutcome3(player, fromChosenOption);
      this.Parent.ChangeNode(1);
    }

    private void NeutralOutcome1(PlayerData player, string userResponse)
    {
      this.Parent.AddPlayerInboxResponse(Translation.GetText("msg-event-droppedlastmatch-neut-1"), userResponse);
      if (player.Ambition != AttributeDiscreteValue.High || player.Loyalty != AttributeDiscreteValue.High)
        return;
      this.Parent.AlterMorale(1, Game.instance.CurrentDate.AddDays(14.0));
    }

    private void NeutralOutcome2(PlayerData player, string userResponse)
    {
      this.Parent.AddPlayerInboxResponse(Translation.GetText("msg-event-droppedlastmatch-neut-1"), userResponse);
      if ((player.Loyalty < AttributeDiscreteValue.Medium || player.HandlingPressure < AttributeDiscreteValue.Medium || player.SquadStatus != ePlayerSquadStatus.KeyPlayer) && player.SquadStatus != ePlayerSquadStatus.FirstTeam)
        return;
      this.Parent.AlterMorale(1, Game.instance.CurrentDate.AddDays(14.0));
    }

    private void NeutralOutcome3(PlayerData player, string userResponse)
    {
      this.Parent.AddPlayerInboxResponse(Translation.GetText("msg-event-droppedlastmatch-neut-1"), userResponse);
      if (player.RatingState == PlayerRatingState.INCREASING || player.Ambition < AttributeDiscreteValue.Medium)
        return;
      this.Parent.AlterMorale(1, Game.instance.CurrentDate.AddDays(14.0));
    }

    private void RefuseRequest()
    {
      PlayerData player = this.Parent.Player;
      int num = Game.instance.RandomRange(0, 100);
      string fromChosenOption = this.GetOptionTextFromChosenOption();
      if (num.WithinRange(0, 30))
        this.NegativeOutcome1(player, fromChosenOption);
      else if (num.WithinRange(31 /*0x1F*/, 60))
        this.NegativeOutcome2(player, fromChosenOption);
      else if (num.WithinRange(61, 100))
        this.NegativeOutcome3(player, fromChosenOption);
      this.Parent.RefusedRequest = true;
      this.Parent.IncrementRefusalCount(1);
      this.Parent.ChangeNode(1);
    }

    private void NegativeOutcome1(PlayerData player, string userResponse)
    {
      PlayerResponse playerResponse = PlayerResponse.Unhappy;
      int modifyAmount = -1;
      if (player.Loyalty == AttributeDiscreteValue.High && player.Ambition == AttributeDiscreteValue.High)
      {
        playerResponse = PlayerResponse.VeryUnhappy;
        modifyAmount = -2;
      }
      this.Parent.AddPlayerInboxResponse(playerResponse, userResponse);
      this.Parent.AlterMorale(modifyAmount, Game.instance.CurrentDate.AddDays(14.0));
    }

    private void NegativeOutcome2(PlayerData player, string userResponse)
    {
      int modifyAmount = -1;
      if (player.Loyalty >= AttributeDiscreteValue.Medium && player.HandlingPressure >= AttributeDiscreteValue.Medium && player.SquadStatus == ePlayerSquadStatus.Rotation || player.SquadStatus == ePlayerSquadStatus.Backup)
        modifyAmount = -2;
      this.Parent.AddPlayerInboxResponse(PlayerResponse.Unhappy, userResponse);
      this.Parent.AlterMorale(modifyAmount, Game.instance.CurrentDate.AddDays(14.0));
    }

    private void NegativeOutcome3(PlayerData player, string userResponse, bool ignoredRequest = false)
    {
      PlayerResponse playerResponse = PlayerResponse.Unhappy;
      int modifyAmount = -1;
      if (player.RatingState == PlayerRatingState.INCREASING)
      {
        playerResponse = PlayerResponse.VeryUnhappy;
        this.Parent.AlterMorale(modifyAmount, Game.instance.CurrentDate.AddDays(14.0));
      }
      else
      {
        if (player.RatingState == PlayerRatingState.PEAK)
          modifyAmount = -2;
        this.Parent.AlterMorale(modifyAmount, Game.instance.CurrentDate.AddDays(14.0));
      }
      if (ignoredRequest)
      {
        this.Parent.AddAutomatedResponse();
        this.Parent.ConcludeEvent();
      }
      else
        this.Parent.AddPlayerInboxResponse(playerResponse, userResponse);
    }

    public override void Ignored()
    {
      PlayerData player = this.Parent.Player;
      this.Parent.AddAutomatedResponse();
      this.Parent.IncrementRefusalCount(1);
      int modifyAmount = -1;
      if (player.Loyalty == AttributeDiscreteValue.High && player.Ambition == AttributeDiscreteValue.High)
        modifyAmount = -2;
      this.Parent.AlterMorale(modifyAmount, Game.instance.CurrentDate.AddDays(14.0));
      this.Parent.ConcludeEvent();
    }
  }

  internal class CheckPromiseKeptNode : PromiseNode
  {
    private PlayNextGameEvent Parent { get; }

    public CheckPromiseKeptNode(PlayNextGameEvent playerEvent)
    {
      this.Parent = playerEvent;
      this.NodeID = 1;
      this.TriggerType = RandomGameEvent.TriggerPoint.PostMatch;
    }

    public override void Execute()
    {
      int count = Game.CurrentUserClubData.GetPlayedFixturesSince(this.Parent.EventStartDate).Count;
      if ((count >= this.Parent.MatchesPlayedDeadline ? 1 : (!this.Parent.Player.NotPlayedInLastXMatches(count) ? 1 : 0)) == 0)
        return;
      this.EvaluatePromise();
      this.Parent.ConcludeEvent();
    }

    public override void EvaluatePromise()
    {
      if (!this.Parent.Player.NotPlayedInLastXMatches(this.Parent.MatchesPlayedDeadline))
      {
        if (this.Parent.RefusedRequest)
          this.Parent.AddPlayerInboxResponse(PlayerResponse.DecisionChanged);
        else
          this.Parent.AddPlayerInboxResponse(PlayerResponse.KeptPromise);
      }
      else
      {
        this.Parent.IncrementBrokenPromiseCount(1);
        if (this.Parent.RefusedRequest)
          return;
        this.Parent.AddPlayerInboxResponse(PlayerResponse.BrokePromise);
        this.Parent.AlterMorale(-2, Game.instance.CurrentDate.AddDays(14.0));
      }
    }
  }
}
