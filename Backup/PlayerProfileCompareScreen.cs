// Decompiled with JetBrains decompiler
// Type: PlayerProfileCompareScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class PlayerProfileCompareScreen : MonoBehaviour
{
  [SerializeField]
  private PlayerCard secondPlayer;
  [Header("Comparison")]
  [SerializeField]
  private GameObject playerComparisonStatsPanel;
  [SerializeField]
  private TMP_Text statHeader1;
  [SerializeField]
  private TMP_Text statHeader2;
  [SerializeField]
  private TMP_Text statHeader3;
  [SerializeField]
  private TMP_Text statHeader4;
  [SerializeField]
  private TMP_Text statHeader5;
  [SerializeField]
  private TMP_Text statHeader6;
  [Header("Squad List")]
  [SerializeField]
  private GameObject squadListPanel;
  [SerializeField]
  private ComparePlayerRow helperRow;
  private PlayerData playerData;
  private PlayerData playerToCompare;

  public void DrawComparePlayerTab(PlayerData data)
  {
    this.playerData = data;
    this.InitialiseVariable();
    this.DrawSquadList();
  }

  private void InitialiseVariable()
  {
    this.squadListPanel = this.transform.Find("SquadList").gameObject;
  }

  private void DrawSquadList()
  {
    this.secondPlayer.gameObject.SetActive(false);
    this.playerComparisonStatsPanel.SetActive(false);
    this.squadListPanel.SetActive(true);
    ReadOnlyList<PlayerData> readOnlyList = !global::UI.IsClubMode ? (ReadOnlyList<PlayerData>) Game.GetInternationalTeam(Game.instance.CurrentManagedAssociationId).Squad.Players : new ReadOnlyList<PlayerData>(Game.clubData(Game.GetCurrentUserClubID()).squad.AllPlayersData);
    for (int index = 0; index < readOnlyList.Count; ++index)
      this.DrawPlayerRow(readOnlyList[index]);
    this.helperRow.gameObject.SetActive(false);
  }

  private void DrawPlayerRow(PlayerData teamMateData)
  {
    if (teamMateData.Id == this.playerData.Id || (this.playerData.Position & teamMateData.Position) == 0)
      return;
    Object.Instantiate<ComparePlayerRow>(this.helperRow, this.helperRow.transform.parent).Populate(teamMateData);
  }

  public void DrawComparePlayerPanel(PlayerData playerDataToCompare)
  {
    this.squadListPanel.SetActive(false);
    this.playerToCompare = playerDataToCompare;
    this.DrawSecondPlayerCard();
    this.DrawComparisonStats();
    this.PopulateChangePlayerButton();
  }

  private void DrawSecondPlayerCard()
  {
    this.secondPlayer.gameObject.SetActive(true);
    this.secondPlayer.Populate(this.playerToCompare);
  }

  private void PopulateChangePlayerButton()
  {
    Button component = this.secondPlayer.transform.Find("ChangePlayerBtn").GetComponent<Button>();
    component.onClick.RemoveAllListeners();
    component.onClick.AddListener(new UnityAction(this.OnClickChangePlayerButton));
  }

  private void OnClickChangePlayerButton()
  {
    this.secondPlayer.gameObject.SetActive(false);
    this.playerComparisonStatsPanel.SetActive(false);
    this.squadListPanel.SetActive(true);
  }

  private void DrawComparisonStats()
  {
    this.playerComparisonStatsPanel.SetActive(true);
    this.PopulateStatTitles(this.playerToCompare.IsGoalKeeper);
    PlayerAttributes attributesForDisplay1 = Attribs.GetAttributesForDisplay(this.playerData);
    PlayerAttributes attributesForDisplay2 = Attribs.GetAttributesForDisplay(this.playerToCompare);
    for (int index = 2; index < attributesForDisplay1.groupedAttrs.Length; ++index)
    {
      Transform circle = this.playerComparisonStatsPanel.transform.Find("Stat" + (index - 2).ToString());
      if ((double) attributesForDisplay1.groupedAttrs[index] == -1.0 || (double) attributesForDisplay2.groupedAttrs[index] == -1.0)
        circle.gameObject.SetActive(false);
      else if (!attributesForDisplay1.isKeeper && !attributesForDisplay2.isKeeper || index <= attributesForDisplay1.groupedAttrs.Length - 1)
        this.PopulateStatBars(circle, attributesForDisplay1.groupedAttrs[index], attributesForDisplay2.groupedAttrs[index]);
    }
  }

  private void PopulateStatTitles(bool isKeeper)
  {
    if (isKeeper)
    {
      this.statHeader1.text = Translation.GetText("attr-shotStopping");
      this.statHeader2.text = Translation.GetText("attr-passing");
      this.statHeader3.text = Translation.GetText("attr-oneOnOnes");
      this.statHeader4.text = Translation.GetText("attr-aerialAbility");
      this.statHeader5.transform.parent.gameObject.SetActive(false);
      this.statHeader6.transform.parent.gameObject.SetActive(false);
    }
    else
    {
      this.statHeader1.text = Translation.GetText("attr-tackling");
      this.statHeader2.text = Translation.GetText("shooting");
      this.statHeader3.text = Translation.GetText("attr-passing");
      this.statHeader4.text = Translation.GetText("attr-dribbling");
      this.statHeader5.text = Translation.GetText("attr-strength");
      this.statHeader6.text = Translation.GetText("attr-pace");
    }
  }

  private void PopulateStatBars(Transform circle, float player1Val, float player2Val)
  {
    ProgressionBar component1 = circle.Find("Circle/Home").GetComponent<ProgressionBar>();
    ProgressionBar component2 = circle.Find("Circle/Away").GetComponent<ProgressionBar>();
    if ((double) player1Val != 0.0 && (double) player2Val != 0.0)
    {
      component1.Populate(0.0f, player1Val, player1Val + player2Val);
      component2.Populate(0.0f, player2Val, player1Val + player2Val);
    }
    circle.Find("HomeText").GetComponent<TextMeshProUGUI>().text = player1Val.ToString();
    circle.Find("AwayText").GetComponent<TextMeshProUGUI>().text = player2Val.ToString();
  }
}
