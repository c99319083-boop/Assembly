// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ImproveModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class ImproveModal : MonoBehaviour
{
  [SerializeField]
  private Button yesButton;
  [SerializeField]
  private Button noButton;

  private void Start()
  {
    this.yesButton.onClick.AddListener(new UnityAction(this.OnClickYesButton));
    this.noButton.onClick.AddListener(new UnityAction(this.OnClickNoButton));
  }

  private void OnClickYesButton()
  {
    ModalController.Instance().CloseModal();
    ModalController.Instance().ShowFeedbackModal();
  }

  private void OnClickNoButton() => ModalController.Instance().CloseModal();
}
