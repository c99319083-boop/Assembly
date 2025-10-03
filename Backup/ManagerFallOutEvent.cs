// Decompiled with JetBrains decompiler
// Type: ManagerFallOutEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class ManagerFallOutEvent : PlayerEvent
{
  public override int TriggerChance { get; } = 100;

  protected override string EventStringIdentifier { get; } = "managerfallout";

  public ManagerFallOutEvent(int playerID = 0)
  {
    if (!this.ShouldTrigger(this.TriggerChance))
      return;
    this.EventName = "Manager Fall Out Event";
    this.EventID = 13;
    this.TimeOutDate = this.EventStartDate.AddDays(2.0);
    this.Player = this.AssignPlayer(new Func<List<PlayerData>>(((PlayerEvent) this).SetTriggerConditions), playerID);
    if (this.Player == null)
      return;
    this.CreateNodes();
    this.CommenceEvent();
  }

  public ManagerFallOutEvent(RandomGameEvent randomGameEvent)
  {
    this.RestoreBaseValues(randomGameEvent);
  }

  protected override List<PlayerData> SetTriggerConditions()
  {
    List<PlayerData> playerDataList = new List<PlayerData>();
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) Game.CurrentUserClubData.squad.Players)
    {
      if (!PlayerEvent.AlreadyHasThisEvent(EventTypes.ManagerFallOut, player.Id))
      {
        PlayerMemory playerMemory = player.ConcernsManagedClub.PlayerMemory;
        if (playerMemory.RefusalCount > 3 && player.Loyalty == AttributeDiscreteValue.Low && player.SquadStatus == ePlayerSquadStatus.KeyPlayer)
          playerDataList.Add(player);
        else if (playerMemory.BrokenPromiseCount > 5 || playerMemory.RefusalCount > 7)
          playerDataList.Add(player);
      }
    }
    return playerDataList;
  }

  public override void CreateNodes()
  {
    this.Nodes = new List<Node>()
    {
      (Node) new ManagerFallOutEvent.EntryNode(this),
      (Node) new ManagerFallOutEvent.CheckPromiseKept(this),
      (Node) new ManagerFallOutEvent.FollowUpNode(this)
    };
  }

  public override void CommenceEvent()
  {
    base.CommenceEvent();
    EventsMessageManager.PlayerEventManagerFallOutEntry(this.Player.Id, (PlayerEvent) this, Game.instance.RandomRange(0, 2));
  }

  internal enum ManagerFallOutNode
  {
    Entry,
    CheckPromiseKept,
    FollowUp,
  }

  internal class EntryNode : OptionsNode
  {
    private ManagerFallOutEvent Parent { get; }

    public EntryNode(ManagerFallOutEvent gameEvent)
    {
      this.NodeID = 0;
      this.Parent = gameEvent;
      this.TriggerType = RandomGameEvent.TriggerPoint.NewDay;
    }

    public override void Execute()
    {
      if (this.HasTimedOut(this.Parent.TimeOutDate))
        this.ChosenOption = 3;
      switch (this.ChosenOption)
      {
        case 0:
          this.AddToTransferList();
          break;
        case 1:
          this.AskToReconsider();
          break;
        case 2:
          this.NotLeaving();
          break;
        case 3:
          this.Ignored();
          break;
      }
    }

    private void AddToTransferList()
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
      this.Parent.Player.AddToTransferList();
      this.Parent.ChangeNode(1);
    }

    private void PositiveOutcome1(PlayerData player, string userResponse)
    {
      PlayerResponse playerResponse = PlayerResponse.Happy;
      int modifyAmount = 1;
      if (player.HandlingPressure >= AttributeDiscreteValue.Medium && player.Loyalty >= AttributeDiscreteValue.Medium && player.Concerns.ColourCode.IsHappy)
      {
        playerResponse = PlayerResponse.VeryHappy;
        modifyAmount = 3;
      }
      this.Parent.AddPlayerInboxResponse(playerResponse, userResponse);
      this.Parent.AlterMorale(modifyAmount, Game.instance.CurrentDate.AddDays(14.0));
    }

    private void PositiveOutcome2(PlayerData player, string userResponse)
    {
      PlayerResponse playerResponse = PlayerResponse.Happy;
      int modifyAmount = 1;
      if (player.Loyalty >= AttributeDiscreteValue.Medium && player.HandlingPressure >= AttributeDiscreteValue.Medium && player.SquadStatus == ePlayerSquadStatus.KeyPlayer || player.SquadStatus == ePlayerSquadStatus.FirstTeam)
      {
        modifyAmount = 2;
        playerResponse = PlayerResponse.VeryHappy;
      }
      this.Parent.AddPlayerInboxResponse(playerResponse, userResponse);
      this.Parent.AlterMorale(modifyAmount, Game.instance.CurrentDate.AddDays(14.0));
    }

    private void PositiveOutcome3(PlayerData player, string userResponse)
    {
      int modifyAmount = 1;
      if (player.Ambition >= AttributeDiscreteValue.Medium && player.HandlingPressure >= AttributeDiscreteValue.Medium)
        modifyAmount = 2;
      this.Parent.AddPlayerInboxResponse(PlayerResponse.Happy, userResponse);
      this.Parent.AlterMorale(modifyAmount, Game.instance.CurrentDate.AddDays(14.0));
    }

    private void AskToReconsider()
    {
      PlayerData player = this.Parent.Player;
      int num = Game.instance.RandomRange(0, 100);
      string fromChosenOption = this.GetOptionTextFromChosenOption();
      if (num.WithinRange(0, 30))
        this.NeutralOutcome1(player, fromChosenOption);
      else if (num.WithinRange(31 /*0x1F*/, 70))
      {
        this.NeutralOutcome2(player, fromChosenOption);
      }
      else
      {
        if (!num.WithinRange(71, 100))
          return;
        this.NeutralOutcome3(player, fromChosenOption);
      }
    }

    private void NeutralOutcome1(PlayerData player, string userResponse)
    {
      if (player.HandlingPressure >= AttributeDiscreteValue.Medium && player.Loyalty >= AttributeDiscreteValue.Medium)
        this.Parent.AlterMorale(1, Game.instance.CurrentDate.AddDays(14.0));
      this.Parent.AddPlayerInboxResponse(PlayerResponse.Happy, userResponse);
    }

    private void NeutralOutcome2(PlayerData player, string userResponse)
    {
      PlayerResponse playerResponse = PlayerResponse.Unhappy;
      if (player.Loyalty >= AttributeDiscreteValue.Medium && player.HandlingPressure >= AttributeDiscreteValue.Medium)
      {
        playerResponse = PlayerResponse.Happy;
        if (player.SquadStatus == ePlayerSquadStatus.KeyPlayer || player.SquadStatus == ePlayerSquadStatus.FirstTeam)
          this.Parent.AlterMorale(1, Game.instance.CurrentDate.AddDays(14.0));
      }
      this.Parent.AddPlayerInboxResponse(playerResponse, userResponse);
    }

    private void NeutralOutcome3(PlayerData player, string userResponse)
    {
      if (player.RatingState != PlayerRatingState.INCREASING && player.Ambition >= AttributeDiscreteValue.Medium)
        this.Parent.AlterMorale(1, Game.instance.CurrentDate.AddDays(14.0));
      this.Parent.AddPlayerInboxResponse(PlayerResponse.Happy, userResponse);
    }

    private void NotLeaving()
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
      this.Parent.IncrementRefusalCount(1);
      this.Parent.ConcludeEvent();
    }

    private void NegativeOutcome1(PlayerData player, string userResponse)
    {
      PlayerResponse playerResponse = PlayerResponse.Unhappy;
      int modifyAmount = -1;
      if (player.Ambition == AttributeDiscreteValue.High && player.Loyalty == AttributeDiscreteValue.High)
      {
        playerResponse = PlayerResponse.VeryUnhappy;
        modifyAmount = -2;
      }
      this.Parent.AddPlayerInboxResponse(playerResponse, userResponse);
      this.Parent.AlterMorale(modifyAmount, Game.instance.CurrentDate.AddDays(14.0));
    }

    private void NegativeOutcome2(PlayerData player, string userResponse)
    {
      PlayerResponse playerResponse = PlayerResponse.Unhappy;
      int modifyAmount = -1;
      if (player.Loyalty >= AttributeDiscreteValue.Medium && player.HandlingPressure >= AttributeDiscreteValue.Medium)
      {
        playerResponse = PlayerResponse.VeryUnhappy;
        if (player.SquadStatus == ePlayerSquadStatus.KeyPlayer || player.SquadStatus == ePlayerSquadStatus.FirstTeam)
          modifyAmount = -2;
      }
      this.Parent.AddPlayerInboxResponse(playerResponse, userResponse);
      this.Parent.AlterMorale(modifyAmount, Game.instance.CurrentDate.AddDays(14.0));
    }

    private void NegativeOutcome3(PlayerData player, string userResponse)
    {
      PlayerResponse playerResponse = PlayerResponse.Unhappy;
      int modifyAmount = -1;
      if (player.Ambition >= AttributeDiscreteValue.Medium && player.RatingState != PlayerRatingState.DECLINING)
      {
        if (player.RatingState == PlayerRatingState.INCREASING)
        {
          playerResponse = PlayerResponse.VeryUnhappy;
          modifyAmount = -3;
        }
        else if (player.RatingState == PlayerRatingState.PEAK)
          modifyAmount = -2;
      }
      this.Parent.AddPlayerInboxResponse(playerResponse, userResponse);
      this.Parent.AlterMorale(modifyAmount, Game.instance.CurrentDate.AddDays(14.0));
    }

    public override void Ignored()
    {
      PlayerData player = this.Parent.Player;
      this.Parent.AddAutomatedResponse();
      int modifyAmount = -1;
      if (player.Ambition >= AttributeDiscreteValue.Medium && player.RatingState != PlayerRatingState.DECLINING)
      {
        if (player.RatingState == PlayerRatingState.INCREASING)
          modifyAmount = -3;
        else if (player.RatingState == PlayerRatingState.PEAK)
          modifyAmount = -2;
      }
      this.Parent.AlterMorale(modifyAmount, Game.instance.CurrentDate.AddDays(14.0));
      this.Parent.ConcludeEvent();
    }
  }

  internal class CheckPromiseKept : PromiseNode
  {
    private ManagerFallOutEvent Parent { get; }

    public CheckPromiseKept(ManagerFallOutEvent gameEvent)
    {
      this.Parent = gameEvent;
      this.NodeID = 1;
      this.TriggerType = RandomGameEvent.TriggerPoint.NewDay;
    }

    public override void Execute()
    {
      if (!(Game.instance.CurrentDate >= this.Parent.EventStartDate.AddDays(3.0)))
        return;
      this.EvaluatePromise();
      this.Parent.ChangeNode(2);
    }

    public override void EvaluatePromise()
    {
      if (!this.Parent.Player.IsTransferListed)
      {
        this.Parent.AlterMorale(-2, Game.instance.CurrentDate.AddDays(14.0));
        this.Parent.IncrementBrokenPromiseCount(1);
      }
      else
        this.Parent.AlterMorale(1, Game.instance.CurrentDate.AddDays(14.0));
    }
  }

  internal class FollowUpNode : PromiseNode
  {
    private ManagerFallOutEvent Parent { get; }

    public FollowUpNode(ManagerFallOutEvent playerEvent)
    {
      this.Parent = playerEvent;
      this.NodeID = 2;
      this.TriggerType = RandomGameEvent.TriggerPoint.NewDay;
    }

    public override void Execute()
    {
      if ((Game.instance.CurrentDate >= this.Parent.EventStartDate.AddDays(60.0) ? 1 : (this.Parent.Player.IsTransferListed ? 0 : (Game.instance.CurrentDate < this.Parent.EventStartDate.AddDays(60.0) ? 1 : 0))) == 0)
        return;
      this.EvaluatePromise();
      this.Parent.ConcludeEvent();
    }

    public override void EvaluatePromise()
    {
      if (this.Parent.Player.IsTransferListed)
        return;
      this.Parent.AlterMorale(-5, Game.instance.CurrentDate.AddDays(14.0));
      this.Parent.IncrementBrokenPromiseCount(1);
    }
  }
}
