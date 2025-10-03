// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TransfersScreen.AdvancedSearch.TransferStatusModal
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

public class TransferStatusModal : MonoBehaviour
{
  public Action<eTransferSearchStatus> OnTransferStatusSelected;
  [SerializeField]
  private Toggle helperRow;
  [SerializeField]
  private Button confirmButton;
  private eTransferSearchStatus selectedStatus;

  public void Populate(eTransferSearchStatus initialSelectedValue)
  {
    Toggle toggle1 = UnityEngine.Object.Instantiate<Toggle>(this.helperRow, this.helperRow.transform.parent);
    toggle1.GetComponentInChildren<TMP_Text>().text = Translation.GetText("any");
    toggle1.onValueChanged.AddListener(new UnityAction<bool>(this.OnSelectAny));
    Toggle toggle2 = UnityEngine.Object.Instantiate<Toggle>(this.helperRow, this.helperRow.transform.parent);
    toggle2.GetComponentInChildren<TMP_Text>().text = Translation.GetText("not-listed");
    toggle2.onValueChanged.AddListener(new UnityAction<bool>(this.OnSelectNotListed));
    Toggle toggle3 = UnityEngine.Object.Instantiate<Toggle>(this.helperRow, this.helperRow.transform.parent);
    toggle3.GetComponentInChildren<TMP_Text>().text = Translation.GetText("loan-listed");
    toggle3.onValueChanged.AddListener(new UnityAction<bool>(this.OnSelectLoanListed));
    Toggle toggle4 = UnityEngine.Object.Instantiate<Toggle>(this.helperRow, this.helperRow.transform.parent);
    toggle4.GetComponentInChildren<TMP_Text>().text = Translation.GetText("transfer-listed");
    toggle4.onValueChanged.AddListener(new UnityAction<bool>(this.OnSelectTransferListed));
    Toggle toggle5 = UnityEngine.Object.Instantiate<Toggle>(this.helperRow, this.helperRow.transform.parent);
    toggle5.GetComponentInChildren<TMP_Text>().text = Translation.GetText("free-agent");
    toggle5.onValueChanged.AddListener(new UnityAction<bool>(this.OnSelectFreeAgent));
    this.helperRow.gameObject.SetActive(false);
    this.confirmButton.onClick.AddListener(new UnityAction(this.OnConfirm));
    switch (initialSelectedValue)
    {
      case eTransferSearchStatus.NotListed:
        toggle2.isOn = true;
        break;
      case eTransferSearchStatus.Listed:
        toggle4.isOn = true;
        break;
      case eTransferSearchStatus.LoanListed:
        toggle3.isOn = true;
        break;
      case eTransferSearchStatus.FreeAgent:
        toggle5.isOn = true;
        break;
      default:
        toggle1.isOn = true;
        break;
    }
  }

  private void OnSelectAny(bool enable)
  {
    if (!enable)
      return;
    this.selectedStatus = eTransferSearchStatus.Any;
  }

  private void OnSelectFreeAgent(bool enable)
  {
    if (!enable)
      return;
    this.selectedStatus = eTransferSearchStatus.FreeAgent;
  }

  private void OnSelectLoanListed(bool enable)
  {
    if (!enable)
      return;
    this.selectedStatus = eTransferSearchStatus.LoanListed;
  }

  private void OnSelectNotListed(bool enable)
  {
    if (!enable)
      return;
    this.selectedStatus = eTransferSearchStatus.NotListed;
  }

  private void OnSelectTransferListed(bool enable)
  {
    if (!enable)
      return;
    this.selectedStatus = eTransferSearchStatus.Listed;
  }

  private void OnConfirm()
  {
    Action<eTransferSearchStatus> transferStatusSelected = this.OnTransferStatusSelected;
    if (transferStatusSelected != null)
      transferStatusSelected(this.selectedStatus);
    ModalController.Instance().CloseModal();
  }
}
