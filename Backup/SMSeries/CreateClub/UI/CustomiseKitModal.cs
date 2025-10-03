// Decompiled with JetBrains decompiler
// Type: SMSeries.CreateClub.UI.CustomiseKitModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.CreateClub.UI;

public class CustomiseKitModal : MonoBehaviour
{
  public static Action<KitStyleAssetID, Sprite> OnKitStyleSelected;
  public static Action<KitSection, Color> OnColourSelected;
  public static Action<KitCustomisationData> OnConfirmKit;
  [SerializeField]
  private Sprite colourSprite;
  [SerializeField]
  private AvailableKitCustomisationAssets kitCustomisationAssets;
  [SerializeField]
  private AvailableColourCustomisationAssets colourCustomisationAssets;
  private Transform optionsPanel;
  private Transform kitPanel;
  private Toggle premiumKitOption;
  private Toggle customKitOption;
  private GameObject helperRow;
  private Transform customKitPreview;
  private Image premiumKitPreview;
  private CreateClubKitData temporaryKitData = new CreateClubKitData();
  private bool homeKit;
  private bool premiumAssetsAvailable;

  public void PopulateModal(bool homeKit, CreateClubKitData kitData)
  {
    this.kitPanel = this.transform.Find("Container/Content/KitPanel");
    this.PopulatePreviewPanel();
    this.homeKit = homeKit;
    this.temporaryKitData = kitData;
    this.PopulateOptionsPanel();
    this.PopulateConfirmButton();
  }

  private void Start()
  {
    if (string.IsNullOrEmpty(this.temporaryKitData.CustomKitID))
    {
      KitStyleAssetID style = (KitStyleAssetID) this.temporaryKitData.Style;
      KitStyleAssetData kitStyleAsset = this.kitCustomisationAssets.GetKitStyleAsset(style);
      Action<KitStyleAssetID, Sprite> kitStyleSelected = CustomiseKitModal.OnKitStyleSelected;
      if (kitStyleSelected != null)
        kitStyleSelected(style, kitStyleAsset.styleImage);
      this.ApplyStoredColours();
    }
    else
      this.premiumKitPreview.sprite = this.GetKitCustomisationData(this.temporaryKitData).PremiumKitImage;
  }

  private void ApplyStoredColours()
  {
    Action<KitSection, Color> onColourSelected1 = CustomiseKitModal.OnColourSelected;
    if (onColourSelected1 != null)
      onColourSelected1(KitSection.PrimaryColour, Helpers.HexToColour(this.temporaryKitData.PrimColour));
    Action<KitSection, Color> onColourSelected2 = CustomiseKitModal.OnColourSelected;
    if (onColourSelected2 != null)
      onColourSelected2(KitSection.SecondaryColour, Helpers.HexToColour(this.temporaryKitData.SecColour));
    Action<KitSection, Color> onColourSelected3 = CustomiseKitModal.OnColourSelected;
    if (onColourSelected3 != null)
      onColourSelected3(KitSection.Shorts, Helpers.HexToColour(this.temporaryKitData.ShortsColour));
    Action<KitSection, Color> onColourSelected4 = CustomiseKitModal.OnColourSelected;
    if (onColourSelected4 == null)
      return;
    onColourSelected4(KitSection.Socks, Helpers.HexToColour(this.temporaryKitData.SocksColour));
  }

  private void PopulatePreviewPanel()
  {
    Transform transform = this.kitPanel.Find("PreviewPanel");
    this.customKitPreview = transform.Find("CustomKit");
    this.premiumKitPreview = transform.Find("PremiumKit").GetComponent<Image>();
  }

  private void PopulateOptionsPanel()
  {
    this.optionsPanel = this.kitPanel.Find("Panel/KitStyle/Panel/List/ScrollView/Viewport/OptionsPanel");
    this.customKitOption = this.optionsPanel.Find("CustomKits").GetComponent<Toggle>();
    this.premiumKitOption = this.optionsPanel.Find("PremiumKits").GetComponent<Toggle>();
    this.helperRow = this.kitPanel.Find("Options/Panel/List/ScrollView/Viewport/OptionsPanel/HelperRow").gameObject;
    this.PopulatePremiumKitsOption();
    this.PopulatePremiumKitList();
    this.PopulatCustomKitsOption();
    if (this.premiumAssetsAvailable)
    {
      this.premiumKitOption.onValueChanged?.Invoke(true);
      this.premiumKitOption.isOn = true;
    }
    else
    {
      this.customKitOption.onValueChanged?.Invoke(true);
      this.customKitOption.isOn = true;
    }
  }

  private void PopulatePremiumKitsOption()
  {
    this.premiumKitOption.onValueChanged.AddListener((UnityAction<bool>) (enabled =>
    {
      if (enabled)
      {
        this.temporaryKitData.Style = (byte) 0;
        this.PopulatePremiumKitList();
      }
      this.premiumKitPreview.gameObject.SetActive(enabled);
    }));
  }

  private void PopulatePremiumKitList()
  {
    this.ClearAssetList();
    List<CustomisationAssetData> kitAssets = this.kitCustomisationAssets.GetKitAssets();
    ToggleGroup component = this.helperRow.transform.parent.GetComponent<ToggleGroup>();
    component.allowSwitchOff = true;
    this.premiumKitPreview.enabled = false;
    for (int index = 0; index < kitAssets.Count; ++index)
    {
      KitAssetData asset = (KitAssetData) kitAssets[index];
      if (asset.UserOwnsKit())
      {
        this.PopulatePremiumKitOption(asset);
        this.premiumAssetsAvailable = true;
      }
    }
    component.allowSwitchOff = false;
    this.helperRow.SetActive(false);
  }

  private void PopulatePremiumKitOption(KitAssetData asset)
  {
    GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.helperRow, this.helperRow.transform.parent);
    gameObject.transform.Find("Item").GetComponent<Image>().sprite = asset.assetImage;
    gameObject.transform.Find("TextPanel/Text").GetComponent<TMP_Text>().text = Translation.GetText(asset.translationID);
    Toggle component = gameObject.GetComponent<Toggle>();
    component.onValueChanged.AddListener((UnityAction<bool>) (enabled =>
    {
      if (enabled)
      {
        asset.OnSelectProduct();
        this.premiumKitPreview.enabled = true;
        this.premiumKitPreview.sprite = asset.assetImage;
        this.temporaryKitData.CustomKitID = asset.ProductID;
      }
      else
        asset.OnDeselectProduct();
    }));
    component.isOn = this.temporaryKitData.CustomKitID == asset.ProductID;
    gameObject.SetActive(true);
  }

  private void PopulatCustomKitsOption()
  {
    Toggle style = this.optionsPanel.Find("Style").GetComponent<Toggle>();
    Transform primaryColour = this.optionsPanel.Find("PrimaryColour");
    Transform secondaryColour = this.optionsPanel.Find("SecondaryColour");
    Transform shortsColour = this.optionsPanel.Find("ShortsColour");
    Transform socksColour = this.optionsPanel.Find("SocksColour");
    this.customKitOption.onValueChanged.AddListener((UnityAction<bool>) (enabled =>
    {
      this.temporaryKitData.CustomKitID = "";
      style.gameObject.SetActive(enabled);
      primaryColour.gameObject.SetActive(enabled);
      secondaryColour.gameObject.SetActive(enabled);
      shortsColour.gameObject.SetActive(enabled);
      socksColour.gameObject.SetActive(enabled);
      this.customKitPreview.gameObject.SetActive(enabled);
      if (!enabled)
        return;
      style.isOn = true;
      style.onValueChanged.Invoke(true);
      this.PopulateKitStyleList();
      this.ApplyStoredColours();
    }));
    this.PopulateStyleOption();
    this.PopulatePrimaryColourOption();
    this.PopulateSecondaryColourOption();
    this.PopulateShortsColourOption();
    this.PopulateSocksColourOption();
  }

  private void PopulateStyleOption()
  {
    this.optionsPanel.Find("Style").GetComponent<Toggle>().onValueChanged.AddListener((UnityAction<bool>) (enabled =>
    {
      if (!enabled)
        return;
      this.PopulateKitStyleList();
    }));
  }

  private void PopulateKitStyleList()
  {
    this.ClearAssetList();
    List<KitStyleAssetData> kitStyleAssets = this.kitCustomisationAssets.GetKitStyleAssets();
    ToggleGroup component1 = this.helperRow.transform.parent.GetComponent<ToggleGroup>();
    component1.allowSwitchOff = true;
    for (int index = 0; index < kitStyleAssets.Count; ++index)
    {
      KitStyleAssetData asset = kitStyleAssets[index];
      GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.helperRow, this.helperRow.transform.parent);
      gameObject.transform.Find("Item").GetComponent<Image>().sprite = asset.assetImage;
      gameObject.transform.Find("TextPanel/Text").GetComponent<TMP_Text>().text = Translation.GetText(asset.translationID);
      Toggle component2 = gameObject.GetComponent<Toggle>();
      component2.onValueChanged.AddListener((UnityAction<bool>) (enabled =>
      {
        if (!enabled)
          return;
        this.temporaryKitData.Style = (byte) asset.assetID;
        Action<KitStyleAssetID, Sprite> kitStyleSelected = CustomiseKitModal.OnKitStyleSelected;
        if (kitStyleSelected == null)
          return;
        kitStyleSelected(asset.assetID, asset.styleImage);
      }));
      component2.isOn = (int) this.temporaryKitData.Style == (int) (byte) asset.assetID;
      gameObject.SetActive(true);
    }
    component1.allowSwitchOff = false;
    this.helperRow.SetActive(false);
  }

  private void PopulatePrimaryColourOption()
  {
    this.optionsPanel.Find("PrimaryColour").GetComponent<Toggle>().onValueChanged.AddListener((UnityAction<bool>) (enabled =>
    {
      if (!enabled)
        return;
      this.PopulateColourList(KitSection.PrimaryColour);
    }));
  }

  private void PopulateSecondaryColourOption()
  {
    this.optionsPanel.Find("SecondaryColour").GetComponent<Toggle>().onValueChanged.AddListener((UnityAction<bool>) (enabled =>
    {
      if (!enabled)
        return;
      this.PopulateColourList(KitSection.SecondaryColour);
    }));
  }

  private void PopulateShortsColourOption()
  {
    this.optionsPanel.Find("ShortsColour").GetComponent<Toggle>().onValueChanged.AddListener((UnityAction<bool>) (enabled =>
    {
      if (!enabled)
        return;
      this.PopulateColourList(KitSection.Shorts);
    }));
  }

  private void PopulateSocksColourOption()
  {
    this.optionsPanel.Find("SocksColour").GetComponent<Toggle>().onValueChanged.AddListener((UnityAction<bool>) (enabled =>
    {
      if (!enabled)
        return;
      this.PopulateColourList(KitSection.Socks);
    }));
  }

  private void PopulateColourList(KitSection kitSection)
  {
    this.ClearAssetList();
    List<ColourAssetData> colourAssets = this.colourCustomisationAssets.GetColourAssets();
    ToggleGroup component1 = this.helperRow.transform.parent.GetComponent<ToggleGroup>();
    component1.allowSwitchOff = true;
    for (int index = 0; index < colourAssets.Count; ++index)
    {
      ColourAssetData asset = colourAssets[index];
      GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.helperRow, this.helperRow.transform.parent);
      gameObject.transform.Find("Item").GetComponent<Image>().sprite = this.colourSprite;
      gameObject.transform.Find("Item").GetComponent<Image>().color = asset.color;
      gameObject.transform.Find("TextPanel/Text").GetComponent<TMP_Text>().text = Translation.GetText(asset.translationID);
      Toggle component2 = gameObject.GetComponent<Toggle>();
      component2.onValueChanged.AddListener((UnityAction<bool>) (enabled =>
      {
        if (!enabled)
          return;
        Action<KitSection, Color> onColourSelected = CustomiseKitModal.OnColourSelected;
        if (onColourSelected != null)
          onColourSelected(kitSection, asset.color);
        switch (kitSection)
        {
          case KitSection.PrimaryColour:
            this.temporaryKitData.PrimColour = asset.color.ToHex();
            break;
          case KitSection.SecondaryColour:
            this.temporaryKitData.SecColour = asset.color.ToHex();
            break;
          case KitSection.Shorts:
            this.temporaryKitData.ShortsColour = asset.color.ToHex();
            break;
          case KitSection.Socks:
            this.temporaryKitData.SocksColour = asset.color.ToHex();
            break;
        }
      }));
      switch (kitSection)
      {
        case KitSection.PrimaryColour:
          component2.isOn = this.temporaryKitData.PrimColour == asset.color.ToHex();
          break;
        case KitSection.SecondaryColour:
          component2.isOn = this.temporaryKitData.SecColour == asset.color.ToHex();
          break;
        case KitSection.Shorts:
          component2.isOn = this.temporaryKitData.ShortsColour == asset.color.ToHex();
          break;
        case KitSection.Socks:
          component2.isOn = this.temporaryKitData.SocksColour == asset.color.ToHex();
          break;
      }
      gameObject.SetActive(true);
    }
    component1.allowSwitchOff = false;
    this.helperRow.SetActive(false);
  }

  private void ClearAssetList()
  {
    foreach (Transform transform in this.helperRow.transform.parent)
    {
      if (transform.name != "HelperRow")
        UnityEngine.Object.Destroy((UnityEngine.Object) transform.gameObject);
    }
  }

  private void PopulateConfirmButton()
  {
    this.kitPanel.Find("PreviewPanel/ConfirmButton").GetComponent<Button>().onClick.AddListener((UnityAction) (() =>
    {
      if (this.homeKit)
        CreateClubScreen.TempHomeKit = this.temporaryKitData;
      else
        CreateClubScreen.TempAwayKit = this.temporaryKitData;
      KitCustomisationData customisationData = this.GetKitCustomisationData(this.temporaryKitData);
      Action<KitCustomisationData> onConfirmKit = CustomiseKitModal.OnConfirmKit;
      if (onConfirmKit != null)
        onConfirmKit(customisationData);
      ModalController.Instance().CloseModal();
    }));
  }

  private KitCustomisationData GetKitCustomisationData(CreateClubKitData kitData)
  {
    Sprite styleImage = this.kitCustomisationAssets.GetKitStyleAsset((KitStyleAssetID) kitData.Style).styleImage;
    Sprite sprite = (Sprite) null;
    if (!string.IsNullOrEmpty(kitData.CustomKitID))
      sprite = this.kitCustomisationAssets.GetKitAsset(kitData.CustomKitID).assetImage;
    return new KitCustomisationData()
    {
      IsHome = this.homeKit,
      KitData = kitData,
      KitStyleImage = styleImage,
      PremiumKitImage = sprite
    };
  }
}
