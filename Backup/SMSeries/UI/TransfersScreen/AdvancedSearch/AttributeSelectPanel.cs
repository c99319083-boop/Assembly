// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TransfersScreen.AdvancedSearch.AttributeSelectPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.TransfersScreen.AdvancedSearch;

public class AttributeSelectPanel : MonoBehaviour
{
  private const int MaxAttributes = 5;
  public Action<List<AttributeSearch>> OnAttributesSelected;
  [SerializeField]
  private AttributeToggle helperRow;
  [SerializeField]
  private Transform technicalParent;
  [SerializeField]
  private Transform physicalParent;
  [SerializeField]
  private Transform mentalParent;
  [SerializeField]
  private Button confirmButton;
  [SerializeField]
  private Button clearButton;
  private List<AttributeSearch> selectedAttributes;
  private List<AttributeToggle> attributeToggles = new List<AttributeToggle>();

  private void OnEnable()
  {
    AttributeToggle.OnAttributeSelected += new Action<int, bool>(this.OnToggleAttributeSelected);
  }

  private void OnDisable()
  {
    AttributeToggle.OnAttributeSelected -= new Action<int, bool>(this.OnToggleAttributeSelected);
  }

  public void Populate(List<AttributeSearch> selectedAttributes)
  {
    this.selectedAttributes = selectedAttributes;
    int[] attributesDisplayOrder1 = AttributesFunctions.GetTechnicalAttributesDisplayOrder(false);
    int[] attributesDisplayOrder2 = AttributesFunctions.GetPhysicalAttributesDisplayOrder(false);
    int[] attributesDisplayOrder3 = AttributesFunctions.GetMentalAttributesDisplayOrder(false);
    this.PopulateAttributePanel(attributesDisplayOrder1, this.technicalParent);
    this.PopulateAttributePanel(attributesDisplayOrder2, this.physicalParent);
    this.PopulateAttributePanel(attributesDisplayOrder3, this.mentalParent);
    this.helperRow.gameObject.SetActive(false);
    this.confirmButton.onClick.AddListener(new UnityAction(this.OnClickConfirmButton));
    this.clearButton.onClick.AddListener(new UnityAction(this.OnClickClearButton));
  }

  public void EnablePanel(List<AttributeSearch> selectedAttributes)
  {
    this.selectedAttributes = selectedAttributes;
    this.ToggleSelectedToggles();
  }

  private void PopulateAttributePanel(int[] attributes, Transform parent)
  {
    for (int index = 0; index < attributes.Length - 1; ++index)
    {
      AttributeToggle attributeToggle = UnityEngine.Object.Instantiate<AttributeToggle>(this.helperRow, parent);
      attributeToggle.Populate(attributes[index]);
      this.attributeToggles.Add(attributeToggle);
    }
  }

  private void OnToggleAttributeSelected(int attributeID, bool enable)
  {
    if (enable)
    {
      if (this.selectedAttributes.Count < 5 && !this.AttributeAlreadySelected(attributeID))
      {
        this.AddAttribute(attributeID);
      }
      else
      {
        Helpers.ShowToast(Translation.TemplateReplace(Translation.GetText("selected-max-number"), new Dictionary<string, string>()
        {
          {
            "Items",
            Translation.GetText("player-attribues")
          }
        }));
        this.SwitchOffToggle(attributeID);
      }
    }
    else
      this.RemoveAttribute(attributeID);
  }

  private void ToggleSelectedToggles()
  {
    for (int index1 = 0; index1 < this.attributeToggles.Count; ++index1)
    {
      this.attributeToggles[index1].ToggleWithoutNotify(false);
      for (int index2 = 0; index2 < this.selectedAttributes.Count; ++index2)
      {
        if (this.attributeToggles[index1].AttributeID == this.selectedAttributes[index2].attributeID)
        {
          this.attributeToggles[index1].ToggleWithoutNotify(true);
          break;
        }
      }
    }
  }

  private void SwitchOffToggle(int attributeID)
  {
    for (int index = 0; index < this.attributeToggles.Count; ++index)
    {
      if (this.attributeToggles[index].AttributeID == attributeID)
      {
        this.attributeToggles[index].ToggleWithoutNotify(false);
        break;
      }
    }
  }

  private bool AttributeAlreadySelected(int attributeID)
  {
    for (int index = 0; index < this.selectedAttributes.Count; ++index)
    {
      if (this.selectedAttributes[index].attributeID == attributeID)
        return true;
    }
    return false;
  }

  private void AddAttribute(int attributeID)
  {
    this.selectedAttributes.Add(new AttributeSearch(attributeID));
  }

  private void RemoveAttribute(int attributeID)
  {
    for (int index = 0; index < this.selectedAttributes.Count; ++index)
    {
      if (this.selectedAttributes[index].attributeID == attributeID)
        this.selectedAttributes.Remove(this.selectedAttributes[index]);
    }
  }

  private void OnClickConfirmButton()
  {
    if (!this.gameObject.activeInHierarchy)
      return;
    Action<List<AttributeSearch>> attributesSelected = this.OnAttributesSelected;
    if (attributesSelected == null)
      return;
    attributesSelected(this.selectedAttributes);
  }

  private void OnClickClearButton()
  {
    for (int index = 0; index < this.attributeToggles.Count; ++index)
      this.attributeToggles[index].ToggleWithoutNotify(false);
  }
}
