// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.CompetitionScreen.PlayerAwardRow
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

public class PlayerAwardRow : MonoBehaviour
{
  [SerializeField]
  private TMP_Text awardDate;
  [SerializeField]
  private TMP_Text playerName;
  [SerializeField]
  private Image nationality;
  [SerializeField]
  private Image playerImage;
  [SerializeField]
  private Button teamOfTheMonthButton;
  [SerializeField]
  private TMP_Text teamName;
  [SerializeField]
  private Image teamImage;
  private PlayerAwardContainer award;
  private eLeagueDataId leagueID;

  private void Awake()
  {
    this.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClickAwardRow));
    if (!((UnityEngine.Object) this.teamOfTheMonthButton != (UnityEngine.Object) null))
      return;
    this.teamOfTheMonthButton.onClick.AddListener(new UnityAction(this.OnClickTeamOfTheMonthButton));
  }

  public void Populate(PlayerAwardContainer award, DateTime seasonStartDate)
  {
    this.award = award;
    this.awardDate.SetText($"{CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(award.month)} {(award.month >= seasonStartDate.Month ? seasonStartDate.Year : seasonStartDate.Year + 1)}");
    PlayerData playerData = Game.playerData(award.playerId);
    this.playerName.SetText(playerData.ShortName);
    ImageController.GetInstance().LoadImage(award.playerId, this.playerImage, ImageType.Player);
    this.teamName.SetText(playerData.ClubName);
    ImageController.GetInstance().LoadImage((int) award.clubId, this.teamImage, ImageType.Club);
    string code = playerData.CountryData().Code;
    this.nationality.sprite = CountryFlagImageController.GetInstance().GetFlagImage(code);
    this.leagueID = (eLeagueDataId) award.compId;
    this.gameObject.SetActive(true);
  }

  private void OnClickAwardRow()
  {
    ModalController.Instance().ShowPlayerProfileModal(this.award.playerId);
  }

  private void OnClickTeamOfTheMonthButton()
  {
    ModalController.Instance().ShowTeamOfMonth(this.award.month, this.leagueID);
  }
}
