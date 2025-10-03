// Decompiled with JetBrains decompiler
// Type: SmBalanceBoost
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json;

#nullable disable
public class SmBalanceBoost : SmProduct
{
  [JsonProperty("Multiplier")]
  public long Multiplier { get; set; }

  [JsonProperty("PurchaseTotal")]
  public double Cost { get; set; }

  public string ProductTitle
  {
    get
    {
      string productTitle;
      switch (this.ProductID)
      {
        case "sm25_newgamecash_1":
          productTitle = Translation.GetText("start-budget-enhanced");
          break;
        case "sm25_newgamecash_2":
          productTitle = Translation.GetText("start-budget-legend");
          break;
        default:
          productTitle = "";
          break;
      }
      return productTitle;
    }
  }
}
