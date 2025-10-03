// Decompiled with JetBrains decompiler
// Type: ContractExtensionEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class ContractExtensionEvent : PlayerEvent
{
  public override int TriggerChance { get; } = 70;

  protected override string EventStringIdentifier { get; } = "contractextension";

  public override List<EventTypes> IncompatibleEventTypes { get; } = new List<EventTypes>()
  {
    EventTypes.ContractExtension
  };

  public ContractExtensionEvent(int playerID = -1)
  {
    if (!this.ShouldTrigger(this.TriggerChance))
      return;
    this.EventName = "Contract Extension Event";
    this.EventID = 3;
    this.TimeOutDate = this.EventStartDate.AddDays(7.0);
    this.Player = this.AssignPlayer(new Func<List<PlayerData>>(((PlayerEvent) this).SetTriggerConditions), playerID);
    if (this.Player == null)
      return;
    this.CreateNodes();
    this.CommenceEvent();
  }

  public ContractExtensionEvent(RandomGameEvent randomGameEvent)
  {
    this.RestoreBaseValues(randomGameEvent);
  }

  protected override List<PlayerData> SetTriggerConditions()
  {
    List<PlayerData> playerDataList = new List<PlayerData>();
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) Game.CurrentUserClubData.squad.Players)
    {
      if (!PlayerEvent.AlreadyHasThisEvent(EventTypes.ContractExtension, player.Id) && !this.HasHadEventRecently(this.IncompatibleEventTypes, player.Id) && !player.IsOnLoan && !player.IsRetiring && player.WillPlayerRenewContract() && !PlayerConcernsManager.HasSeriousConcern(player) && !PlayerConcernContractWage.HasRecentlySignedContract(player) && player.Contract.YearsLeft < (byte) 2 && player.Compatibility != RGYBCompatibility.Low && player.Morale >= (byte) 7 && !TransfersController.instance.HasPlayerTransfersInProgress(player.Id) && player.Loyalty != AttributeDiscreteValue.Low && (player.Loyalty != AttributeDiscreteValue.Medium || (double) player.CareerStats.AveragePerformanceCurrentSeason() >= 7.5))
        playerDataList.Add(player);
    }
    return playerDataList;
  }

  public override void CreateNodes()
  {
    this.Nodes = new List<Node>()
    {
      (Node) new ContractExtensionEvent.EntryNode(this),
      (Node) new ContractExtensionEvent.CheckPromiseKeptNode(this)
    };
  }

  public override void CommenceEvent()
  {
    base.CommenceEvent();
    EventsMessageManager.PlayerEventContractExtensionEntry(this.Player.Id, (PlayerEvent) this, Game.instance.RandomRange(0, 2));
  }

  internal enum ContractExtensionNode
  {
    Entry,
    CheckPromiseKept,
  }

  internal class EntryNode : OptionsNode
  {
    public ContractExtensionEvent Parent { get; }

    public EntryNode(ContractExtensionEvent gameEvent)
    {
      this.Parent = gameEvent;
      this.NodeID = 0;
      this.TriggerType = RandomGameEvent.TriggerPoint.PreMatch;
    }

    public override void Execute()
    {
      if (this.HasTimedOut(this.Parent.TimeOutDate))
        this.ChosenOption = 3;
      switch (this.ChosenOption)
      {
        case 0:
          this.PromiseNewContract();
          break;
        case 1:
          this.PromiseContractInYear();
          break;
        case 2:
          this.RefuseNewContract();
          break;
        case 3:
          this.Ignored();
          break;
      }
    }

    private void PromiseNewContract()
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
      ModalController.Instance().ShowPlayerProfileModal(this.Parent.Player.Id, PlayerProfileBase.PlayerTabs.Contract);
      PlayerProfileHelpers.OfferContract(this.Parent.Player);
      this.Parent.TimeOutDate = Game.instance.CurrentDate.AddDays(4.0);
      this.Parent.ChangeNode(1);
    }

    private void PositiveOutcome1(PlayerData player, string userResponse)
    {
      if (player.Ambition >= AttributeDiscreteValue.Medium && player.Concerns.ColourCode.IsHappy)
      {
        this.Parent.AddPlayerInboxResponse(PlayerResponse.Happy, userResponse);
        this.Parent.AlterMorale(2, Game.instance.CurrentDate.AddDays(14.0));
      }
      else
      {
        this.Parent.AddPlayerInboxResponse(PlayerResponse.Happy, userResponse);
        this.Parent.AlterMorale(1, Game.instance.CurrentDate.AddDays(14.0));
      }
    }

    private void PositiveOutcome2(PlayerData player, string userResponse)
    {
      this.Parent.AddPlayerInboxResponse(PlayerResponse.Happy, userResponse);
      this.Parent.AlterMorale(1, Game.instance.CurrentDate.AddDays(14.0));
    }

    private void PositiveOutcome3(PlayerData player, string userResponse)
    {
      if (player.Loyalty >= AttributeDiscreteValue.Medium && player.SquadStatus == ePlayerSquadStatus.KeyPlayer || player.SquadStatus == ePlayerSquadStatus.FirstTeam)
      {
        this.Parent.AddPlayerInboxResponse(PlayerResponse.VeryHappy, userResponse);
        this.Parent.AlterMorale(3, Game.instance.CurrentDate.AddDays(14.0));
      }
      else
      {
        this.Parent.AddPlayerInboxResponse(PlayerResponse.Happy, userResponse);
        this.Parent.AlterMorale(1, Game.instance.CurrentDate.AddDays(14.0));
      }
    }

    private void PromiseContractInYear()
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
      this.Parent.TimeOutDate = Season.NextSeasonStartDate;
      this.Parent.ChangeNode(1);
    }

    private void NeutralOutcome1(PlayerData player, string userResponse)
    {
      if (player.Loyalty >= AttributeDiscreteValue.Medium || player.Concerns.ColourCode.IsHappy)
      {
        this.Parent.AddPlayerInboxResponse(PlayerResponse.Happy, userResponse);
        this.Parent.AlterMorale(1, Game.instance.CurrentDate.AddDays(14.0));
      }
      else
      {
        this.Parent.AddPlayerInboxResponse(PlayerResponse.Unhappy, userResponse);
        this.Parent.AlterMorale(-1, Game.instance.CurrentDate.AddDays(14.0));
      }
    }

    private void NeutralOutcome2(PlayerData player, string userResponse)
    {
      if (player.Ambition >= AttributeDiscreteValue.Medium)
      {
        this.Parent.AddPlayerInboxResponse(PlayerResponse.Happy, userResponse);
        this.Parent.AlterMorale(1, Game.instance.CurrentDate.AddDays(14.0));
      }
      else
      {
        this.Parent.AddPlayerInboxResponse(PlayerResponse.Unhappy, userResponse);
        this.Parent.AlterMorale(-1, Game.instance.CurrentDate.AddDays(14.0));
      }
    }

    private void NeutralOutcome3(PlayerData player, string userResponse)
    {
      if (player.Concerns.ColourCode.IsHappy)
      {
        this.Parent.AddPlayerInboxResponse(PlayerResponse.Happy, userResponse);
        this.Parent.AlterMorale(1, Game.instance.CurrentDate.AddDays(14.0));
      }
      else
      {
        this.Parent.AddPlayerInboxResponse(PlayerResponse.Unhappy, userResponse);
        this.Parent.AlterMorale(-1, Game.instance.CurrentDate.AddDays(14.0));
      }
    }

    private void RefuseNewContract()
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
      this.Parent.TimeOutDate = Game.instance.CurrentDate.AddDays(4.0);
      this.Parent.ConcludeEvent();
    }

    private void NegativeOutcome1(PlayerData player, string userResponse)
    {
      if (player.Ambition >= AttributeDiscreteValue.Medium)
      {
        this.Parent.AddPlayerInboxResponse(PlayerResponse.Unhappy, userResponse);
        this.Parent.AlterMorale(-2, Game.instance.CurrentDate.AddDays(14.0));
      }
      else if (player.Loyalty >= AttributeDiscreteValue.Medium)
      {
        this.Parent.AddPlayerInboxResponse(PlayerResponse.Unhappy, userResponse);
        this.Parent.AlterMorale(-1, Game.instance.CurrentDate.AddDays(14.0));
      }
      else
      {
        this.Parent.AddPlayerInboxResponse(PlayerResponse.Unhappy, userResponse);
        this.Parent.AlterMorale(-1, Game.instance.CurrentDate.AddDays(14.0));
      }
    }

    private void NegativeOutcome2(PlayerData player, string userResponse)
    {
      this.Parent.AddPlayerInboxResponse(PlayerResponse.Unhappy, userResponse);
      this.Parent.AlterMorale(-1, Game.instance.CurrentDate.AddDays(14.0));
    }

    private void NegativeOutcome3(PlayerData player, string userResponse, bool ignoredRequest = false)
    {
      PlayerResponse playerResponse = PlayerResponse.Unhappy;
      int modifyAmount = -1;
      if (player.SquadStatus == ePlayerSquadStatus.KeyPlayer || player.SquadStatus == ePlayerSquadStatus.FirstTeam)
      {
        if (player.Loyalty == AttributeDiscreteValue.High)
        {
          playerResponse = PlayerResponse.VeryUnhappy;
          modifyAmount = -3;
        }
        else if (player.Loyalty == AttributeDiscreteValue.Low && player.Morale < (byte) 2)
        {
          playerResponse = PlayerResponse.VeryUnhappy;
          modifyAmount = -3;
        }
      }
      if (ignoredRequest)
      {
        this.Parent.AddAutomatedResponse();
        this.Parent.IncrementRefusalCount(1);
      }
      else
        this.Parent.AddPlayerInboxResponse(playerResponse, userResponse);
      this.Parent.AlterMorale(modifyAmount, Game.instance.CurrentDate.AddDays(14.0));
    }

    public override void Ignored()
    {
      this.NegativeOutcome3(this.Parent.Player, string.Empty, true);
      this.Parent.ConcludeEvent();
    }
  }

  internal class CheckPromiseKeptNode : PromiseNode
  {
    private ContractExtensionEvent Parent { get; }

    public CheckPromiseKeptNode(ContractExtensionEvent playerEvent)
    {
      this.Parent = playerEvent;
      this.NodeID = 1;
      this.TriggerType = RandomGameEvent.TriggerPoint.NewDay;
    }

    public override void Execute()
    {
      if (!(Game.instance.CurrentDate >= this.Parent.TimeOutDate))
        return;
      this.EvaluatePromise();
      this.Parent.ConcludeEvent();
    }

    public override void EvaluatePromise()
    {
      if (this.Parent.Player.Contract.RemainingDays >= 365.0)
      {
        Game.instance.RandomRange(0, 100).WithinRange(0, 40);
      }
      else
      {
        this.Parent.AlterMorale(-2, Game.instance.CurrentDate.AddMonths(2));
        this.Parent.IncrementBrokenPromiseCount(1);
      }
    }
  }
}
