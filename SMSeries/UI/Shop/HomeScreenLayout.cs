// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Shop.HomeScreenLayout
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.Shop;

public class HomeScreenLayout : MonoBehaviour, IShopScreenLayout
{
  [SerializeField]
  private List<Transform> slots = new List<Transform>();

  public void PopulateProducts()
  {
    HomeScreenConfig instance = HomeScreenConfig.Instance;
    if (instance == null)
      return;
    HomeScreenConfig homeScreenConfig = this.ValidateConfig(instance);
    for (int index1 = 0; index1 < homeScreenConfig.Slots.Length; ++index1)
    {
      HomeSlotConfig slot1 = homeScreenConfig.Slots[index1];
      if (index1 < this.slots.Count)
      {
        Transform slot2 = this.slots[index1];
        Transform parent = slot2;
        CarouselController component;
        if (slot2.TryGetComponent<CarouselController>(out component))
          parent = slot2.transform.Find("UnitContainer/Units");
        for (int index2 = 0; index2 < slot1.Items.Length; ++index2)
          this.PopulateProduct(slot1.Items[index2], parent);
        if ((Object) component != (Object) null)
          component.Populate(slot1.DisplayInterval);
      }
    }
  }

  private HomeScreenConfig ValidateConfig(HomeScreenConfig screenConfig)
  {
    string vertexOffer = CustomerDataController.Instance.VertexOffer;
    bool flag1 = false;
    bool flag2 = false;
    bool flag3 = string.IsNullOrEmpty(vertexOffer);
    int index1 = -1;
    for (int index2 = 0; index2 < screenConfig.Slots.Length; ++index2)
    {
      HomeSlotConfig slot = screenConfig.Slots[index2];
      for (int index3 = 0; index3 < slot.Items.Length; ++index3)
      {
        string productId = slot.Items[index3].ProductID;
        if (productId == "Vertex")
        {
          flag1 = true;
          index1 = index2;
        }
        else if (productId == vertexOffer)
        {
          flag2 = true;
          break;
        }
      }
    }
    if (flag1 && flag2 | flag3)
      screenConfig.Slots[index1] = HomeSlotConfig.GetReplacementSlot();
    return screenConfig;
  }

  private void PopulateProduct(FirebaseProduct firebaseProduct, Transform parent)
  {
    if (firebaseProduct.ProductID == "Vertex")
    {
      string vertexOffer = CustomerDataController.Instance.VertexOffer;
      firebaseProduct.ProductID = vertexOffer;
      firebaseProduct.Image = vertexOffer;
    }
    ProductPanel productPanel = ProductPanel.CreateProductPanel(firebaseProduct.ProductID, parent, true);
    productPanel.PopulateProduct(firebaseProduct);
    Animation component;
    if (!productPanel.TryGetComponent<Animation>(out component))
      return;
    component.playAutomatically = true;
    component.Play();
  }
}
