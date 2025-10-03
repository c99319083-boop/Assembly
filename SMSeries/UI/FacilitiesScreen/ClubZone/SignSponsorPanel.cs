// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.FacilitiesScreen.ClubZone.SignSponsorPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.FacilitiesScreen.ClubZone;

public class SignSponsorPanel : MonoBehaviour
{
  [Header("Details Panel")]
  [SerializeField]
  private TMP_Text title;
  [SerializeField]
  private Image sponsorImage;
  [SerializeField]
  private TMP_Text value1;
  [SerializeField]
  private TMP_Text value2;
  [SerializeField]
  private TMP_Text value3;
  [SerializeField]
  private Toggle signDealToggle;
  [Header("Confirm Panel")]
  [SerializeField]
  private TMP_Text sponsorName;
  [SerializeField]
  private Button confirmButton;
  [SerializeField]
  private Button declineButton;
  [Header("Sponsor Signed UI")]
  [SerializeField]
  private GameObject blocker;
  [SerializeField]
  private GameObject sponsorSignedIcon;
  private Animator animator;
  private Sponsor sponsor;

  public void Populate(Sponsor sponsor)
  {
    this.sponsor = sponsor;
    this.animator = this.GetComponent<Animator>();
    this.PopulateDetailsPanel();
    if (sponsor.IsUserSponsor())
      this.PopulateCurrentSponsor();
    else
      this.PopulateConfirmPanel();
  }

  private void PopulateDetailsPanel()
  {
    this.title.text = SponsorUIData.GetName(this.sponsor.ID);
    this.sponsorImage.sprite = UnityEngine.Resources.Load<Sprite>(SponsorUIData.GetLogoFileName(this.sponsor.ID));
    this.value1.SetText("{0} " + Translation.GetText("gn-Season"), (float) this.sponsor.Seasons);
    this.value2.text = this.sponsor.GetSponsorAmountPerTime();
    this.value3.text = MonetaryHelpers.GetValueTextPrecise((double) (this.sponsor.GetPerSeasonAmount() * this.sponsor.Seasons));
  }

  public void OnToggle(bool enable) => this.animator.Play(enable ? "SponsorBoxOpen" : "Close");

  private void PopulateConfirmPanel()
  {
    this.sponsorName.text = SponsorUIData.GetName(this.sponsor.ID);
    this.confirmButton.onClick.AddListener(new UnityAction(this.OnClickConfirm));
    this.declineButton.onClick.AddListener(new UnityAction(this.OnClickDecline));
  }

  private void OnClickConfirm()
  {
    Game.instance.CurrentManagedClub.SignSponsor(this.sponsor);
    this.PopulateCurrentSponsor();
    this.animator.Play("Close");
  }

  private void OnClickDecline()
  {
    this.animator.Play("Close");
    this.signDealToggle.isOn = false;
  }

  public void Disable()
  {
    this.signDealToggle.gameObject.SetActive(false);
    this.blocker.SetActive(!this.sponsor.IsUserSponsor());
  }

  public void PopulateCurrentSponsor()
  {
    this.signDealToggle.gameObject.SetActive(false);
    this.sponsorSignedIcon.SetActive(true);
    this.blocker.SetActive(false);
  }
}
