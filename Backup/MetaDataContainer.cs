// Decompiled with JetBrains decompiler
// Type: MetaDataContainer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json;
using SMSeries.Publishing.FreeGiftEvents;
using SMSeries.Publishing.GiveawayEvents;
using System.Collections.Generic;

#nullable disable
public class MetaDataContainer
{
  [JsonProperty("InGameItems")]
  public InGameItemsContainer InGameItems { get; set; }

  [JsonProperty("DailyLoginRewards")]
  public Dictionary<string, DailyLoginRewardsContents> DailyLoginRewardsDict { get; set; }

  [JsonProperty("GiveawayRewards")]
  public Dictionary<string, GiveawayEvent> GiveawayEvents { get; set; }

  [JsonProperty("FreeGifts")]
  public Dictionary<string, FreeGiftEvent> FreeGiftEvents { get; set; }

  [JsonProperty("Version")]
  public VersionContainer Version { get; set; }

  [JsonProperty("ServerTime")]
  public long ServerTime { get; set; }

  [JsonProperty("Settings")]
  public SettingsContainer SettingsContainer { get; set; }

  [JsonProperty("ReleaseDayRewards")]
  public ReleaseDayRewards ReleaseDayRewards { get; set; }

  [JsonProperty("ObjectiveRewards")]
  public ObjectiveRewards ObjectiveRewards { get; set; }

  [JsonProperty("ValidUltimateEditionYears")]
  public ActiveSpecialEditionEntries ActiveSpecialEditionEntries { get; set; }
}
