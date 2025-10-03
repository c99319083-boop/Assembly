// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TerminateLoanModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class TerminateLoanModal : MonoBehaviour
{
  [SerializeField]
  private PlayerCard playerCard;
  [SerializeField]
  private TMP_Text description;
  [SerializeField]
  private TMP_Text terminationCost;
  [SerializeField]
  private TMP_Text currentClubBalance;
  [SerializeField]
  private TMP_Text clubBalanceAfterTermination;
  [SerializeField]
  private Button confirmButton;
  private PlayerData playerData;

  public void Populate(PlayerData playerData)
  {
    this.playerData = playerData;
    this.playerCard.Populate(playerData);
    this.SetDescription();
    this.SetValues();
    if ((int) playerData.ClubIDLoanParent == (int) Game.instance.CurrentManagedClubId)
    {
      this.confirmButton.onClick.AddListener(new UnityAction(this.RecallFromLoan));
    }
    else
    {
      if ((int) playerData.ClubId != (int) Game.instance.CurrentManagedClubId)
        return;
      this.confirmButton.onClick.AddListener(new UnityAction(this.TerminateLoan));
    }
  }

  private void SetDescription()
  {
    string originalString = Translation.GetText("loan-terminate-remain") + "\n";
    string str = Translation.GetText("loan-terminate-penalty") + "\n";
    Dictionary<string, string> replacements = new Dictionary<string, string>()
    {
      {
        "Value",
        MonetaryHelpers.GetLongValueText((double) this.playerData.Contract.Wage)
      },
      {
        "Player Name",
        this.playerData.Name
      },
      {
        "Number",
        this.playerData.LoanWeeksRemaining.ToString()
      }
    };
    this.description.SetText(Translation.TemplateReplace(originalString, replacements) + str.Replace("{Percentage Number}", "50"));
  }

  private void SetValues()
  {
    this.terminationCost.SetText(MonetaryHelpers.GetLongValueText((double) this.playerData.LoanTerminationCost));
    this.currentClubBalance.SetText(MonetaryHelpers.GetLongValueText(Game.instance.CurrentManagedClub.Balance));
    this.clubBalanceAfterTermination.SetText(MonetaryHelpers.GetLongValueText(Game.instance.CurrentManagedClub.Balance - (double) this.playerData.LoanTerminationCost));
  }

  public void TerminateLoan()
  {
    if (Game.instance.CurrentManagedClub.TerminatePlayerLoan(this.playerData))
      this.RefreshUIAfterLoanChanges();
    else
      Helpers.ShowToast(Translation.GetText("chairman-blocks-release"));
  }

  public void RecallFromLoan()
  {
    if (TransfersController.instance.LoanManager.ReturnManager.RecallPlayerFromLoan(this.playerData.Id))
    {
      this.RefreshUIAfterLoanChanges();
      CrashReportLogging.Log($"Recalling Player {this.playerData.Id} from loan");
    }
    else
      Helpers.ShowToast(Translation.GetText("loan-recall-not-allowed"));
  }

  private void RefreshUIAfterLoanChanges()
  {
    ModalController.Instance().CloseModal();
    ModalController.Instance().CloseModal();
    ModalController.Instance().ShowPlayerProfileModal(this.playerData.Id);
  }
}
