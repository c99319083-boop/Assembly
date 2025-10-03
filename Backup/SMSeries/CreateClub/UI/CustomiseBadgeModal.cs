// Decompiled with JetBrains decompiler
// Type: SMSeries.CreateClub.UI.CustomiseBadgeModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.CreateClub.UI;

public class CustomiseBadgeModal : MonoBehaviour
{
  public static Action<BadgeStyleAssetID> OnBadgeStyleSelected;
  public static Action<Sprite> OnMotifStyleSelected;
  public static Action<BadgeSection, Color> OnColourSelected;
  public static Action<Color> OnTeamNameColourSelected;
  public static Action<string> OnTeamNameChanged;
  public static Action<bool> OnTogglePremiumBadge;
  public static Action<Sprite> OnSetPremiumBadgeImage;
  public static System.Action OnConfirmBadge;
  [SerializeField]
  private Sprite colourSprite;
  [SerializeField]
  private AvailableBadgeCustomisationAssets badgeCustomisationAssets;
  [SerializeField]
  private AvailableColourCustomisationAssets colourCustomisationAssets;
  private Transform badgePanel;
  private Transform optionsPanel;
  private Toggle premiumBadgeOption;
  private Toggle customBadgeOption;
  private GameObject helperRow;
  private CreateClubBadgeData temporaryBadgeData = new CreateClubBadgeData();
  private InputField nameInputField;
  private Button confirmButton;
  private bool premiumAssetsAvailable;

  public void PopulateModal(CreateClubBadgeData badgeData)
  {
    this.badgePanel = this.transform.Find("Container/Content/BadgePanel");
    this.nameInputField = this.badgePanel.Find("Options/Panel/List/NamePanel/InputField").GetComponent<InputField>();
    this.nameInputField.SetTextWithoutNotify(badgeData.TeamName);
    this.confirmButton = this.badgePanel.Find("PreviewPanel/ConfirmButton").GetComponent<Button>();
    this.confirmButton.onClick.AddListener(new UnityAction(this.OnClickConfirmButton));
    this.temporaryBadgeData = badgeData;
    this.PopulateOptionsPanel();
  }

  private void Start()
  {
    BadgeStyleAssetID badgeStyle = (BadgeStyleAssetID) this.temporaryBadgeData.BadgeStyle;
    Action<BadgeStyleAssetID> badgeStyleSelected = CustomiseBadgeModal.OnBadgeStyleSelected;
    if (badgeStyleSelected != null)
      badgeStyleSelected(badgeStyle);
    Action<BadgeSection, Color> onColourSelected1 = CustomiseBadgeModal.OnColourSelected;
    if (onColourSelected1 != null)
      onColourSelected1(BadgeSection.PrimaryColour, Helpers.HexToColour(this.temporaryBadgeData.BadgePrimCol));
    Action<BadgeSection, Color> onColourSelected2 = CustomiseBadgeModal.OnColourSelected;
    if (onColourSelected2 != null)
      onColourSelected2(BadgeSection.SecondaryColour, Helpers.HexToColour(this.temporaryBadgeData.BadgeSecCol));
    Action<BadgeSection, Color> onColourSelected3 = CustomiseBadgeModal.OnColourSelected;
    if (onColourSelected3 != null)
      onColourSelected3(BadgeSection.Motif, Helpers.HexToColour(this.temporaryBadgeData.MotifCol));
    Action<BadgeSection, Color> onColourSelected4 = CustomiseBadgeModal.OnColourSelected;
    if (onColourSelected4 != null)
      onColourSelected4(BadgeSection.Name, Helpers.HexToColour(this.temporaryBadgeData.TeamNameCol));
    Action<Color> nameColourSelected = CustomiseBadgeModal.OnTeamNameColourSelected;
    if (nameColourSelected != null)
      nameColourSelected(Helpers.HexToColour(this.temporaryBadgeData.TeamNameCol));
    Action<string> onTeamNameChanged = CustomiseBadgeModal.OnTeamNameChanged;
    if (onTeamNameChanged == null)
      return;
    onTeamNameChanged(this.temporaryBadgeData.TeamName);
  }

  private void OnDisable()
  {
    SceneManager.UnloadSceneAsync("BadgeCreation", UnloadSceneOptions.UnloadAllEmbeddedSceneObjects).completed += new Action<AsyncOperation>(this.UnloadScene);
  }

  private void UnloadScene(AsyncOperation asyncOperation) => UnityEngine.Resources.UnloadUnusedAssets();

  private void PopulateOptionsPanel()
  {
    this.optionsPanel = this.badgePanel.Find("Panel/BadgeStyle/Panel/List/ScrollView/Viewport/OptionsPanel");
    this.customBadgeOption = this.optionsPanel.Find("CustomBadges").GetComponent<Toggle>();
    this.premiumBadgeOption = this.optionsPanel.Find("PremiumBadges").GetComponent<Toggle>();
    this.helperRow = this.badgePanel.Find("Options/Panel/List/ScrollView/Viewport/OptionsPanel/HelperRow").gameObject;
    this.premiumBadgeOption.onValueChanged.AddListener(new UnityAction<bool>(this.OnTogglePremiumBadgeOption));
    this.PopulatePremiumBadgeList();
    this.PopulateCustomBadgeOption();
    if (this.premiumAssetsAvailable)
    {
      this.premiumBadgeOption.onValueChanged?.Invoke(true);
      this.premiumBadgeOption.isOn = true;
    }
    else
    {
      this.customBadgeOption.onValueChanged?.Invoke(true);
      this.customBadgeOption.isOn = true;
    }
  }

  private void OnTogglePremiumBadgeOption(bool enable)
  {
    if (enable)
    {
      this.nameInputField.transform.parent.gameObject.SetActive(false);
      this.badgePanel.Find("Options/Panel/List/ScrollView").gameObject.SetActive(true);
      this.confirmButton.interactable = false;
      this.PopulatePremiumBadgeList();
    }
    Action<bool> togglePremiumBadge = CustomiseBadgeModal.OnTogglePremiumBadge;
    if (togglePremiumBadge == null)
      return;
    togglePremiumBadge(enable);
  }

  private void PopulatePremiumBadgeList()
  {
    this.ClearAssetList();
    List<CustomisationAssetData> badgeAssets = this.badgeCustomisationAssets.GetBadgeAssets();
    ToggleGroup component = this.helperRow.transform.parent.GetComponent<ToggleGroup>();
    component.allowSwitchOff = true;
    Action<bool> togglePremiumBadge = CustomiseBadgeModal.OnTogglePremiumBadge;
    if (togglePremiumBadge != null)
      togglePremiumBadge(false);
    for (int index = 0; index < badgeAssets.Count; ++index)
    {
      BadgeAssetData asset = (BadgeAssetData) badgeAssets[index];
      if (asset.UserOwnsBadge())
      {
        this.PopulatePremiumBadgeOption((CustomisationAssetData) asset);
        this.premiumAssetsAvailable = true;
      }
    }
    component.allowSwitchOff = false;
    this.helperRow.SetActive(false);
  }

  private void PopulatePremiumBadgeOption(CustomisationAssetData asset)
  {
    GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.helperRow, this.helperRow.transform.parent);
    gameObject.transform.Find("Item").GetComponent<Image>().sprite = asset.assetImage;
    gameObject.transform.Find("TextPanel/Text").GetComponent<TMP_Text>().text = Translation.GetText(asset.translationID);
    gameObject.GetComponent<Toggle>().onValueChanged.AddListener((UnityAction<bool>) (enabled =>
    {
      if (enabled)
      {
        asset.OnSelectProduct();
        Action<bool> togglePremiumBadge = CustomiseBadgeModal.OnTogglePremiumBadge;
        if (togglePremiumBadge != null)
          togglePremiumBadge(true);
        Action<Sprite> premiumBadgeImage = CustomiseBadgeModal.OnSetPremiumBadgeImage;
        if (premiumBadgeImage != null)
          premiumBadgeImage(asset.assetImage);
        this.confirmButton.interactable = true;
      }
      else
        asset.OnDeselectProduct();
    }));
    gameObject.SetActive(true);
  }

  private void PopulateCustomBadgeOption()
  {
    Toggle style = this.optionsPanel.Find("Style").GetComponent<Toggle>();
    Transform primaryColour = this.optionsPanel.Find("PrimaryColour");
    Transform secondaryColour = this.optionsPanel.Find("SecondaryColour");
    Transform motif = this.optionsPanel.Find("Motif");
    Transform motifColour = this.optionsPanel.Find("MotifColour");
    Transform nameColour = this.optionsPanel.Find("NameColour");
    Transform nameInput = this.optionsPanel.Find("NameInput");
    this.customBadgeOption.onValueChanged.AddListener((UnityAction<bool>) (enabled =>
    {
      style.gameObject.SetActive(enabled);
      primaryColour.gameObject.SetActive(enabled);
      secondaryColour.gameObject.SetActive(enabled);
      motif.gameObject.SetActive(enabled);
      motifColour.gameObject.SetActive(enabled);
      Action<bool> togglePremiumBadge = CustomiseBadgeModal.OnTogglePremiumBadge;
      if (togglePremiumBadge != null)
        togglePremiumBadge(!enabled);
      nameColour.gameObject.SetActive(enabled);
      nameInput.gameObject.SetActive(enabled);
      if (!enabled)
        return;
      this.confirmButton.interactable = true;
      Action<string> onTeamNameChanged = CustomiseBadgeModal.OnTeamNameChanged;
      if (onTeamNameChanged != null)
        onTeamNameChanged(this.temporaryBadgeData.TeamName);
      this.PopulateBadgeStyleList();
      style.isOn = true;
      style.onValueChanged.Invoke(true);
    }));
    this.PopulateStyleOption();
    this.PopulatePrimaryColourOption();
    this.PopulateSecondaryColourOption();
    this.PopulateMotifOption();
    this.PopulateMotifColourOption();
    this.PopulateNameColourOption();
    this.PopulateNameInputOption();
  }

  private void PopulateStyleOption()
  {
    this.optionsPanel.Find("Style").GetComponent<Toggle>().onValueChanged.AddListener((UnityAction<bool>) (enabled =>
    {
      if (!enabled)
        return;
      this.PopulateBadgeStyleList();
    }));
  }

  private void PopulateBadgeStyleList()
  {
    this.ClearAssetList();
    List<BadgeStyleAssetData> badgeStyleAssets = this.badgeCustomisationAssets.GetBadgeStyleAssets();
    ToggleGroup component1 = this.helperRow.transform.parent.GetComponent<ToggleGroup>();
    component1.allowSwitchOff = true;
    for (int index = 0; index < badgeStyleAssets.Count; ++index)
    {
      BadgeStyleAssetData asset = badgeStyleAssets[index];
      GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.helperRow, this.helperRow.transform.parent);
      gameObject.transform.Find("Item").GetComponent<Image>().sprite = asset.assetImage;
      gameObject.transform.Find("TextPanel/Text").GetComponent<TMP_Text>().text = Translation.GetText(asset.translationID);
      Toggle component2 = gameObject.GetComponent<Toggle>();
      component2.onValueChanged.AddListener((UnityAction<bool>) (enabled =>
      {
        if (!enabled)
          return;
        Action<BadgeStyleAssetID> badgeStyleSelected = CustomiseBadgeModal.OnBadgeStyleSelected;
        if (badgeStyleSelected != null)
          badgeStyleSelected(asset.assetID);
        this.temporaryBadgeData.BadgeStyle = (byte) asset.assetID;
        Action<BadgeSection, Color> onColourSelected1 = CustomiseBadgeModal.OnColourSelected;
        if (onColourSelected1 != null)
          onColourSelected1(BadgeSection.PrimaryColour, Helpers.HexToColour(this.temporaryBadgeData.BadgePrimCol));
        Action<BadgeSection, Color> onColourSelected2 = CustomiseBadgeModal.OnColourSelected;
        if (onColourSelected2 != null)
          onColourSelected2(BadgeSection.SecondaryColour, Helpers.HexToColour(this.temporaryBadgeData.BadgeSecCol));
        Sprite assetImage = this.badgeCustomisationAssets.GetMotifAsset((MotifStyleAssetID) this.temporaryBadgeData.Motif).assetImage;
        Action<Sprite> motifStyleSelected = CustomiseBadgeModal.OnMotifStyleSelected;
        if (motifStyleSelected != null)
          motifStyleSelected(assetImage);
        Action<BadgeSection, Color> onColourSelected3 = CustomiseBadgeModal.OnColourSelected;
        if (onColourSelected3 != null)
          onColourSelected3(BadgeSection.Motif, Helpers.HexToColour(this.temporaryBadgeData.MotifCol));
        this.nameInputField.SetTextWithoutNotify(this.temporaryBadgeData.TeamName);
        Action<Color> nameColourSelected = CustomiseBadgeModal.OnTeamNameColourSelected;
        if (nameColourSelected != null)
          nameColourSelected(Helpers.HexToColour(this.temporaryBadgeData.TeamNameCol));
        if (!string.IsNullOrEmpty(this.nameInputField.text))
        {
          Action<string> onTeamNameChanged = CustomiseBadgeModal.OnTeamNameChanged;
          if (onTeamNameChanged == null)
            return;
          onTeamNameChanged(this.nameInputField.text);
        }
        else
        {
          Action<string> onTeamNameChanged = CustomiseBadgeModal.OnTeamNameChanged;
          if (onTeamNameChanged == null)
            return;
          onTeamNameChanged(this.temporaryBadgeData.TeamName);
        }
      }));
      component2.isOn = (int) this.temporaryBadgeData.BadgeStyle == (int) (byte) asset.assetID;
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
      this.PopulateColourList(BadgeSection.PrimaryColour);
    }));
  }

  private void PopulateSecondaryColourOption()
  {
    this.optionsPanel.Find("SecondaryColour").GetComponent<Toggle>().onValueChanged.AddListener((UnityAction<bool>) (enabled =>
    {
      if (!enabled)
        return;
      this.PopulateColourList(BadgeSection.SecondaryColour);
    }));
  }

  private void PopulateMotifOption()
  {
    this.optionsPanel.Find("Motif").GetComponent<Toggle>().onValueChanged.AddListener((UnityAction<bool>) (enabled =>
    {
      if (!enabled)
        return;
      this.PopulateMotifStyleList();
    }));
  }

  private void PopulateMotifStyleList()
  {
    this.ClearAssetList();
    List<MotifStyleAssetData> motifAssets = this.badgeCustomisationAssets.GetMotifAssets();
    ToggleGroup component1 = this.helperRow.transform.parent.GetComponent<ToggleGroup>();
    component1.allowSwitchOff = true;
    for (int index = 0; index < motifAssets.Count; ++index)
    {
      MotifStyleAssetData asset = motifAssets[index];
      GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.helperRow, this.helperRow.transform.parent);
      gameObject.transform.Find("Item").GetComponent<Image>().sprite = asset.assetImage;
      gameObject.transform.Find("TextPanel/Text").GetComponent<TMP_Text>().text = Translation.GetText(asset.translationID);
      Toggle component2 = gameObject.GetComponent<Toggle>();
      component2.onValueChanged.AddListener((UnityAction<bool>) (enabled =>
      {
        if (!enabled)
          return;
        Action<Sprite> motifStyleSelected = CustomiseBadgeModal.OnMotifStyleSelected;
        if (motifStyleSelected != null)
          motifStyleSelected(asset.assetImage);
        this.temporaryBadgeData.Motif = (byte) asset.assetID;
      }));
      component2.isOn = (int) this.temporaryBadgeData.Motif == (int) (byte) asset.assetID;
      gameObject.SetActive(true);
    }
    component1.allowSwitchOff = false;
    this.helperRow.SetActive(false);
  }

  private void PopulateMotifColourOption()
  {
    this.optionsPanel.Find("MotifColour").GetComponent<Toggle>().onValueChanged.AddListener((UnityAction<bool>) (enabled =>
    {
      if (!enabled)
        return;
      this.PopulateColourList(BadgeSection.Motif);
    }));
  }

  private void PopulateNameColourOption()
  {
    this.optionsPanel.Find("NameColour").GetComponent<Toggle>().onValueChanged.AddListener((UnityAction<bool>) (enabled =>
    {
      if (!enabled)
        return;
      this.PopulateColourList(BadgeSection.Name);
    }));
  }

  private void PopulateNameInputOption()
  {
    Toggle component = this.optionsPanel.Find("NameInput").GetComponent<Toggle>();
    Transform assetList = this.badgePanel.Find("Options/Panel/List/ScrollView");
    component.onValueChanged.AddListener((UnityAction<bool>) (enabled =>
    {
      this.nameInputField.transform.parent.gameObject.SetActive(enabled);
      assetList.gameObject.SetActive(!enabled);
    }));
    this.nameInputField.transform.Find("Placeholder").GetComponent<Text>().text = Translation.GetText("enter-text");
    this.nameInputField.onValueChanged.AddListener((UnityAction<string>) (input =>
    {
      Action<string> onTeamNameChanged = CustomiseBadgeModal.OnTeamNameChanged;
      if (onTeamNameChanged != null)
        onTeamNameChanged(input);
      this.temporaryBadgeData.TeamName = input;
    }));
  }

  private void PopulateColourList(BadgeSection badgeSection)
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
        switch (badgeSection)
        {
          case BadgeSection.PrimaryColour:
            this.temporaryBadgeData.BadgePrimCol = asset.color.ToHex();
            break;
          case BadgeSection.SecondaryColour:
            this.temporaryBadgeData.BadgeSecCol = asset.color.ToHex();
            break;
          case BadgeSection.Motif:
            this.temporaryBadgeData.MotifCol = asset.color.ToHex();
            break;
          case BadgeSection.Name:
            this.temporaryBadgeData.TeamNameCol = asset.color.ToHex();
            break;
        }
        if (badgeSection != BadgeSection.Name)
        {
          Action<BadgeSection, Color> onColourSelected = CustomiseBadgeModal.OnColourSelected;
          if (onColourSelected == null)
            return;
          onColourSelected(badgeSection, asset.color);
        }
        else
        {
          Action<Color> nameColourSelected = CustomiseBadgeModal.OnTeamNameColourSelected;
          if (nameColourSelected == null)
            return;
          nameColourSelected(asset.color);
        }
      }));
      switch (badgeSection)
      {
        case BadgeSection.PrimaryColour:
          component2.isOn = this.temporaryBadgeData.BadgePrimCol == asset.color.ToHex();
          break;
        case BadgeSection.SecondaryColour:
          component2.isOn = this.temporaryBadgeData.BadgeSecCol == asset.color.ToHex();
          break;
        case BadgeSection.Motif:
          component2.isOn = this.temporaryBadgeData.MotifCol == asset.color.ToHex();
          break;
        case BadgeSection.Name:
          component2.isOn = this.temporaryBadgeData.TeamNameCol == asset.color.ToHex();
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

  private void OnClickConfirmButton()
  {
    CreateClubScreen.TempBadgeData = this.temporaryBadgeData;
    System.Action onConfirmBadge = CustomiseBadgeModal.OnConfirmBadge;
    if (onConfirmBadge != null)
      onConfirmBadge();
    CreateClubScreen.HasSetBadge = true;
  }
}
