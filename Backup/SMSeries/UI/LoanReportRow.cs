// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.LoanReportRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class LoanReportRow : MonoBehaviour
{
  [SerializeField]
  private PlayerPosition position;
  [SerializeField]
  private Image nationality;
  [SerializeField]
  private TMP_Text playerName;
  [SerializeField]
  private Image clubImage;
  [SerializeField]
  private TMP_Text clubName;
  [SerializeField]
  private RatingIcon playerRating;
  [SerializeField]
  private TMP_Text ratingDifference;
  [SerializeField]
  private TMP_Text age;
  [SerializeField]
  private TMP_Text appearances;
  [SerializeField]
  private TMP_Text goals;
  [SerializeField]
  private TMP_Text assists;
  [SerializeField]
  private TMP_Text manOfTheMatch;
  [SerializeField]
  private TMP_Text minutes;
  [SerializeField]
  private TMP_Text averagePerformance;
  [SerializeField]
  private TMP_Text yellowCards;
  [SerializeField]
  private TMP_Text redCards;
  private PlayerData playerData;

  public void Populate(LoanReport report, PlayerSeasonStats stats)
  {
    this.playerData = Game.playerData(report.PlayerID);
    this.position.Populate(this.playerData.FavouredPosition());
    this.nationality.sprite = CountryFlagImageController.GetInstance().GetFlagImage(this.playerData.CountryData().Code);
    this.playerName.SetText(this.playerData.FullName);
    ImageController.GetInstance().LoadImage((int) this.playerData.ClubId, this.clubImage, ImageType.Club);
    this.clubName.SetText(this.playerData.ClubData.Name);
    this.playerRating.Populate((float) this.playerData.DisplayRating);
    this.ratingDifference.SetText("+{0.00}", (float) (this.playerData.GetRatingPrecise(Game.instance.CurrentDate) - report.StartRating));
    this.age.SetText("{0}", (float) this.playerData.Age);
    this.appearances.SetText("{0}({1})", (float) stats.AllStats.GetStat(StatType.Appearances), (float) stats.AllStats.GetStat(StatType.SubstituteAppearances));
    this.goals.SetText("{0}", (float) stats.AllStats.GetStat(StatType.Goal));
    this.assists.SetText("{0}", (float) stats.AllStats.GetStat(StatType.Assist));
    this.manOfTheMatch.SetText("{0}", (float) stats.AllStats.GetStat(StatType.ManOfTheMatch));
    this.minutes.SetText("{0}", (float) stats.AllStats.GetStat(StatType.MinutesPlayed));
    this.averagePerformance.SetText("{0.00}", stats.AllStats.GetAveragePerformance());
    this.yellowCards.SetText("{0}", (float) stats.AllStats.GetStat(StatType.Yellows));
    this.redCards.SetText("{0}", (float) stats.AllStats.GetStat(StatType.Reds));
    this.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClickReportRow));
    this.gameObject.SetActive(true);
  }

  private void OnClickReportRow()
  {
    ModalController.Instance().ShowPlayerProfileModal(this.playerData.Id);
  }
}
