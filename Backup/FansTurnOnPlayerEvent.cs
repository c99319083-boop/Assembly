// Decompiled with JetBrains decompiler
// Type: FansTurnOnPlayerEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class FansTurnOnPlayerEvent : PlayerEvent
{
  public override int TriggerChance { get; } = 70;

  protected override string EventStringIdentifier { get; } = "fansturnonplayer";

  public FansTurnOnPlayerEvent(int playerID = -1)
  {
    if (!(Game.CurrentUserClubData.LastFixture != (Fixture) null) || !this.ShouldTrigger(this.TriggerChance))
      return;
    this.EventName = "Fans Turn On Player Event";
    this.EventID = 7;
    this.TimeOutDate = this.EventStartDate.AddDays(2.0);
    this.Player = this.AssignPlayer(new Func<List<PlayerData>>(((PlayerEvent) this).SetTriggerConditions), playerID);
    if (this.Player == null)
      return;
    this.CreateNodes();
    this.CommenceEvent();
  }

  public FansTurnOnPlayerEvent(RandomGameEvent randomGameEvent)
  {
    this.RestoreBaseValues(randomGameEvent);
  }

  protected override List<PlayerData> SetTriggerConditions()
  {
    List<PlayerData> playerDataList = new List<PlayerData>();
    Club currentUserClubData = Game.CurrentUserClubData;
    ManagedClub currentUserClub = Game.CurrentUserClub;
    Fixture lastFixture = currentUserClubData.LastFixture;
    if (lastFixture.GetFixtureResultForTeam(currentUserClubData.ID) != Fixture.FixtureResult.Lose)
      return playerDataList;
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) currentUserClubData.squad.Players)
    {
      if (!PlayerEvent.AlreadyHasThisEvent(EventTypes.FansTurnOnPlayer, player.Id) && player.LastMatchGameTime > 45 && player.ConcernsManagedClub.PlayerFormExtra.IsConcerned && player.Concerns.ClubResults.IsConcerned && (double) currentUserClub.PerformanceManager.RecentAveragePerformance(player.Id, lastFixture.Time, false) <= 6.5)
        playerDataList.Add(player);
    }
    return playerDataList;
  }

  public override void CreateNodes()
  {
    this.Nodes = new List<Node>()
    {
      (Node) new FansTurnOnPlayerEvent.EntryNode(this)
    };
  }

  public override void CommenceEvent()
  {
    base.CommenceEvent();
    EventsMessageManager.PlayerEventFansTurnOnPlayerEntry(this.Player.Id, (PlayerEvent) this, Game.instance.RandomRange(0, 2));
  }

  internal enum FansTurnOnPlayerNode
  {
    Entry,
  }

  internal class EntryNode : OptionsNode
  {
    private FansTurnOnPlayerEvent Parent { get; }

    public EntryNode(FansTurnOnPlayerEvent gameEvent)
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
          this.ReassurePlayer();
          break;
        case 1:
          this.MotivatePlayer();
          break;
        case 2:
          this.CriticisePlayer();
          break;
        case 3:
          this.Ignored();
          break;
      }
    }

    private void ReassurePlayer()
    {
      this.Parent.AddPlayerInboxResponse(PlayerResponse.Happy, this.GetOptionTextFromChosenOption());
      this.Parent.AlterMorale(2, Game.instance.CurrentDate.AddDays(14.0));
      this.Parent.ConcludeEvent();
    }

    private void MotivatePlayer()
    {
      this.Parent.AddPlayerInboxResponse(PlayerResponse.Happy, this.GetOptionTextFromChosenOption());
      this.Parent.AlterMorale(2, Game.instance.CurrentDate.AddDays(14.0));
      this.Parent.ConcludeEvent();
    }

    private void CriticisePlayer(bool ignoredRequest = false)
    {
      if (ignoredRequest)
        this.Parent.AddAutomatedResponse();
      else
        this.Parent.AddPlayerInboxResponse(PlayerResponse.Unhappy, this.GetOptionTextFromChosenOption());
      this.Parent.AlterMorale(-1, Game.instance.CurrentDate.AddDays(14.0));
      this.Parent.ConcludeEvent();
    }

    public override void Ignored() => this.CriticisePlayer(true);
  }
}
