// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ContractResultPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class ContractResultPanel : MonoBehaviour
{
  private const string SuccessfulAnimation = "ContractAccepted";
  private const string UnsuccessfulAnimation = "ContractRefused";
  public static System.Action OnCloseModal;
  [SerializeField]
  private PlayerCard playerCard;
  [SerializeField]
  private Animator contractResultAnimation;
  [SerializeField]
  private Image userClubBadge;
  [SerializeField]
  private Button continueButton;
  private bool successfulResult;

  private void OnEnable() => global::UI.GetInstance().backButtonEnabled = false;

  private void OnDisable()
  {
    global::UI.GetInstance().backButtonEnabled = true;
    ContractResultPanel.OnCloseModal = (System.Action) null;
  }

  public void Populate(PlayerData playerData, bool successfulResult)
  {
    this.successfulResult = successfulResult;
    this.playerCard.Populate(playerData);
    ImageController.GetInstance().LoadImage((int) Game.instance.CurrentManagedClubId, this.userClubBadge, ImageType.Club);
    this.continueButton.onClick.AddListener(new UnityAction(this.OnClickContinueButton));
    this.PlayAnimation(successfulResult ? "ContractAccepted" : "ContractRefused");
  }

  private void OnClickContinueButton()
  {
    if (ContractResultPanel.OnCloseModal != null)
    {
      System.Action onCloseModal = ContractResultPanel.OnCloseModal;
      if (onCloseModal == null)
        return;
      onCloseModal();
    }
    else
    {
      if (this.successfulResult)
        global::UI.GetInstance().ChangeScreen(9, forceRedraw: true);
      ModalController.Instance().CloseAllModals();
    }
  }

  private void PlayAnimation(string animation)
  {
    this.contractResultAnimation.gameObject.SetActive(true);
    this.contractResultAnimation.Play(animation);
  }
}
