// Decompiled with JetBrains decompiler
// Type: ForeignPlayerVisitingHomeEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class ForeignPlayerVisitingHomeEvent : PlayerEvent
{
  public override int TriggerChance { get; } = 90;

  public DateTime ReturnDate
  {
    get => this.DateTime3;
    set => this.DateTime3 = value;
  }

  protected override string EventStringIdentifier { get; } = "foreignplayervisithome";

  public ForeignPlayerVisitingHomeEvent(int playerID = -1)
  {
    if (!this.ShouldTrigger(this.TriggerChance))
      return;
    this.EventName = "Foreign Player Visiting Home Event";
    this.EventID = 5;
    this.TimeOutDate = Game.instance.CurrentDate.AddDays(1.0);
    this.Player = this.AssignPlayer(new Func<List<PlayerData>>(((PlayerEvent) this).SetTriggerConditions), playerID);
    this.ReturnDate = Game.instance.CurrentDate.AddDays(7.0);
    if (this.Player == null)
      return;
    this.CreateNodes();
    this.CommenceEvent();
  }

  public ForeignPlayerVisitingHomeEvent(RandomGameEvent randomGameEvent)
  {
    this.RestoreBaseValues(randomGameEvent);
    this.ReturnDate = randomGameEvent.DateTime3;
  }

  protected override List<PlayerData> SetTriggerConditions()
  {
    List<PlayerData> playerDataList = new List<PlayerData>();
    Club currentUserClubData = Game.CurrentUserClubData;
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) currentUserClubData.squad.Players)
    {
      if (!PlayerEvent.AlreadyHasThisEvent(EventTypes.ForeignPlayerVisitingHome, player.Id) && player.IsRespawn && player.CountryDataId != currentUserClubData.AssociationId)
        playerDataList.Add(player);
    }
    return playerDataList;
  }

  public override void CreateNodes()
  {
    this.Nodes = new List<Node>()
    {
      (Node) new ForeignPlayerVisitingHomeEvent.EntryNode(this)
    };
  }

  public override void CommenceEvent()
  {
    base.CommenceEvent();
    EventsMessageManager.PlayerEventForeignPlayerGoingHomeEntry(this.Player.Id, (PlayerEvent) this, Game.instance.RandomRange(0, 2));
    this.Player.StatusInfo.AbsentFromSquad = true;
  }

  internal enum ForeignPlayerVisitingHomeNode
  {
    Entry,
    ReturnToClub,
  }

  internal class EntryNode : OptionsNode
  {
    private ForeignPlayerVisitingHomeEvent Parent { get; }

    public EntryNode(ForeignPlayerVisitingHomeEvent gameEvent)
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
          this.SympathiseWithPlayer();
          break;
        case 1:
          this.ExpressDisappointment();
          break;
        case 2:
          this.Ignored();
          break;
      }
    }

    private void SympathiseWithPlayer()
    {
      this.Parent.ReturnDate = this.Parent.ReturnDate.AddDays(2.0);
      this.Parent.AddPlayerInboxResponse(PlayerResponse.VeryHappy, this.GetOptionTextFromChosenOption());
      this.Parent.ChangeNode(1);
    }

    private void ExpressDisappointment()
    {
      this.Parent.ReturnDate = this.Parent.ReturnDate.AddDays(6.0);
      this.Parent.AddPlayerInboxResponse(PlayerResponse.VeryUnhappy, this.GetOptionTextFromChosenOption());
      this.Parent.ChangeNode(1);
    }

    public override void Ignored()
    {
      this.Parent.ReturnDate = this.Parent.ReturnDate.AddDays(6.0);
      this.Parent.AddAutomatedResponse();
      this.Parent.ChangeNode(1);
    }
  }

  internal class ReturnToClubNode : Node
  {
    private ForeignPlayerVisitingHomeEvent Parent { get; }

    public ReturnToClubNode(ForeignPlayerVisitingHomeEvent gameEvent)
    {
      this.NodeID = 1;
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
