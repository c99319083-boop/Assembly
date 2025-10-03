// Decompiled with JetBrains decompiler
// Type: PromoAdDatum
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json;
using System;

#nullable disable
public class PromoAdDatum
{
  [JsonProperty("PromoID")]
  public long PromoId { get; set; }

  [JsonProperty("GameName")]
  public string GameName { get; set; } = "";

  [JsonProperty("TitleTextID")]
  public string TitleTextId { get; set; } = "";

  [JsonProperty("BodyTextID")]
  public string BodyTextId { get; set; } = "";

  [JsonProperty("DisclaimerTextID")]
  public string DisclaimerTextId { get; set; } = "";

  [JsonProperty("LogoImage")]
  public string LogoImage { get; set; } = "";

  [JsonProperty("BackgroundImage")]
  public string BackgroundImage { get; set; } = "";

  [JsonProperty("StoreButtonImage")]
  public string StoreButtonImage { get; set; } = "";

  [JsonProperty("UseLangImages")]
  [JsonConverter(typeof (FluffyParseStringConverter))]
  public bool UseLangImages { get; set; }

  [JsonProperty("LinkURL")]
  public Uri LinkUrl { get; set; }

  [JsonProperty("UsageWeight")]
  public long UsageWeight { get; set; }

  [JsonProperty("Limit")]
  public long Limit { get; set; }

  [JsonProperty("VIPEnabled")]
  [JsonConverter(typeof (FluffyParseStringConverter))]
  public bool VipEnabled { get; set; }

  [JsonProperty("TitleText")]
  public string TitleText { get; set; } = "";

  [JsonProperty("BodyText")]
  public string BodyText { get; set; } = "";

  [JsonProperty("DisclaimerText")]
  public string DisclaimerText { get; set; } = "";
}
