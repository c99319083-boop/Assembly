// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.OverviewScreen.EndOfSeasonButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.OverviewScreen;

public class EndOfSeasonButton : PanelButton
{
  [SerializeField]
  private TMP_Text nextSeasonDate;
  [Header("Carousel")]
  [SerializeField]
  [Range(2f, 10f)]
  private int displayInterval;
  [SerializeField]
  private CarouselController carousel;
  [Header("Winners")]
  [SerializeField]
  private SeasonWinnerPanel seasonWinners;
  [Header("Awards")]
  [SerializeField]
  private SeasonAwardPanel goldenBootAward;
  [SerializeField]
  private SeasonAwardPanel playMakerAward;
  [SerializeField]
  private SeasonAwardPanel playerOfTheYearAward;

  private void Awake() => this.PopulateButton();

  private void OnEnable() => this.Populate();

  private void Populate()
  {
    Club currentUserClubData = Game.CurrentUserClubData;
    short winningTeamId = !MLSPlayoffs.Instance.isMLSPlayoffsFinished ? ChosenLeague.GetCurrentTopClub(currentUserClubData.LeagueID) : MLSPlayoffs.Instance.Honours[(short) Season.GetEndYear(Game.instance.g_season.SeasonID)];
    string currentSeasonId = currentUserClubData.Association.GetCurrentSeasonID();
    this.seasonWinners.Populate(winningTeamId, currentSeasonId);
    this.goldenBootAward.Populate(AwardType.LeagueGoldenBoot, currentSeasonId);
    this.playMakerAward.Populate(AwardType.LeaguePlaymaker, currentSeasonId);
    this.playerOfTheYearAward.Populate(AwardType.LeaguePlayerYear, currentSeasonId);
    this.PopulateNextSeasonStartDate();
    this.carousel.Populate(this.displayInterval);
  }

  private void PopulateNextSeasonStartDate()
  {
    this.nextSeasonDate.SetText(Translation.SingularReplace("next-season-starts-date", TimeDateHelpers.FormatShortDateForVersion(Season.NextSeasonStartDate)));
  }

  protected override void OnClickButton() => global::UI.GetInstance().ChangeScreen(95);
}
