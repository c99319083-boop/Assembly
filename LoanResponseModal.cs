// Decompiled with JetBrains decompiler
// Type: LoanResponseModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class LoanResponseModal : MonoBehaviour
{
  [SerializeField]
  private PlayerCard playerCard;
  [SerializeField]
  private TMP_Text bidInfo;
  [SerializeField]
  private Button acceptButton;
  [SerializeField]
  private Button rejectButton;
  private PlayerData playerData;
  private LoanBid loanBid;

  public void Populate(PlayerData playerData, LoanBid loanBid)
  {
    this.playerData = playerData;
    this.loanBid = loanBid;
    this.playerCard.Populate(playerData);
    this.PopulateBidInfoPanel();
    this.acceptButton.onClick.AddListener(new UnityAction(this.OnClickAcceptLoanBid));
    this.rejectButton.onClick.AddListener(new UnityAction(this.OnClickRejectLoanBid));
  }

  private void PopulateBidInfoPanel()
  {
    Dictionary<string, string> replacements = new Dictionary<string, string>()
    {
      {
        "Club From Name",
        $"<color=#EFAD3F>{Club.GetName(this.loanBid.ClubBidFromId)}</color>"
      },
      {
        "Player Name",
        $"<color=#EFAD3F>{this.playerData.GetSurname()}</color>"
      },
      {
        "Player Surname",
        $"<color=#EFAD3F>{this.playerData.GetSurname()}</color>"
      }
    };
    this.bidInfo.SetText(Translation.TemplateReplace(Translation.GetText("msg-loan-bid-received-1b"), replacements));
  }

  private void OnClickAcceptLoanBid()
  {
    TransfersController.instance.LoanManager.acceptLoanBid(this.loanBid);
    Helpers.ShowToast(Translation.GetText("bid-accepted"));
    Messages.RefreshMessages();
    PlayerProfileHelpers.RefreshPlayerProfile();
    ModalController.Instance().CloseModal();
  }

  private void OnClickRejectLoanBid()
  {
    TransfersController.instance.LoanManager.RejectLoanBidForPlayerFromClub((int) this.loanBid.ClubBidFromId, this.playerData.Id);
    Helpers.ShowToast(Translation.GetText("bid-rejected"));
    Messages.RefreshMessages();
    PlayerProfileHelpers.RefreshPlayerProfile();
    ModalController.Instance().CloseModal();
  }
}
