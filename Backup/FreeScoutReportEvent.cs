// Decompiled with JetBrains decompiler
// Type: FreeScoutReportEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class FreeScoutReportEvent : PlayerEvent
{
  protected override string EventStringIdentifier { get; } = "freescoutreport";

  public FreeScoutReportEvent(int playerID = -1)
  {
    if (!this.ShouldTrigger(this.TriggerChance))
      return;
    this.EventName = "Free Scout Report Event";
    this.EventID = 29;
    this.TimeOutDate = this.EventStartDate.AddDays(14.0);
    this.Player = this.AssignPlayer(new Func<List<PlayerData>>(((PlayerEvent) this).SetTriggerConditions), playerID);
  }

  public FreeScoutReportEvent(RandomGameEvent randomGameEvent)
  {
    this.RestoreBaseValues(randomGameEvent);
  }

  protected override List<PlayerData> SetTriggerConditions()
  {
    List<PlayerData> playerDataList = new List<PlayerData>();
    int num = Game.Rand.Next(0, 2);
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) Game.CurrentUserClubData.squad.Players)
    {
      if (num == 0)
      {
        if (player.Concerns.ColourCode.IsHappy || player.IsInjured)
          continue;
      }
      else if ((double) player.Morale > 6.5 || player.IsInjured)
        continue;
      playerDataList.Add(player);
    }
    return playerDataList;
  }

  public override void CreateNodes()
  {
    this.Nodes = new List<Node>()
    {
      (Node) new FreeScoutReportEvent.EntryNode(this)
    };
  }

  public override void CommenceEvent()
  {
    base.CommenceEvent();
    EventsMessageManager.PlayerEventFreeScoutReportEntry(this.Player.Id, (PlayerEvent) this, Game.instance.RandomRange(0, 2));
  }

  internal enum FreeScoutReportNode
  {
    Entry,
  }

  internal class EntryNode : OptionsNode
  {
    private FreeScoutReportEvent Parent { get; }

    public EntryNode(FreeScoutReportEvent gameEvent)
    {
      this.Parent = gameEvent;
      this.NodeID = 0;
      this.TriggerType = RandomGameEvent.TriggerPoint.NewDay;
    }

    public override void Execute()
    {
      if (this.HasTimedOut(this.Parent.TimeOutDate))
        this.ChosenOption = 3;
      switch (this.ChosenOption)
      {
        case 0:
          this.Response01();
          break;
        case 1:
          this.Response02();
          break;
        case 2:
          this.Response03();
          break;
        case 3:
          this.Ignored();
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

    private void Response03()
    {
      this.Parent.AddPlayerInboxResponse(PlayerResponse.Happy, this.GetOptionTextFromChosenOption());
      this.Parent.ConcludeEvent();
    }

    public override void Ignored()
    {
      this.Parent.AddAutomatedResponse();
      this.Parent.ConcludeEvent();
    }
  }
}
