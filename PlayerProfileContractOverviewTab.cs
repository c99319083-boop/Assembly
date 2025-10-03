// Decompiled with JetBrains decompiler
// Type: PlayerProfileContractOverviewTab
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

#nullable disable
public class PlayerProfileContractOverviewTab : MonoBehaviour
{
  private PlayerData playerData;
  private PlayerProfileContractScreenNew contractScreen;
  private GameObject keyPointsPanel;
  private GameObject keyPointHelper;
  private string temporaryText;
  private short managedClubId;
  private ContractInfo contractInfo;

  public void DrawContractOverviewTab(PlayerData data)
  {
    this.playerData = data;
    this.contractInfo = ContractInfo.GetDefaultNewContractDemands(this.playerData);
    this.InitialiseOverviewTab();
    this.DrawDetailsPanel();
    this.DrawSquadStatusPanel();
    this.DrawExpiryPanel();
  }

  private void InitialiseOverviewTab()
  {
    this.contractScreen = this.transform.parent.GetComponent<PlayerProfileContractScreenNew>();
    this.gameObject.SetActive(true);
    this.keyPointsPanel = this.transform.Find("SellingPoints").gameObject;
    this.keyPointHelper = this.transform.Find("SellingPoints/Point1").gameObject;
    this.managedClubId = Game.GetCurrentUserClubID();
  }

  private void DrawDetailsPanel() => this.DrawKeyPoints();

  private void DrawKeyPoints()
  {
    this.ClearKeyPoints();
    if ((int) this.playerData.ClubId == (int) Game.instance.CurrentManagedClubId)
      this.DrawOwnPlayerContent();
    else if (!this.playerData.IsFreeAgent)
      this.DrawNotOwnPlayerContent();
    this.DrawPlayerCommonContent();
  }

  private void ClearKeyPoints()
  {
    foreach (Transform transform in this.keyPointsPanel.transform)
    {
      if (transform.name.Contains("(Clone)"))
        UnityEngine.Object.Destroy((UnityEngine.Object) transform.gameObject);
    }
  }

  private void DrawOwnPlayerContent()
  {
    this.DrawLoyaltyText();
    this.DrawHandlingPressureText();
    this.DrawAmbitionText();
  }

  private void DrawLoyaltyText()
  {
    this.temporaryText = this.playerData.Loyalty != AttributeDiscreteValue.High ? (this.playerData.Loyalty != AttributeDiscreteValue.Low ? Translation.GetText("medium-loyalty") : Translation.GetText("low-loyalty")) : Translation.GetText("high-loyalty");
    this.CreateKeyPointRow(this.temporaryText);
  }

  private void DrawHandlingPressureText()
  {
    this.temporaryText = this.playerData.HandlingPressure != AttributeDiscreteValue.High ? (this.playerData.HandlingPressure != AttributeDiscreteValue.Low ? Translation.GetText("medium-pressure") : Translation.GetText("low-pressure")) : Translation.GetText("high-pressure");
    this.CreateKeyPointRow(this.temporaryText);
  }

  private void DrawAmbitionText()
  {
    this.temporaryText = this.playerData.Ambition != AttributeDiscreteValue.High ? (this.playerData.Ambition != AttributeDiscreteValue.Low ? Translation.GetText("medium-ambition") : Translation.GetText("low-ambition")) : Translation.GetText("high-ambition");
    this.CreateKeyPointRow(this.temporaryText);
  }

  private void DrawNotOwnPlayerContent()
  {
    if (Game.clubData(this.playerData.ClubId).AreBitterRivals(Game.instance.CurrentManagedClubId))
      this.DrawClubRivalsText();
    else
      this.DrawNotRivalsText();
  }

  private void DrawClubRivalsText()
  {
    this.CreateKeyPointRow(Translation.GetText("tranreport-rivals"));
  }

  private void DrawNotRivalsText()
  {
    if (this.playerData.WillTalkToClub(this.managedClubId))
      this.CreateKeyPointRow(Translation.GetText("tranreport-keen"));
    else
      this.CreateKeyPointRow(Translation.GetText("tranreport-notinterested"));
  }

  private void DrawPlayerCommonContent()
  {
    if (this.playerData.HasClub)
    {
      this.DrawSquadStatusText();
      if (this.playerData.IsTransferListed)
        this.DrawTransferListedText();
      else
        this.DrawContractRelatedText();
    }
    this.DrawWageText();
  }

  private void DrawSquadStatusText()
  {
    if (this.playerData.IsOnLoan)
      this.temporaryText = Translation.TemplateReplace(Translation.GetText("tranreport-onloan-player"), new Dictionary<string, string>()
      {
        {
          "Club Name",
          Club.GetName(this.playerData.ClubIDLoanParent)
        }
      });
    else
      this.temporaryText = this.contractScreen.GetSquadStatusText();
    this.CreateKeyPointRow(this.temporaryText);
  }

  private void DrawTransferListedText()
  {
    this.temporaryText = !Game.clubData(this.playerData.ClubId).squad.SquadTopPlayers.Contains(this.playerData.Id, 5) ? ((int) this.playerData.ClubId != (int) this.managedClubId ? Translation.GetText("tranreport-listed") : Translation.GetText("transfer-listed")) : ((int) this.playerData.ClubId != (int) this.managedClubId ? Translation.GetText("tranreport-star-listed") : Translation.GetText("moral-transfer-listed"));
    this.CreateKeyPointRow(this.temporaryText);
  }

  private void DrawContractRelatedText()
  {
    int remainingDays = (int) this.playerData.Contract.RemainingDays;
    if ((int) this.playerData.ClubId != (int) this.managedClubId)
    {
      if (this.playerData.IsTransferBanned)
        this.CreateKeyPointRow(Translation.GetText("tranreport-recently-moved"));
      else if (remainingDays >= 1460)
      {
        this.CreateKeyPointRow(Translation.GetText("tranreport-long-contract"));
      }
      else
      {
        if (remainingDays >= 365)
          return;
        this.CreateKeyPointRow(Translation.GetText("tranreport-low-contract"));
      }
    }
    else
      this.CreateKeyPointRow(Translation.GetText("tranreport-contract"));
  }

  private void DrawWageText()
  {
    if (this.playerData.IsOwnedByManagedClub && !this.playerData.WillPlayerRenewContract())
      this.CreateKeyPointRow(Translation.GetText("player-will-not-discuss-contract"));
    else
      this.CreateKeyPointRow(Translation.GetText("tranreport-wage"));
  }

  private void CreateKeyPointRow(string text, DateTime returnDate = default (DateTime))
  {
    Club currentUserClubData = Game.CurrentUserClubData;
    GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.keyPointHelper, this.keyPointsPanel.transform, false);
    gameObject.SetActive(true);
    gameObject.GetComponent<TextMeshProUGUI>().text = Translation.TemplateReplace(text, new Dictionary<string, string>()
    {
      {
        "Player Name",
        this.playerData.GetSurname()
      },
      {
        "Club Name 1",
        currentUserClubData.Name
      },
      {
        "Club Name",
        Club.GetName(this.playerData.ClubId)
      },
      {
        "Club Name 2",
        currentUserClubData.Name
      },
      {
        "Contract Remaining",
        Helpers.GetTimeRemaining(Game.instance.CurrentDate, this.playerData.Contract.ExpiryDate)
      },
      {
        "Wage",
        MonetaryHelpers.GetLongValueText(this.contractInfo.GetNegotiationWageForUserManager(this.playerData))
      },
      {
        "Fee",
        MonetaryHelpers.GetLongValueText((double) (int) this.playerData.CalculateTotalSigningFee(this.managedClubId))
      },
      {
        "Date",
        TimeDateHelpers.FormatShortDateForVersion(returnDate)
      }
    });
  }

  private void DrawSquadStatusPanel()
  {
    this.transform.Find("Top/SquadStatus/ContentTextGray").GetComponent<TextMeshProUGUI>().text = PlayerSquadStatus.GetStatusString(this.playerData.SquadStatus);
    if ((int) this.playerData.ClubId == (int) this.managedClubId)
    {
      this.transform.Find("Top/SquadStatus/SquadStatusChangeHeader").GetComponent<TextMeshProUGUI>().text = Translation.GetText("change-squad-status");
      List<ePlayerSquadStatus> availableSquadStatuses = PlayerSquadStatus.GetAvailableSquadStatuses(this.playerData, PlayerSquadStatus.Mode.OwnPlayer);
      if (!availableSquadStatuses.Contains(this.playerData.SquadStatus))
        availableSquadStatuses.Add(this.playerData.SquadStatus);
      this.transform.Find("Top/SquadStatus/SquadStatus").GetComponent<SquadStatusDropdown>().Init(availableSquadStatuses, this.playerData.SquadStatus, (Action<ePlayerSquadStatus>) (newSquadStatus =>
      {
        this.playerData.SetSquadStatus(newSquadStatus);
        this.DrawKeyPoints();
        EventSystemTriggers.UpdatedSquadStatus(this.playerData.Id, newSquadStatus);
        this.transform.Find("Top/SquadStatus/ContentTextGray").GetComponent<TextMeshProUGUI>().text = PlayerSquadStatus.GetStatusString(this.playerData.SquadStatus);
      }));
    }
    else if (this.playerData.IsFreeAgent)
    {
      this.transform.Find("Top/SquadStatus").gameObject.SetActive(false);
    }
    else
    {
      this.transform.Find("Top/SquadStatus/SquadStatusChangeHeader").gameObject.SetActive(false);
      this.transform.Find("Top/SquadStatus/SquadStatus").gameObject.SetActive(false);
    }
  }

  private void DrawExpiryPanel()
  {
    if (this.playerData.HasClub)
    {
      this.transform.Find("Top/Expires/Description").GetComponent<TextMeshProUGUI>().text = Helpers.GetTimeRemaining(Game.instance.CurrentDate, this.playerData.Contract.ExpiryDate);
      this.transform.Find("Top/Expires/Wages").GetComponent<TextMeshProUGUI>().text = $"{MonetaryHelpers.GetValueText((double) this.playerData.Contract.Wage)} {Translation.GetText("per-week")}";
      this.transform.Find("Top/Expires/ContentTextGray").GetComponent<TextMeshProUGUI>().text = TimeDateHelpers.FormatShortDateForVersion(this.playerData.Contract.ExpiryDate);
    }
    else
    {
      this.transform.Find("Top/Expires/Description").GetComponent<TextMeshProUGUI>().text = Translation.GetText("free-agent");
      this.transform.Find("Top/Expires/Wages").GetComponent<TextMeshProUGUI>().text = string.Empty;
      this.transform.Find("Top/Expires/ContentTextGray").GetComponent<TextMeshProUGUI>().text = string.Empty;
    }
  }
}
