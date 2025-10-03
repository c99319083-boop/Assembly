// Decompiled with JetBrains decompiler
// Type: UserDataContainer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json;
using SMSeries.Publishing.NewsFeed;
using SMSeries.Publishing.PromoEvents;
using System;
using System.Collections.Generic;

#nullable disable
public class UserDataContainer
{
  [JsonProperty("Newsfeed")]
  public List<NewsFeedDataEntry> NewsfeedEntries = new List<NewsFeedDataEntry>();

  [JsonProperty("SpecialEditionStatus")]
  public SpecialEditionStatus SpecialEditionStatus { get; set; }

  [JsonProperty("Event")]
  public PromoEvent CurrentEvent { get; set; }

  [JsonProperty("EventProgress")]
  public PromoEventProgress CurrentEventProgress { get; set; }

  [JsonProperty("StarterBundleRewarded")]
  public bool StarterBundleRewarded { get; set; }

  [JsonProperty("VertexOffer")]
  public string VertexOffer { get; set; } = "";

  [JsonProperty("SteamCurrencyCode")]
  public string SteamCurrencyCode { get; set; } = "";

  [JsonProperty("CashTokens")]
  public int CashTokens { get; set; }

  [JsonProperty("CashToAdd")]
  public long CashToAdd { get; set; }

  [JsonProperty("Kits")]
  public List<string> Kits { get; set; } = new List<string>();

  [JsonProperty("Badges")]
  public List<string> Badges { get; set; } = new List<string>();

  [JsonProperty("ManagerItems")]
  public List<string> ManagerItems { get; set; } = new List<string>();

  [JsonProperty("EnhancedEditionVersions")]
  public List<int> PurchasedEnhancedEditionProducts { get; set; } = new List<int>();

  [JsonProperty("UltimateVersions")]
  public List<int> PurchasedUltimateEditionProducts { get; set; } = new List<int>();

  [JsonProperty("LastClaim")]
  public long LastClaim { get; set; }

  [JsonProperty("LastItemRequest")]
  public long LastItemRequest { get; set; }

  [JsonProperty("DailyLoginReset")]
  [JsonConverter(typeof (FluffyParseStringConverter))]
  public bool DailyLoginReset { get; set; }

  [JsonProperty("RegisterdDailyLoginDates")]
  public List<long> RegisterdDailyLoginDates { get; set; } = new List<long>();

  [JsonProperty("ClaimedDailyLoginRewards")]
  public List<int> ClaimedDailyLoginRewards { get; set; } = new List<int>();

  [JsonProperty("FreeGiftIdsClaimed")]
  public List<string> FreeGiftIdsClaimed { get; set; } = new List<string>();

  [JsonProperty("FreePackDate")]
  public long FreePackDate { get; set; }

  [JsonProperty("Credits")]
  public int Gold { get; set; } = 100;

  [JsonProperty("ObjectivesClaimedCount")]
  public int ObjectivesClaimedCount { get; set; }

  [JsonProperty("ObjectiveLastClaimDate")]
  public long ObjectiveLastClaimDate { get; set; }

  [JsonProperty("ManagerLevel")]
  public int ManagerLevel { get; set; }

  [JsonProperty("ManagerPoints")]
  public int ManagerPoints { get; set; }

  [JsonProperty("ManagerBadge")]
  public ManagerBadge CurManagerBadge { get; set; }

  [JsonProperty("UserManagerProfile")]
  public UserManagerProfileContainer UserManagerProfile { get; set; }

  [JsonProperty("RegistrationDate")]
  public long RegistrationDate { get; set; }

  [JsonProperty("PurchasedShopItems")]
  public List<PurchasedShopItem> PurchasedShopItems { get; set; } = new List<PurchasedShopItem>();

  [JsonProperty("PurchaseTotal")]
  public double PurchaseTotal { get; set; }

  [JsonProperty("Uid")]
  public string Uid { get; set; }

  [JsonProperty("Boosts")]
  public int Boosts { get; set; } = 5;

  [JsonProperty("SaveSlots")]
  public int SaveSlots { get; set; } = 2;

  [JsonProperty("AccountDeletionRequested")]
  [JsonConverter(typeof (FluffyParseStringConverter))]
  public bool AccountDeletionRequested { get; set; }

  [JsonProperty("GDPRDataRequested")]
  [JsonConverter(typeof (FluffyParseStringConverter))]
  public bool GDPRDataRequested { get; set; }

  [JsonProperty("ReleaseRewardClaimed")]
  [JsonConverter(typeof (FluffyParseStringConverter))]
  public bool ReleaseRewardClaimed { get; set; }

  public DateTime GetRegistrationDate()
  {
    long registrationDate = CustomerDataController.Instance.CustomerDataHolder.Userdata.RegistrationDate;
    return Constants.UnixEpochTime.AddMilliseconds((double) registrationDate).Date;
  }

  [JsonProperty("GiveawayClaimDate")]
  public long GiveawayClaimDate { get; set; }

  public DateTime GiveawayClaimDateTime
  {
    get => Constants.UnixEpochTime.AddMilliseconds((double) this.GiveawayClaimDate);
  }

  [JsonProperty("GiveawayPaidClaimDate")]
  public long GiveawayPaidClaimDate { get; set; }

  [JsonProperty("GiveawayItemIndex")]
  public int GiveawayItemIndex { get; set; }
}
