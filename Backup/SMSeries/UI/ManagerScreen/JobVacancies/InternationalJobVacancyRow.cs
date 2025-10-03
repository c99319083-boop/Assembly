// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ManagerScreen.JobVacancies.InternationalJobVacancyRow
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

public class InternationalJobVacancyRow : MonoBehaviour
{
  [Header("Team Info")]
  [SerializeField]
  private TMP_Text teamName;
  [SerializeField]
  private Image teamIcon;
  [Header("Ratings")]
  [SerializeField]
  private ProgressionBar teamRating;
  [Header("Buttons")]
  [SerializeField]
  private Button viewButton;
  [SerializeField]
  private Button applyButton;
  private InternationalTeam team;

  public void Populate(InternationalTeam team)
  {
    this.team = team;
    this.teamName.text = team.Name;
    ImageController.GetInstance().LoadInternationalTeamImage(team, this.teamIcon);
    this.teamRating.Populate(0.0f, (float) Helpers.calculateClubStarRatingNumber(team.Rating), 10f);
    this.viewButton.onClick.AddListener(new UnityAction(this.OnClickViewButton));
    this.PopulateApplyButton();
    this.gameObject.SetActive(true);
  }

  private void OnClickViewButton()
  {
    ModalController.Instance().ShowInternationalTeamModal(this.team);
  }

  private void PopulateApplyButton()
  {
    this.applyButton.interactable = Game.instance.CurrentManagedAssociationId == this.team.AssociationID;
    this.applyButton.onClick.AddListener(new UnityAction(this.Apply));
  }

  private void Apply()
  {
    this.ConfirmJobOffer(this.GetConfirmMessageText(), new System.Action(this.AcceptJobOffer));
  }

  private void ConfirmJobOffer(string confirmMessage, System.Action onConfirmJobOffer)
  {
    ModalController.Instance().ShowInternationalJobConfirmModal(this.team, confirmMessage, onConfirmJobOffer);
  }

  private void AcceptJobOffer()
  {
    this.GetComponent<InternationalJobController>().TakeInternationalJob(this.team.AssociationID);
  }

  private string GetConfirmMessageText()
  {
    Dictionary<string, string> replacements = this.GetReplacements(this.team);
    string confirmMessageText = Translation.TemplateReplace(Translation.GetText("take-control-confirm"), replacements);
    if (Game.instance.ManagesInternationalTeam)
    {
      string str = Translation.TemplateReplace(Translation.GetText("int-changeteam"), replacements);
      confirmMessageText = $"{confirmMessageText}\n\n{str}";
    }
    return confirmMessageText;
  }

  private Dictionary<string, string> GetReplacements(InternationalTeam team)
  {
    return new Dictionary<string, string>()
    {
      {
        "Club Name",
        team.Name
      },
      {
        "Amount",
        team.CreditCost.ToString()
      },
      {
        "current club",
        Game.instance.ManagesInternationalTeam ? Game.instance.CurrentManagedInternationalTeam.Name : ""
      }
    };
  }
}
