// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Shop.DynamicProductPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace SMSeries.UI.Shop;

public class DynamicProductPanel : ProductPanel
{
  public override void PopulateProduct(FirebaseProduct product)
  {
    foreach (Component component1 in this.transform)
    {
      ProductPanel component2;
      if (component1.TryGetComponent<ProductPanel>(out component2))
        component2.PopulateProduct(product);
    }
  }

  protected override void OnClickProduct()
  {
  }
}
