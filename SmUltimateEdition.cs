// Decompiled with JetBrains decompiler
// Type: SmUltimateEdition
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json;

#nullable disable
public class SmUltimateEdition : SmProduct
{
  public static string ActiveEditionId
  {
    get
    {
      string str;
      switch (VersionControl.CurrentGameVersion)
      {
        case VersionControl.GameVersion.SM25:
          str = "sm25_ultimate_edition";
          break;
        case VersionControl.GameVersion.SM26:
          str = "sm26_ultimate_edition";
          break;
        default:
          str = (string) null;
          break;
      }
      string activeEditionId = str;
      if (!string.IsNullOrEmpty(activeEditionId))
        return activeEditionId;
      CrashReportLogging.Log($"No valid active Ultimate Edition Product Id found for {VersionControl.BuildVersion}");
      return activeEditionId;
    }
  }

  public static string ActiveEditionOfferId
  {
    get
    {
      string str;
      switch (VersionControl.CurrentGameVersion)
      {
        case VersionControl.GameVersion.SM25:
          str = "sm25_ultimate_edition_offer";
          break;
        case VersionControl.GameVersion.SM26:
          str = "sm26_ultimate_edition_offer";
          break;
        default:
          str = (string) null;
          break;
      }
      string activeEditionOfferId = str;
      if (!string.IsNullOrEmpty(activeEditionOfferId))
        return activeEditionOfferId;
      CrashReportLogging.Log($"No valid active Ultimate Edition Product Offer Id found for {VersionControl.BuildVersion}");
      return activeEditionOfferId;
    }
  }

  public static string ActiveEditionId_A
  {
    get
    {
      string str;
      switch (VersionControl.CurrentGameVersion)
      {
        case VersionControl.GameVersion.SM25:
          str = "sm25_ultimate_edition_a";
          break;
        case VersionControl.GameVersion.SM26:
          str = "sm26_ultimate_edition_a";
          break;
        default:
          str = (string) null;
          break;
      }
      string activeEditionIdA = str;
      if (!string.IsNullOrEmpty(activeEditionIdA))
        return activeEditionIdA;
      CrashReportLogging.Log($"No valid active Ultimate Edition _A Product Id found for {VersionControl.BuildVersion}");
      return activeEditionIdA;
    }
  }

  public static string ActiveEditionOfferId_A
  {
    get
    {
      string str;
      switch (VersionControl.CurrentGameVersion)
      {
        case VersionControl.GameVersion.SM25:
          str = "sm25_ultimate_edition_offer_a";
          break;
        case VersionControl.GameVersion.SM26:
          str = "sm26_ultimate_edition_offer_a";
          break;
        default:
          str = (string) null;
          break;
      }
      string activeEditionOfferIdA = str;
      if (!string.IsNullOrEmpty(activeEditionOfferIdA))
        return activeEditionOfferIdA;
      CrashReportLogging.Log($"No valid active Ultimate Edition _A Product Offer Id found for {VersionControl.BuildVersion}");
      return activeEditionOfferIdA;
    }
  }

  [JsonProperty("Credits")]
  public long Gold { get; set; }

  [JsonProperty("Boosts")]
  public long Boosts { get; set; }

  [JsonProperty("SaveSlots")]
  public long SaveSlots { get; set; }

  [JsonProperty("VIP")]
  public bool Vip { get; set; }

  [JsonProperty("PurchaseTotal")]
  public double PurchaseTotal { get; set; }
}
