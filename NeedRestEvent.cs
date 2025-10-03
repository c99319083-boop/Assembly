// Decompiled with JetBrains decompiler
// Type: NeedRestEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class NeedRestEvent : PlayerEvent, IMatchSpecific
{
  protected override string EventStringIdentifier { get; } = "needrest";

  public override int TriggerChance { get; } = 80 /*0x50*/;

  public override List<EventTypes> IncompatibleEventTypes { get; } = new List<EventTypes>()
  {
    EventTypes.PaternityLeave,
    EventTypes.SquadIllness,
    EventTypes.PlayNextGame
  };

  public int EventFixtureID
  {
    get => this.Int4;
    set => this.Int4 = value;
  }

  public bool RefusedRequest
  {
    get => this.Bool1;
    set => this.Bool1 = value;
  }

  public NeedRestEvent(int playerID = -1)
  {
    NextFixtureInfo nextFixtureForTeam = FixtureListHelpers.GetNextFixtureForTeam(Game.instance.CurrentManagedClubId);
    if (!this.ShouldTrigger(this.TriggerChance) || nextFixtureForTeam == null)
      return;
    this.EventName = "Need Rest Event";
    this.EventID = 1;
    this.TimeOutDate = nextFixtureForTeam.date.AddHours(3.0);
    this.Player = this.AssignPlayer(new Func<List<PlayerData>>(((PlayerEvent) this).SetTriggerConditions), playerID);
    this.EventFixtureID = nextFixtureForTeam.fixture.FixtureDbRecordId;
    if (this.Player == null)
      return;
    this.CreateNodes();
    this.CommenceEvent();
  }

  public NeedRestEvent(RandomGameEvent randomGameEvent) => this.RestoreBaseValues(randomGameEvent);

  protected override List<PlayerData> SetTriggerConditions()
  {
    List<PlayerData> playerDataList = new List<PlayerData>();
    bool flag = Fixture.IsBigMatch(FixtureListHelpers.GetNextFixtureForTeam(Game.instance.CurrentManagedClubId).fixture);
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) Game.CurrentUserClubData.squad.Players)
    {
      if (!PlayerEvent.AlreadyHasThisEvent(EventTypes.NeedRest, player.Id) && !this.HasHadEventRecently(this.IncompatibleEventTypes, player.Id) && !player.IsInjured && player.LastMatchGameTime != 0)
      {
        byte fitness = player.Fitness;
        if (fitness > (byte) 85)
        {
          if (fitness >= (byte) 90)
            continue;
        }
        else if (!player.IsGoalKeeper && !flag && (player.Ambition <= AttributeDiscreteValue.Medium && player.Loyalty <= AttributeDiscreteValue.Medium || player.Compatibility == RGYBCompatibility.Low))
          goto label_7;
        if (player.HandlingPressure > AttributeDiscreteValue.Medium || !player.Concerns.PlayerForm.IsConcerned)
          continue;
label_7:
        playerDataList.Add(player);
      }
    }
    return playerDataList;
  }

  public override void CreateNodes()
  {
    this.Nodes = new List<Node>()
    {
      (Node) new NeedRestEvent.EntryNode(this),
      (Node) new NeedRestEvent.CheckPromiseKept(this)
    };
  }

  public override void CommenceEvent()
  {
    base.CommenceEvent();
    EventsMessageManager.PlayerEventNeedRestEntry(this.Player.Id, (PlayerEvent) this, Game.instance.RandomRange(0, 2));
  }

  public void UpdateEvent(Fixture fixture)
  {
    if (!fixture.IsPlayed || fixture.FixtureDbRecordId != this.EventFixtureID || !(this.CurrentNode is NeedRestEvent.EntryNode currentNode))
      return;
    currentNode.ChosenOption = 3;
    currentNode.Execute();
  }

  internal enum NeedRestNode
  {
    Entry,
    PlayerResponse,
  }

  internal class EntryNode : OptionsNode
  {
    private NeedRestEvent Parent { get; }

    public EntryNode(NeedRestEvent gameEvent)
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
          this.MissMatch();
          break;
        case 1:
          this.MissTraining();
          break;
        case 2:
          this.RefuseRest();
          break;
        case 3:
          this.Ignored();
          break;
      }
    }

    private void MissMatch()
    {
      PlayerResponse playerResponse = PlayerResponse.VeryHappy;
      int modifyAmount = 2;
      if (this.Parent.Player.SquadStatus == ePlayerSquadStatus.KeyPlayer)
      {
        playerResponse = PlayerResponse.Happy;
        modifyAmount = 1;
      }
      this.Parent.AddPlayerInboxResponse(playerResponse, this.GetOptionTextFromChosenOption());
      this.Parent.AlterMorale(modifyAmount, Game.instance.CurrentDate.AddDays(14.0));
      this.Parent.Player.StatusInfo.AbsentFromSquad = true;
      this.Parent.ChangeNode(1);
    }

    private void MissTraining()
    {
      PlayerResponse playerResponse = PlayerResponse.VeryHappy;
      int modifyAmount = 2;
      if (this.Parent.Player.SquadStatus == ePlayerSquadStatus.KeyPlayer)
      {
        playerResponse = PlayerResponse.Happy;
        modifyAmount = 1;
      }
      this.Parent.AddPlayerInboxResponse(playerResponse, this.GetOptionTextFromChosenOption());
      this.Parent.AlterMorale(modifyAmount, Game.instance.CurrentDate.AddDays(14.0));
      this.Parent.ChangeNode(1);
    }

    private void RefuseRest()
    {
      this.Parent.AlterMorale(-2, Game.instance.CurrentDate.AddDays(14.0));
      this.Parent.AddPlayerInboxResponse(PlayerResponse.Unhappy, this.GetOptionTextFromChosenOption());
      this.Parent.IncrementRefusalCount(1);
      this.Parent.RefusedRequest = true;
      this.Parent.ConcludeEvent();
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

  internal class CheckPromiseKept : PromiseNode
  {
    private NeedRestEvent Parent { get; }

    public CheckPromiseKept(NeedRestEvent gameEvent)
    {
      this.NodeID = 1;
      this.TriggerType = RandomGameEvent.TriggerPoint.PostMatch;
      this.Parent = gameEvent;
    }

    public override void Execute()
    {
      this.EvaluatePromise();
      this.Parent.ConcludeEvent();
    }

    public override void EvaluatePromise()
    {
      if (!this.Parent.Player.NotPlayedInLastXMatches(1))
      {
        this.Parent.Player.ApplyFitnessBoost(10);
        if (this.Parent.RefusedRequest)
          this.Parent.AddPlayerInboxResponse(PlayerResponse.DecisionChanged);
        else
          this.Parent.AddPlayerInboxResponse(PlayerResponse.KeptPromise);
      }
      else
      {
        this.Parent.IncrementBrokenPromiseCount(1);
        this.Parent.AddPlayerInboxResponse(PlayerResponse.BrokePromise);
        this.Parent.AlterMorale(-2, Game.instance.CurrentDate.AddDays(14.0));
      }
      this.Parent.Player.StatusInfo.AbsentFromSquad = false;
    }
  }
}
