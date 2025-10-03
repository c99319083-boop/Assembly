// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ManagerScreen.Finances.SponsorPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.ManagerScreen.Finances;

public class SponsorPanel : MonoBehaviour
{
  [Header("Active Sponsor")]
  [SerializeField]
  private GameObject activeSponsorPanel;
  [SerializeField]
  private Image sponsorImage;
  [SerializeField]
  private TMP_Text sponsorDuration;
  [SerializeField]
  private TMP_Text sponsorValue;
  [Header("No Sponsor")]
  [SerializeField]
  private Button chooseSponsorButton;

  public void Populate(SponsorDetail sponsorDetail)
  {
    if (sponsorDetail.ShouldGenerateSponsor)
      Sponsor.GenerateSponsors();
    bool flag = sponsorDetail.CurrentSponsorID != 0;
    if (flag)
      this.PopulateCurrentSponsor(sponsorDetail.CurrentSponsor);
    else
      this.PopulateNoSponsor();
    this.activeSponsorPanel.SetActive(flag);
    this.chooseSponsorButton.gameObject.SetActive(!flag);
  }

  private void PopulateCurrentSponsor(Sponsor sponsor)
  {
    this.sponsorImage.sprite = UnityEngine.Resources.Load<Sprite>(SponsorUIData.GetLogoFileName(sponsor.ID));
    this.sponsorDuration.text = $"{sponsor.Seasons.ToString()} {Translation.GetText("gn-Season")}";
    this.sponsorValue.text = $"{MonetaryHelpers.GetValueTextPrecise((double) sponsor.GetPerSeasonAmount())} {Translation.GetText("per-season")}";
    if (sponsor.PayFrequency == Sponsor.PaymentFrequency.Annual)
      return;
    TMP_Text sponsorValue = this.sponsorValue;
    sponsorValue.text = $"{sponsorValue.text} ({sponsor.GetSponsorAmountPerTime()})";
  }

  private void PopulateNoSponsor()
  {
    this.chooseSponsorButton.onClick.RemoveAllListeners();
    this.chooseSponsorButton.onClick.AddListener((UnityAction) (() => global::UI.GetInstance().ChangeScreen(74)));
  }
}
