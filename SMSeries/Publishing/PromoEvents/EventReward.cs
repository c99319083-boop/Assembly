// Decompiled with JetBrains decompiler
// Type: SMSeries.Publishing.PromoEvents.EventReward
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json;

#nullable disable
namespace SMSeries.Publishing.PromoEvents;

public class EventReward
{
  [JsonProperty("Gold")]
  public long Gold { get; set; }

  [JsonProperty("Boosts")]
  public long Boosts { get; set; }
}
