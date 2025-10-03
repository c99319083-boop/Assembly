// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.MainMenu.SaveLoadModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI.Shop;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.MainMenu;

public class SaveLoadModal : MonoBehaviour
{
  private const byte MinSlots = 2;
  private const byte VipEnticementSlots = 5;
  public static System.Action OnModalClosed;
  [SerializeField]
  private SaveLoadRow helperRow;
  [Header("Products")]
  [SerializeField]
  private SavesProductPanel saveProduct1;
  [SerializeField]
  private SavesProductPanel saveProduct2;
  [SerializeField]
  private VIPProductPanel vipProduct;
  [SerializeField]
  private AdFreeProductPanel adFreeProduct;
  private bool isLoadGame;
  private SaveType saveType;
  private bool isSteamPlatform;

  private void Awake()
  {
    this.isSteamPlatform = true;
    ShopController.OnPurchaseProcessed += new Action<string>(this.OnPurchaseProcessed);
  }

  private void OnDestroy()
  {
    ShopController.OnPurchaseProcessed -= new Action<string>(this.OnPurchaseProcessed);
    System.Action onModalClosed = SaveLoadModal.OnModalClosed;
    if (onModalClosed == null)
      return;
    onModalClosed();
  }

  private void OnPurchaseProcessed(string productId)
  {
    if (!ShopProducts.ProductContainsExtraSaveSlots(productId))
      return;
    this.helperRow.transform.parent.DisableAllChildren();
    this.DrawSaveSlots();
    this.PopulateProducts();
  }

  public void Populate(SaveType saveType, bool isLoadGame)
  {
    this.isLoadGame = isLoadGame;
    this.saveType = saveType;
    this.DrawSaveSlots();
    this.PopulateProducts();
    this.helperRow.gameObject.SetActive(false);
  }

  private void PopulateProducts()
  {
    bool ultimateEditionUser = CustomerDataController.Instance.IsUltimateEditionUser;
    bool enhancedEditionUser = CustomerDataController.Instance.IsEnhancedEditionUser;
    if (ultimateEditionUser)
    {
      this.saveProduct1.PopulateProduct(SavesScreenConfig.Instance.GetFirebaseProduct("sm25_saves_2"));
      this.saveProduct2.PopulateProduct(SavesScreenConfig.Instance.GetFirebaseProduct("sm25_saves_3"));
    }
    else
    {
      this.vipProduct.PopulateProduct();
      if (!this.isSteamPlatform)
        this.adFreeProduct.PopulateProduct();
    }
    this.saveProduct1.gameObject.SetActive(ultimateEditionUser);
    this.saveProduct2.gameObject.SetActive(ultimateEditionUser);
    this.vipProduct.gameObject.SetActive(!ultimateEditionUser);
    this.adFreeProduct.gameObject.SetActive(!this.isSteamPlatform && !enhancedEditionUser);
  }

  private void DrawSaveSlots()
  {
    Dictionary<int, SaveMetadata> gameSlotMetadata = Save.GetSaveGameSlotMetadata();
    int num = Mathf.Max(CustomerDataController.Instance.SaveSlots, 2);
    for (int index = 0; index < num; ++index)
    {
      if (gameSlotMetadata.ContainsKey(index))
      {
        if (this.IsSaveSlotValid(index))
          this.DrawOccupiedSlot(gameSlotMetadata[index], index);
      }
      else if (!this.isLoadGame && this.IsSaveSlotValid(index))
        this.DrawEmptySlot(index);
    }
    if (num != 2)
      return;
    this.DrawEnticementSlots();
  }

  private void DrawEnticementSlots()
  {
    for (int saveSlot = 2; saveSlot < 7; ++saveSlot)
      this.DrawEmptySlot(saveSlot);
  }

  private void DrawOccupiedSlot(SaveMetadata metaData, int saveSlot)
  {
    UnityEngine.Object.Instantiate<SaveLoadRow>(this.helperRow, this.helperRow.transform.parent).DrawOccupiedSaveSlot(saveSlot, metaData, this.isLoadGame);
  }

  private void DrawEmptySlot(int saveSlot)
  {
    UnityEngine.Object.Instantiate<SaveLoadRow>(this.helperRow, this.helperRow.transform.parent).DrawEmptySaveSlot(saveSlot);
  }

  private bool IsSaveSlotValid(int saveSlot)
  {
    if (this.saveType == SaveType.Both || this.saveType == SaveType.Career && saveSlot != 0)
      return true;
    return this.saveType == SaveType.CreateClub && saveSlot != 1;
  }
}
