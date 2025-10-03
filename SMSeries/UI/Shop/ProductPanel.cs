// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Shop.ProductPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.Shop;

public abstract class ProductPanel : MonoBehaviour
{
  public const string EnhancedEdition = "EnhancedEdition";
  public const string UltimateEdition = "UltimateEdition";
  public const string SpotlightProduct = "Spotlight";
  private const string OfferwallProduct = "Offerwall";
  private const string SaleBackground = "Special";
  [SerializeField]
  private Image productImage;
  [Header("Sale")]
  [SerializeField]
  private Image panelBackground;

  protected virtual void Awake()
  {
    Button component;
    if (!this.TryGetComponent<Button>(out component))
      return;
    component.onClick.AddListener(new UnityAction(this.OnClickProduct));
  }

  public static ProductPanel CreateProductPanel(
    ShopProducts.ProductType productType,
    Transform parent)
  {
    return Object.Instantiate<GameObject>(UnityEngine.Resources.Load<GameObject>("Shop/" + ProductPanel.GetPrimaryProductTemplate(productType)), parent).GetComponent<ProductPanel>();
  }

  public static ProductPanel CreateProductPanel(string productID, Transform parent, bool isDynamic = false)
  {
    productID = FirebaseProduct.ValidateProductId(productID);
    CrashReportLogging.Log("Creating Product Panel for " + productID);
    ShopProducts.ProductType productType = ShopProducts.GetProductType(productID);
    GameObject original = UnityEngine.Resources.Load<GameObject>("Shop/" + (productType == ShopProducts.ProductType.None ? ProductPanel.GetBespokeProductTemplate(productID) : ProductPanel.GetPrimaryProductTemplate(productType, isDynamic)));
    return (Object) original == (Object) null ? (ProductPanel) null : Object.Instantiate<GameObject>(original, parent).GetComponent<ProductPanel>();
  }

  private static string GetPrimaryProductTemplate(
    ShopProducts.ProductType productType,
    bool isDynamic = false)
  {
    string primaryProductTemplate;
    switch (productType)
    {
      case ShopProducts.ProductType.Gold:
        primaryProductTemplate = "GoldTemplate";
        break;
      case ShopProducts.ProductType.Cash:
        primaryProductTemplate = "CashTemplate";
        break;
      case ShopProducts.ProductType.CashToken:
        primaryProductTemplate = "CashTokenTemplate";
        break;
      case ShopProducts.ProductType.Boosts:
        primaryProductTemplate = "BoostTemplate";
        break;
      case ShopProducts.ProductType.Saves:
        primaryProductTemplate = isDynamic ? "DynamicSaveTemplate" : "SaveTemplate";
        break;
      case ShopProducts.ProductType.Bundle:
        primaryProductTemplate = isDynamic ? "DynamicBundleTemplate" : "BundleTemplate";
        break;
      case ShopProducts.ProductType.UltimateEdition:
        primaryProductTemplate = isDynamic ? "DynamicUltimatePackTemplate" : "UltimatePackTemplate";
        break;
      case ShopProducts.ProductType.EnhancedEdition:
        primaryProductTemplate = "AdFreeTemplate";
        break;
      default:
        primaryProductTemplate = "";
        break;
    }
    return primaryProductTemplate;
  }

  private static string GetBespokeProductTemplate(string productID)
  {
    string bespokeProductTemplate;
    switch (productID)
    {
      case "Spotlight":
        bespokeProductTemplate = "SpotlightTemplate";
        break;
      case "Offerwall":
        bespokeProductTemplate = "GoldTemplate";
        break;
      default:
        bespokeProductTemplate = "";
        break;
    }
    return bespokeProductTemplate;
  }

  public abstract void PopulateProduct(FirebaseProduct product);

  protected void PopulateProductImage(string productId)
  {
    if (string.IsNullOrEmpty(productId))
      return;
    Sprite sprite = UnityEngine.Resources.Load<Sprite>("ShopImages/" + productId);
    if (!((Object) sprite != (Object) null))
      return;
    this.productImage.sprite = sprite;
  }

  protected void PopulateBackgroundImage(string backgroundImage)
  {
    if (string.IsNullOrEmpty(backgroundImage))
      return;
    ProductBackground productBackground = ShopController.Instance.productBackgrounds.GetProductBackground(backgroundImage);
    if (productBackground == null)
      return;
    this.transform.GetComponent<Image>().sprite = productBackground.backgroundSprite;
  }

  protected void EnableSaleBackground()
  {
    ProductBackground productBackground = ShopController.Instance.productBackgrounds.GetProductBackground("Special");
    if (productBackground == null)
      return;
    this.panelBackground.sprite = productBackground.backgroundSprite;
  }

  protected void PopulateInfoBanner(string bannerInfo)
  {
    Transform transform = this.transform.Find("PromoInfo/InfoBanner");
    bool flag = !string.IsNullOrEmpty(bannerInfo);
    transform.gameObject.SetActive(flag);
    if (!flag)
      return;
    transform.Find("Text").GetComponent<TMP_Text>().SetText(Translation.GetText(bannerInfo));
  }

  protected void PopulateExtraAmount(string extraAmount)
  {
    Transform transform = this.transform.Find("PromoInfo/ValueBanner");
    bool flag = !string.IsNullOrEmpty(extraAmount);
    transform.gameObject.SetActive(flag);
    if (!flag)
      return;
    transform.Find("Text").GetComponent<TMP_Text>().SetText($"{extraAmount} {Translation.GetText("extra")}");
  }

  protected abstract void OnClickProduct();
}
