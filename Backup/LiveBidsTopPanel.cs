// Decompiled with JetBrains decompiler
// Type: LiveBidsTopPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class LiveBidsTopPanel : MonoBehaviour
{
  [SerializeField]
  private Button closeButton;
  [SerializeField]
  private Sprite continueSprite;

  private void OnEnable() => this.SetupCloseButton();

  public void SetupCloseButton()
  {
    this.closeButton.onClick.RemoveAllListeners();
    this.closeButton.onClick.AddListener(new UnityAction(this.OnClickCloseButton));
  }

  private void OnClickCloseButton()
  {
    ModalController.Instance().CloseModal();
    PlayerProfileHelpers.RefreshPlayerProfile();
  }

  public void SetupReceivedCloseButton(
    GameObject modal,
    bool auctionStillInProgress = false,
    bool bidAccepted = false)
  {
    if (!auctionStillInProgress)
    {
      if (bidAccepted)
      {
        this.closeButton.GetComponent<Image>().sprite = this.continueSprite;
        this.closeButton.GetComponentInChildren<TextMeshProUGUI>().text = Translation.GetText("continue");
      }
      else
        this.closeButton.GetComponentInChildren<TextMeshProUGUI>().text = Translation.GetText("exit");
      this.closeButton.onClick.RemoveAllListeners();
      this.closeButton.onClick.AddListener(new UnityAction(ModalController.Instance().CloseModal));
      BackButtonAction.SetBackBtnFunction(new System.Action(ModalController.Instance().CloseModal));
    }
    else
    {
      this.closeButton.GetComponentInChildren<TextMeshProUGUI>().text = Translation.GetText("end-auction");
      this.closeButton.onClick.RemoveAllListeners();
      this.closeButton.onClick.AddListener(new UnityAction(modal.GetComponent<LiveBidsReceivedController>().EndAuctionPopUp));
      BackButtonAction.SetBackBtnFunction(new System.Action(modal.GetComponent<LiveBidsReceivedController>().EndAuctionPopUp));
    }
  }

  public void ToggleExitButton(bool enabled) => this.closeButton.interactable = enabled;
}
