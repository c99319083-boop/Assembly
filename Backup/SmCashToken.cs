// Decompiled with JetBrains decompiler
// Type: SmCashToken
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json;

#nullable disable
public class SmCashToken : SmProduct
{
  public const long BaseCashValue = 5000000;

  [JsonProperty("CashTokens")]
  public long CashTokens { get; set; }

  [JsonProperty("CreditPrice")]
  public long Cost { get; set; }

  public static float GetCashValue(long tokens) => App.instance.GetCashAmount(5000000L * tokens);
}
