// Decompiled with JetBrains decompiler
// Type: UserManagerProfileContainer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json;
using System.Collections.Generic;

#nullable disable
public class UserManagerProfileContainer
{
  [JsonProperty("RewardVideoFreePackDate")]
  public long RewardVideoFreePackDate { get; set; }

  [JsonProperty("ReviewFlag")]
  [JsonConverter(typeof (FluffyParseStringConverter))]
  public bool ReviewFlag { get; set; }

  [JsonProperty("RewardAdsWatched")]
  public int RewardAdsWatched { get; set; }

  [JsonProperty("IsPreRegUser")]
  public bool IsPreRegUser { get; set; }

  [JsonProperty("LastRewardAdWatchedTime")]
  public long LastRewardAdWatchedTime { get; set; }

  [JsonProperty("SpecialOfferExpiryTime")]
  public long SpecialOfferExpiryTime { get; set; }

  [JsonProperty("SpecialOfferEndTime")]
  public long SpecialOfferEndTime { get; set; }

  [JsonProperty("SpecialOfferType")]
  public string SpecialOfferType { get; set; }

  [JsonProperty("AdvertisingID")]
  public string AdvertisingID { get; set; } = "0";

  [JsonProperty("NewsFeedLastViewed")]
  public long NewsFeedLastViewed { get; set; }

  [JsonProperty("ManagerName")]
  public string ManagerUserName { get; set; } = "";

  [JsonProperty("ManagerBadge")]
  public ManagerBadge CurManagerBadge { get; set; }

  [JsonProperty("BaseManagerType")]
  public ManagerType BaseManagerType { get; set; }

  [JsonProperty("ManagerXP")]
  public int ManagerXP { get; set; }

  [JsonProperty("BronzeTrophies")]
  public int BronzeTrophies { get; set; }

  [JsonProperty("SilverTrophies")]
  public int SilverTrophies { get; set; }

  [JsonProperty("GoldTrophies")]
  public int GoldTrophies { get; set; }

  [JsonProperty("CareerHistory")]
  public Dictionary<string, CareerEntryList> CareerHistory { get; set; } = new Dictionary<string, CareerEntryList>();

  [JsonProperty("TrophiesEarned")]
  public Dictionary<short, TrophyList> TrophiesEarned { get; set; } = new Dictionary<short, TrophyList>();

  [JsonProperty("HasAcceptedTargetedAds")]
  [JsonConverter(typeof (FluffyParseStringConverter))]
  public bool HasAcceptedTargetedAds { get; set; }

  [JsonProperty("IsOver18")]
  [JsonConverter(typeof (FluffyParseStringConverter))]
  public bool IsOver18 { get; set; }

  [JsonProperty("DataPackHolder")]
  public DataPackContainer DataPackHolder { get; set; } = new DataPackContainer();

  [JsonProperty("CustomerDeviceData")]
  public CustomerDeviceData CustomerDeviceData { get; set; } = new CustomerDeviceData();
}
