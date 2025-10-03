// Decompiled with JetBrains decompiler
// Type: PlayerFormPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

#nullable disable
public class PlayerFormPanel : MonoBehaviour
{
  [SerializeField]
  private GameObject statusBanner;
  [SerializeField]
  private TMP_Text form;
  [SerializeField]
  private TMP_Text squadStatus;
  [SerializeField]
  private TMP_Text future;
  [SerializeField]
  private TMP_Text transferStatus;
  [SerializeField]
  private TMP_Text interestedClubs;
  private PlayerData playerData;

  public void Populate(PlayerData playerData)
  {
    this.playerData = playerData;
    this.form.text = string.Join(" ", ((IEnumerable<int>) playerData.RecentForm).Select<int, string>((Func<int, string>) (x => $"<color=#{FixtureKitHelper.ColorToHex(App.instance.getColourForText((float) x))}>{x}</color>")));
    this.squadStatus.text = playerData.IsFreeAgent ? Translation.GetText("free-agent") : PlayerSquadStatus.GetStatusString(playerData.SquadStatus);
    this.DrawTransferStatusPanel();
    this.future.text = this.GetFutureText();
    this.transferStatus.text = this.GetTransferStatusText();
    this.interestedClubs.text = this.GetInterestedClubsString();
  }

  private string GetInterestedClubsString()
  {
    string interestedClubsString = Translation.GetText("None");
    LoanBid loanBid = TransfersController.instance.LoanManager.LoanBidFromClubForPlayer((int) Game.instance.CurrentManagedClub.ClubID, this.playerData.Id);
    List<TransferBid> transferBidList = TransfersController.instance.TransferBidManager.UnprocessedBidForPlayer(this.playerData.Id);
    if (transferBidList.Count > 0)
    {
      for (int index = 0; index < transferBidList.Count; ++index)
        interestedClubsString = index != 0 ? $"{interestedClubsString}, {Club.GetName(transferBidList[index].ClubBidFromId)}" : Club.GetName(transferBidList[index].ClubBidFromId);
    }
    else if (loanBid != null)
      interestedClubsString = Club.GetName(loanBid.ClubBidFromId);
    return interestedClubsString;
  }

  private string GetFutureText()
  {
    PlayerConcern seriousConcernIfExists = PlayerConcernsManager.GetSeriousConcernIfExists(this.playerData);
    if (seriousConcernIfExists != null)
      return Translation.GetText(seriousConcernIfExists.GetReasonTextID(this.playerData));
    return this.playerData.Concerns.ClubStatus.IsHappy ? Translation.GetText(this.playerData.Concerns.ClubStatus.GetReasonTextID(this.playerData)) : "-";
  }

  private string GetTransferStatusText()
  {
    if (this.playerData.IsFreeAgent)
      return Translation.GetText("free-agent");
    if (this.playerData.IsOnTransferList)
      return Translation.GetText("transfer-listed");
    return this.playerData.IsOnLoanList ? Translation.GetText("loan-listed") : Translation.GetText("randev-PG-MUNMHF-0");
  }

  private void DrawTransferStatusPanel()
  {
    this.statusBanner.SetActive(true);
    TextMeshProUGUI componentInChildren = this.statusBanner.GetComponentInChildren<TextMeshProUGUI>();
    if (this.playerData.IsFreeAgent)
      componentInChildren.text = Translation.GetText("free-agent");
    else if (TransfersController.instance.GetPendingTransfer(this.playerData.Id) != null)
      componentInChildren.text = Translation.GetText("transfer-pending");
    else if (this.playerData.IsOnTransferList)
      componentInChildren.text = Translation.GetText("transfer-listed");
    else if (this.playerData.IsOnLoanList)
      componentInChildren.text = Translation.GetText("loan-listed");
    else if (this.playerData.IsOnLoan)
    {
      componentInChildren.text = $"{Translation.GetText("on-loan-from")} {Club.GetName(this.playerData.ClubIDLoanParent)}{Environment.NewLine}";
      string str1 = Translation.GetText("loan-ends").Replace("{Date}", TimeDateHelpers.FormatShortDateForVersion(this.playerData.LoanReturnDate));
      componentInChildren.text += str1;
      if (this.playerData.OptionToBuyFee <= 0)
        return;
      string str2 = (" ; " + Translation.GetText("agree-trans-fee")).Replace("{Cost}", MonetaryHelpers.GetLongValueText((double) this.playerData.OptionToBuyFee));
      componentInChildren.text += str2;
    }
    else
      this.statusBanner.SetActive(false);
  }
}
