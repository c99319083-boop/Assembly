// Decompiled with JetBrains decompiler
// Type: UEDetailModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI.Shop;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class UEDetailModal : MonoBehaviour
{
  [SerializeField]
  private VIPProductPanel productPanel;
  [SerializeField]
  private Button productButton;
  private string productId;

  private void Awake()
  {
    this.AssignProductId();
    this.productPanel.PopulateProduct();
    this.productButton.onClick.RemoveAllListeners();
    this.productButton.onClick.AddListener(new UnityAction(this.OnClickProductButton));
  }

  private void AssignProductId()
  {
    this.productId = SmUltimateEdition.ActiveEditionId;
    string saleProductID;
    if (!ShopProducts.TryGetCorrespondingSaleProductID(this.productId, out saleProductID) || !ShopProducts.IsUltimateEditionProductOnSale())
      return;
    this.productId = saleProductID;
  }

  private void OnClickProductButton()
  {
    ShopHelpers.PurchaseInAppProduct(this.productId, this.gameObject);
  }
}
