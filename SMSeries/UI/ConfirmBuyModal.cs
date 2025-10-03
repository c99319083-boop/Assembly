// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ConfirmBuyModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class ConfirmBuyModal : MonoBehaviour
{
  [SerializeField]
  private Button cancelButton;
  [SerializeField]
  private Button confirmButton;
  [SerializeField]
  private TMP_Text description;
  [SerializeField]
  private Image image;
  private Action<string> confirmClickedCallback;
  private string productID;

  private void Awake()
  {
    this.cancelButton.onClick.AddListener(new UnityAction(this.CancelClicked));
    this.confirmButton.onClick.AddListener(new UnityAction(this.ConfirmClicked));
  }

  public void Populate(
    string productID,
    string productName,
    long cost,
    Sprite productImage,
    Action<string> callback)
  {
    this.productID = productID;
    this.description.SetText(productName);
    this.image.sprite = productImage;
    this.confirmButton.GetComponentInChildren<TextMeshProUGUI>().text = string.Format("{0:#,###0}", (object) cost);
    this.confirmClickedCallback = callback;
  }

  private void ConfirmClicked()
  {
    Action<string> confirmClickedCallback = this.confirmClickedCallback;
    if (confirmClickedCallback == null)
      return;
    confirmClickedCallback(this.productID);
  }

  private void CancelClicked() => ModalController.Instance().CloseModal();
}
