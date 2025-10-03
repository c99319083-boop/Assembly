// Decompiled with JetBrains decompiler
// Type: ContractWageEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class ContractWageEvent : PlayerEvent
{
  public override int TriggerChance { get; } = 20;

  public int ExpectedWage
  {
    get => this.Int2;
    set => this.Int2 = value;
  }

  protected override string EventStringIdentifier { get; } = "contractwage";

  public ContractWageEvent(int playerID = -1)
  {
    if (!this.ShouldTrigger(this.TriggerChance))
      return;
    this.EventName = "Contract Wage Event";
    this.EventID = 2;
    this.TimeOutDate = Game.instance.CurrentDate.AddDays(2.0);
    this.Player = this.AssignPlayer(new Func<List<PlayerData>>(((PlayerEvent) this).SetTriggerConditions), playerID);
    if (this.Player == null)
      return;
    this.CreateNodes();
    this.CommenceEvent();
  }

  public ContractWageEvent(RandomGameEvent randomGameEvent)
  {
    this.RestoreBaseValues(randomGameEvent);
    this.ExpectedWage = randomGameEvent.Int2;
  }

  protected override List<PlayerData> SetTriggerConditions()
  {
    List<PlayerData> playerDataList = new List<PlayerData>();
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) Game.CurrentUserClubData.squad.Players)
    {
      if (!PlayerEvent.AlreadyHasThisEvent(EventTypes.ContractWage, player.Id) && player.WillPlayerRenewContract() && player.CanExtendContract && !TransfersController.instance.PlayerOnBlackList(player.Id) && (player.SquadStatus == ePlayerSquadStatus.KeyPlayer && player.Morale < (byte) 7 && player.Loyalty == AttributeDiscreteValue.Low || player.SquadStatus == ePlayerSquadStatus.KeyPlayer && player.ConcernsManagedClub.PlayerFormExtra.IsHappy || player.SquadStatus == ePlayerSquadStatus.FirstTeam && player.Morale < (byte) 8 && player.Loyalty == AttributeDiscreteValue.Medium || player.SquadStatus == ePlayerSquadStatus.FirstTeam && player.Morale < (byte) 7 && player.Contract.RemainingDays > 2.0 || player.SquadStatus == ePlayerSquadStatus.FirstTeam && player.Morale < (byte) 7 && player.Ambition == AttributeDiscreteValue.High && player.SeasonForm < 7.6 && player.TeamCohesion.Total < 80 /*0x50*/))
        playerDataList.Add(player);
    }
    return playerDataList;
  }

  public override void CreateNodes()
  {
    this.Nodes = new List<Node>()
    {
      (Node) new ContractWageEvent.EntryNode(this),
      (Node) new ContractWageEvent.CheckPromiseKeptNode(this)
    };
  }

  public override void CommenceEvent()
  {
    base.CommenceEvent();
    EventsMessageManager.PlayerEventContractWageEntry(this.Player.Id, (PlayerEvent) this, Game.instance.RandomRange(0, 2));
  }

  internal enum ContractWageNode
  {
    Entry,
    CheckPromiseKept,
  }

  internal class EntryNode : OptionsNode
  {
    private ContractWageEvent Parent { get; }

    public EntryNode(ContractWageEvent gameEvent)
    {
      this.Parent = gameEvent;
      this.NodeID = 0;
      this.TriggerType = RandomGameEvent.TriggerPoint.PreMatch;
    }

    public override void Execute()
    {
      this.CalculateExpectedWage();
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
          this.RefuseRequest();
          break;
        case 3:
          this.Ignored();
          break;
      }
    }

    private void CalculateExpectedWage()
    {
      this.Parent.ExpectedWage = (int) this.Parent.Player.GetRequestedNewContractWage(this.Parent.Player.ClubId, (int) this.Parent.Player.CalculateExpectedNewContractLength(true));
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
      PlayerResponse playerResponse = PlayerResponse.Happy;
      int modifyAmount = 1;
      if (player.Ambition >= AttributeDiscreteValue.Medium && player.Concerns.ColourCode.IsHappy)
      {
        playerResponse = PlayerResponse.VeryHappy;
        modifyAmount = 2;
      }
      this.Parent.AddPlayerInboxResponse(playerResponse, userResponse);
      this.Parent.AlterMorale(modifyAmount, Game.instance.CurrentDate.AddDays(14.0));
    }

    private void PositiveOutcome2(PlayerData player, string userResponse)
    {
      PlayerResponse playerResponse = PlayerResponse.Happy;
      int modifyAmount = 1;
      if (player.Concerns.ColourCode.IsHappy && player.Ambition >= AttributeDiscreteValue.Medium)
      {
        playerResponse = PlayerResponse.VeryHappy;
        modifyAmount = 2;
      }
      this.Parent.AddPlayerInboxResponse(playerResponse, userResponse);
      this.Parent.AlterMorale(modifyAmount, Game.instance.CurrentDate.AddDays(14.0));
    }

    private void PositiveOutcome3(PlayerData player, string userResponse)
    {
      PlayerResponse playerResponse = PlayerResponse.Happy;
      int modifyAmount = 1;
      if (player.Loyalty == AttributeDiscreteValue.High && player.SquadStatus == ePlayerSquadStatus.KeyPlayer || player.SquadStatus == ePlayerSquadStatus.FirstTeam)
      {
        playerResponse = PlayerResponse.VeryHappy;
        modifyAmount = 3;
      }
      this.Parent.AddPlayerInboxResponse(playerResponse, userResponse);
      this.Parent.AlterMorale(modifyAmount, Game.instance.CurrentDate.AddDays(14.0));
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
      PlayerResponse playerResponse = PlayerResponse.Unhappy;
      int modifyAmount = -1;
      if (player.Ambition >= AttributeDiscreteValue.Medium || player.Concerns.ColourCode.IsHappy || player.Loyalty >= AttributeDiscreteValue.Medium && player.Concerns.ColourCode.IsHappy)
      {
        playerResponse = PlayerResponse.Happy;
        modifyAmount = 1;
      }
      this.Parent.AddPlayerInboxResponse(playerResponse, userResponse);
      this.Parent.AlterMorale(modifyAmount, Game.instance.CurrentDate.AddDays(14.0));
    }

    private void NeutralOutcome2(PlayerData player, string userResponse)
    {
      PlayerResponse playerResponse = PlayerResponse.Unhappy;
      int modifyAmount = -1;
      if (player.Ambition >= AttributeDiscreteValue.Medium)
      {
        playerResponse = PlayerResponse.Happy;
        modifyAmount = 1;
      }
      this.Parent.AddPlayerInboxResponse(playerResponse, userResponse);
      this.Parent.AlterMorale(modifyAmount, Game.instance.CurrentDate.AddDays(14.0));
    }

    private void NeutralOutcome3(PlayerData player, string userResponse)
    {
      PlayerResponse playerResponse = PlayerResponse.Unhappy;
      int modifyAmount = -1;
      if (player.Concerns.ColourCode.IsHappy)
      {
        playerResponse = PlayerResponse.Happy;
        modifyAmount = 1;
      }
      this.Parent.AddPlayerInboxResponse(playerResponse, userResponse);
      this.Parent.AlterMorale(modifyAmount, Game.instance.CurrentDate.AddDays(14.0));
    }

    private void RefuseRequest()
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
      this.Parent.ChangeNode(1);
    }

    private void NegativeOutcome1(PlayerData player, string userResponse)
    {
      PlayerResponse playerResponse = PlayerResponse.Unhappy;
      int modifyAmount = -1;
      if (player.Ambition >= AttributeDiscreteValue.Medium && player.Concerns.ColourCode.IsHappy)
        modifyAmount = -2;
      this.Parent.AddPlayerInboxResponse(playerResponse, userResponse);
      this.Parent.AlterMorale(modifyAmount, Game.instance.CurrentDate.AddDays(14.0));
    }

    private void NegativeOutcome2(PlayerData player, string userResponse)
    {
      this.Parent.AddPlayerInboxResponse(PlayerResponse.Unhappy, userResponse);
      this.Parent.AlterMorale(-1, Game.instance.CurrentDate.AddDays(14.0));
    }

    private void NegativeOutcome3(PlayerData player, string userResponse)
    {
      PlayerResponse playerResponse = PlayerResponse.Unhappy;
      int modifyAmount = -1;
      if (player.SquadStatus == ePlayerSquadStatus.KeyPlayer || player.SquadStatus == ePlayerSquadStatus.FirstTeam)
      {
        playerResponse = PlayerResponse.VeryUnhappy;
        modifyAmount = -3;
      }
      this.Parent.AddPlayerInboxResponse(playerResponse, userResponse);
      this.Parent.AlterMorale(modifyAmount, Game.instance.CurrentDate.AddDays(14.0));
    }

    public override void Ignored()
    {
      int modifyAmount = -1;
      if (this.Parent.Player.Ambition >= AttributeDiscreteValue.Medium && this.Parent.Player.Concerns.ColourCode.IsHappy)
        modifyAmount = -2;
      this.Parent.AddAutomatedResponse();
      this.Parent.AlterMorale(modifyAmount, Game.instance.CurrentDate.AddDays(14.0));
      this.Parent.ConcludeEvent();
    }
  }

  internal class CheckPromiseKeptNode : PromiseNode
  {
    private ContractWageEvent Parent { get; }

    public CheckPromiseKeptNode(ContractWageEvent playerEvent)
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
      if (this.Parent.Player.Contract.Wage >= this.Parent.ExpectedWage)
      {
        this.Parent.AlterMorale(2, Game.instance.CurrentDate.AddDays(7.0));
      }
      else
      {
        this.Parent.AlterMorale(-2, Game.instance.CurrentDate.AddMonths(2));
        this.Parent.IncrementBrokenPromiseCount(1);
      }
    }
  }
}
