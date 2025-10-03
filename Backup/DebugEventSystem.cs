// Decompiled with JetBrains decompiler
// Type: DebugEventSystem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class DebugEventSystem : MonoBehaviour
{
  [SerializeField]
  private GameObject textRow;
  [SerializeField]
  private Transform textRowParent;
  [SerializeField]
  private GameObject eventIDRow;
  [SerializeField]
  private Transform eventIDRowParent;
  [SerializeField]
  private TMP_Text totalEventCount;
  [SerializeField]
  private TMP_Text activeEventCount;

  public static List<EventDebugData> EventHistory { get; set; } = new List<EventDebugData>();

  public void CreateNeedRestEvent()
  {
    NeedRestEvent needRestEvent = new NeedRestEvent();
  }

  public void CreatePreMatchEvent()
  {
    PlayNextGameEvent playNextGameEvent = new PlayNextGameEvent();
  }

  public void CreateContrageWageEvent()
  {
  }

  public void CreateContrageExtensionEvent()
  {
    ContractExtensionEvent contractExtensionEvent = new ContractExtensionEvent();
  }

  public void CreateWantTransferEvent()
  {
    WantTransferEvent wantTransferEvent = new WantTransferEvent();
  }

  public void CreateForeignPlayerVisitingHomeEvent()
  {
    ForeignPlayerVisitingHomeEvent visitingHomeEvent = new ForeignPlayerVisitingHomeEvent();
  }

  public void ManagerPoachRumourEvent()
  {
    ManagerPoachEvent managerPoachEvent = new ManagerPoachEvent();
  }

  public void FansTurnOnPlayerEvent()
  {
    global::FansTurnOnPlayerEvent turnOnPlayerEvent = new global::FansTurnOnPlayerEvent();
  }

  public void PreSeasonUnfitPlayerEvent()
  {
    global::PreSeasonUnfitPlayerEvent unfitPlayerEvent = new global::PreSeasonUnfitPlayerEvent();
  }

  public void NewSigningConcernEvent()
  {
  }

  public void SubbedOffAngryEvent()
  {
    global::SubbedOffAngryEvent subbedOffAngryEvent = new global::SubbedOffAngryEvent();
  }

  public void DroppedLastMatchEvent()
  {
    global::DroppedLastMatchEvent droppedLastMatchEvent = new global::DroppedLastMatchEvent();
  }

  public void SquadIllnesEvent()
  {
    SquadIllnessEvent squadIllnessEvent = new SquadIllnessEvent();
  }

  public void ManagerFallOutEvent()
  {
  }

  public void NewChallengeEvent()
  {
    global::NewChallengeEvent newChallengeEvent = new global::NewChallengeEvent();
  }

  public void PaternityLeaveEvent()
  {
    global::PaternityLeaveEvent paternityLeaveEvent = new global::PaternityLeaveEvent();
  }

  public void TrainingBustUpEvent()
  {
    global::TrainingBustUpEvent trainingBustUpEvent = new global::TrainingBustUpEvent();
  }

  public void MediaPraisePlayerEvent()
  {
    global::MediaPraisePlayerEvent praisePlayerEvent = new global::MediaPraisePlayerEvent();
  }

  public void SpotlightPlayerEvent()
  {
    global::SpotlightPlayerEvent spotlightPlayerEvent = new global::SpotlightPlayerEvent();
  }

  public void ConcernGameTimeEvent()
  {
    global::ConcernGameTimeEvent concernGameTimeEvent = new global::ConcernGameTimeEvent();
  }

  public void ConcernGameTimeTooHighEvent()
  {
    global::ConcernGameTimeTooHighEvent timeTooHighEvent = new global::ConcernGameTimeTooHighEvent();
  }

  public void BigGamePlayersEvent()
  {
    global::BigGamePlayersEvent gamePlayersEvent = new global::BigGamePlayersEvent();
  }

  public void LogAllActiveEvents()
  {
    foreach (RandomGameEvent pooledEvent in Game.instance.eventSystemController.PooledEvents)
      pooledEvent.DebugMessage();
  }

  public void LogAllMoraleModifiers()
  {
    foreach (PlayerData playerData in Game.instance.eventSystemController.PooledEvents.OfType<PlayerEvent>().Select<PlayerEvent, PlayerData>((Func<PlayerEvent, PlayerData>) (x => x.Player)).Where<PlayerData>((Func<PlayerData, bool>) (g => g.ConcernsManagedClub.MoraleModifiers.Count > 0)).ToList<PlayerData>())
    {
      PlayerData player = playerData;
      player.ConcernsManagedClub.MoraleModifiers.ForEach((Action<EventMoraleModifier>) (x => DebugSM.LogError($"{player.FullName}: {x.EventID} {x.MoraleText} | {x.MoraleModifier} | {x.ExpiryDate}")));
    }
  }

  public void RemoveAllMoraleModifiers()
  {
    foreach (PlayerData playerData in Game.instance.eventSystemController.PooledEvents.OfType<PlayerEvent>().Select<PlayerEvent, PlayerData>((Func<PlayerEvent, PlayerData>) (x => x.Player)).Where<PlayerData>((Func<PlayerData, bool>) (g => g.ConcernsManagedClub.MoraleModifiers.Count > 0)).ToList<PlayerData>())
      playerData.ConcernsManagedClub.MoraleModifiers.RemoveAll((Predicate<EventMoraleModifier>) (x => x.EventID != EventMoraleModifier.MoraleModifierID.None));
  }

  public static void LogAllRecentGoals()
  {
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) Game.CurrentUserClubData.squad.Players)
      DebugSM.LogError($"{player.FullName}'s Goals: {Game.instance.CurrentManagedClub.PerformanceManager.GoalsFromLastNAppearances(player.Id, 5, false)} Days at Club: {player.DaysAtClub} Last Transfer Date: {player.LastTransferDate}");
  }

  public static void LogAllInboxEvents()
  {
    List<Message> list1 = Game.instance.CurrentManagedClub.messages.Where<Message>((Func<Message, bool>) (x => x.Type == eMessageType.Event)).OrderBy<Message, int>((Func<Message, int>) (x => x.MessageId)).ToList<Message>();
    List<PlayerEvent> list2 = Game.instance.eventSystemController.PooledEvents.OfType<PlayerEvent>().OrderBy<PlayerEvent, int>((Func<PlayerEvent, int>) (x => x.EventMessageID)).ToList<PlayerEvent>();
    foreach (Message message in list1)
      DebugSM.LogError($"ID: {message.MessageId} | Name: {message.title}");
    foreach (PlayerEvent playerEvent in list2)
      DebugSM.LogError($"ID: {playerEvent.EventMessageID} | Name: {playerEvent.Player?.FullName} {playerEvent.EventName} Commenced: {playerEvent.EventStartDate} Message Found: {playerEvent.EventMessage != null}");
  }

  public static void LogEventPoolCount()
  {
    DebugSM.LogError($"Events stored in pool: {Game.instance.eventSystemController.PooledEvents.Count}");
  }

  public void CloseEventLogger() => ModalController.Instance().CloseModal();

  public void LogEventHistory()
  {
    this.LogEventDetails();
    foreach (Transform transform in this.eventIDRowParent)
    {
      if (transform.gameObject.activeInHierarchy)
        UnityEngine.Object.Destroy((UnityEngine.Object) transform.gameObject);
    }
    List<\u003C\u003Ef__AnonymousType0<string, int>> list = DebugEventSystem.EventHistory.GroupBy<EventDebugData, string>((Func<EventDebugData, string>) (x => x.EventID)).Select(x => new
    {
      Name = x.Key,
      Count = x.Count<EventDebugData>()
    }).OrderByDescending(x => x.Count).ThenBy(x => x.Name).ToList();
    for (int index = 0; index < list.Count; ++index)
    {
      GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.eventIDRow, this.eventIDRowParent);
      gameObject.GetComponentInChildren<TMP_Text>().text = $"<color=#00C59A>{list[index].Name}:</color> x{list[index].Count}";
      if (index % 2 == 0)
        gameObject.GetComponent<Image>().color = new Color(0.0f, 0.0f, 0.0f, 0.0f);
      gameObject.SetActive(true);
    }
    this.totalEventCount.text = $"Total Event Count: {DebugEventSystem.EventHistory.Count}";
    this.activeEventCount.text = $"Active Event Count: {Game.instance.eventSystemController.PooledEvents.Count}";
  }

  public void LogEventDetails(string filterType = null)
  {
    foreach (Transform transform in this.textRowParent)
    {
      if (transform.gameObject.activeInHierarchy)
        UnityEngine.Object.Destroy((UnityEngine.Object) transform.gameObject);
    }
    List<EventDebugData> list = DebugEventSystem.EventHistory.ToList<EventDebugData>();
    switch (filterType)
    {
      case "ID":
        list = list.OrderBy<EventDebugData, int>((Func<EventDebugData, int>) (x => x.PlayerId)).ToList<EventDebugData>();
        break;
      case "Event":
        list = list.OrderBy<EventDebugData, string>((Func<EventDebugData, string>) (x => x.EventID)).ToList<EventDebugData>();
        break;
      case "Date":
        list = list.OrderBy<EventDebugData, DateTime>((Func<EventDebugData, DateTime>) (x => x.StartDate)).ToList<EventDebugData>();
        break;
    }
    for (int index = 0; index < list.Count; ++index)
    {
      GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.textRow, this.textRowParent);
      string str = DebugEventSystem.EventHistory[index].StartDate.ToString("dd MMMM yy");
      gameObject.GetComponentInChildren<TMP_Text>().text = $"<color=#00C59A>PlayerId:</color> {list[index].PlayerId} | <color=#00C59A>EventType:</color> {list[index].EventID} | <color=#00C59A>GameDate:</color> {str}";
      if (index % 2 == 0)
        gameObject.GetComponent<Image>().color = new Color(0.0f, 0.0f, 0.0f, 0.0f);
      gameObject.SetActive(true);
    }
  }
}
