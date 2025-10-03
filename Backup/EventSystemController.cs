// Decompiled with JetBrains decompiler
// Type: EventSystemController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public class EventSystemController
{
  private const int MaxActiveEvents = 25;
  private const int MaxEventsPerTriggerType = 5;
  public static Action<RandomGameEvent.TriggerPoint> OnTriggerEvents;

  public static Dictionary<System.Action, RandomGameEvent.TriggerPoint> AllEvents { get; }

  public List<RandomGameEvent> PooledEvents { get; set; } = new List<RandomGameEvent>();

  public static void TriggerEvents(RandomGameEvent.TriggerPoint triggerType)
  {
    Action<RandomGameEvent.TriggerPoint> onTriggerEvents = EventSystemController.OnTriggerEvents;
    if (onTriggerEvents == null)
      return;
    onTriggerEvents(triggerType);
  }

  public EventSystemController()
  {
    EventSystemController.OnTriggerEvents = new Action<RandomGameEvent.TriggerPoint>(this.RunEvents);
  }

  public void RunEvents(RandomGameEvent.TriggerPoint triggerType)
  {
    this.CleanUpEventsForInvalidPlayers();
    List<RandomGameEvent> list = Game.instance.eventSystemController.PooledEvents.Where<RandomGameEvent>((Func<RandomGameEvent, bool>) (x => x.CurrentNode.TriggerType == triggerType)).ToList<RandomGameEvent>();
    if (list.Count < 5 && this.PooledEvents.Count < 25 && App.instance.PlayedFirstMatch)
      this.CreateNewEvents(triggerType);
    EventSystemController.StepThroughPooledEvents(list);
    if (triggerType != RandomGameEvent.TriggerPoint.NewDay)
      return;
    this.CheckAllMoraleModifiers();
  }

  private void CreateNewEvents(RandomGameEvent.TriggerPoint triggerType)
  {
    foreach (KeyValuePair<System.Action, RandomGameEvent.TriggerPoint> allEvent in EventSystemController.AllEvents)
    {
      if (allEvent.Value == triggerType)
        allEvent.Key();
    }
  }

  public void CleanUpEventsForInvalidPlayers()
  {
    List<RandomGameEvent> pooledEvents = Game.instance.eventSystemController.PooledEvents;
    ReadOnlyPlayerList players = Game.CurrentUserClubData.squad.Players;
    for (int index = pooledEvents.Count - 1; index >= 0; --index)
    {
      if (pooledEvents[index] is PlayerEvent playerEvent)
      {
        if (!players.Contains(Game.playerData(playerEvent.PlayerID)))
          pooledEvents.RemoveAt(index);
        else if (pooledEvents[index] is NewSigningConcernEvent signingConcernEvent)
          pooledEvents.Remove((RandomGameEvent) signingConcernEvent);
      }
    }
  }

  public bool PlayerHasActiveAbsenceEvent(int playerId)
  {
    foreach (RandomGameEvent pooledEvent in this.PooledEvents)
    {
      if (pooledEvent is PlayerEvent playerEvent && this.EventCanTriggerAbsence(pooledEvent.EventType) && playerId == playerEvent.PlayerID)
        return true;
    }
    return false;
  }

  private bool EventCanTriggerAbsence(EventTypes eventType)
  {
    if (eventType <= EventTypes.ForeignPlayerVisitingHome)
    {
      if (eventType != EventTypes.NeedRest && eventType != EventTypes.ForeignPlayerVisitingHome)
        goto label_4;
    }
    else if (eventType != EventTypes.PreSeasonUnfitPlayer && eventType != EventTypes.SquadIllness && eventType != EventTypes.PaternityLeave)
      goto label_4;
    return true;
label_4:
    return false;
  }

  public static void UpdateMatchSpecificEvents(Fixture fixture)
  {
    Game.instance.eventSystemController.CleanUpEventsForInvalidPlayers();
    for (int index = 0; index < Game.instance.eventSystemController.PooledEvents.Count; ++index)
    {
      if (Game.instance.eventSystemController.PooledEvents[index] is IMatchSpecific pooledEvent)
        pooledEvent.UpdateEvent(fixture);
    }
  }

  public static bool EventAlreadyExists(int eventID)
  {
    for (int index = 0; index < Game.instance.eventSystemController.PooledEvents.Count; ++index)
    {
      if (Game.instance.eventSystemController.PooledEvents[index].EventID == eventID)
        return true;
    }
    return false;
  }

  public static int GetActiveEventCountOfType(int eventID)
  {
    int eventCountOfType = 0;
    for (int index = 0; index < Game.instance.eventSystemController.PooledEvents.Count; ++index)
    {
      if (Game.instance.eventSystemController.PooledEvents[index].EventID == eventID)
        ++eventCountOfType;
    }
    return eventCountOfType;
  }

  public static bool PlayerEventAlreadyExists(int eventID, int playerID)
  {
    for (int index = 0; index < Game.instance.eventSystemController.PooledEvents.Count; ++index)
    {
      if (Game.instance.eventSystemController.PooledEvents[index] is PlayerEvent pooledEvent && pooledEvent.EventID == eventID && pooledEvent.PlayerID == playerID)
        return true;
    }
    return false;
  }

  public static void StepThroughPooledEvents(List<RandomGameEvent> eventsToTrigger)
  {
    foreach (RandomGameEvent randomGameEvent in eventsToTrigger)
      randomGameEvent.CurrentNode.Execute();
  }

  public void CheckAllMoraleModifiers()
  {
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) Game.CurrentUserClubData.squad.Players)
      this.CheckMoraleModifier(player);
  }

  private void CheckMoraleModifier(PlayerData playerData)
  {
    List<EventMoraleModifier> moraleModifiers = playerData.ConcernsManagedClub.MoraleModifiers;
    for (int index = moraleModifiers.Count - 1; index >= 0; --index)
    {
      if (this.HasExpired(moraleModifiers[index]))
        moraleModifiers.RemoveAt(index);
    }
  }

  private bool HasExpired(EventMoraleModifier modifier)
  {
    return modifier.ExpiryDate <= Game.instance.CurrentDate;
  }

  static EventSystemController()
  {
    PlayNextGameEvent playNextGameEvent;
    ContractExtensionEvent contractExtensionEvent;
    FansTurnOnPlayerEvent turnOnPlayerEvent;
    PreSeasonUnfitPlayerEvent unfitPlayerEvent;
    SubbedOffAngryEvent subbedOffAngryEvent;
    DroppedLastMatchEvent droppedLastMatchEvent;
    NewChallengeEvent newChallengeEvent;
    PaternityLeaveEvent paternityLeaveEvent;
    MediaPraisePlayerEvent praisePlayerEvent;
    BigGamePlayersEvent gamePlayersEvent;
    EventSystemController.AllEvents = new Dictionary<System.Action, RandomGameEvent.TriggerPoint>()
    {
      {
        (System.Action) (() => playNextGameEvent = new PlayNextGameEvent()),
        RandomGameEvent.TriggerPoint.PreMatch
      },
      {
        (System.Action) (() => contractExtensionEvent = new ContractExtensionEvent()),
        RandomGameEvent.TriggerPoint.NewDay
      },
      {
        (System.Action) (() => turnOnPlayerEvent = new FansTurnOnPlayerEvent()),
        RandomGameEvent.TriggerPoint.PostMatch
      },
      {
        (System.Action) (() => unfitPlayerEvent = new PreSeasonUnfitPlayerEvent()),
        RandomGameEvent.TriggerPoint.SeasonStart
      },
      {
        (System.Action) (() => subbedOffAngryEvent = new SubbedOffAngryEvent()),
        RandomGameEvent.TriggerPoint.PostMatch
      },
      {
        (System.Action) (() => droppedLastMatchEvent = new DroppedLastMatchEvent()),
        RandomGameEvent.TriggerPoint.PostMatch
      },
      {
        (System.Action) (() => newChallengeEvent = new NewChallengeEvent()),
        RandomGameEvent.TriggerPoint.NewDay
      },
      {
        (System.Action) (() => paternityLeaveEvent = new PaternityLeaveEvent()),
        RandomGameEvent.TriggerPoint.NewDay
      },
      {
        (System.Action) (() => praisePlayerEvent = new MediaPraisePlayerEvent()),
        RandomGameEvent.TriggerPoint.PostMatch
      },
      {
        (System.Action) (() => gamePlayersEvent = new BigGamePlayersEvent()),
        RandomGameEvent.TriggerPoint.PreMatch
      }
    };
  }
}
