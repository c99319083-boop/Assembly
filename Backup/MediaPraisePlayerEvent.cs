// Decompiled with JetBrains decompiler
// Type: MediaPraisePlayerEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class MediaPraisePlayerEvent : PlayerEvent
{
  public override int TriggerChance => 100;

  protected override string EventStringIdentifier { get; } = "mediapraiseplayer";

  public MediaPraisePlayerEvent(int playerID = -1)
  {
    if (!this.ShouldTrigger(this.TriggerChance))
      return;
    this.EventName = "Media Praise Player Event";
    this.EventID = 17;
    this.TimeOutDate = this.EventStartDate.AddDays(2.0);
    this.Player = this.AssignPlayer(new Func<List<PlayerData>>(((PlayerEvent) this).SetTriggerConditions), playerID);
    if (this.Player == null)
      return;
    this.CreateNodes();
    this.CommenceEvent();
  }

  public MediaPraisePlayerEvent(RandomGameEvent randomGameEvent)
  {
    this.RestoreBaseValues(randomGameEvent);
  }

  protected override List<PlayerData> SetTriggerConditions()
  {
    List<PlayerData> playerDataList = new List<PlayerData>();
    Club currentUserClubData = Game.CurrentUserClubData;
    PlayerPerformanceManager performanceManager = Game.instance.CurrentManagedClub.PerformanceManager;
    DateTime sinceDate = Game.instance.CurrentDate.AddMonths(-2);
    if (currentUserClubData.NumberOfGamesPlayedThisSeason < (short) 6)
      return playerDataList;
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) currentUserClubData.squad.Players)
    {
      if (!PlayerEvent.AlreadyHasThisEvent(EventTypes.MediaPraisePlayer, player.Id) && player.ConcernsManagedClub.PlayerFormExtra.IsHappy && (double) performanceManager.RecentAveragePerformance(player.Id, sinceDate, false) >= 7.5 && (double) performanceManager.PerformanceInLastMatch(player.Id) >= 8.5 && player.LastMatchGameTime >= 60)
        playerDataList.Add(player);
    }
    return playerDataList;
  }

  public override void CreateNodes()
  {
    this.Nodes = new List<Node>()
    {
      (Node) new MediaPraisePlayerEvent.EntryNode(this)
    };
  }

  public override void CommenceEvent()
  {
    base.CommenceEvent();
    EventsMessageManager.PlayerEventMediaPraisePlayerEntry(this.Player.Id, (PlayerEvent) this, Game.instance.RandomRange(0, 2));
  }

  internal enum MediaPraisePlayerNode
  {
    Entry,
  }

  internal class EntryNode : OptionsNode
  {
    private MediaPraisePlayerEvent Parent { get; }

    public EntryNode(MediaPraisePlayerEvent gameEvent)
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
          this.PraisePlayer();
          break;
        case 1:
          this.PraiseTeam();
          break;
        case 2:
          this.StillWantMore();
          break;
        case 3:
          this.Ignored();
          break;
      }
      this.Parent.ConcludeEvent();
    }

    private void PraisePlayer()
    {
      PlayerData player = this.Parent.Player;
      int num = Game.instance.RandomRange(0, 100);
      string fromChosenOption = this.GetOptionTextFromChosenOption();
      if (num.WithinRange(0, 50))
      {
        this.PraisePlayerOutcome1(player, fromChosenOption);
      }
      else
      {
        if (!num.WithinRange(51, 100))
          return;
        this.PraisePlayerOutcome2(player, fromChosenOption);
      }
    }

    private void PraisePlayerOutcome1(PlayerData player, string userResponse)
    {
      PlayerResponse playerResponse = PlayerResponse.Happy;
      int modifyAmount = 1;
      if (player.Loyalty == AttributeDiscreteValue.High && player.Morale <= (byte) 6)
      {
        playerResponse = PlayerResponse.VeryHappy;
        modifyAmount = 3;
      }
      this.Parent.AddPlayerInboxResponse(playerResponse, userResponse);
      this.Parent.AlterMorale(modifyAmount, Game.instance.CurrentDate.AddDays(14.0));
    }

    private void PraisePlayerOutcome2(PlayerData player, string userResponse)
    {
      PlayerResponse playerResponse = PlayerResponse.Happy;
      int modifyAmount = 1;
      if (player.Loyalty == AttributeDiscreteValue.Low && player.Ambition == AttributeDiscreteValue.High)
      {
        playerResponse = PlayerResponse.Neutral;
        modifyAmount = -1;
        Game.instance.RandomRange(0, 100).WithinRange(0, 30);
      }
      this.Parent.AddPlayerInboxResponse(playerResponse, userResponse);
      this.Parent.AlterMorale(modifyAmount, Game.instance.CurrentDate.AddDays(14.0));
    }

    private void PraiseTeam()
    {
      PlayerData player = this.Parent.Player;
      int num = Game.instance.RandomRange(0, 100);
      string fromChosenOption = this.GetOptionTextFromChosenOption();
      if (num.WithinRange(0, 50))
      {
        this.PraiseTeamOutcome1(player, fromChosenOption);
      }
      else
      {
        if (!num.WithinRange(51, 100))
          return;
        this.PraiseTeamOutcome2(player, fromChosenOption);
      }
    }

    private void PraiseTeamOutcome1(PlayerData player, string userResponse)
    {
      PlayerResponse playerResponse = PlayerResponse.Happy;
      int modifyAmount = 1;
      if (player.Loyalty == AttributeDiscreteValue.High && player.Morale <= (byte) 6)
      {
        playerResponse = PlayerResponse.VeryHappy;
        modifyAmount = 3;
      }
      this.Parent.AddPlayerInboxResponse(playerResponse, userResponse);
      this.BoostSquad();
      this.Parent.AlterMorale(modifyAmount, Game.instance.CurrentDate.AddDays(14.0));
    }

    private void PraiseTeamOutcome2(PlayerData player, string userResponse)
    {
      PlayerResponse playerResponse = PlayerResponse.Happy;
      int modifyAmount = 1;
      if (player.Loyalty == AttributeDiscreteValue.Low && player.Ambition == AttributeDiscreteValue.High)
      {
        playerResponse = PlayerResponse.Neutral;
        modifyAmount = -1;
      }
      else if (player.Loyalty == AttributeDiscreteValue.High)
      {
        playerResponse = PlayerResponse.VeryHappy;
        modifyAmount = 3;
      }
      this.Parent.AddPlayerInboxResponse(playerResponse, userResponse);
      this.BoostSquad();
      this.Parent.AlterMorale(modifyAmount, Game.instance.CurrentDate.AddDays(14.0));
    }

    private void BoostSquad()
    {
      foreach (PlayerData player in (ReadOnlyList<PlayerData>) Game.CurrentUserClubData.squad.Players)
      {
        if (player.Loyalty >= AttributeDiscreteValue.Medium && player.Morale <= (byte) 7)
        {
          EventMoraleModifier moraleModifier = new EventMoraleModifier(EventMoraleModifier.MoraleModifierID.None, "", 2, Game.instance.CurrentDate.AddDays(14.0));
          player.ConcernsManagedClub.AddMoraleModifier(moraleModifier);
        }
      }
    }

    private void StillWantMore()
    {
      PlayerData player = this.Parent.Player;
      int num = Game.instance.RandomRange(0, 100);
      string fromChosenOption = this.GetOptionTextFromChosenOption();
      if (num.WithinRange(0, 50))
      {
        this.WantMoreOutcome1(player, fromChosenOption);
      }
      else
      {
        if (!num.WithinRange(51, 100))
          return;
        this.WantMoreOutcome2(player, fromChosenOption);
      }
    }

    private void WantMoreOutcome1(PlayerData player, string userResponse)
    {
      PlayerResponse playerResponse = PlayerResponse.Unhappy;
      int modifyAmount = -1;
      if (player.Loyalty == AttributeDiscreteValue.High && player.Ambition == AttributeDiscreteValue.High)
      {
        playerResponse = PlayerResponse.Happy;
        modifyAmount = 3;
      }
      this.Parent.AddPlayerInboxResponse(playerResponse, userResponse);
      this.Parent.AlterMorale(modifyAmount, Game.instance.CurrentDate.AddDays(14.0));
    }

    private void WantMoreOutcome2(PlayerData player, string userResponse)
    {
      PlayerResponse playerResponse = PlayerResponse.Unhappy;
      int modifyAmount = -1;
      if (player.Loyalty >= AttributeDiscreteValue.Medium && player.HandlingPressure == AttributeDiscreteValue.High)
      {
        playerResponse = PlayerResponse.Neutral;
        modifyAmount = 2;
      }
      else if (player.DaysAtClub < 90 && player.HandlingPressure >= AttributeDiscreteValue.Medium)
      {
        playerResponse = PlayerResponse.Neutral;
        modifyAmount = 1;
      }
      this.Parent.AddPlayerInboxResponse(playerResponse, userResponse);
      this.Parent.AlterMorale(modifyAmount, Game.instance.CurrentDate.AddDays(14.0));
    }

    public override void Ignored()
    {
      this.Parent.ConcludeEvent();
      Messages.DeleteByID(this.Parent.EventMessageID);
    }
  }
}
