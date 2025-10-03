// Decompiled with JetBrains decompiler
// Type: TrainingBustUpEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public class TrainingBustUpEvent : PlayerEvent
{
  public override int TriggerChance { get; } = 100;

  public PlayerData SecondPlayer
  {
    get => Game.CurrentUserClubData.squad.GetPlayerById(this.Int2);
    set => this.Int2 = value.Id;
  }

  protected override string EventStringIdentifier { get; } = "trainingbustup";

  public TrainingBustUpEvent(int playerID = -1)
  {
    if (!this.ShouldTrigger(this.TriggerChance))
      return;
    this.EventName = "Training Bust Up Player Event";
    this.EventID = 16 /*0x10*/;
    this.TimeOutDate = this.EventStartDate.AddDays(2.0);
    this.Player = this.AssignPlayer(new Func<List<PlayerData>>(((PlayerEvent) this).SetTriggerConditions), playerID);
    List<PlayerData> list = this.SetTriggerConditions().Where<PlayerData>((Func<PlayerData, bool>) (x => x.Id != this.Player.Id)).ToList<PlayerData>();
    if (list.Count > 0)
      this.SecondPlayer = list.RandomElement<PlayerData>();
    if (this.Player == null || this.SecondPlayer == null)
      return;
    this.CreateNodes();
    this.CommenceEvent();
  }

  public TrainingBustUpEvent(RandomGameEvent randomGameEvent)
  {
    this.SecondPlayer = Game.CurrentUserClubData.squad.GetPlayerById(randomGameEvent.Int2);
    if (this.SecondPlayer == null)
      this.ConcludeEvent();
    this.RestoreBaseValues(randomGameEvent);
  }

  protected override List<PlayerData> SetTriggerConditions()
  {
    List<PlayerData> playerDataList = new List<PlayerData>();
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) Game.CurrentUserClubData.squad.Players)
    {
      if (!PlayerEvent.AlreadyHasThisEvent(EventTypes.PlayNextGame, player.Id) && !player.IsInjured && (!player.Concerns.ColourCode.IsHappy || (double) player.Morale < 6.5))
        playerDataList.Add(player);
    }
    return playerDataList;
  }

  public override void CreateNodes()
  {
    this.Nodes = new List<Node>()
    {
      (Node) new TrainingBustUpEvent.EntryNode(this)
    };
  }

  public override void CommenceEvent()
  {
    base.CommenceEvent();
    EventsMessageManager.PlayerEventTrainingBustUpEntry(this.Player.Id, (PlayerEvent) this, Game.instance.RandomRange(0, 2));
  }

  public override void DebugMessage()
  {
    DebugSM.LogError($"EVENT: {this.EventName} | PLAYERS: {this.Player.FullName} {this.Player.Id} AND {this.SecondPlayer.FullName} {this.SecondPlayer.Id} | CURRENT NODE: {this.CurrentNodeID} | START DATE: {this.EventStartDate}");
  }

  internal enum TrainingBustUpNode
  {
    Entry,
  }

  internal class EntryNode : OptionsNode
  {
    private TrainingBustUpEvent Parent { get; }

    public EntryNode(TrainingBustUpEvent gameEvent)
    {
      this.Parent = gameEvent;
      this.NodeID = 0;
      this.TriggerType = RandomGameEvent.TriggerPoint.NewDay;
    }

    public override void Execute()
    {
      bool ignored = this.HasTimedOut(this.Parent.TimeOutDate);
      if (ignored)
        this.ChosenOption = 2;
      switch (this.ChosenOption)
      {
        case 0:
          this.Response01();
          break;
        case 1:
          this.Response02();
          break;
        case 2:
          this.Response03(ignored);
          break;
      }
    }

    private void Response01()
    {
      this.Parent.AddPlayerInboxResponse(PlayerResponse.Happy, this.GetOptionTextFromChosenOption());
      this.Parent.ConcludeEvent();
    }

    private void Response02()
    {
      this.Parent.AddPlayerInboxResponse(PlayerResponse.Happy, this.GetOptionTextFromChosenOption());
      this.Parent.ConcludeEvent();
    }

    private void Response03(bool ignored = false)
    {
      if (ignored)
        this.Parent.AddAutomatedResponse();
      else
        this.Parent.AddPlayerInboxResponse(PlayerResponse.Happy, this.GetOptionTextFromChosenOption());
      this.Parent.ConcludeEvent();
    }
  }
}
