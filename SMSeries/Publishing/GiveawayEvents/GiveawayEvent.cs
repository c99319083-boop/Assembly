// Decompiled with JetBrains decompiler
// Type: SMSeries.Publishing.GiveawayEvents.GiveawayEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json;
using System;
using System.Collections.Generic;

#nullable disable
namespace SMSeries.Publishing.GiveawayEvents;

public class GiveawayEvent
{
  public const int MinimumRewardsPerDay = 3;
  private const int RandomPoolIndexModifier = 100;
  private static GiveawayEvent currentEvent;
  private List<Reward> currentDayRewards;

  public static Dictionary<string, GiveawayEvent> Config
  {
    get => CustomerDataController.Instance.CustomerDataHolder.Metadata.GiveawayEvents;
  }

  public static GiveawayEvent CurrentEvent
  {
    get
    {
      if (GiveawayEvent.currentEvent == null)
      {
        foreach (KeyValuePair<string, GiveawayEvent> keyValuePair in GiveawayEvent.Config)
        {
          GiveawayEvent giveawayEvent = keyValuePair.Value;
          if (giveawayEvent.IsEventActive)
          {
            GiveawayEvent.ActiveEventId = keyValuePair.Key;
            GiveawayEvent.currentEvent = giveawayEvent;
            break;
          }
        }
      }
      return GiveawayEvent.currentEvent;
    }
  }

  public static string ActiveEventId { get; private set; }

  public static string[] ActiveEventIndexes { get; private set; }

  public bool IsEventActive
  {
    get => DateTime.UtcNow >= this.StartDateTime && DateTime.UtcNow < this.EndDateTime;
  }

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

  [JsonProperty("StartDate")]
  public long StartDate { get; set; }

  public DateTime StartDateTime => Constants.UnixEpochTime.AddMilliseconds((double) this.StartDate);

  [JsonProperty("EndDate")]
  public long EndDate { get; set; }

  public DateTime EndDateTime => Constants.UnixEpochTime.AddMilliseconds((double) this.EndDate);

  [JsonProperty("DayEntries")]
  public List<GiveawayDayEntry> DayEntries { get; set; }

  [JsonProperty("ShowIAP")]
  public bool ShowIAP { get; set; }

  [JsonProperty("RandomPool")]
  public List<Reward> RandomPool { get; set; }

  public int CurrentDay
  {
    get
    {
      DateTime dateTime = DateTime.Now;
      DateTime date1 = dateTime.Date;
      dateTime = this.StartDateTime;
      DateTime date2 = dateTime.Date;
      return (date1 - date2).Days + 1;
    }
  }

  private GiveawayDayEntry CurrentDayEntry
  {
    get
    {
      int currentDay = this.CurrentDay;
      for (int index = 0; index < this.DayEntries.Count; ++index)
      {
        if (this.DayEntries[index].Day == currentDay)
          return this.DayEntries[index];
      }
      return (GiveawayDayEntry) null;
    }
  }

  public List<Reward> CurrentDayRewards
  {
    get
    {
      if (this.currentDayRewards == null)
      {
        GiveawayEvent.ActiveEventIndexes = new string[3];
        this.currentDayRewards = new List<Reward>();
        this.GetDefinedRewards();
        this.GetRandomRewards();
      }
      return this.currentDayRewards;
    }
  }

  private void GetDefinedRewards()
  {
    GiveawayDayEntry currentDayEntry = this.CurrentDayEntry;
    if (currentDayEntry == null)
      return;
    for (int index = 0; index < currentDayEntry.Rewards.Count; ++index)
    {
      GiveawayEvent.ActiveEventIndexes[index] = index.ToString();
      this.currentDayRewards.Add(currentDayEntry.Rewards[index]);
    }
  }

  private void GetRandomRewards()
  {
    if (this.currentDayRewards.Count >= 3)
      return;
    for (int count = this.currentDayRewards.Count; count < 3; ++count)
    {
      int index = Game.Rand.Next(this.RandomPool.Count);
      GiveawayEvent.ActiveEventIndexes[count] = (index + 100).ToString();
      this.currentDayRewards.Add(this.RandomPool[index]);
    }
  }
}
