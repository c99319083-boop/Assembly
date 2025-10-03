// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TransfersScreen.AdvancedSearch.ContractExpiryModal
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

public class ContractExpiryModal : MonoBehaviour
{
  public Action<ContractSearchEnquiry> OnExpiryLengthSelected;
  [SerializeField]
  private Slider slider;
  [SerializeField]
  private TMP_Text valueText;
  [SerializeField]
  private Button decreaseButton;
  [SerializeField]
  private Button increaseButton;
  [SerializeField]
  private Button confirmButton;

  public void Populate()
  {
    this.slider.value = 0.0f;
    this.slider.minValue = 0.0f;
    this.slider.maxValue = 4f;
    this.valueText.text = ContractLengthSearch.GetContractSearchStringFromSliderVal((int) this.slider.value);
    this.slider.onValueChanged.AddListener(new UnityAction<float>(this.OnSliderValueChanged));
    this.decreaseButton.onClick.AddListener(new UnityAction(this.OnClickDecrease));
    this.increaseButton.onClick.AddListener(new UnityAction(this.OnClickIncrease));
    this.confirmButton.onClick.AddListener(new UnityAction(this.OnClickConfirm));
  }

  private void OnSliderValueChanged(float value)
  {
    this.valueText.text = ContractLengthSearch.GetContractSearchStringFromSliderVal((int) value);
  }

  private void OnClickDecrease()
  {
    if ((double) this.slider.value == (double) this.slider.minValue)
      return;
    --this.slider.value;
  }

  private void OnClickIncrease()
  {
    if ((double) this.slider.value == (double) this.slider.maxValue)
      return;
    ++this.slider.value;
  }

  private void OnClickConfirm()
  {
    Action<ContractSearchEnquiry> expiryLengthSelected = this.OnExpiryLengthSelected;
    if (expiryLengthSelected != null)
      expiryLengthSelected((ContractSearchEnquiry) this.slider.value);
    ModalController.Instance().CloseModal();
  }
}
