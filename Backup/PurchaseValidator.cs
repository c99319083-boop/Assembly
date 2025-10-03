// Decompiled with JetBrains decompiler
// Type: PurchaseValidator
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class PurchaseValidator
{
  public static void ValidateNonConsumableReceipts()
  {
  }

  private static void LogErrorForMissingSpecialEdition(string productID)
  {
    int productType = (int) ShopProducts.GetProductType(productID);
    if (productType == 8 && !CustomerDataController.Instance.CustomerDataHolder.Userdata.SpecialEditionStatus.IsEnhancedEditionUser)
    {
      CrashReportLogging.Log($"User has a receipt for {productID} but IsEnhancedEditionUser flag is FALSE");
      UnityEngine.Debug.LogError((object) "Missing Enhanced Edition Purchase");
    }
    if (productType != 7 || CustomerDataController.Instance.CustomerDataHolder.Userdata.SpecialEditionStatus.IsUltimateEditionUser)
      return;
    CrashReportLogging.Log($"User has a receipt for {productID} but IsUltimateEditionUser flag is FALSE");
    UnityEngine.Debug.LogError((object) "Missing Ultimate Edition Purchase");
  }
}
