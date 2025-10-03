// Decompiled with JetBrains decompiler
// Type: SMSeries.Publishing.FreeGiftEvents.FreeGiftEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json;
using System;
using System.Collections.Generic;

#nullable disable
namespace SMSeries.Publishing.FreeGiftEvents;

public class FreeGiftEvent
{
  private const string NoActiveEventId = "None";
  private static FreeGiftEvent currentEvent;
  private static string activeEventId;

  public static Dictionary<string, FreeGiftEvent> Config
  {
    get => CustomerDataController.Instance.CustomerDataHolder.Metadata.FreeGiftEvents;
  }

  public static FreeGiftEvent CurrentEvent
  {
    get
    {
      if (string.IsNullOrEmpty(FreeGiftEvent.activeEventId))
        FreeGiftEvent.SetActiveEventValues();
      return FreeGiftEvent.currentEvent;
    }
  }

  public static string ActiveEventId
  {
    get
    {
      if (string.IsNullOrEmpty(FreeGiftEvent.activeEventId))
        FreeGiftEvent.SetActiveEventValues();
      return FreeGiftEvent.activeEventId;
    }
  }

  public static void SetActiveEventValues()
  {
    foreach (KeyValuePair<string, FreeGiftEvent> keyValuePair in FreeGiftEvent.Config)
    {
      FreeGiftEvent freeGiftEvent = keyValuePair.Value;
      if (freeGiftEvent.IsEventActive)
      {
        FreeGiftEvent.activeEventId = keyValuePair.Key;
        FreeGiftEvent.currentEvent = freeGiftEvent;
        return;
      }
    }
    FreeGiftEvent.activeEventId = "None";
  }

  public bool IsEventActive
  {
    get => DateTime.UtcNow >= this.StartDateTime && DateTime.UtcNow < this.EndDateTime;
  }

  [JsonProperty("Title")]
  public string Title { get; set; }

  [JsonProperty("StartDate")]
  public long StartDate { get; set; }

  public DateTime StartDateTime => Constants.UnixEpochTime.AddMilliseconds((double) this.StartDate);

  [JsonProperty("EndDate")]
  public long EndDate { get; set; }

  public DateTime EndDateTime => Constants.UnixEpochTime.AddMilliseconds((double) this.EndDate);

  [JsonProperty("Rewards")]
  public List<Reward> Rewards { get; set; }

  [JsonProperty("Theme")]
  public string Theme { get; set; }

  public EventTheme EventTheme
  {
    get
    {
      EventTheme result;
      return Enum.TryParse<EventTheme>(this.Theme, true, out result) ? result : EventTheme.Generic;
    }
  }
}
