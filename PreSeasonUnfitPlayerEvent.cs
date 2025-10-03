// Decompiled with JetBrains decompiler
// Type: PreSeasonUnfitPlayerEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class PreSeasonUnfitPlayerEvent : PlayerEvent
{
  public override int TriggerChance { get; } = 100;

  protected override string EventStringIdentifier { get; } = "preseasonunfitplayer";

  public PreSeasonUnfitPlayerEvent(int playerID = -1)
  {
    if (!this.ShouldTrigger(this.TriggerChance))
      return;
    this.EventName = "PreSeason Unfit Player Event";
    this.EventID = 8;
    this.TimeOutDate = this.EventStartDate.AddDays(2.0);
    this.Player = this.AssignPlayer(new Func<List<PlayerData>>(((PlayerEvent) this).SetTriggerConditions), playerID);
    if (this.Player == null)
      return;
    this.CreateNodes();
    this.CommenceEvent();
  }

  public PreSeasonUnfitPlayerEvent(RandomGameEvent randomGameEvent)
  {
    this.RestoreBaseValues(randomGameEvent);
  }

  protected override List<PlayerData> SetTriggerConditions()
  {
    List<PlayerData> playerDataList = new List<PlayerData>();
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) Game.CurrentUserClubData.squad.Players)
    {
      if (!PlayerEvent.AlreadyHasThisEvent(EventTypes.PreSeasonUnfitPlayer, player.Id) && !player.IsInjured && (player.Ambition == AttributeDiscreteValue.Low && player.Loyalty <= AttributeDiscreteValue.Medium && player.Compatibility <= RGYBCompatibility.Medium || player.Ambition <= AttributeDiscreteValue.Medium && player.Loyalty == AttributeDiscreteValue.Low && player.Compatibility <= RGYBCompatibility.Medium || player.Ambition <= AttributeDiscreteValue.Medium && player.Loyalty <= AttributeDiscreteValue.Medium && player.Compatibility == RGYBCompatibility.Low))
        playerDataList.Add(player);
    }
    return playerDataList;
  }

  public override void CreateNodes()
  {
    this.Nodes = new List<Node>()
    {
      (Node) new PreSeasonUnfitPlayerEvent.EntryNode(this)
    };
  }

  public override void CommenceEvent()
  {
    base.CommenceEvent();
    this.Player.StatusInfo.Fitness = (byte) 40;
    EventsMessageManager.PlayerEventPreSeasonUnfitPlayerEntry(this.Player.Id, (PlayerEvent) this, Game.instance.RandomRange(0, 2));
  }

  internal enum PreSeasonUnfitPlayerNode
  {
    Entry,
  }

  internal class EntryNode : OptionsNode
  {
    private PreSeasonUnfitPlayerEvent Parent { get; }

    public EntryNode(PreSeasonUnfitPlayerEvent gameEvent)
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
        case 1:
        case 2:
          this.HandleResponse(this.GetOptionTextFromChosenOption());
          break;
        case 3:
          this.Ignored();
          break;
      }
    }

    private void HandleResponse(string response)
    {
      PlayerData player = this.Parent.Player;
      int num = Game.instance.RandomRange(0, 100);
      if (num.WithinRange(0, 50))
        this.Possibility1(player, response);
      else if (num.WithinRange(51, 80 /*0x50*/))
        this.Possibility2(player, response);
      else if (num.WithinRange(81, 99))
        this.Possibility3(player, response);
      else if (num == 100)
        this.Possibility4(player, response);
      this.Parent.ConcludeEvent();
    }

    private void Possibility1(PlayerData player, string userResponse)
    {
      PlayerResponse playerResponse = PlayerResponse.Unhappy;
      int modifyAmount = -1;
      if (player.Ambition >= AttributeDiscreteValue.Medium || player.HandlingPressure >= AttributeDiscreteValue.Medium)
      {
        playerResponse = PlayerResponse.Happy;
        modifyAmount = 2;
      }
      else if (player.RatingState == PlayerRatingState.DECLINING)
      {
        playerResponse = PlayerResponse.VeryUnhappy;
        modifyAmount = -4;
      }
      this.Parent.AddPlayerInboxResponse(playerResponse, userResponse);
      this.Parent.AlterMorale(modifyAmount, Game.instance.CurrentDate.AddDays(14.0));
    }

    private void Possibility2(PlayerData player, string userResponse)
    {
      PlayerResponse playerResponse = PlayerResponse.Unhappy;
      int modifyAmount = -1;
      if (!player.Concerns.ColourCode.IsHappy)
        modifyAmount = -3;
      this.Parent.AddPlayerInboxResponse(playerResponse, userResponse);
      this.Parent.AlterMorale(modifyAmount, Game.instance.CurrentDate.AddDays(14.0));
    }

    private void Possibility3(PlayerData player, string userResponse)
    {
      PlayerResponse playerResponse = PlayerResponse.Unhappy;
      int modifyAmount = -1;
      if (player.SquadStatus == ePlayerSquadStatus.KeyPlayer && player.Loyalty == AttributeDiscreteValue.High)
      {
        playerResponse = PlayerResponse.VeryHappy;
        modifyAmount = 2;
      }
      this.Parent.AddPlayerInboxResponse(playerResponse, userResponse);
      this.Parent.AlterMorale(modifyAmount, Game.instance.CurrentDate.AddDays(14.0));
    }

    private void Possibility4(PlayerData player, string userResponse)
    {
      PlayerResponse playerResponse = PlayerResponse.Unhappy;
      int modifyAmount = -1;
      if (player.SquadStatus == ePlayerSquadStatus.KeyPlayer && player.Loyalty == AttributeDiscreteValue.Low && player.Morale < (byte) 2)
      {
        playerResponse = PlayerResponse.VeryUnhappy;
        modifyAmount = -2;
      }
      this.Parent.AddPlayerInboxResponse(playerResponse, userResponse);
      this.Parent.AlterMorale(modifyAmount, Game.instance.CurrentDate.AddDays(14.0));
    }

    public override void Ignored()
    {
      int modifyAmount = -1;
      if (this.Parent.Player.RatingState == PlayerRatingState.DECLINING)
        modifyAmount = -4;
      this.Parent.AddAutomatedResponse();
      this.Parent.AlterMorale(modifyAmount, Game.instance.CurrentDate.AddDays(14.0));
      this.Parent.ConcludeEvent();
    }
  }
}
