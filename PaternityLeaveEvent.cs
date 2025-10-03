// Decompiled with JetBrains decompiler
// Type: PaternityLeaveEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class PaternityLeaveEvent : PlayerEvent
{
  public override int TriggerChance { get; } = 5;

  public DateTime ReturnDate
  {
    get => this.DateTime3;
    set => this.DateTime3 = value;
  }

  protected override string EventStringIdentifier { get; } = "paternityleave";

  public PaternityLeaveEvent(int playerID = -1)
  {
    if (!this.ShouldTrigger(this.GetTriggerChance()))
      return;
    this.EventName = "Paternity Leave Event";
    this.EventID = 15;
    this.TimeOutDate = this.EventStartDate.AddDays(2.0);
    this.Player = this.AssignPlayer(new Func<List<PlayerData>>(((PlayerEvent) this).SetTriggerConditions), playerID);
    if (this.Player == null)
      return;
    this.CreateNodes();
    this.CommenceEvent();
  }

  private int GetTriggerChance()
  {
    int triggerChance = this.TriggerChance;
    int eventCountOfType = EventSystemController.GetActiveEventCountOfType(15);
    for (int index = 0; index < eventCountOfType; ++index)
      triggerChance -= 2;
    return triggerChance;
  }

  public PaternityLeaveEvent(RandomGameEvent randomGameEvent)
  {
    this.RestoreBaseValues(randomGameEvent);
    this.ReturnDate = randomGameEvent.DateTime3;
  }

  protected override List<PlayerData> SetTriggerConditions()
  {
    List<PlayerData> playerDataList = new List<PlayerData>();
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) Game.CurrentUserClubData.squad.Players)
    {
      if (!PlayerEvent.AlreadyHasThisEvent(EventTypes.PaternityLeave, player.Id) && player.IsRespawn && player.Age >= 22 && player.Age <= 35 && player.TimeSinceLastEvent.TotalDays > 365.0)
        playerDataList.Add(player);
    }
    return playerDataList;
  }

  public override void CreateNodes()
  {
    this.Nodes = new List<Node>()
    {
      (Node) new PaternityLeaveEvent.EntryNode(this),
      (Node) new PaternityLeaveEvent.ReturnToClubNode(this)
    };
  }

  public override void CommenceEvent()
  {
    base.CommenceEvent();
    int stringIndex = Game.instance.RandomRange(0, 1);
    if (this.Player.ConcernsManagedClub.PlayerMemory.RefusalCount > 2 || this.Player.ConcernsManagedClub.PlayerMemory.BrokenPromiseCount > 2)
      stringIndex = 2;
    EventsMessageManager.PlayerEventPaternityLeaveEntry(this.Player.Id, (PlayerEvent) this, stringIndex);
  }

  internal enum PaternityLeaveNode
  {
    Entry,
    ReturnToClub,
  }

  internal class EntryNode : OptionsNode
  {
    private PaternityLeaveEvent Parent { get; }

    public EntryNode(PaternityLeaveEvent gameEvent)
    {
      this.NodeID = 0;
      this.Parent = gameEvent;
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
          this.CongratulateNewBorn();
          break;
        case 1:
          this.FewDaysOff();
          break;
        case 2:
          this.RefuseRequest(ignored);
          break;
      }
    }

    private void CongratulateNewBorn()
    {
      this.Parent.AddPlayerInboxResponse(PlayerResponse.VeryHappy, this.GetOptionTextFromChosenOption());
      this.Parent.AlterMorale(2, Game.instance.CurrentDate.AddMonths(2));
      this.Parent.Player.StatusInfo.AbsentFromSquad = true;
      this.Parent.ReturnDate = Game.instance.CurrentDate.AddDays(14.0);
      this.Parent.ChangeNode(1);
    }

    private void FewDaysOff()
    {
      this.Parent.AddPlayerInboxResponse(PlayerResponse.Happy, this.GetOptionTextFromChosenOption());
      this.Parent.AlterMorale(1, Game.instance.CurrentDate.AddMonths(2));
      this.Parent.ReturnDate = Game.instance.CurrentDate.AddDays(5.0);
      this.Parent.Player.StatusInfo.AbsentFromSquad = true;
      this.Parent.ChangeNode(1);
    }

    private void RefuseRequest(bool ignored = false)
    {
      if (ignored)
        this.Parent.AddAutomatedResponse();
      else
        this.Parent.AddPlayerInboxResponse(PlayerResponse.VeryUnhappy, this.GetOptionTextFromChosenOption());
      this.Parent.AlterMorale(-3, Game.instance.CurrentDate.AddMonths(10));
      this.Parent.IncrementRefusalCount(1);
      this.Parent.ConcludeEvent();
    }
  }

  internal class ReturnToClubNode : Node
  {
    private PaternityLeaveEvent Parent { get; }

    public ReturnToClubNode(PaternityLeaveEvent gameEvent)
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
