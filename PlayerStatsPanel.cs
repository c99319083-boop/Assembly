// Decompiled with JetBrains decompiler
// Type: PlayerStatsPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;

#nullable disable
public class PlayerStatsPanel : MonoBehaviour
{
  private PlayerData playerData;
  private InternationalPlayer internationalPlayer;
  private StatContainer playerStats;
  private StatContainer internationalStats;

  public void Draw(int playerID)
  {
    this.playerData = Game.playerData(playerID);
    this.playerStats = this.playerData.CareerStats.CurrentSeasonStats;
    this.PopulateStatTitles();
    this.DrawClubStats();
    if (InternationalController.Instance.PlayerController.TryGet(this.playerData, out this.internationalPlayer))
    {
      this.internationalStats = this.internationalPlayer.InternationalCareerStats.SeasonStats.TotalStats;
      this.DrawInternationalStats();
    }
    else
      this.DisableInternationalStats();
  }

  private void PopulateStatTitles()
  {
    if (this.playerData.IsGoalKeeper)
    {
      this.transform.Find("Item1/Cell0/Text").GetComponent<TMP_Text>().text = Translation.GetText("goals");
      this.transform.Find("Item2/Cell0/Text").GetComponent<TMP_Text>().text = Translation.GetText("clean-sheets");
    }
    else
    {
      this.transform.Find("Item1/Cell0/Text").GetComponent<TMP_Text>().text = Translation.GetText("goals");
      this.transform.Find("Item2/Cell0/Text").GetComponent<TMP_Text>().text = Translation.GetText("assists");
    }
    this.transform.Find("Item3/Cell0/Text").GetComponent<TMP_Text>().text = Translation.GetText("stats-page-avp");
    this.transform.Find("Item4/Cell0/Text").GetComponent<TMP_Text>().text = Translation.GetText("appearances");
  }

  private void DrawClubStats()
  {
    if (this.playerData.IsGoalKeeper)
    {
      this.transform.Find("Item1/Cell1/Text").GetComponent<TMP_Text>().text = this.playerStats.GetStat(StatType.Goal).ToString();
      this.transform.Find("Item2/Cell1/Text").GetComponent<TMP_Text>().text = this.playerStats.GetStat(StatType.CleanSheets).ToString();
    }
    else
    {
      this.transform.Find("Item1/Cell1/Text").GetComponent<TMP_Text>().text = this.playerStats.GetStat(StatType.Goal).ToString();
      this.transform.Find("Item2/Cell1/Text").GetComponent<TMP_Text>().text = this.playerStats.GetStat(StatType.Assist).ToString();
    }
    this.transform.Find("Item3/Cell1/Text").GetComponent<TMP_Text>().text = this.playerStats.GetAveragePerformance().ToString("F2");
    this.transform.Find("Item4/Cell1/Text").GetComponent<TMP_Text>().text = $"{this.playerStats.Stats[2]}" + $"({this.playerStats.Stats[3]})";
  }

  private void DrawInternationalStats()
  {
    if (this.playerData.IsGoalKeeper)
    {
      this.transform.Find("Item1/Cell2/Text").GetComponent<TMP_Text>().text = this.internationalStats.GetStat(StatType.Goal).ToString();
      this.transform.Find("Item2/Cell2/Text").GetComponent<TMP_Text>().text = this.internationalStats.GetStat(StatType.CleanSheets).ToString();
    }
    else
    {
      this.transform.Find("Item1/Cell2/Text").GetComponent<TMP_Text>().text = this.internationalStats.GetStat(StatType.Goal).ToString();
      this.transform.Find("Item2/Cell2/Text").GetComponent<TMP_Text>().text = this.internationalStats.GetStat(StatType.Assist).ToString();
    }
    this.transform.Find("Item3/Cell2/Text").GetComponent<TMP_Text>().text = this.internationalStats.GetAveragePerformance().ToString("F2");
    this.transform.Find("Item4/Cell2/Text").GetComponent<TMP_Text>().text = $"{this.internationalStats.Stats[2]}" + $"({this.internationalStats.Stats[3]})";
  }

  private void DisableInternationalStats()
  {
    this.transform.Find("HeaderBar/Cell2").gameObject.SetActive(false);
    this.transform.Find("Item1/Cell2").gameObject.SetActive(false);
    this.transform.Find("Item2/Cell2").gameObject.SetActive(false);
    this.transform.Find("Item3/Cell2").gameObject.SetActive(false);
    this.transform.Find("Item4/Cell2").gameObject.SetActive(false);
  }
}
