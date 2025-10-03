// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TransfersScreen.AdvancedSearch.ChemistryStatusModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.TransfersScreen.AdvancedSearch;

public class ChemistryStatusModal : MonoBehaviour
{
  public Action<ChemistrySearchStatus> OnChemistryStatusSelected;
  [SerializeField]
  private Toggle helperRow;
  [SerializeField]
  private Button confirmButton;
  private ChemistrySearchStatus selectedStatus;

  public void Populate(ChemistrySearchStatus initialSelectedValue)
  {
    this.selectedStatus = initialSelectedValue;
    this.CreateToggle(ChemistrySearchStatus.Any);
    this.CreateToggle(ChemistrySearchStatus.MediumOrHigh);
    this.CreateToggle(ChemistrySearchStatus.High);
    this.helperRow.gameObject.SetActive(false);
    this.confirmButton.onClick.AddListener(new UnityAction(this.OnConfirm));
  }

  private void CreateToggle(ChemistrySearchStatus statusValue)
  {
    Toggle toggle = UnityEngine.Object.Instantiate<Toggle>(this.helperRow, this.helperRow.transform.parent);
    toggle.GetComponentInChildren<TMP_Text>().text = statusValue.GetTranslation();
    toggle.isOn = this.selectedStatus == statusValue;
    toggle.onValueChanged.AddListener((UnityAction<bool>) (isOn =>
    {
      if (!isOn)
        return;
      this.selectedStatus = statusValue;
    }));
  }

  private void OnConfirm()
  {
    Action<ChemistrySearchStatus> chemistryStatusSelected = this.OnChemistryStatusSelected;
    if (chemistryStatusSelected != null)
      chemistryStatusSelected(this.selectedStatus);
    ModalController.Instance().CloseModal();
  }
}
