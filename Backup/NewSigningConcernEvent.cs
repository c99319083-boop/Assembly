// Decompiled with JetBrains decompiler
// Type: NewSigningConcernEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class NewSigningConcernEvent : PlayerEvent
{
  public override int TriggerChance { get; } = 100;

  public PlayerData RecentlySignedPlayer
  {
    get => Game.CurrentUserClubData.squad.GetPlayerById(this.Int2);
    set => this.Int2 = value != null ? value.Id : -1;
  }

  protected override string EventStringIdentifier { get; } = "concernnewsigning";

  public NewSigningConcernEvent(int newlySignedPlayerID, int playerID = -1)
  {
    if (!this.ShouldTrigger(this.TriggerChance))
      return;
    this.EventName = "New Signing Concern Event";
    this.EventID = 9;
    this.TimeOutDate = this.EventStartDate.AddDays(2.0);
    this.RecentlySignedPlayer = Game.CurrentUserClubData.squad.GetPlayerById(newlySignedPlayerID);
    if (this.RecentlySignedPlayer != null)
      this.Player = this.AssignPlayer(new Func<List<PlayerData>>(((PlayerEvent) this).SetTriggerConditions), playerID);
    if (this.Player == null)
      return;
    this.CreateNodes();
    this.CommenceEvent();
  }

  public NewSigningConcernEvent(RandomGameEvent randomGameEvent)
  {
    this.RestoreBaseValues(randomGameEvent);
    this.RecentlySignedPlayer = this.AssignPlayer(randomGameEvent.Int2, this.RecentlySignedPlayer);
  }

  protected override List<PlayerData> SetTriggerConditions()
  {
    List<PlayerData> playerDataList = new List<PlayerData>();
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) Game.CurrentUserClubData.squad.Players)
    {
      if (!PlayerEvent.AlreadyHasThisEvent(EventTypes.NewSigningConcern, player.Id) && player.Id != this.RecentlySignedPlayer.Id && player.PreferredPosition == this.RecentlySignedPlayer.PreferredPosition && (int) player.RatingQuick <= (int) this.RecentlySignedPlayer.RatingQuick && PlayerSquadStatus.Compare(player.SquadStatus, ePlayerSquadStatus.Rotation) >= 0 && (player.HandlingPressure == AttributeDiscreteValue.Low || player.ConcernsManagedClub.PlayerFormExtra.IsConcerned || player.ConcernsManagedClub.ContractSquadStatusExtra.IsConcerned || player.ConcernsManagedClub.PlayerGameTime.IsConcerned || player.HandlingPressure <= AttributeDiscreteValue.Medium && player.Ambition == AttributeDiscreteValue.High))
        playerDataList.Add(player);
    }
    return playerDataList;
  }

  public override void CreateNodes()
  {
    this.Nodes = new List<Node>()
    {
      (Node) new NewSigningConcernEvent.EntryNode(this),
      (Node) new NewSigningConcernEvent.CheckPromiseKeptNode(this)
    };
  }

  public override void CommenceEvent()
  {
    base.CommenceEvent();
    EventsMessageManager.PlayerEventNewSigningConcernEntry(this.Player.Id, (PlayerEvent) this, Game.instance.RandomRange(0, 1));
    this.AddMoraleModifier(EventMoraleModifier.CreateMoraleModifier(EventMoraleModifier.MoraleModifierID.ConcernedAtSigning, -2, Game.instance.CurrentDate.AddDays(90.0)), false);
  }

  public override void DebugMessage()
  {
    DebugSM.LogError($"EVENT: {this.EventName} | PLAYERS: {this.Player.FullName} {this.Player.Id} AND {this.RecentlySignedPlayer.FullName} {this.RecentlySignedPlayer.Id} | CURRENT NODE: {this.CurrentNodeID} | START DATE: {this.EventStartDate}");
  }

  internal enum NewSigningConcernNode
  {
    Entry,
    CheckPromiseKept,
  }

  internal class EntryNode : OptionsNode
  {
    private NewSigningConcernEvent Parent { get; }

    public EntryNode(NewSigningConcernEvent gameEvent)
    {
      this.Parent = gameEvent;
      this.NodeID = 0;
      this.TriggerType = RandomGameEvent.TriggerPoint.NewDay;
    }

    public override void Execute()
    {
      if (this.HasTimedOut(this.Parent.TimeOutDate))
        this.ChosenOption = 2;
      switch (this.ChosenOption)
      {
        case 0:
          this.PromiseSameGameTime();
          break;
        case 1:
          this.GameTimeMightChange();
          break;
        case 2:
          this.GameTimeWillReduce();
          break;
      }
    }

    private void PromiseSameGameTime()
    {
      this.Parent.AddPlayerInboxResponse(PlayerResponse.Happy, this.GetOptionTextFromChosenOption());
      this.Parent.AlterMorale(2, Game.instance.CurrentDate.AddDays(90.0));
      this.Parent.ChangeNode(1);
    }

    private void GameTimeMightChange()
    {
      this.Parent.AddPlayerInboxResponse(PlayerResponse.Unhappy, this.GetOptionTextFromChosenOption());
      this.Parent.ChangeNode(1);
    }

    private void GameTimeWillReduce(bool ignoredRequest = false)
    {
      if (ignoredRequest)
        this.Parent.AddAutomatedResponse();
      else
        this.Parent.AddPlayerInboxResponse(PlayerResponse.Unhappy, this.GetOptionTextFromChosenOption());
      this.Parent.ConcludeEvent();
    }
  }

  internal class CheckPromiseKeptNode : PromiseNode
  {
    private NewSigningConcernEvent Parent { get; }

    public CheckPromiseKeptNode(NewSigningConcernEvent playerEvent)
    {
      this.Parent = playerEvent;
      this.NodeID = 1;
      this.TriggerType = RandomGameEvent.TriggerPoint.NewDay;
    }

    public override void Execute()
    {
      if (!(Game.instance.CurrentDate >= this.Parent.EventStartDate.AddDays(90.0)))
        return;
      if (!this.Parent.Player.IsInjured)
        this.EvaluatePromise();
      this.Parent.ConcludeEvent();
    }

    public override void EvaluatePromise()
    {
      if (!this.Parent.Player.ConcernsManagedClub.PlayerGameTime.IsConcerned)
      {
        this.Parent.AddPlayerInboxResponse(PlayerResponse.KeptPromise);
      }
      else
      {
        this.Parent.AddPlayerInboxResponse(PlayerResponse.BrokePromise);
        this.Parent.AlterMorale(-2, Game.instance.CurrentDate.AddDays(14.0));
        this.Parent.IncrementBrokenPromiseCount(1);
      }
    }
  }
}
