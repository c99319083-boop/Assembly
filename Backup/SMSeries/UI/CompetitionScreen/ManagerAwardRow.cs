// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.CompetitionScreen.ManagerAwardRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.CompetitionScreen;

public class ManagerAwardRow : MonoBehaviour
{
  [SerializeField]
  private TMP_Text awardDate;
  [SerializeField]
  private TMP_Text managerName;
  [SerializeField]
  private Image nationality;
  [SerializeField]
  private Image managerImage;
  [SerializeField]
  private TMP_Text teamName;
  [SerializeField]
  private Image teamImage;
  private ManagerAwardContainer award;

  private void Awake()
  {
    this.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClickAwardRow));
  }

  public void Populate(ManagerAwardContainer award, DateTime seasonStartDate)
  {
    this.award = award;
    this.awardDate.SetText($"{CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(award.Month)} {(award.Month >= seasonStartDate.Month ? seasonStartDate.Year : seasonStartDate.Year + 1)}");
    ManagerData managerData = Game.managerData(award.ManagerId);
    this.managerName.SetText(ManagerList.GetName(award.ManagerId));
    ImageController.GetInstance().LoadImage(award.ManagerId, this.managerImage, ImageType.Manager);
    if (award.ClubId != (short) -1)
    {
      Club club = Game.clubData(award.ClubId);
      this.teamName.SetText(club.Name);
      ImageController.GetInstance().LoadImage((int) club.ID, this.teamImage, ImageType.Club);
    }
    else
    {
      this.teamName.SetText(Translation.GetText(managerData.Status == ManagerStatus.Retired ? "retired" : "unemployed"));
      this.teamImage.sprite = ImageController.GetInstance().LoadDefaultImage(ImageType.Club);
    }
    string code = managerData.CountryData().Code;
    this.nationality.sprite = CountryFlagImageController.GetInstance().GetFlagImage(code);
    this.gameObject.SetActive(true);
  }

  private void OnClickAwardRow()
  {
  }
}
