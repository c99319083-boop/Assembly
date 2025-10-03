// Decompiled with JetBrains decompiler
// Type: SMSeries.Publishing.GiveawayEvents.GiveawayResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json;

#nullable disable
namespace SMSeries.Publishing.GiveawayEvents;

public class GiveawayResponse
{
  [JsonProperty("Day")]
  public int Day;
  [JsonProperty("CashTokens")]
  public int CashTokens;
  [JsonProperty("Boosts")]
  public int Boosts;
  [JsonProperty("Credits")]
  public int Gold;
  [JsonProperty("Badge")]
  public string Badge;
  [JsonProperty("Kit")]
  public string Kit;
  [JsonProperty("ManagerItem")]
  public string ManagerItem;
}
