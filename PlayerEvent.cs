// Decompiled with JetBrains decompiler
// Type: PlayerEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public abstract class PlayerEvent : RandomGameEvent
{
  protected virtual string EventStringIdentifier { get; }

  public virtual bool IsConcernEvent { get; }

  internal PlayerData Player { get; set; }

  public int PlayerID
  {
    get => this.Int1;
    set => this.Int1 = value;
  }

  public Dictionary<string, string> EventStringReplacements => this.GetReplacements();

  public virtual PlayerData AssignPlayer(Func<List<PlayerData>> getValidPlayers, int playerId = -1)
  {
    if (playerId == -1)
    {
      List<PlayerData> validList = getValidPlayers();
      if (validList.Count > 0)
        this.Player = this.GetRandomPlayer(validList);
    }
    else
      this.Player = Game.CurrentUserClubData.squad.GetPlayerById(playerId);
    if (this.Player == null)
    {
      this.ConcludeEvent();
      return (PlayerData) null;
    }
    this.PlayerID = this.Player.Id;
    return this.Player;
  }

  public PlayerData AssignPlayer(int playerId)
  {
    this.Player = Game.CurrentUserClubData.squad.GetPlayerById(playerId);
    if (this.Player != null)
      return this.Player;
    this.ConcludeEvent();
    return (PlayerData) null;
  }

  public PlayerData AssignPlayer(int playerId, PlayerData playerData)
  {
    playerData = Game.CurrentUserClubData.squad.GetPlayerById(playerId);
    if (playerData != null)
      return playerData;
    this.ConcludeEvent();
    return (PlayerData) null;
  }

  public PlayerData GetRandomPlayer(List<PlayerData> validList)
  {
    return validList.RandomElement<PlayerData>();
  }

  protected virtual List<PlayerData> SetTriggerConditions()
  {
    throw new NotImplementedException("GetValidPlayers should be implemented in classes derived from PlayerEvent");
  }

  public static bool AlreadyHasThisEvent(EventTypes eventType, int playerID)
  {
    for (int index = 0; index < Game.instance.eventSystemController.PooledEvents.Count; ++index)
    {
      if (Game.instance.eventSystemController.PooledEvents[index] is PlayerEvent pooledEvent && (EventTypes) pooledEvent.EventID == eventType && pooledEvent.PlayerID == playerID)
        return true;
    }
    return false;
  }

  public bool HasHadEventRecently(EventTypes eventType, int playerId)
  {
    PlayerData playerById = Game.CurrentUserClubData.squad.GetPlayerById(playerId);
    if (playerById != null)
    {
      foreach (EventTypes pastEvent in (Queue<int>) playerById.ConcernsManagedClub.PlayerMemory.PastEvents)
      {
        if (pastEvent == eventType)
          return true;
      }
    }
    return false;
  }

  public bool HasHadEventRecently(List<EventTypes> eventTypes, int playerId)
  {
    PlayerData playerById = Game.CurrentUserClubData.squad.GetPlayerById(playerId);
    if (playerById != null)
    {
      foreach (EventTypes eventType in eventTypes)
      {
        foreach (EventTypes pastEvent in (Queue<int>) playerById.ConcernsManagedClub.PlayerMemory.PastEvents)
        {
          if (pastEvent == eventType)
            return true;
        }
      }
    }
    return false;
  }

  public override void CommenceEvent()
  {
    base.CommenceEvent();
    if (this.Player == null)
      return;
    this.Player.ConcernsManagedClub.PlayerMemory.PastEvents.Enqueue(this.EventID);
    if (this.IsConcernEvent || this.Player.StatusInfo == null)
      return;
    this.Player.StatusInfo.LastEventDate = Game.instance.CurrentDate;
  }

  protected override void RestoreBaseValues(RandomGameEvent randomGameEvent)
  {
    this.PlayerID = randomGameEvent.Int1;
    this.Player = this.AssignPlayer(this.PlayerID);
    base.RestoreBaseValues(randomGameEvent);
  }

  public void AddMoraleModifier(EventMoraleModifier moraleModifier, bool displayMoraleChange = true)
  {
    this.Player.ConcernsManagedClub.AddMoraleModifier(moraleModifier);
    if (!displayMoraleChange)
      return;
    this.DisplayMoraleChange(moraleModifier.MoraleModifier);
  }

  public void AlterMorale(int modifyAmount, DateTime expiryDate, bool displayMoraleChange = true)
  {
    this.AddMoraleModifier(new EventMoraleModifier(EventMoraleModifier.MoraleModifierID.None, "", modifyAmount, expiryDate), displayMoraleChange);
  }

  public static void AlterMorale(PlayerData player, int modifyAmount, DateTime expiryDate)
  {
    EventMoraleModifier moraleModifier = new EventMoraleModifier(EventMoraleModifier.MoraleModifierID.None, "", modifyAmount, expiryDate);
    player.ConcernsManagedClub.AddMoraleModifier(moraleModifier);
  }

  private void DisplayMoraleChange(int moraleModifier)
  {
    string key = moraleModifier <= 0 ? (moraleModifier <= -4 ? "msg-event-moraledecrease-big" : "msg-event-moraledecrease-normal") : (moraleModifier >= 4 ? "msg-event-moraleincrease-big" : "msg-event-moraleincrease-normal");
    if (this.EventMessage == null)
      return;
    InboxScreen.AppendMessage(this.EventMessage, Translation.TemplateReplace(Translation.GetText(key), this.EventStringReplacements));
    InboxScreen.DrawSinglePlayer(this.Player.Id, this.EventMessage);
  }

  public void RemoveMoraleModifier(EventMoraleModifier.MoraleModifierID modifierID)
  {
    this.Player.ConcernsManagedClub.RemoveMoraleModifier(modifierID);
  }

  public void IncrementRefusalCount(int amount)
  {
    this.Player.ConcernsManagedClub.PlayerMemory.RefusalCount += amount;
  }

  protected void IncrementBrokenPromiseCount(int amount)
  {
    this.Player.ConcernsManagedClub.PlayerMemory.BrokenPromiseCount += amount;
  }

  public void AddPlayerInboxResponse(PlayerResponse playerResponse, string userResponse = null)
  {
    DateTime dateTime = Game.instance.CurrentDate;
    DateTime date1 = dateTime.Date;
    dateTime = this.LastUpdated;
    DateTime date2 = dateTime.Date;
    if (date1 != date2)
      InboxScreen.AppendMessage(this.EventMessage, TimeDateHelpers.FormatShortDateForVersion(Game.instance.CurrentDate), true);
    InboxScreen.UpdateMessage(this.EventMessage, this.EventStringIdentifier == null || playerResponse == PlayerResponse.DecisionChanged ? this.GetGenericEmotionResponse(playerResponse) : this.AddEventSpecificEmotionResponseText(playerResponse), userResponse, true);
  }

  private string GetGenericEmotionResponse(PlayerResponse playerResponse)
  {
    int num = Game.instance.RandomRange(1, 10);
    switch (playerResponse)
    {
      case PlayerResponse.Happy:
        return Translation.TemplateReplace(Translation.GetText($"msg-event-happyoutcome-{num}"), this.EventStringReplacements);
      case PlayerResponse.VeryHappy:
        return Translation.TemplateReplace(Translation.GetText($"msg-event-veryhappyoutcome-{num}"), this.EventStringReplacements);
      case PlayerResponse.Unhappy:
        return Translation.TemplateReplace(Translation.GetText($"msg-event-unhappyoutcome-{num}"), this.EventStringReplacements);
      case PlayerResponse.VeryUnhappy:
        return Translation.TemplateReplace(Translation.GetText($"msg-event-veryunhappyoutcome-{num}"), this.EventStringReplacements);
      case PlayerResponse.Neutral:
        return Translation.TemplateReplace(Translation.GetText($"msg-event-neutraloutcome-{num}"), this.EventStringReplacements);
      case PlayerResponse.Ignored:
        return Translation.TemplateReplace(Translation.GetText($"msg-event-ignoredoutcome-{num}"), this.EventStringReplacements);
      case PlayerResponse.KeptPromise:
        return Translation.TemplateReplace(Translation.GetText($"msg-event-keptpromise-{num}"), this.EventStringReplacements);
      case PlayerResponse.BrokePromise:
        return Translation.TemplateReplace(Translation.GetText($"msg-event-brokepromise-{num}"), this.EventStringReplacements);
      case PlayerResponse.DecisionChanged:
        return Translation.TemplateReplace(Translation.GetText($"msg-event-decisionchanged-{Game.instance.RandomRange(1, 3)}"), this.EventStringReplacements);
      default:
        return string.Empty;
    }
  }

  public void AddPlayerInboxResponse(string playerMessage, string userResponse = null)
  {
    InboxScreen.UpdateMessage(this.EventMessage, playerMessage, userResponse);
  }

  public void AddAutomatedResponse()
  {
    string playerResponse = Translation.TemplateReplace(Translation.GetText($"msg-event-ignoredoutcome-{Game.instance.RandomRange(1, 10)}"), this.EventStringReplacements);
    DateTime dateTime = Game.instance.CurrentDate;
    DateTime date1 = dateTime.Date;
    dateTime = this.LastUpdated;
    DateTime date2 = dateTime.Date;
    if (date1 != date2)
      InboxScreen.AppendMessage(this.EventMessage, TimeDateHelpers.FormatShortDateForVersion(Game.instance.CurrentDate), true);
    if (this.EventMessage == null)
      return;
    InboxScreen.UpdateMessage(this.EventMessage, playerResponse, string.Empty, true);
  }

  public string AddEventSpecificEmotionResponseText(PlayerResponse emotion, bool isConcernEvent = false)
  {
    string str1 = (string) null;
    string str2 = (string) null;
    string str3 = isConcernEvent ? "concern" : "event";
    switch (emotion)
    {
      case PlayerResponse.Happy:
        str1 = "pos";
        break;
      case PlayerResponse.VeryHappy:
        str1 = "pos";
        break;
      case PlayerResponse.Unhappy:
        str1 = "neg";
        break;
      case PlayerResponse.VeryUnhappy:
        str1 = "neg";
        break;
      case PlayerResponse.Neutral:
        str1 = "neut";
        break;
    }
    if (!string.IsNullOrEmpty(str1))
    {
      int num = Game.instance.RandomRange(1, 3);
      try
      {
        str2 = Translation.TemplateReplace(Translation.GetText($"msg-{str3}-{this.EventStringIdentifier}-{str1}-{num}"), this.EventStringReplacements);
      }
      catch (Exception ex)
      {
        return this.GetGenericEmotionResponse(emotion);
      }
    }
    return str2 == null || str2.Contains("###") ? this.GetGenericEmotionResponse(emotion) : str2;
  }

  public Dictionary<string, string> GetReplacements()
  {
    return new Dictionary<string, string>()
    {
      {
        "Player Name",
        this.Player.GetSurname()
      },
      {
        "Player First Name",
        this.Player.Name
      },
      {
        "Club Name",
        this.Player.IsFreeAgent ? Translation.GetText("free-agent") : this.Player.ClubData.Name
      }
    };
  }

  public override void DebugMessage()
  {
    DebugSM.LogError($"EVENT: {this.EventName} | PLAYER: {this.Player.FullName} {this.Player.Id} | CURRENT NODE: {this.CurrentNodeID} | START DATE: {this.EventStartDate}");
  }
}
