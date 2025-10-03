// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TransfersScreen.AdvancedSearch.AttributeModal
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
namespace SMSeries.UI.TransfersScreen.AdvancedSearch;

public class AttributeModal : MonoBehaviour
{
  private const int MaxAttributes = 5;
  public Action<List<AttributeSearch>> OnAttributesSelected;
  [SerializeField]
  private AttributeSelectPanel attributeSelectPanel;
  [SerializeField]
  private Button addButton;
  [SerializeField]
  private Button clearButton;
  [SerializeField]
  private TMP_Text selectedAttributesCount;
  [SerializeField]
  private AttributeRow helperRow;
  private List<AttributeRow> selectedAttributeRows = new List<AttributeRow>();
  [SerializeField]
  private GameObject noData;
  [SerializeField]
  private Button confirmButton;
  private List<AttributeSearch> selectedAttributes;

  public void Populate(List<AttributeSearch> previouslySelectedAttributes = null)
  {
    this.selectedAttributes = previouslySelectedAttributes;
    this.PopulateSelectedAttributes(previouslySelectedAttributes);
    this.selectedAttributesCount.SetText("{0}/{1}", (float) this.selectedAttributes.Count, 5f);
    this.attributeSelectPanel.Populate(this.selectedAttributes);
    this.attributeSelectPanel.OnAttributesSelected += new Action<List<AttributeSearch>>(this.PopulateSelectedAttributes);
    this.addButton.onClick.AddListener(new UnityAction(this.OnClickAddAttributesButton));
    this.clearButton.onClick.AddListener(new UnityAction(this.OnClickClearButton));
    this.confirmButton.onClick.AddListener(new UnityAction(this.OnClickConfirmButton));
    this.helperRow.gameObject.SetActive(false);
  }

  private void PopulateSelectedAttributes(List<AttributeSearch> selectedAttributes)
  {
    this.RemoveExistingRows();
    this.selectedAttributesCount.SetText("{0}/{1}", (float) selectedAttributes.Count, 5f);
    for (int index = 0; index < selectedAttributes.Count; ++index)
    {
      AttributeRow attributeRow = UnityEngine.Object.Instantiate<AttributeRow>(this.helperRow, this.helperRow.transform.parent);
      attributeRow.Populate(selectedAttributes[index]);
      attributeRow.OnClickClear += new Action<int>(this.RemoveAttribute);
      this.selectedAttributeRows.Add(attributeRow);
    }
    this.noData.SetActive(selectedAttributes.Count <= 0);
  }

  private void RemoveAttribute(int attributeID)
  {
    for (int index = 0; index < this.selectedAttributeRows.Count; ++index)
    {
      if (this.selectedAttributeRows[index].AttributeID == attributeID)
      {
        AttributeRow selectedAttributeRow = this.selectedAttributeRows[index];
        this.selectedAttributeRows.Remove(this.selectedAttributeRows[index]);
        UnityEngine.Object.Destroy((UnityEngine.Object) selectedAttributeRow.gameObject);
      }
    }
    for (int index = 0; index < this.selectedAttributes.Count; ++index)
    {
      if (this.selectedAttributes[index].attributeID == attributeID)
        this.selectedAttributes.Remove(this.selectedAttributes[index]);
    }
  }

  private void RemoveExistingRows()
  {
    for (int index = 0; index < this.selectedAttributeRows.Count; ++index)
      UnityEngine.Object.Destroy((UnityEngine.Object) this.selectedAttributeRows[index].gameObject);
    this.selectedAttributeRows.Clear();
  }

  private void OnClickAddAttributesButton()
  {
    this.attributeSelectPanel.EnablePanel(this.selectedAttributes);
    this.attributeSelectPanel.gameObject.SetActive(true);
  }

  private void OnClickClearButton()
  {
    this.RemoveExistingRows();
    this.selectedAttributes.Clear();
  }

  private void OnClickConfirmButton()
  {
    if (this.attributeSelectPanel.gameObject.activeInHierarchy)
    {
      this.attributeSelectPanel.gameObject.SetActive(false);
    }
    else
    {
      Action<List<AttributeSearch>> attributesSelected = this.OnAttributesSelected;
      if (attributesSelected != null)
        attributesSelected(this.selectedAttributes);
      ModalController.Instance().CloseModal();
    }
  }
}
