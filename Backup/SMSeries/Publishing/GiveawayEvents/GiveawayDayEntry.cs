// Decompiled with JetBrains decompiler
// Type: SMSeries.Publishing.GiveawayEvents.GiveawayDayEntry
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json;
using System.Collections.Generic;

#nullable disable
namespace SMSeries.Publishing.GiveawayEvents;

public class GiveawayDayEntry
{
  [JsonProperty("Day")]
  public int Day { get; set; }

  [JsonProperty("Rewards")]
  public List<Reward> Rewards { get; set; }
}
