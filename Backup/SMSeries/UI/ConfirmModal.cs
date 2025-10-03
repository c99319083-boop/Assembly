// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ConfirmModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class ConfirmModal : MonoBehaviour
{
  [SerializeField]
  private TMP_Text title;
  [SerializeField]
  private TMP_Text description;
  [SerializeField]
  private Button closeButton;
  [SerializeField]
  private Button confirmButton;
  [SerializeField]
  private Button cancelButton;
  private System.Action onClickConfirm;
  private System.Action onClickCancel;

  private void Awake()
  {
    this.confirmButton.onClick.AddListener(new UnityAction(this.OnClickConfirmButton));
    this.cancelButton.onClick.AddListener(new UnityAction(this.OnClickCancelButton));
    this.closeButton.onClick.AddListener(new UnityAction(this.OnClickCloseButton));
  }

  public void Populate(
    string title,
    string description,
    System.Action onClickConfirm,
    string confirmText = "")
  {
    this.onClickConfirm = onClickConfirm;
    this.title.SetText(title);
    this.description.SetText(description);
    this.confirmButton.GetComponentInChildren<TMP_Text>().SetText(string.IsNullOrEmpty(confirmText) ? Translation.GetText("confirm") : confirmText);
  }

  public void Populate(
    string title,
    string description,
    System.Action onClickConfirm,
    System.Action onClickCancel,
    string confirmText = "")
  {
    this.onClickConfirm = onClickConfirm;
    this.onClickCancel = onClickCancel;
    this.title.SetText(title);
    this.description.SetText(description);
    this.confirmButton.GetComponentInChildren<TMP_Text>().SetText(string.IsNullOrEmpty(confirmText) ? Translation.GetText("confirm") : confirmText);
  }

  public void HideCloseButtons()
  {
    this.cancelButton.gameObject.SetActive(false);
    this.closeButton.gameObject.SetActive(false);
  }

  private void OnClickConfirmButton()
  {
    this.confirmButton.interactable = false;
    this.onClickConfirm();
  }

  private void OnClickCancelButton()
  {
    System.Action onClickCancel = this.onClickCancel;
    if (onClickCancel != null)
      onClickCancel();
    ModalController.Instance().CloseModal();
  }

  private void OnClickCloseButton()
  {
    System.Action onClickCancel = this.onClickCancel;
    if (onClickCancel == null)
      return;
    onClickCancel();
  }
}
