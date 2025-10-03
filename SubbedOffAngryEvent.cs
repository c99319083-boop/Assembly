// Decompiled with JetBrains decompiler
// Type: SubbedOffAngryEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class SubbedOffAngryEvent : PlayerEvent
{
  public override int TriggerChance { get; } = 100;

  protected override string EventStringIdentifier { get; } = "subbedoffangry";

  public SubbedOffAngryEvent(int playerID = -1)
  {
    if (!this.ShouldTrigger(this.TriggerChance) || Game.CurrentUserClubData.LastFixture == (Fixture) null)
      return;
    this.EventName = "Subbed Off Angry Event";
    this.EventID = 10;
    this.TimeOutDate = this.EventStartDate.AddDays(2.0);
    this.Player = this.AssignPlayer(new Func<List<PlayerData>>(((PlayerEvent) this).SetTriggerConditions), playerID);
    if (this.Player == null)
      return;
    this.CreateNodes();
    this.CommenceEvent();
  }

  public SubbedOffAngryEvent(RandomGameEvent randomGameEvent)
  {
    this.RestoreBaseValues(randomGameEvent);
  }

  protected override List<PlayerData> SetTriggerConditions()
  {
    List<PlayerData> playerDataList = new List<PlayerData>();
    Club currentUserClubData = Game.CurrentUserClubData;
    Fixture lastFixture = currentUserClubData.LastFixture;
    if (lastFixture == (Fixture) null || lastFixture.sub == null || lastFixture.sub.Count == 0 || lastFixture.GetFixtureResultForTeam(currentUserClubData.ID) != Fixture.FixtureResult.Lose)
      return playerDataList;
    Span<int> span = stackalloc int[lastFixture.sub.Count];
    for (int index = 0; index < lastFixture.sub.Count; ++index)
      span[index] = lastFixture.sub[index].playeroffid;
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) currentUserClubData.squad.Players)
    {
      if (!PlayerEvent.AlreadyHasThisEvent(EventTypes.SubbedOffAngry, player.Id) && MemoryExtensions.IndexOf<int>(span, player.Id) != -1 && !player.IsInjured && PlayerSquadStatus.Compare(player.SquadStatus, ePlayerSquadStatus.FirstTeam) >= 0 && (player.Compatibility == RGYBCompatibility.Low || player.ConcernsManagedClub.PlayerFormExtra.IsConcerned || player.Concerns.ClubResults.IsConcerned || PlayerConcernsManager.HasSeriousConcern(player) || player.Loyalty == AttributeDiscreteValue.Low && player.Ambition >= AttributeDiscreteValue.Medium))
        playerDataList.Add(player);
    }
    return playerDataList;
  }

  public override void CreateNodes()
  {
    this.Nodes = new List<Node>()
    {
      (Node) new SubbedOffAngryEvent.EntryNode(this),
      (Node) new SubbedOffAngryEvent.CheckPromiseKeptNode(this),
      (Node) new SubbedOffAngryEvent.FollowUpNode(this)
    };
  }

  public override void CommenceEvent()
  {
    base.CommenceEvent();
    EventsMessageManager.PlayerEventSubbedOffAngryEntry(this.Player.Id, (PlayerEvent) this, Game.instance.RandomRange(0, 1));
  }

  internal enum SubbedOffAngryNode
  {
    Entry,
    CheckPromiseKept,
    FollowUp,
  }

  internal class EntryNode : OptionsNode
  {
    private SubbedOffAngryEvent Parent { get; }

    public EntryNode(SubbedOffAngryEvent gameEvent)
    {
      this.NodeID = 0;
      this.Parent = gameEvent;
      this.TriggerType = RandomGameEvent.TriggerPoint.PostMatch;
    }

    public override void Execute()
    {
      if (this.HasTimedOut(this.Parent.TimeOutDate))
        this.ChosenOption = 2;
      switch (this.ChosenOption)
      {
        case 0:
          this.PlayNextGame();
          break;
        case 1:
          this.PlayerLookedTired();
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
      int modifyAmount = 0;
      if (player.LastMatchGameTime < 70 && player.Fitness <= (byte) 75)
        modifyAmount = 2;
      else if (player.Loyalty >= AttributeDiscreteValue.Medium)
        modifyAmount = 1;
      this.Parent.AddPlayerInboxResponse(PlayerResponse.Happy, userResponse);
      this.Parent.AlterMorale(modifyAmount, Game.instance.CurrentDate.AddDays(14.0));
    }

    private void PositiveOutcome2(PlayerData player, string userResponse)
    {
      if (player.Concerns.ColourCode.IsHappy)
        this.Parent.AlterMorale(1, Game.instance.CurrentDate.AddDays(14.0));
      this.Parent.AddPlayerInboxResponse(PlayerResponse.Happy, userResponse);
    }

    private void PositiveOutcome3(PlayerData player, string userResponse)
    {
      if (player.Loyalty >= AttributeDiscreteValue.Medium && player.SquadStatus == ePlayerSquadStatus.KeyPlayer || player.SquadStatus == ePlayerSquadStatus.FirstTeam)
      {
        this.Parent.AddPlayerInboxResponse(PlayerResponse.VeryHappy, userResponse);
        this.Parent.AlterMorale(2, Game.instance.CurrentDate.AddDays(14.0));
      }
      else
        this.Parent.AddPlayerInboxResponse(PlayerResponse.Happy, userResponse);
    }

    private void PlayerLookedTired()
    {
      PlayerData player = this.Parent.Player;
      int num = Game.instance.RandomRange(0, 100);
      string fromChosenOption = this.GetOptionTextFromChosenOption();
      if (num.WithinRange(0, 30))
        this.NeutralOutcome1(player, fromChosenOption);
      else if (num.WithinRange(31 /*0x1F*/, 70))
        this.NeutralOutcome2(player, fromChosenOption);
      else if (num.WithinRange(71, 100))
        this.NeutralOutcome3(player, fromChosenOption);
      this.Parent.ConcludeEvent();
    }

    private void NeutralOutcome1(PlayerData player, string userResponse)
    {
      PlayerResponse playerResponse;
      int modifyAmount;
      if (player.LastMatchGameTime < 70 && player.Fitness <= (byte) 70)
      {
        playerResponse = PlayerResponse.Happy;
        modifyAmount = 1;
      }
      else if (player.Ambition >= AttributeDiscreteValue.Medium)
      {
        playerResponse = PlayerResponse.Happy;
        modifyAmount = 1;
      }
      else
      {
        playerResponse = PlayerResponse.Unhappy;
        modifyAmount = -1;
      }
      this.Parent.AddPlayerInboxResponse(playerResponse, userResponse);
      this.Parent.AlterMorale(modifyAmount, Game.instance.CurrentDate.AddDays(14.0));
    }

    private void NeutralOutcome2(PlayerData player, string userResponse)
    {
      PlayerResponse playerResponse;
      int modifyAmount;
      if (player.Loyalty >= AttributeDiscreteValue.Medium && player.SquadStatus == ePlayerSquadStatus.FirstTeam || player.SquadStatus == ePlayerSquadStatus.KeyPlayer)
      {
        playerResponse = PlayerResponse.Happy;
        modifyAmount = 1;
      }
      else
      {
        playerResponse = PlayerResponse.Unhappy;
        modifyAmount = -1;
      }
      this.Parent.AddPlayerInboxResponse(playerResponse, userResponse);
      this.Parent.AlterMorale(modifyAmount, Game.instance.CurrentDate.AddDays(14.0));
    }

    private void NeutralOutcome3(PlayerData player, string userResponse)
    {
      PlayerResponse playerResponse;
      int modifyAmount;
      if (player.Ambition >= AttributeDiscreteValue.Medium && player.SquadStatus == ePlayerSquadStatus.Rotation || player.SquadStatus == ePlayerSquadStatus.Backup)
      {
        playerResponse = PlayerResponse.Happy;
        modifyAmount = 1;
      }
      else
      {
        playerResponse = PlayerResponse.Unhappy;
        modifyAmount = -1;
      }
      this.Parent.AddPlayerInboxResponse(playerResponse, userResponse);
      this.Parent.AlterMorale(modifyAmount, Game.instance.CurrentDate.AddDays(14.0));
    }

    private void StandByDecision()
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
      this.Parent.ConcludeEvent();
    }

    private void NegativeOutcome1(PlayerData player, string userResponse)
    {
      PlayerResponse playerResponse = PlayerResponse.Unhappy;
      int modifyAmount = -1;
      if (player.Loyalty >= AttributeDiscreteValue.Medium && player.SquadStatus == ePlayerSquadStatus.KeyPlayer || player.SquadStatus == ePlayerSquadStatus.FirstTeam)
      {
        playerResponse = PlayerResponse.VeryUnhappy;
        modifyAmount = -2;
      }
      this.Parent.AddPlayerInboxResponse(playerResponse, userResponse);
      this.Parent.AlterMorale(modifyAmount, Game.instance.CurrentDate.AddDays(14.0));
    }

    private void NegativeOutcome2(PlayerData player, string userResponse)
    {
      int modifyAmount = 0;
      if (player.Ambition >= AttributeDiscreteValue.Medium && player.SquadStatus == ePlayerSquadStatus.Rotation || player.SquadStatus == ePlayerSquadStatus.Backup)
        modifyAmount = -1;
      this.Parent.AddPlayerInboxResponse(PlayerResponse.Unhappy, userResponse);
      this.Parent.AlterMorale(modifyAmount, Game.instance.CurrentDate.AddDays(14.0));
    }

    private void NegativeOutcome3(PlayerData player, string userResponse)
    {
      PlayerResponse playerResponse = PlayerResponse.Unhappy;
      int modifyAmount = -1;
      if (player.Loyalty == AttributeDiscreteValue.Low && player.Ambition == AttributeDiscreteValue.High)
      {
        playerResponse = PlayerResponse.VeryUnhappy;
        modifyAmount = -2;
      }
      this.Parent.AddPlayerInboxResponse(playerResponse, userResponse);
      this.Parent.AlterMorale(modifyAmount, Game.instance.CurrentDate.AddDays(14.0));
    }

    public override void Ignored()
    {
      this.Parent.IncrementRefusalCount(1);
      this.Parent.AddAutomatedResponse();
      int modifyAmount = -1;
      if (this.Parent.Player.Loyalty >= AttributeDiscreteValue.Medium && this.Parent.Player.SquadStatus == ePlayerSquadStatus.KeyPlayer || this.Parent.Player.SquadStatus == ePlayerSquadStatus.FirstTeam)
        modifyAmount = -2;
      this.Parent.AlterMorale(modifyAmount, Game.instance.CurrentDate.AddDays(14.0));
    }
  }

  internal class CheckPromiseKeptNode : PromiseNode
  {
    private SubbedOffAngryEvent Parent { get; }

    public CheckPromiseKeptNode(SubbedOffAngryEvent playerEvent)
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
      if (this.Parent.Player.LastMatchGameTime > 75)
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
      this.Parent.ConcludeEvent();
    }
  }

  internal class FollowUpNode : PromiseNode
  {
    private SubbedOffAngryEvent Parent { get; }

    public FollowUpNode(SubbedOffAngryEvent playerEvent)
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
      if (Game.instance.CurrentManagedClub.PerformanceManager.RecentMinutesPlayed(this.Parent.PlayerID, this.Parent.EventStartDate, false) < 60)
      {
        this.Parent.AlterMorale(-2, Game.instance.CurrentDate.AddDays(14.0));
        this.Parent.IncrementBrokenPromiseCount(1);
      }
      else
        this.Parent.AlterMorale(1, Game.instance.CurrentDate.AddDays(14.0));
    }
  }
}
