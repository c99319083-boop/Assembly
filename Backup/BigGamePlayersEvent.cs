// Decompiled with JetBrains decompiler
// Type: BigGamePlayersEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class BigGamePlayersEvent : PlayerEvent
{
  private const int maxPlayers = 3;

  protected override string EventStringIdentifier { get; } = "biggameplayers";

  public List<int> Players { get; set; } = new List<int>();

  public BigGamePlayersEvent()
  {
    NextFixtureInfo nextFixtureForTeam = FixtureListHelpers.GetNextFixtureForTeam(Game.instance.CurrentManagedClubId);
    if (nextFixtureForTeam == null || nextFixtureForTeam.fixture.competitiontype != eCompetitionType.Continental && !nextFixtureForTeam.fixture.finalCompetitionFixture && !Game.CurrentUserClubData.NextMatchAgainstRival)
      return;
    this.EventName = "Big Game Players Event";
    this.EventID = 30;
    this.TimeOutDate = this.EventStartDate.AddDays(30.0);
    PlayerSquad squad = Game.CurrentUserClubData.squad;
    List<PlayerData> playerDataList = new List<PlayerData>();
    int num = 0;
    while (playerDataList.Count < 3 && num < Game.CurrentUserClubData.squad.Count)
    {
      PlayerData playerData = squad.BestPlayer(num++);
      UnlockedManagerTraitData trait;
      if (!ManagerTraitsController.Instance.TryGetTrait(TraitId.BigGamePlayers, out trait) || (double) playerData.DisplayRating > (double) trait.CurrentLevelData.AffectAmount)
        playerDataList.Add(playerData);
    }
    if (playerDataList.Count != 3)
      return;
    foreach (PlayerData player in playerDataList)
    {
      this.Players.Add(player.Id);
      player.ConcernsManagedClub.PlayerMemory.PastEvents.Enqueue(this.EventID);
      if (Game.instance.RandomRange(0, 100).WithinRange(0, 25))
        PlayerEvent.AlterMorale(player, -5, this.EventStartDate.AddDays(1.0));
    }
    this.CreateNodes();
    this.CommenceEvent();
  }

  public BigGamePlayersEvent(RandomGameEvent randomGameEvent)
  {
    this.EventName = randomGameEvent.EventName;
    this.EventID = randomGameEvent.EventID;
    this.EventStartDate = randomGameEvent.EventStartDate;
    this.TimeOutDate = randomGameEvent.TimeOutDate;
    this.LastUpdated = randomGameEvent.LastUpdated;
    this.CurrentNodeID = randomGameEvent.CurrentNodeID;
    this.EventMessageID = randomGameEvent.EventMessageID;
    this.CreateNodes();
  }

  public override void CreateNodes()
  {
    this.Nodes = new List<Node>()
    {
      (Node) new BigGamePlayersEvent.EntryNode(this)
    };
  }

  public override void CommenceEvent()
  {
    base.CommenceEvent();
    EventsMessageManager.PlayerEventBigGamePlayersEntry(this.Players, (PlayerEvent) this);
  }

  public override void DebugMessage()
  {
    DebugSM.LogError($"EVENT: {this.EventName} | CURRENT NODE: {this.CurrentNodeID} | START DATE: {this.EventStartDate}");
  }

  internal enum BigGamePlayersNode
  {
    Entry,
  }

  internal class EntryNode : OptionsNode
  {
    private BigGamePlayersEvent Parent { get; }

    public EntryNode(BigGamePlayersEvent gameEvent)
    {
      this.Parent = gameEvent;
      this.NodeID = 0;
      this.TriggerType = RandomGameEvent.TriggerPoint.NewDay;
      this.Options = new List<NodeOption>(0);
    }

    public override void Execute()
    {
      UI.GetInstance().ChangeScreen(15);
      this.Parent.ConcludeEvent();
      Messages.DeleteByID(this.Parent.EventMessageID);
    }

    public override void Ignored()
    {
      this.Parent.ConcludeEvent();
      Messages.DeleteByID(this.Parent.EventMessageID);
    }
  }
}
