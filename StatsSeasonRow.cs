// Decompiled with JetBrains decompiler
// Type: StatsSeasonRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class StatsSeasonRow : MonoBehaviour
{
  private StatsSeasonRow.StatsType displayedStats;
  private int seasonID;
  private IEnumerable<Transfer> transfersIn;

  private List<short> ClubsPlayedForIds { get; } = new List<short>();

  private List<CompetitionID> IDsDisplayed { get; } = new List<CompetitionID>();

  private PlayerData PlayerData { get; set; }

  private GameObject TransferHelperRow { get; set; }

  private GameObject CompetitionStatsHelper { get; set; }

  private GameObject TotalStatsHelper { get; set; }

  private GameObject SeasonPanel { get; set; }

  private GameObject SeasonTitlePanel { get; set; }

  private GameObject CurrentRow { get; set; }

  public PlayerSeasonStats SeasonStats { get; set; }

  public List<StatContainer> InternationalStats { get; set; }

  private StatType[] GeneralStats { get; set; } = new StatType[8]
  {
    StatType.Appearances,
    StatType.Goal,
    StatType.Assist,
    StatType.ManOfTheMatch,
    StatType.MinutesPlayed,
    StatType.AveragePerformance,
    StatType.Yellows,
    StatType.Reds
  };

  private StatType[] AttackingStats { get; set; } = new StatType[9]
  {
    StatType.FoulsWon,
    StatType.ShotsOnGoal,
    StatType.Goal,
    StatType.PassesMade,
    StatType.PassesReceived,
    StatType.Crosses,
    StatType.Dribbles,
    StatType.DistanceDribbled,
    StatType.Sprints
  };

  private StatType[] DefensiveStats { get; set; } = new StatType[8]
  {
    StatType.FoulsConceded,
    StatType.TacklesMade,
    StatType.ChallengesWon,
    StatType.ChallengesLost,
    StatType.Intercepts,
    StatType.Smothers,
    StatType.Clearances,
    StatType.CleanSheets
  };

  public StatType[] CurrentSelectedStats { get; set; }

  public void DrawSeasonRow(
    PlayerData data,
    SeasonStatsCombined playerSeasonStats,
    IEnumerable<Transfer> playerTransfers)
  {
    this.PlayerData = data;
    this.seasonID = playerSeasonStats.SeasonStats.SeasonID;
    this.SeasonStats = playerSeasonStats.SeasonStats;
    this.InternationalStats = playerSeasonStats.InternationalStats;
    this.transfersIn = playerTransfers;
    this.InitialiseRow();
    this.ClearSeasonPanel();
    this.SetupHeaderPanel();
    this.DrawCompetitionRows();
    this.DrawTransferContent();
    this.ChangeStatsHeader(StatsSeasonRow.StatsType.General);
    this.SetupHeaderButtons();
    if (this.seasonID == Game.instance.g_season.FindCurrentSeasonID())
      return;
    this.SeasonPanelContentToggle(false);
  }

  private void InitialiseRow()
  {
    this.gameObject.SetActive(true);
    this.SeasonPanel = this.transform.Find("SeasonPanel").gameObject;
    this.SeasonTitlePanel = this.transform.Find("SeasonPanel/SeasonTitle").gameObject;
    this.TransferHelperRow = this.SeasonPanel.transform.Find("TransferHelper").gameObject;
    this.TotalStatsHelper = this.SeasonPanel.transform.Find("TotalStatsHelper").gameObject;
    this.CompetitionStatsHelper = this.SeasonPanel.transform.Find("CompStatsHelper").gameObject;
    this.CurrentSelectedStats = this.GeneralStats;
  }

  private void ClearSeasonPanel()
  {
    this.SeasonPanel.transform.Find("TransferHelper").gameObject.SetActive(false);
    this.SeasonPanel.transform.Find("AwardsHelper").gameObject.SetActive(false);
    this.SeasonPanel.transform.Find("NoInfoRow").gameObject.SetActive(false);
  }

  private void SetupHeaderPanel()
  {
    this.SeasonTitlePanel.transform.Find("SeasonText").GetComponent<TextMeshProUGUI>().text = Game.instance.g_season.seasonIdStringManager.FindStr(this.seasonID);
    Button component = this.SeasonTitlePanel.transform.Find("expandbutton").GetComponent<Button>();
    component.onClick.RemoveAllListeners();
    component.onClick.AddListener((UnityAction) (() => this.ToggleSeasonPanel()));
  }

  private void ToggleSeasonPanel()
  {
    if (this.SeasonTitlePanel.transform.Find("expandbutton/open").gameObject.activeSelf)
      this.SeasonPanelContentToggle(false);
    else
      this.SeasonPanelContentToggle(true);
  }

  private void SeasonPanelContentToggle(bool enabled)
  {
    this.ToggleCollapsableRows(enabled);
    this.SeasonTitlePanel.transform.Find("expandbutton/open").gameObject.SetActive(enabled);
    this.SeasonTitlePanel.transform.Find("expandbutton/close").gameObject.SetActive(!enabled);
  }

  private void ToggleCollapsableRows(bool enabled)
  {
    if (!enabled)
    {
      this.DisableCollapsableObjectsInStatPanel();
    }
    else
    {
      this.ToggleTransferStats(true);
      this.ToggleCompetitionStats(true);
    }
    this.EnableObjectsRequiredForDisplayedStatType();
  }

  private void ToggleTransferStats(bool enabled)
  {
    foreach (Transform transform in this.SeasonPanel.transform)
    {
      if (transform.gameObject.name.Contains("TransferHelper(Clone)"))
        transform.gameObject.SetActive(enabled);
    }
  }

  private void ToggleCompetitionStats(bool enabled)
  {
    foreach (Transform transform in this.SeasonPanel.transform)
    {
      if (transform.gameObject.name.Contains("CompStats Player"))
        transform.gameObject.SetActive(transform.gameObject.name.Contains(this.displayedStats.ToString()));
    }
  }

  private void DisableCollapsableObjectsInStatPanel()
  {
    foreach (Transform transform in this.SeasonPanel.transform)
    {
      if (transform.gameObject.name != "SeasonTitle" && transform.gameObject.name != "TotalStatsHelper")
        transform.gameObject.SetActive(false);
    }
  }

  private void EnableObjectsRequiredForDisplayedStatType()
  {
    switch (this.displayedStats)
    {
      case StatsSeasonRow.StatsType.General:
        this.SeasonPanel.transform.Find("CompStatsHeaderGeneral").gameObject.SetActive(true);
        break;
      case StatsSeasonRow.StatsType.Attacking:
        this.SeasonPanel.transform.Find("CompStatsHeaderAttacking").gameObject.SetActive(true);
        break;
      case StatsSeasonRow.StatsType.Defensive:
        this.SeasonPanel.transform.Find("CompStatsHeaderDefending").gameObject.SetActive(true);
        break;
    }
  }

  public void ChangeStatsType(StatsSeasonRow.StatsType type)
  {
    this.displayedStats = type;
    switch (type)
    {
      case StatsSeasonRow.StatsType.General:
        this.ChangeStatsHeader(StatsSeasonRow.StatsType.General);
        this.ChangeStatRows(this.GeneralStats);
        break;
      case StatsSeasonRow.StatsType.Attacking:
        this.ChangeStatsHeader(StatsSeasonRow.StatsType.Attacking);
        this.ChangeStatRows(this.AttackingStats);
        this.ToggleTransferStats(false);
        break;
      case StatsSeasonRow.StatsType.Defensive:
        this.ChangeStatsHeader(StatsSeasonRow.StatsType.Defensive);
        this.ChangeStatRows(this.DefensiveStats);
        this.ToggleTransferStats(false);
        break;
    }
  }

  private void DrawCompetitionRows()
  {
    this.CheckStatsListsForMultipleClubs();
    this.DrawRows(this.SeasonStats.LeagueStats);
    this.DrawRows(this.SeasonStats.CupStats);
    this.DrawRows(this.SeasonStats.ContinentalStats);
    this.DrawInternationalRows();
    this.DrawTotalRow(this.TotalStatsHelper);
  }

  private void DrawInternationalRows()
  {
    foreach (StatContainer internationalStat in this.InternationalStats)
      this.DrawCompetitionRow(internationalStat);
  }

  private void DrawClubRows(StatContainer container, List<StatContainer> stats)
  {
    int counter = 1;
    for (int index = stats.Count - 1; index >= 0; --index)
    {
      if (this.CheckIfCompetitionMatches(container, stats[index]))
      {
        Transform newClubRow = this.CurrentRow.transform.Find("CompStatsClubHelper" + counter.ToString());
        if ((Object) newClubRow == (Object) null)
          newClubRow = this.CreateNewClubRow(counter);
        this.DrawClubRow(stats[index], newClubRow.gameObject);
        ++counter;
      }
    }
  }

  private Transform CreateNewClubRow(int counter)
  {
    Transform newClubRow = Object.Instantiate<Transform>(this.CurrentRow.transform.Find("CompStatsClubHelper1"), this.CurrentRow.transform);
    newClubRow.name = "CompStatsClubHelper" + counter.ToString();
    return newClubRow;
  }

  private void DrawRows(List<StatContainer> stats)
  {
    this.IDsDisplayed.Clear();
    foreach (StatContainer stat in stats)
    {
      if (!this.IDsDisplayed.Contains(stat.CompetitionStatsInfo.Id))
      {
        this.IDsDisplayed.Add(stat.CompetitionStatsInfo.Id);
        if (this.ClubsPlayedForIds.Count > 1)
        {
          this.DrawCompetitionRow(stat, StatsList: stats);
          this.DrawClubRows(stat, stats);
        }
        else
          this.DrawCompetitionRow(stat);
      }
    }
  }

  private void CheckStatsListsForMultipleClubs()
  {
    foreach (StatContainer leagueStat in this.SeasonStats.LeagueStats)
    {
      if (!this.ClubsPlayedForIds.Contains(leagueStat.ClubId))
        this.ClubsPlayedForIds.Add(leagueStat.ClubId);
    }
    foreach (StatContainer cupStat in this.SeasonStats.CupStats)
    {
      if (!this.ClubsPlayedForIds.Contains(cupStat.ClubId))
        this.ClubsPlayedForIds.Add(cupStat.ClubId);
    }
    foreach (StatContainer continentalStat in this.SeasonStats.ContinentalStats)
    {
      if (!this.ClubsPlayedForIds.Contains(continentalStat.ClubId))
        this.ClubsPlayedForIds.Add(continentalStat.ClubId);
    }
  }

  private void ChangeStatRows(StatType[] stats)
  {
    this.CurrentSelectedStats = stats;
    this.DrawRows(this.SeasonStats.LeagueStats);
    this.DrawRows(this.SeasonStats.CupStats);
    this.DrawRows(this.SeasonStats.ContinentalStats);
    this.DrawTotalRow(this.SeasonPanel.transform.Find("TotalStatsHelper").gameObject);
    if (!this.SeasonTitlePanel.transform.Find("expandbutton/open").gameObject.activeSelf)
    {
      this.ToggleCollapsableRows(false);
    }
    else
    {
      this.DisableCollapsableObjectsInStatPanel();
      this.ToggleCollapsableRows(true);
    }
  }

  private bool CheckIfCompetitionMatches(
    StatContainer container,
    StatContainer competitionToCompare)
  {
    return container.CompetitionStatsInfo.Id == competitionToCompare.CompetitionStatsInfo.Id && container.CompetitionStatsInfo.Type == competitionToCompare.CompetitionStatsInfo.Type;
  }

  private void ChangeStatsHeader(StatsSeasonRow.StatsType type)
  {
    this.SeasonPanel.transform.Find("CompStatsHeaderGeneral").gameObject.SetActive(type == StatsSeasonRow.StatsType.General);
    this.SeasonPanel.transform.Find("CompStatsHeaderAttacking").gameObject.SetActive(type == StatsSeasonRow.StatsType.Attacking);
    this.SeasonPanel.transform.Find("CompStatsHeaderDefending").gameObject.SetActive(type == StatsSeasonRow.StatsType.Defensive);
  }

  private void SetupHeaderButtons()
  {
    this.SetupGeneralHeaderButtons();
    this.SetupAttackingHeaderButtons();
    this.SetupDefensiveHeaderButtons();
  }

  private void SetupGeneralHeaderButtons()
  {
    Transform transform = this.SeasonPanel.transform.Find("CompStatsHeaderGeneral");
    transform.Find("Item1").GetComponent<Button>().onClick.RemoveAllListeners();
    transform.Find("Item2").GetComponent<Button>().onClick.RemoveAllListeners();
    transform.Find("Item3").GetComponent<Button>().onClick.RemoveAllListeners();
    transform.Find("Item4").GetComponent<Button>().onClick.RemoveAllListeners();
    transform.Find("Item5").GetComponent<Button>().onClick.RemoveAllListeners();
    transform.Find("Item7").GetComponent<Button>().onClick.RemoveAllListeners();
    transform.Find("Item8").GetComponent<Button>().onClick.RemoveAllListeners();
    transform.Find("Item9").GetComponent<Button>().onClick.RemoveAllListeners();
    transform.Find("Item1").GetComponent<Button>().onClick.AddListener((UnityAction) (() => Helpers.ShowToast($"{Translation.GetText("appearances").ToUpper()}({Translation.GetText("Squad-Substitutes").ToUpper()})")));
    transform.Find("Item2").GetComponent<Button>().onClick.AddListener((UnityAction) (() => Helpers.ShowToast(Translation.GetText("goals"))));
    transform.Find("Item3").GetComponent<Button>().onClick.AddListener((UnityAction) (() => Helpers.ShowToast(Translation.GetText("assists"))));
    transform.Find("Item4").GetComponent<Button>().onClick.AddListener((UnityAction) (() => Helpers.ShowToast(Translation.GetText("playerinfo-manofmatch"))));
    transform.Find("Item5").GetComponent<Button>().onClick.AddListener((UnityAction) (() => Helpers.ShowToast(Translation.GetText("minutes-played"))));
    transform.Find("Item7").GetComponent<Button>().onClick.AddListener((UnityAction) (() => Helpers.ShowToast(Translation.GetText("stats-page-avp"))));
    transform.Find("Item8").GetComponent<Button>().onClick.AddListener((UnityAction) (() => Helpers.ShowToast(Translation.GetText("stats-page-yc"))));
    transform.Find("Item9").GetComponent<Button>().onClick.AddListener((UnityAction) (() => Helpers.ShowToast(Translation.GetText("stats-page-rc"))));
  }

  private void SetupAttackingHeaderButtons()
  {
    Transform transform = this.SeasonPanel.transform.Find("CompStatsHeaderAttacking");
    transform.Find("Item1").GetComponent<Button>().onClick.RemoveAllListeners();
    transform.Find("Item2").GetComponent<Button>().onClick.RemoveAllListeners();
    transform.Find("Item3").GetComponent<Button>().onClick.RemoveAllListeners();
    transform.Find("Item4").GetComponent<Button>().onClick.RemoveAllListeners();
    transform.Find("Item5").GetComponent<Button>().onClick.RemoveAllListeners();
    transform.Find("Item6").GetComponent<Button>().onClick.RemoveAllListeners();
    transform.Find("Item7").GetComponent<Button>().onClick.RemoveAllListeners();
    transform.Find("Item8").GetComponent<Button>().onClick.RemoveAllListeners();
    transform.Find("Item1").GetComponent<Button>().onClick.AddListener((UnityAction) (() => Helpers.ShowToast(Translation.GetText("fouls-won-stat"))));
    transform.Find("Item2").GetComponent<Button>().onClick.AddListener((UnityAction) (() => Helpers.ShowToast(Translation.GetText("shots-on-target"))));
    transform.Find("Item3").GetComponent<Button>().onClick.AddListener((UnityAction) (() => Helpers.ShowToast(Translation.GetText("goals"))));
    transform.Find("Item4").GetComponent<Button>().onClick.AddListener((UnityAction) (() => Helpers.ShowToast(Translation.GetText("passes-made"))));
    transform.Find("Item5").GetComponent<Button>().onClick.AddListener((UnityAction) (() => Helpers.ShowToast(Translation.GetText("passes-received"))));
    transform.Find("Item6").GetComponent<Button>().onClick.AddListener((UnityAction) (() => Helpers.ShowToast(Translation.GetText("crosses-stat"))));
    transform.Find("Item7").GetComponent<Button>().onClick.AddListener((UnityAction) (() => Helpers.ShowToast(Translation.GetText("dribble-stat"))));
    transform.Find("Item8").GetComponent<Button>().onClick.AddListener((UnityAction) (() => Helpers.ShowToast(Translation.GetText("dribble-distance-stat"))));
    transform.Find("Item9").GetComponent<Button>().onClick.AddListener((UnityAction) (() => Helpers.ShowToast(Translation.GetText("sprints-stat"))));
  }

  private void SetupDefensiveHeaderButtons()
  {
    Transform transform = this.SeasonPanel.transform.Find("CompStatsHeaderDefending");
    transform.Find("Item1").GetComponent<Button>().onClick.RemoveAllListeners();
    transform.Find("Item2").GetComponent<Button>().onClick.RemoveAllListeners();
    transform.Find("Item3").GetComponent<Button>().onClick.RemoveAllListeners();
    transform.Find("Item4").GetComponent<Button>().onClick.RemoveAllListeners();
    transform.Find("Item5").GetComponent<Button>().onClick.RemoveAllListeners();
    transform.Find("Item6").GetComponent<Button>().onClick.RemoveAllListeners();
    transform.Find("Item7").GetComponent<Button>().onClick.RemoveAllListeners();
    transform.Find("Item8").GetComponent<Button>().onClick.RemoveAllListeners();
    transform.Find("Item1").GetComponent<Button>().onClick.AddListener((UnityAction) (() => Helpers.ShowToast(Translation.GetText("fouls-conceeded-stat"))));
    transform.Find("Item2").GetComponent<Button>().onClick.AddListener((UnityAction) (() => Helpers.ShowToast(Translation.GetText("tackles-made"))));
    transform.Find("Item3").GetComponent<Button>().onClick.AddListener((UnityAction) (() => Helpers.ShowToast(Translation.GetText("challenges-won"))));
    transform.Find("Item4").GetComponent<Button>().onClick.AddListener((UnityAction) (() => Helpers.ShowToast(Translation.GetText("challenges-lost"))));
    transform.Find("Item5").GetComponent<Button>().onClick.AddListener((UnityAction) (() => Helpers.ShowToast(Translation.GetText("intercepts-stat"))));
    transform.Find("Item6").GetComponent<Button>().onClick.AddListener((UnityAction) (() => Helpers.ShowToast(Translation.GetText("smothers-stat"))));
    transform.Find("Item7").GetComponent<Button>().onClick.AddListener((UnityAction) (() => Helpers.ShowToast(Translation.GetText("clearances-stat"))));
    transform.Find("Item8").GetComponent<Button>().onClick.AddListener((UnityAction) (() => Helpers.ShowToast(Translation.GetText("clean-sheets"))));
  }

  private void DrawCompetitionRow(
    StatContainer stats,
    GameObject row = null,
    List<StatContainer> StatsList = null)
  {
    string n = $"CompStats Player {this.PlayerData.Id} Club {stats.ClubId} SeasonID {this.seasonID} CompID: | {stats.CompetitionStatsInfo.Id} | {this.displayedStats}";
    Transform transform = this.SeasonPanel.transform.Find(n);
    if ((Object) row == (Object) null)
    {
      row = !((Object) transform == (Object) null) ? transform.gameObject : Object.Instantiate<GameObject>(this.CompetitionStatsHelper, this.SeasonPanel.transform);
      row.name = n;
    }
    this.CurrentRow = row;
    this.CurrentRow.SetActive(true);
    this.CurrentRow.transform.Find("CompStatsTotalHelper/CompName").GetComponent<TextMeshProUGUI>().text = Helpers.GetCompetitionName(stats.CompetitionStatsInfo.Type, stats.CompetitionStatsInfo.Id);
    if (stats.CompetitionStatsInfo.Type != eCompetitionType.International)
      ImageController.GetInstance().LoadImage((int) stats.CompetitionStatsInfo.Id, this.CurrentRow.transform.Find("CompStatsTotalHelper/compimage").GetComponent<Image>(), this.ChooseImageType(stats.CompetitionStatsInfo.Type));
    else
      this.CurrentRow.transform.Find("CompStatsTotalHelper/compimage").GetComponent<Image>().sprite = TrophyImageController.GetInstance().GetInternationalTrophyImage(stats.CompetitionStatsInfo.Id);
    if (this.ClubsPlayedForIds.Count > 1 && StatsList != null && StatsList.Count > 1)
      this.DrawCompetitionTotalRowStats(this.CurrentRow.transform.Find("CompStatsTotalHelper").gameObject, this.CreateCompetitionStatslist(stats, StatsList));
    else
      this.DrawRowStats(this.CurrentRow.transform.Find("CompStatsTotalHelper").gameObject, stats, false, stats.CompetitionStatsInfo.Type);
  }

  private ImageType ChooseImageType(eCompetitionType type)
  {
    switch (type)
    {
      case eCompetitionType.International:
        return ImageType.InternationalCup;
      case eCompetitionType.League:
        return ImageType.League;
      case eCompetitionType.Cup:
        return ImageType.Cup;
      case eCompetitionType.Continental:
        return ImageType.ContiComp;
      default:
        return ImageType.Generic;
    }
  }

  private void DrawClubRow(StatContainer stats, GameObject row)
  {
    row.SetActive(true);
    ImageController.GetInstance().LoadImage((int) stats.ClubId, row.transform.Find("clubimage").GetComponent<Image>(), ImageType.Club);
    row.transform.Find("club").GetComponent<TextMeshProUGUI>().text = Club.GetName(stats.ClubId);
    this.DrawRowStats(row, stats, false, stats.CompetitionStatsInfo.Type);
  }

  private void DrawTotalRow(GameObject row = null)
  {
    if ((Object) row == (Object) null)
    {
      row = Object.Instantiate<GameObject>(this.TotalStatsHelper, this.SeasonPanel.transform);
      row.transform.Find("Comp").GetComponent<TextMeshProUGUI>().text = Translation.GetText("total").ToUpper();
    }
    row.SetActive(true);
    row.transform.SetAsLastSibling();
    this.DrawRowStats(row, this.SeasonStats.AllStats, true, eCompetitionType.Friendly);
  }

  private void DrawRowStats(
    GameObject row,
    StatContainer stats,
    bool total,
    eCompetitionType compType)
  {
    int num;
    for (int i = 0; i < 10; ++i)
    {
      if (i < this.CurrentSelectedStats.Length)
      {
        Transform transform = row.transform;
        num = i + 1;
        string n = "Item" + num.ToString();
        TextMeshProUGUI component = transform.Find(n).GetComponent<TextMeshProUGUI>();
        if (this.CurrentSelectedStats[i] != StatType.TotalPerformance)
        {
          component.gameObject.SetActive(true);
          if (this.CurrentSelectedStats[i] == StatType.Appearances)
            component.text = $"{stats.GetStat(this.CurrentSelectedStats[i])}({stats.GetStat(StatType.SubstituteAppearances)})";
          else if (this.CurrentSelectedStats[i] == StatType.AveragePerformance)
          {
            this.DrawAveragePerformance(row, stats, total, compType, i);
          }
          else
          {
            TextMeshProUGUI textMeshProUgui = component;
            num = stats.GetStat(this.CurrentSelectedStats[i]);
            string str = num.ToString();
            textMeshProUgui.text = str;
          }
        }
        else
          component.gameObject.SetActive(false);
      }
      else
      {
        Transform transform = row.transform;
        num = i + 1;
        string n = "Item" + num.ToString();
        transform.Find(n).gameObject.SetActive(false);
      }
    }
  }

  private void DrawAveragePerformance(
    GameObject row,
    StatContainer stats,
    bool total,
    eCompetitionType compType,
    int i)
  {
    row.transform.Find("Item" + (i + 1).ToString()).GetComponent<TextMeshProUGUI>().text = stats.GetAveragePerformance().ToString("F2");
  }

  private List<StatContainer> CreateCompetitionStatslist(
    StatContainer currentCompetitionStats,
    List<StatContainer> statsList)
  {
    List<StatContainer> competitionStatslist = new List<StatContainer>();
    competitionStatslist.Add(currentCompetitionStats);
    foreach (StatContainer stats in statsList)
    {
      if (!competitionStatslist.Contains(stats) && stats.CompetitionStatsInfo.Id == currentCompetitionStats.CompetitionStatsInfo.Id)
        competitionStatslist.Add(stats);
    }
    return competitionStatslist;
  }

  private void DrawCompetitionTotalRowStats(GameObject row, List<StatContainer> statsList)
  {
    int num;
    for (int index = 0; index < 10; ++index)
    {
      if (index < this.CurrentSelectedStats.Length)
      {
        Transform transform = row.transform;
        num = index + 1;
        string n = "Item" + num.ToString();
        this.DrawStat(transform.Find(n).gameObject, statsList, index);
      }
      else
      {
        Transform transform = row.transform;
        num = index + 1;
        string n = "Item" + num.ToString();
        transform.Find(n).gameObject.SetActive(false);
      }
    }
  }

  private void DrawStat(GameObject statObject, List<StatContainer> statsList, int index)
  {
    statObject.SetActive(true);
    int num = 0;
    for (int index1 = 0; index1 < statsList.Count; ++index1)
      num += statsList[index1].GetStat(this.CurrentSelectedStats[index]);
    statObject.GetComponent<TextMeshProUGUI>().text = num.ToString();
  }

  private void DrawTransferContent()
  {
    if ((Object) this.SeasonPanel == (Object) null)
      return;
    int currentSeasonId = Game.instance.g_season.FindCurrentSeasonID();
    string str1 = Game.instance.g_season.seasonIdStringManager.FindStr(currentSeasonId);
    string str2 = Game.instance.g_season.seasonIdStringManager.FindStr(this.seasonID);
    foreach (Transfer bid in this.transfersIn)
    {
      if (bid.Type != eType.LoanReturn && bid.Type != eType.Respawn && bid.SeasonId == str2)
      {
        bool enable = false;
        if (str2 == str1)
          enable = true;
        this.DrawTransferRow(bid, enable);
      }
    }
  }

  private void DrawTransferRow(Transfer bid, bool enable)
  {
    GameObject gameObject = Object.Instantiate<GameObject>(this.TransferHelperRow, this.SeasonPanel.transform);
    gameObject.SetActive(enable);
    gameObject.transform.SetSiblingIndex(gameObject.transform.parent.childCount - 2);
    gameObject.transform.Find("Date").GetComponent<TextMeshProUGUI>().SetText(TimeDateHelpers.FormatShortDateForVersion(bid.Date));
    gameObject.transform.Find("ClubTo").GetComponent<TextMeshProUGUI>().text = Club.GetName(bid.ClubBidFromId);
    ImageController.GetInstance().LoadImage((int) bid.ClubBidFromId, gameObject.transform.Find("ClubToBadge").GetComponent<Image>(), ImageType.Club);
    gameObject.transform.Find("ClubFrom").GetComponent<TextMeshProUGUI>().text = Club.GetName(bid.ClubBidToId);
    ImageController.GetInstance().LoadImage((int) bid.ClubBidToId, gameObject.transform.Find("TeamFromBadge").GetComponent<Image>(), ImageType.Club);
    TextMeshProUGUI component = gameObject.transform.Find("Fee").GetComponent<TextMeshProUGUI>();
    switch (bid.Type)
    {
      case eType.Loan:
        component.text = Translation.GetText("loan");
        break;
      case eType.Retired:
        component.text = Translation.GetText("retired");
        break;
      default:
        component.text = MonetaryHelpers.GetLongValueText((double) bid.Amount);
        break;
    }
  }

  public enum StatsType
  {
    General,
    Attacking,
    Defensive,
  }
}
