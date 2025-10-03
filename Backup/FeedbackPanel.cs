// Decompiled with JetBrains decompiler
// Type: FeedbackPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

#nullable disable
public class FeedbackPanel : MonoBehaviour
{
  [SerializeField]
  private Transform CurrentBidsPanel;
  private PlayerData playerData;
  private int permanentTransferInterest;
  private int loanInterest;
  private int loanToBuyInterest;
  private List<string> feedbackStrings = new List<string>();
  private Dictionary<string, string> replacements;
  private TextMeshProUGUI InitialFeedbackText;

  public void DisplayInitialReceivedFeedback(PlayerData data)
  {
    this.SetupPanel(data);
    this.feedbackStrings.Add(this.GetSquadStatusText());
    this.DisplayStrings();
  }

  public void DisplayInitialSentFeedback(PlayerData data)
  {
    this.SetupPanel(data);
    this.AddClubsDesireToSellString();
    this.DisplayDesiredValue();
    this.DisplayStrings();
  }

  private void SetupPanel(PlayerData data)
  {
    this.playerData = data;
    this.replacements = new Dictionary<string, string>();
    this.InitialFeedbackText = this.transform.Find("FeedbackPointsPanel/InitialBidInfo").GetComponent<TextMeshProUGUI>();
    this.SetupReplacementDictionary();
  }

  private void AddClubsDesireToSellString()
  {
    if (this.playerData.IsTransferListed)
      this.feedbackStrings.Add(Translation.GetText("transfer-outgoing-interest4"));
    else if (this.permanentTransferInterest < 20 && this.loanInterest < 20 && this.loanToBuyInterest < 20)
      this.feedbackStrings.Add(Translation.GetText("transfer-outgoing-interest1"));
    else if (this.permanentTransferInterest < 40 && this.loanInterest > 60)
      this.feedbackStrings.Add(Translation.GetText("transfer-outgoing-interest2"));
    else if (this.permanentTransferInterest > 40 && this.permanentTransferInterest < 60)
      this.feedbackStrings.Add(Translation.GetText("transfer-outgoing-interest3"));
    else if (this.permanentTransferInterest > 60 && this.permanentTransferInterest < 80 /*0x50*/)
    {
      this.feedbackStrings.Add(Translation.GetText("transfer-outgoing-interest4"));
    }
    else
    {
      if (this.permanentTransferInterest <= 60)
        return;
      this.feedbackStrings.Add(Translation.GetText("transfer-outgoing-interest5"));
    }
  }

  private void DisplayDesiredValue()
  {
    if (this.permanentTransferInterest > 50)
      this.feedbackStrings.Add(Translation.GetText("transfer-outgoing-value1"));
    else
      this.feedbackStrings.Add(Translation.GetText("transfer-outgoing-value2"));
  }

  private void SetupReplacementDictionary()
  {
    this.replacements.Add("Player Name", this.playerData.Surname);
    this.replacements.Add("Parent Club Name", Club.GetName(this.playerData.ClubId));
    this.replacements.Add("Value", MonetaryHelpers.GetLongValueText((double) TransfersController.instance.PlayerAuction.RequiredBidAmount * 0.75));
    this.replacements.Add("Club Name", Club.GetName(Game.instance.CurrentManagedClubId));
  }

  private void DisplayStrings()
  {
    string originalString = "";
    for (int index = 0; index < this.feedbackStrings.Count; ++index)
    {
      originalString += this.feedbackStrings[index];
      if (index != this.feedbackStrings.Count - 1)
        originalString = originalString + Environment.NewLine + Environment.NewLine;
    }
    this.InitialFeedbackText.text = Translation.TemplateReplace(originalString, this.replacements);
  }

  public void UpdateText(string text) => this.InitialFeedbackText.text = text;

  private string GetSquadStatusText()
  {
    string squadStatusText;
    switch (this.playerData.SquadStatus)
    {
      case ePlayerSquadStatus.None:
      case ePlayerSquadStatus.NotNeeded:
        squadStatusText = Translation.GetText("tranreport-fringe-player");
        break;
      case ePlayerSquadStatus.KeyPlayer:
        squadStatusText = Translation.GetText("tranreport-star-player");
        break;
      case ePlayerSquadStatus.FirstTeam:
        squadStatusText = Translation.GetText("tranreport-firstteam-player");
        break;
      case ePlayerSquadStatus.Rotation:
      case ePlayerSquadStatus.Backup:
        squadStatusText = Translation.GetText(this.playerData.IsGoalKeeper ? "tranreport-backup-keeper" : "tranreport-squad-player");
        break;
      case ePlayerSquadStatus.HotProspect:
        squadStatusText = Translation.GetText("tranreport-prospect-player");
        break;
      case ePlayerSquadStatus.Youngster:
        squadStatusText = Translation.GetText("tranreport-youngster-player");
        break;
      default:
        squadStatusText = (string) null;
        break;
    }
    return squadStatusText;
  }
}
