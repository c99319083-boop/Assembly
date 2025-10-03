// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.FacilitiesScreen.ClubZone.SignSponsorModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.FacilitiesScreen.ClubZone;

public class SignSponsorModal : MonoBehaviour
{
  [SerializeField]
  private List<SignSponsorPanel> sponsorPanels;
  [Header("Sponsor Signed Animation Panel")]
  [SerializeField]
  private Animation animationPanel;
  [SerializeField]
  private TMP_Text durationValue;
  [SerializeField]
  private TMP_Text instalmentsValue;
  [SerializeField]
  private TMP_Text totalValue;
  [SerializeField]
  private Image clubIcon;
  [SerializeField]
  private Image signedSponsorIcon;
  private ManagedClub managedClub;

  private void Awake()
  {
    this.managedClub = Game.instance.CurrentManagedClub;
    this.Populate();
    AnalyticsController.LogEvent("visitClubZoneAction");
  }

  private void OnEnable() => ManagedClub.OnSignSponsor += new Action<Sponsor>(this.SignSponsor);

  private void OnDisable() => ManagedClub.OnSignSponsor -= new Action<Sponsor>(this.SignSponsor);

  public void Populate()
  {
    Game.instance.CurrentManagedClub.CheckSponsorContract();
    if (Sponsor.ShouldGenerateSponsors())
      this.managedClub.GenerateSponsors();
    this.DrawAvailableSponsors();
    if (this.managedClub.CurrentSponsor.ID != 0)
      this.DisableOtherSponsors();
    AnalyticsController.LogEvent("visitClubZoneSponsor");
  }

  private void DisableOtherSponsors()
  {
    for (int index = 0; index < this.sponsorPanels.Count; ++index)
      this.sponsorPanels[index].Disable();
  }

  private void DrawAvailableSponsors()
  {
    for (int index = 0; index < this.managedClub.AvailableSponsors.Count; ++index)
      this.sponsorPanels[index].Populate(this.managedClub.AvailableSponsors[index]);
  }

  private void SignSponsor(Sponsor sponsor)
  {
    this.UpdateTasklist();
    this.LogTrackingEvent(sponsor);
    this.DisableOtherSponsors();
    this.SignAnimation(sponsor);
  }

  private void UpdateTasklist()
  {
    if (!TasklistManager.ContainsType(TaskType.SignSponsor))
      return;
    TasklistManager.RemoveTask(TaskType.SignSponsor);
  }

  private void LogTrackingEvent(Sponsor sponsor)
  {
    AnalyticsController.LogEvent("clubZoneSponsor", new Dictionary<string, string>()
    {
      {
        "sponsorName",
        SponsorUIData.GetName(sponsor.ID)
      },
      {
        "sponsorDuration",
        $"{sponsor.Seasons} Seasons"
      },
      {
        "saveID",
        FirebaseEventParam.GetsaveUIDParamValue()
      }
    });
  }

  private void SignAnimation(Sponsor sponsor)
  {
    this.animationPanel.gameObject.SetActive(true);
    ImageController.GetInstance().LoadImage((int) this.managedClub.ClubID, this.clubIcon, ImageType.Club);
    this.durationValue.SetText("{0} " + Translation.GetText("gn-Season"), (float) sponsor.Seasons);
    this.instalmentsValue.text = sponsor.GetSponsorAmountPerTime();
    this.totalValue.text = MonetaryHelpers.GetValueTextPrecise((double) (sponsor.GetPerSeasonAmount() * sponsor.Seasons));
    this.signedSponsorIcon.sprite = UnityEngine.Resources.Load<Sprite>(SponsorUIData.GetLogoFileName(sponsor.ID));
    this.animationPanel.PlayQueued("SponsorSignAnimation");
  }
}
