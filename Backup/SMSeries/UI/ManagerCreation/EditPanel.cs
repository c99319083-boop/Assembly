// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ManagerCreation.EditPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ManagerCreation;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.ManagerCreation;

public class EditPanel : MonoBehaviour
{
  public static Action<CustomisationType> OnOptionSelected;
  [Header("Tabs")]
  [SerializeField]
  private Toggle itemsTab;
  [SerializeField]
  private Toggle colourTab;
  [Header("Colour Charts")]
  [SerializeField]
  private Sprite skinChart;
  [SerializeField]
  private Sprite hairChart;
  [Header("Options")]
  [SerializeField]
  private ColourSelector colourSelector;
  [SerializeField]
  private ItemRow helperRow;
  [SerializeField]
  private AccessoryToggleGroups accessoryToggleGroups;
  private Transform parent;
  private CustomisationType lastSelectedAssetType;

  private void Awake() => this.parent = this.helperRow.transform.parent;

  private void OnEnable()
  {
    this.colourSelector.onColourSelected += new Action<Color>(this.OnColourSelected);
  }

  private void OnDisable()
  {
    this.colourSelector.onColourSelected -= new Action<Color>(this.OnColourSelected);
  }

  private void OnColourSelected(Color color)
  {
    switch (this.lastSelectedAssetType)
    {
      case CustomisationType.Skin:
        ManagerEditor3D.Instance.SetSkinColour(color);
        break;
      case CustomisationType.Hair:
        ManagerEditor3D.Instance.SetHairColour(color);
        break;
      case CustomisationType.FacialHair:
        ManagerEditor3D.Instance.SetFacialHairColour(color);
        break;
    }
  }

  public void PopulateType(CustomisationType type)
  {
    Action<CustomisationType> onOptionSelected = EditPanel.OnOptionSelected;
    if (onOptionSelected != null)
      onOptionSelected(type);
    this.lastSelectedAssetType = type;
    this.ToggleTabs(type);
    this.PopulateItems(ManagerEditor3D.Instance.availableCreationAssets.GetAssetsForType(type));
  }

  public void PopulateItems(List<CreationAssetData> assets)
  {
    foreach (Transform transform in this.parent)
    {
      if ((UnityEngine.Object) transform.gameObject != (UnityEngine.Object) this.helperRow.gameObject)
        UnityEngine.Object.Destroy((UnityEngine.Object) transform.gameObject);
    }
    this.parent.GetComponent<ToggleGroup>().allowSwitchOff = true;
    for (int index = 0; index < assets.Count; ++index)
      this.DrawItem(assets[index]);
    this.helperRow.gameObject.SetActive(false);
    this.parent.GetComponent<ToggleGroup>().allowSwitchOff = false;
  }

  private void DrawItem(CreationAssetData asset)
  {
    ItemRow itemRow = UnityEngine.Object.Instantiate<ItemRow>(this.helperRow, this.parent);
    if (asset is AccessoryCreationAssetData creationAssetData)
    {
      ToggleGroup toggleGroup = this.accessoryToggleGroups.GetToggleGroup(creationAssetData.accessoryType);
      itemRow.SetAccessoryToggleGroup(toggleGroup);
    }
    itemRow.Populate(asset);
    if (asset.IsSelected())
      itemRow.Select();
    itemRow.gameObject.SetActive(true);
  }

  public void ToggleTabs(CustomisationType type)
  {
    this.ToggleItemsTab(type);
    this.ToggleColourTab(type);
  }

  private void ToggleItemsTab(CustomisationType type)
  {
    bool flag = type.CanEditItem();
    this.itemsTab.gameObject.SetActive(flag);
    if (flag)
    {
      this.itemsTab.onValueChanged?.Invoke(true);
      this.itemsTab.isOn = true;
    }
    else
    {
      this.colourTab.onValueChanged?.Invoke(true);
      this.colourTab.isOn = true;
    }
  }

  private void ToggleColourTab(CustomisationType type)
  {
    bool flag = type.CanEditColour();
    if (!flag)
    {
      this.itemsTab.onValueChanged?.Invoke(true);
      this.itemsTab.isOn = true;
    }
    else
      this.SetColourChartImage(type);
    this.colourTab.gameObject.SetActive(flag);
  }

  private void SetColourChartImage(CustomisationType type)
  {
    switch (type)
    {
      case CustomisationType.Skin:
        this.colourSelector.SetChartImage(this.skinChart);
        break;
      case CustomisationType.Hair:
      case CustomisationType.FacialHair:
        this.colourSelector.SetChartImage(this.hairChart);
        break;
    }
  }
}
