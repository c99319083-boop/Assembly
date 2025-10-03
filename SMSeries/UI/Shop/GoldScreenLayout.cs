// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Shop.GoldScreenLayout
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.Shop;

public class GoldScreenLayout : MonoBehaviour, IShopScreenLayout
{
  [SerializeField]
  private List<GoldProductPanel> productPanels = new List<GoldProductPanel>();

  public void PopulateProducts()
  {
    GoldScreenConfig instance = GoldScreenConfig.Instance;
    if (instance == null)
      return;
    for (int index = 0; index < this.productPanels.Count; ++index)
    {
      if (index < instance.Items.Length)
        this.productPanels[index].PopulateProduct(instance.Items[index]);
      else
        this.productPanels[index].gameObject.SetActive(false);
    }
  }
}
