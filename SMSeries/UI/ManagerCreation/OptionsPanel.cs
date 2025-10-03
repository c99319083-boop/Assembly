// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ManagerCreation.OptionsPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ManagerCreation;
using System;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.ManagerCreation;

public class OptionsPanel : MonoBehaviour
{
  [Header("Option Rows")]
  [SerializeField]
  private OptionRow managerType;
  [SerializeField]
  private OptionRow skin;
  [SerializeField]
  private OptionRow hair;
  [SerializeField]
  private OptionRow facialHair;
  [SerializeField]
  private OptionRow accessories;
  [SerializeField]
  private OptionRow torso;
  [SerializeField]
  private OptionRow legs;
  [SerializeField]
  private OptionRow shoes;
  [SerializeField]
  private OptionRow nationality;
  private OptionRow lastSelectedOption;
  [Header("Edit Panel References")]
  [SerializeField]
  private EditPanel editPanel;
  [SerializeField]
  private ColourSelector colourSelector;
  private ManagerCreationSaveData managerCreationSaveData;
  private CanvasGroup canvasGroup;

  public ManagerType SelectedManagerType { get; private set; }

  private void Awake() => this.canvasGroup = this.GetComponent<CanvasGroup>();

  private void OnEnable()
  {
    this.colourSelector.onColourSelected += new Action<Color>(this.OnColourSelected);
    CreationAssetData.OnAssetSelected += new System.Action(this.RefreshSelectedAssets);
  }

  private void OnDisable()
  {
    this.colourSelector.onColourSelected -= new Action<Color>(this.OnColourSelected);
    CreationAssetData.OnAssetSelected -= new System.Action(this.RefreshSelectedAssets);
  }

  public void ToggleCanvasGroup(bool enable)
  {
    this.canvasGroup.alpha = enable ? 1f : 0.0f;
    this.canvasGroup.interactable = enable;
  }

  private void OnColourSelected(Color color) => this.lastSelectedOption.UpdatePreviewColour(color);

  private void RefreshSelectedAssets()
  {
    ManagerCreationSaveData newSaveData = ManagerEditor3D.Instance.NewSaveData;
    this.hair.UpdatePreviewText(HairCreationAssetData.GetProductName(newSaveData.HairID));
    this.facialHair.UpdatePreviewText(FacialHairCreationAssetData.GetProductName(newSaveData.FacialHairID));
    this.torso.UpdatePreviewText(TorsoCreationAssetData.GetProductName(newSaveData.TorsoID));
    this.legs.UpdatePreviewText(LegsCreationAssetData.GetProductName(newSaveData.LegsID));
    this.shoes.UpdatePreviewText(ShoesCreationAssetData.GetProductName(newSaveData.ShoesID));
  }

  public void Populate()
  {
    this.managerCreationSaveData = Game.instance.managerCreationSaveData;
    this.SelectedManagerType = CustomerDataController.Instance.CustomerDataHolder.Userdata.UserManagerProfile.BaseManagerType;
    this.PopulateSkinOption();
    this.PopulateHairOption();
    this.PopulateFacialHairOption();
    this.PopulateAccessoriesOption();
    this.PopulateTorsoOption();
    this.PopulateLegsOption();
    this.PopulateShoesOption();
    this.PopulateNationalityOption();
  }

  private void PopulateSkinOption()
  {
    this.PopulateOption(this.skin, "", Helpers.HexToColour(this.managerCreationSaveData.SkinColour), CustomisationType.Skin);
  }

  private void PopulateHairOption()
  {
    Color colour = Helpers.HexToColour(this.managerCreationSaveData.HairColour);
    this.PopulateOption(this.hair, HairCreationAssetData.GetProductName(this.managerCreationSaveData.HairID), colour, CustomisationType.Hair);
  }

  private void PopulateFacialHairOption()
  {
    Color colour = Helpers.HexToColour(this.managerCreationSaveData.FacialHairColour);
    this.PopulateOption(this.facialHair, FacialHairCreationAssetData.GetProductName(this.managerCreationSaveData.FacialHairID), colour, CustomisationType.FacialHair);
  }

  private void PopulateAccessoriesOption()
  {
    this.PopulateOption(this.accessories, "", CustomisationType.Accessory);
  }

  private void PopulateTorsoOption()
  {
    this.PopulateOption(this.torso, TorsoCreationAssetData.GetProductName(this.managerCreationSaveData.TorsoID), CustomisationType.Torso);
  }

  private void PopulateLegsOption()
  {
    this.PopulateOption(this.legs, LegsCreationAssetData.GetProductName(this.managerCreationSaveData.LegsID), CustomisationType.Legs);
  }

  private void PopulateShoesOption()
  {
    this.PopulateOption(this.shoes, ShoesCreationAssetData.GetProductName(this.managerCreationSaveData.ShoesID), CustomisationType.Shoes);
  }

  private void PopulateOption(
    OptionRow optionRow,
    string title,
    CustomisationType customisationType)
  {
    optionRow.Populate(title, (System.Action) (() =>
    {
      this.editPanel.PopulateType(customisationType);
      this.lastSelectedOption = optionRow;
    }));
  }

  private void PopulateOption(
    OptionRow optionRow,
    string title,
    Color color,
    CustomisationType customisationType)
  {
    optionRow.Populate(title, color, (System.Action) (() =>
    {
      this.editPanel.PopulateType(customisationType);
      this.lastSelectedOption = optionRow;
    }));
  }

  private void PopulateNationalityOption()
  {
    CountryData countryData = Game.instance.g_CountryData[(int) this.managerCreationSaveData.NationalityID];
    Sprite flagImage = CountryFlagImageController.GetInstance().GetFlagImage(countryData.Code);
    this.nationality.Populate(countryData.Name, flagImage, (System.Action) (() =>
    {
      NationalityModal nationalityModal = ModalController.Instance().ShowNationalitySelectModal();
      nationalityModal.Populate(ManagerEditor3D.Instance.NewSaveData.NationalityID, false);
      nationalityModal.OnNationalitySelected += new Action<CountryAssociationID>(this.OnNationalitySelected);
    }));
  }

  private void OnNationalitySelected(CountryAssociationID nationalityID)
  {
    CountryData countryData = Game.instance.g_CountryData[(int) nationalityID];
    this.nationality.UpdatePreviewImage(CountryFlagImageController.GetInstance().GetFlagImage(countryData.Code));
    this.nationality.UpdatePreviewText(countryData.Name);
    ManagerEditor3D.Instance.NewSaveData.NationalityID = nationalityID;
  }
}
