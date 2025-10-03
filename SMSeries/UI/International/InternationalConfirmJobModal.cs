// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.International.InternationalConfirmJobModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.International;

public class InternationalConfirmJobModal : MonoBehaviour
{
  [SerializeField]
  private Image teamImage;
  [SerializeField]
  private TMP_Text description;
  [SerializeField]
  private Button confirmButton;
  [SerializeField]
  private Button cancelButton;
  private System.Action onClickConfirm;

  private void Awake()
  {
    this.confirmButton.onClick.AddListener(new UnityAction(this.OnClickConfirmButton));
    this.cancelButton.onClick.AddListener(new UnityAction(ModalController.Instance().CloseModal));
  }

  public void Populate(InternationalTeam internationalTeam, string message, System.Action onClickConfirm)
  {
    this.onClickConfirm = onClickConfirm;
    this.description.SetText(message);
    ImageController.GetInstance().LoadInternationalTeamImage(internationalTeam, this.teamImage);
  }

  private void OnClickConfirmButton()
  {
    this.confirmButton.interactable = false;
    this.onClickConfirm();
  }
}
