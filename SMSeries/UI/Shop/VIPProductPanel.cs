// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Shop.VIPProductPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.Shop;

public class VIPProductPanel : ProductPanel
{
  [SerializeField]
  private TMP_Text title;
  [SerializeField]
  private TMP_Text purchaseButtonText;
  [SerializeField]
  private Button purchaseButton;
  [Header("Contents UI")]
  [SerializeField]
  private TMP_Text contentsSaveSlots;
  [SerializeField]
  private TMP_Text contentsGold;
  [SerializeField]
  private TMP_Text contentsAdFree;
  [SerializeField]
  private TMP_Text contentsBoosts;
  private SmUltimateEdition product;

  private bool OnSale => ShopProducts.IsUltimateEditionProductOnSale();

  protected override void Awake()
  {
    base.Awake();
    if (!((Object) this.purchaseButton != (Object) null))
      return;
    this.purchaseButton.onClick.AddListener(new UnityAction(this.OnClickPurchaseButton));
  }

  public void PopulateProduct()
  {
    this.PopulateProduct(new FirebaseProduct()
    {
      ProductID = SmUltimateEdition.ActiveEditionId
    });
  }

  public override void PopulateProduct(FirebaseProduct firebaseProduct)
  {
    string productID = FirebaseProduct.ValidateProductId(firebaseProduct.ProductID);
    string saleProductID;
    if (ShopProducts.TryGetCorrespondingSaleProductID(productID, out saleProductID) && this.OnSale)
    {
      productID = saleProductID;
      this.EnableSaleBackground();
    }
    this.product = ShopProducts.InGameItems.GetUltimateEditionItem(productID);
    this.PopulateContents();
    this.title.SetText(Translation.SingularReplace("iap-ultimate-edition", "SM26"));
    this.purchaseButtonText.SetText(ShopController.Instance.GetPriceText(this.product.ProductID));
    this.contentsAdFree.transform.parent.gameObject.SetActive(false);
  }

  private void PopulateContents()
  {
    this.contentsAdFree.SetText(Translation.GetText(RemoteConfig.GetValue(RemoteKeys.AdFreeDescriptionString, "ad-free")));
    this.contentsSaveSlots.SetText(Translation.SingularReplace("iap-name-save-slots", this.product.SaveSlots.ToString()));
    this.contentsGold.SetText(Translation.SingularReplace("iap-desc-credits", string.Format("{0:#,###0}", (object) this.product.Gold)));
    if (!((Object) this.contentsBoosts != (Object) null))
      return;
    this.contentsBoosts.SetText(Translation.SingularReplace("iap-desc-boosts", this.product.Boosts.ToString()));
  }

  private void OnClickPurchaseButton()
  {
    ShopHelpers.PurchaseInAppProduct(this.product.ProductID, this.gameObject);
  }

  protected override void OnClickProduct() => ModalController.Instance().ShowUEInfoModal();
}
