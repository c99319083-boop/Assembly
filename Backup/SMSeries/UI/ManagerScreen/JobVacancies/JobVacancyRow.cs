// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ManagerScreen.JobVacancies.JobVacancyRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.ManagerScreen.JobVacancies;

public class JobVacancyRow : MonoBehaviour
{
  [Header("Team Info")]
  [SerializeField]
  private TMP_Text teamName;
  [SerializeField]
  private Image teamIcon;
  [SerializeField]
  private Image leagueIcon;
  [SerializeField]
  private Image countryIcon;
  [Header("Ratings")]
  [SerializeField]
  private ProgressionBar teamRating;
  [SerializeField]
  private ProgressionBar financesRating;
  [Header("Buttons")]
  [SerializeField]
  private Button viewButton;
  [SerializeField]
  private Button applyButton;
  private Club club;
  private bool isJobOffer;

  public short ClubId => this.club == null ? (short) -1 : this.club.ID;

  public void Populate(Club club, bool isJobOffer = false)
  {
    this.club = club;
    this.isJobOffer = isJobOffer;
    this.teamName.text = club.GetName();
    ImageController.GetInstance().LoadImage((int) club.ID, this.teamIcon, ImageType.Club);
    Helpers.LoadCompetitionImage(eCompetitionType.League, (CompetitionID) club.LeagueID, this.leagueIcon);
    this.countryIcon.sprite = CountryFlagImageController.GetInstance().GetFlagImage(club.Country.Code);
    this.teamRating.Populate(0.0f, club.RatingNormalized, 10f);
    this.financesRating.Populate(0.0f, Helpers.GetFinanceStarRating(club.FinanceRating), 10f);
    this.viewButton.onClick.AddListener(new UnityAction(this.OnClickViewButton));
    this.PopulateApplyButton();
    this.gameObject.SetActive(true);
  }

  private void OnClickViewButton()
  {
    ModalController.Instance().ShowOppositionClubModal((int) this.club.ID);
  }

  private void PopulateApplyButton()
  {
    this.applyButton.interactable = !Game.instance.jobApplicationManager.AppliedClubs.Contains((int) this.club.ID) && Game.instance.ManagedClubProfile.CanManageClub(this.club);
    this.applyButton.onClick.AddListener(new UnityAction(this.Apply));
  }

  private void Apply()
  {
    ModalController.Instance().ShowConfirmModal(Translation.GetText("confirm"), Translation.TemplateReplace(Translation.GetText(this.isJobOffer ? "take-control-confirm" : "apply-job-confirm"), new Dictionary<string, string>()
    {
      {
        "Club Name",
        this.club.GetName()
      }
    }), new System.Action(this.OnConfirmApply));
  }

  private void OnConfirmApply()
  {
    ModalController.Instance().CloseModal();
    if (this.isJobOffer)
    {
      Game.instance.jobApplicationManager.ConfirmTakeJob(this.club.ID);
    }
    else
    {
      Game.instance.jobApplicationManager.ApplyForJob(this.club.ID);
      Helpers.ShowToast(Translation.GetText("application-sent"));
    }
    this.applyButton.interactable = false;
  }
}
