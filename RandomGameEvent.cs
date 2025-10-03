// Decompiled with JetBrains decompiler
// Type: RandomGameEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public class RandomGameEvent
{
  public virtual int TriggerChance { get; } = 100;

  public EventTypes EventType => (EventTypes) this.EventID;

  public int EventID { get; set; }

  public string EventName { get; set; }

  public DateTime EventStartDate { get; set; }

  public DateTime TimeOutDate { get; set; }

  public DateTime LastUpdated { get; set; }

  public List<Node> Nodes { get; set; } = new List<Node>();

  public int CurrentNodeID { get; set; }

  public Node CurrentNode
  {
    get
    {
      return this.Nodes.Where<Node>((Func<Node, bool>) (x => x.NodeID == this.CurrentNodeID)).FirstOrDefault<Node>();
    }
  }

  public int EventMessageID { get; set; }

  public Message EventMessage
  {
    get
    {
      return Game.instance.CurrentManagedClub.messages.FirstOrDefault<Message>((Func<Message, bool>) (x => x.MessageId == this.EventMessageID));
    }
  }

  public virtual List<EventTypes> IncompatibleEventTypes { get; } = new List<EventTypes>();

  public int Int1 { get; set; }

  public int Int2 { get; set; }

  public int Int3 { get; set; }

  public int Int4 { get; set; }

  public bool Bool1 { get; set; }

  public DateTime DateTime1 { get; set; }

  public DateTime DateTime2 { get; set; }

  public DateTime DateTime3 { get; set; }

  public List<string> StoredOptionTexts { get; set; } = new List<string>();

  public List<int> StoredOptionIDs { get; set; } = new List<int>();

  public virtual void CreateNodes()
  {
    throw new NotImplementedException("CreateNodes should be implemented in classes derived from RandomGameEvent. This is where you need to add the Event-specific Nodes to the Nodes List Property");
  }

  public bool ShouldTrigger(int triggerChance)
  {
    return Game.instance.RandomRange(0, 100) <= triggerChance;
  }

  public virtual void CommenceEvent()
  {
    this.EventStartDate = Game.instance.CurrentDate;
    DateTime timeOutDate = this.TimeOutDate;
    this.TimeOutDate = this.TimeOutDate;
    this.LastUpdated = this.EventStartDate;
    Game.instance.eventSystemController.PooledEvents.Add(this);
    AnalyticsController.LogEvent("randomGameEvent", "eventType", this.EventType.ToString());
  }

  public virtual void ConcludeEvent()
  {
    Game.instance.eventSystemController.PooledEvents.Remove(this);
    if (this.EventMessage == null)
      return;
    this.EventMessage.Type = eMessageType.Club;
  }

  public void ChangeNode(int nodeID)
  {
    this.CurrentNodeID = nodeID;
    if (this.CurrentNode is INodeWakeUp currentNode)
      currentNode.OnTransition();
    if (!(this.CurrentNode is OptionsNode))
      return;
    this.EventMessage.HasResponses = true;
  }

  public virtual void DebugMessage()
  {
  }

  protected virtual void RestoreBaseValues(RandomGameEvent randomGameEvent)
  {
    this.EventName = randomGameEvent.EventName;
    this.EventID = randomGameEvent.EventID;
    this.EventStartDate = randomGameEvent.EventStartDate;
    this.TimeOutDate = randomGameEvent.TimeOutDate;
    this.LastUpdated = randomGameEvent.LastUpdated;
    this.CurrentNodeID = randomGameEvent.CurrentNodeID;
    this.EventMessageID = randomGameEvent.EventMessageID;
    this.Int1 = randomGameEvent.Int1;
    this.Int2 = randomGameEvent.Int2;
    this.Int3 = randomGameEvent.Int3;
    this.Int4 = randomGameEvent.Int4;
    this.Bool1 = randomGameEvent.Bool1;
    this.DateTime1 = randomGameEvent.DateTime1;
    this.DateTime2 = randomGameEvent.DateTime2;
    this.DateTime3 = randomGameEvent.DateTime3;
    this.CreateNodes();
    if (!(this.CurrentNode is OptionsNode currentNode))
      return;
    for (int index = 0; index < randomGameEvent.StoredOptionTexts.Count; ++index)
      currentNode.Options.Add(new NodeOption(randomGameEvent.StoredOptionTexts[index], randomGameEvent.StoredOptionIDs[index]));
  }

  public static RandomGameEvent GetEventType(RandomGameEvent randomGameEvent)
  {
    switch (randomGameEvent.EventID)
    {
      case 0:
        return (RandomGameEvent) new PlayNextGameEvent(randomGameEvent);
      case 1:
        return (RandomGameEvent) new NeedRestEvent(randomGameEvent);
      case 2:
        return (RandomGameEvent) new ContractWageEvent(randomGameEvent);
      case 3:
        return (RandomGameEvent) new ContractExtensionEvent(randomGameEvent);
      case 4:
        return (RandomGameEvent) new WantTransferEvent(randomGameEvent);
      case 5:
        return (RandomGameEvent) new ForeignPlayerVisitingHomeEvent(randomGameEvent);
      case 6:
        return (RandomGameEvent) new ManagerPoachEvent(randomGameEvent);
      case 7:
        return (RandomGameEvent) new FansTurnOnPlayerEvent(randomGameEvent);
      case 8:
        return (RandomGameEvent) new PreSeasonUnfitPlayerEvent(randomGameEvent);
      case 9:
        return (RandomGameEvent) new NewSigningConcernEvent(randomGameEvent);
      case 10:
        return (RandomGameEvent) new SubbedOffAngryEvent(randomGameEvent);
      case 11:
        return (RandomGameEvent) new DroppedLastMatchEvent(randomGameEvent);
      case 12:
        return (RandomGameEvent) new SquadIllnessEvent(randomGameEvent);
      case 13:
        return (RandomGameEvent) new ManagerFallOutEvent(randomGameEvent);
      case 14:
        return (RandomGameEvent) new NewChallengeEvent(randomGameEvent);
      case 15:
        return (RandomGameEvent) new PaternityLeaveEvent(randomGameEvent);
      case 16 /*0x10*/:
        return (RandomGameEvent) new TrainingBustUpEvent(randomGameEvent);
      case 17:
        return (RandomGameEvent) new MediaPraisePlayerEvent(randomGameEvent);
      case 19:
        return (RandomGameEvent) new SpotlightPlayerEvent(randomGameEvent);
      case 20:
        return (RandomGameEvent) new ConcernGameTimeEvent(randomGameEvent);
      case 21:
        return (RandomGameEvent) new ConcernClubStatusEvent(randomGameEvent);
      case 22:
        return (RandomGameEvent) new ConcernContractWageEvent(randomGameEvent);
      case 23:
        return (RandomGameEvent) new ConcernNotNeededEvent(randomGameEvent);
      case 24:
        return (RandomGameEvent) new ConcernSquadStatusTooLowEvent(randomGameEvent);
      case 25:
        return (RandomGameEvent) new ConcernStatusBelowExpectedEvent(randomGameEvent);
      case 26:
        return (RandomGameEvent) new ConcernGameTimeTooHighEvent(randomGameEvent);
      case 27:
        return (RandomGameEvent) new ConcernTransferRequestEvent(randomGameEvent);
      case 28:
        return (RandomGameEvent) new TrainingPerformanceEvent(randomGameEvent);
      case 29:
        return (RandomGameEvent) new FreeScoutReportEvent(randomGameEvent);
      case 30:
        return (RandomGameEvent) new BigGamePlayersEvent(randomGameEvent);
      default:
        throw new NotImplementedException("Could not find a Random App Event with the specified Unique ID. Add missing Event Types to the 'GetEventType' Extension method");
    }
  }

  public enum TriggerPoint
  {
    Instant,
    NewDay,
    PreMatch,
    PostMatch,
    SeasonStart,
    SeasonEnd,
    ConcernChange,
    TransferIn,
    TransferOut,
    TransferWindowStart,
    TransferWindowEnd,
    WinCompetition,
    MonthlyAwards,
    CupKnockedOut,
    RejectTransferBid,
    FacilityComplete,
    FacilityUpgrade,
    TrainingInjury,
    AcceptPreSeasonTournament,
    MonthStart,
  }
}
