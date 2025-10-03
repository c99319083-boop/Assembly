// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.AutomatedErrorModal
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

public class AutomatedErrorModal : MonoBehaviour
{
  [SerializeField]
  private TMP_InputField inputField;
  [SerializeField]
  private Button cancelButton;
  [SerializeField]
  private Button confirmButton;
  private Action<string> onClickConfirm;
  private System.Action onClickCancel;

  private void Awake()
  {
    this.confirmButton.onClick.AddListener(new UnityAction(this.OnClickConfirmButton));
    this.cancelButton.onClick.AddListener(new UnityAction(this.OnClickCancelButton));
  }

  public void Populate(Action<string> onClickConfirm, System.Action onClickCancel)
  {
    this.onClickConfirm = onClickConfirm;
    this.onClickCancel = onClickCancel;
  }

  private void OnClickConfirmButton()
  {
    global::UI.GetInstance().ShowGenericLoading();
    Action<string> onClickConfirm = this.onClickConfirm;
    if (onClickConfirm == null)
      return;
    onClickConfirm(this.inputField.text ?? "");
  }

  private void OnClickCancelButton()
  {
    System.Action onClickCancel = this.onClickCancel;
    if (onClickCancel == null)
      return;
    onClickCancel();
  }
}
