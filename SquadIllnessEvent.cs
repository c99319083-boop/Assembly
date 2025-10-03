// Decompiled with JetBrains decompiler
// Type: SquadIllnessEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class SquadIllnessEvent : PlayerEvent
{
  public override int TriggerChance { get; } = 25;

  protected override string EventStringIdentifier { get; } = "squadillness";

  public DateTime ReturnDate
  {
    get => this.DateTime3;
    set => this.DateTime3 = value;
  }

  public SquadIllnessEvent(int playerID = -1)
  {
    if (!this.ShouldTrigger(this.TriggerChance))
      return;
    this.EventName = "Squad Illness Event";
    this.EventID = 12;
    this.TimeOutDate = this.EventStartDate.AddDays(2.0);
    this.Player = this.AssignPlayer(new Func<List<PlayerData>>(((PlayerEvent) this).SetTriggerConditions), playerID);
    if (this.Player == null)
      return;
    this.CreateNodes();
    this.CommenceEvent();
  }

  public SquadIllnessEvent(RandomGameEvent randomGameEvent)
  {
    this.RestoreBaseValues(randomGameEvent);
    this.ReturnDate = randomGameEvent.DateTime3;
  }

  protected override List<PlayerData> SetTriggerConditions()
  {
    List<PlayerData> playerDataList = new List<PlayerData>();
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) Game.CurrentUserClubData.squad.Players)
    {
      if (!PlayerEvent.AlreadyHasThisEvent(EventTypes.SquadIllness, player.Id) && !this.HasHadEventRecently(EventTypes.SquadIllness, player.Id) && (player.Fitness <= (byte) 50 && player.Morale <= (byte) 7 || player.Fitness <= (byte) 60 && player.Age > 25))
        playerDataList.Add(player);
    }
    return playerDataList;
  }

  public override void CreateNodes()
  {
    this.Nodes = new List<Node>()
    {
      (Node) new SquadIllnessEvent.EntryNode(this),
      (Node) new SquadIllnessEvent.ReturnToClubNode(this)
    };
  }

  public override void CommenceEvent()
  {
    base.CommenceEvent();
    EventsMessageManager.PlayerEventSquadIllnessEntry(this.Player.Id, (PlayerEvent) this);
    ((SquadIllnessEvent.EntryNode) this.CurrentNode).GoHomeAndRestResponse();
  }

  internal enum SquadIllnessNode
  {
    Entry,
    StayWithTeam,
    ReturnToClub,
  }

  internal class EntryNode : Node
  {
    private SquadIllnessEvent Parent { get; }

    public EntryNode(SquadIllnessEvent gameEvent)
    {
      this.NodeID = 0;
      this.Parent = gameEvent;
      this.TriggerType = RandomGameEvent.TriggerPoint.NewDay;
    }

    public override void Execute()
    {
    }

    internal void GoHomeAndRestResponse()
    {
      this.Parent.Player.StatusInfo.AbsentFromSquad = true;
      this.Parent.ReturnDate = Game.instance.CurrentDate.AddDays(7.0);
      this.Parent.ChangeNode(2);
    }
  }

  internal class ReturnToClubNode : Node
  {
    private SquadIllnessEvent Parent { get; }

    public ReturnToClubNode(SquadIllnessEvent gameEvent)
    {
      this.NodeID = 2;
      this.Parent = gameEvent;
      this.TriggerType = RandomGameEvent.TriggerPoint.NewDay;
    }

    public override void Execute()
    {
      if (!(Game.instance.CurrentDate >= this.Parent.ReturnDate))
        return;
      this.Parent.Player.StatusInfo.AbsentFromSquad = false;
      this.Parent.ConcludeEvent();
    }
  }
}
