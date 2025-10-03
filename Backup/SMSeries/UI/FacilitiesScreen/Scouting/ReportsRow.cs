// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.FacilitiesScreen.Scouting.ReportsRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.FacilitiesScreen.Scouting;

public class ReportsRow : MonoBehaviour
{
  [SerializeField]
  private PlayerPotential potential;
  [SerializeField]
  private Image developmentIcon;
  [SerializeField]
  private TMP_Text compatibility;
  [SerializeField]
  private TMP_Text transferStatus;
  [SerializeField]
  private TMP_Text date;
  [SerializeField]
  private TMP_Text playerAge;
  [SerializeField]
  private TMP_Text playerValue;
  [SerializeField]
  private PlayerCard playerCard;
  [SerializeField]
  private Button viewReportButton;
  [SerializeField]
  private Button deleteButton;
  private ScoutSearchPlayer scoutedPlayer;
  private PlayerData playerData;
  public Action<ReportsRow> OnDeleteRow;

  public void Populate(ScoutSearchPlayer player, DateTime reportDate)
  {
    this.scoutedPlayer = player;
    this.playerData = Game.playerData(player.playerid);
    this.playerCard.Populate(this.playerData);
    this.PopulatePlayerDetails();
    this.PopulatePotential();
    this.PopulatePlayerImprovement();
    this.PopulateCompatibility();
    this.PopulateTransferStatus();
    this.PopulateReportFeatures(reportDate);
    this.transform.SetAsFirstSibling();
    this.gameObject.SetActive(true);
  }

  private void PopulateReportFeatures(DateTime reportDate)
  {
    this.date.SetText(TimeDateHelpers.FormatShorterDateForVersion(reportDate));
    this.viewReportButton.onClick.AddListener(new UnityAction(this.OnClickViewReport));
    this.deleteButton.onClick.AddListener(new UnityAction(this.OnClickDelete));
  }

  private void PopulatePlayerDetails()
  {
    this.playerAge.SetText("{0}", (float) this.playerData.Age);
    this.playerValue.SetText(MonetaryHelpers.GetValueText((double) this.playerData.Value));
  }

  private void PopulatePlayerImprovement()
  {
    this.developmentIcon.sprite = this.playerData.RatingState.GetImage();
  }

  private void PopulatePotential()
  {
    this.potential.Populate(this.playerData, this.scoutedPlayer.predictedPotential);
  }

  private void PopulateCompatibility()
  {
    this.compatibility.SetText(Translation.TemplateReplace(RGYBCodeHelpers.GetCompatiblityForClub(Game.CurrentUserClubData, this.playerData).GetTranslation(), new Dictionary<string, string>()
    {
      {
        "Player Name",
        this.playerData.ShortName
      },
      {
        "Club Name",
        Game.CurrentUserClubData.GetName()
      }
    }));
  }

  private void PopulateTransferStatus()
  {
    int clubId = (int) this.playerData.ClubId;
    this.transferStatus.text = clubId == -1 || !this.playerData.IsTransferListed ? (clubId == -1 || !TransfersController.instance.LoanManager.IsPlayerOnLoanList(this.playerData) ? (clubId != -1 ? Translation.GetText("not-listed") : Translation.GetText("free-agent")) : Translation.GetText("loan-listed")) : Translation.GetText("transfer-listed");
  }

  private void OnClickViewReport()
  {
    ModalController.Instance().ShowPlayerProfileModal(this.scoutedPlayer.playerid, PlayerProfileBase.PlayerTabs.Report);
    AnalyticsController.LogEvent("scoutReportView");
  }

  private void OnClickDelete()
  {
    this.scoutedPlayer.deleted = true;
    AnalyticsController.LogEvent("scoutReportDelete");
    this.OnDeleteRow(this);
    UnityEngine.Object.Destroy((UnityEngine.Object) this.gameObject);
  }

  public void Filter(FilterSettings filters)
  {
    this.gameObject.SetActive(!this.ShouldDisablePlayer(filters));
  }

  private bool ShouldDisablePlayer(FilterSettings filters)
  {
    if (filters.minAge != 0 && this.playerData.Age < filters.minAge || filters.maxAge != 0 && this.playerData.Age > filters.maxAge || filters.position != 0 && this.playerData.PreferredPosition != filters.position || filters.minValue != 0.0 && (double) this.playerData.Value < filters.minValue || filters.maxValue != 0.0 && (double) this.playerData.Value > filters.maxValue || filters.rating != 0 && this.playerData.DisplayRating < filters.rating || filters.potential != 0 && this.scoutedPlayer.predictedPotential.Lower < filters.potential)
      return true;
    if (filters.interested == 0)
      return false;
    bool transferToClub = this.playerData.IsWillingToTransferToClub(Game.GetCurrentUserClubID());
    return filters.interested != 1 ? transferToClub : !transferToClub;
  }
}
