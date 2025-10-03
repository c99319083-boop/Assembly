// Decompiled with JetBrains decompiler
// Type: LeagueTableParent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class LeagueTableParent : MonoBehaviour
{
  private static LeagueTableParent instance;
  [SerializeField]
  private Transform leagueTableParent;
  [SerializeField]
  private GameObject leagueTableEntryPrefab;
  private Dictionary<int, GameObject> entries;

  public static LeagueTableParent Instance
  {
    get
    {
      if ((Object) LeagueTableParent.instance == (Object) null)
      {
        LeagueTableParent.instance = Object.FindObjectOfType<LeagueTableParent>(true);
        LeagueTableParent.instance.entries = new Dictionary<int, GameObject>();
        LeagueTableParent.instance.gameObject.SetActive(false);
      }
      return LeagueTableParent.instance;
    }
  }

  private void Awake()
  {
    if (!((Object) LeagueTableParent.instance == (Object) null))
      return;
    LeagueTableParent.instance = this;
    this.entries = new Dictionary<int, GameObject>();
    LeagueTableParent.instance.gameObject.SetActive(false);
  }

  public void AddLeagueTableEntry(
    LiveTableOutput data,
    short clubId,
    int index,
    int pos,
    bool firstDraw)
  {
    GameObject gameObject = !this.entries.ContainsKey((int) data.clubID) ? Object.Instantiate<GameObject>(this.leagueTableEntryPrefab, this.leagueTableParent) : this.entries[(int) data.clubID];
    this.entries.Add((int) data.clubID, gameObject);
    gameObject.transform.Find("GoalDiff").GetComponent<TextMeshProUGUI>().text = data.StartingGD.ToString();
    gameObject.transform.Find("Points").GetComponent<TextMeshProUGUI>().text = data.currentPoints.ToString();
    gameObject.transform.Find("Pos").GetComponent<TextMeshProUGUI>().text = pos.ToString();
    gameObject.transform.Find("Played").GetComponent<TextMeshProUGUI>().text = data.played.ToString();
    if (Game.clubData(data.clubID) != null)
    {
      if (Game.clubData(data.clubID).ShortName != null)
        gameObject.transform.Find("ClubName").GetComponent<TextMeshProUGUI>().text = Game.clubData(data.clubID).ShortName.ToUpper();
    }
    else
      gameObject.transform.Find("ClubName").GetComponent<TextMeshProUGUI>().text = data.clubName;
    ImageController.GetInstance().LoadImage((int) data.clubID, gameObject.transform.Find("ClubImage/Image").GetComponent<Image>(), ImageType.Club);
    if (data.clubName == Club.GetName(clubId))
      gameObject.transform.Find("TeamHighlight").gameObject.SetActive(true);
    else
      gameObject.transform.Find("TeamHighlight").gameObject.SetActive(false);
    int num = 0;
    if (firstDraw)
      num = 1;
    if (data.currentPosition + num > data.StartPosition)
      gameObject.transform.Find("ArrowImage").GetComponent<Image>().sprite = global::UI.GetInstance().moraleSpriteData.Decline;
    else if (data.currentPosition + num < data.StartPosition)
      gameObject.transform.Find("ArrowImage").GetComponent<Image>().sprite = global::UI.GetInstance().moraleSpriteData.Developing;
    else
      gameObject.transform.Find("ArrowImage").GetComponent<Image>().sprite = global::UI.GetInstance().moraleSpriteData.NoChange;
    gameObject.transform.localScale = Vector3.one;
    if (this.leagueTableParent.transform.childCount > 1 && !this.gameObject.activeInHierarchy)
      this.gameObject.SetActive(true);
    gameObject.gameObject.SetActive(true);
  }

  public void UpdateLeagueTablePosition(LiveTableOutput data, int index)
  {
    GameObject entry = this.entries[(int) data.clubID];
    if (!((Object) entry != (Object) null))
      return;
    entry.transform.SetSiblingIndex(index + 1);
  }

  public void UpdateLeagueTableData(LiveTableOutput data, int i, bool firstDraw, int pos)
  {
    GameObject entry = this.entries[(int) data.clubID];
    if (!((Object) entry != (Object) null))
      return;
    entry.transform.Find("GoalDiff").GetComponent<TextMeshProUGUI>().text = data.StartingGD.ToString();
    entry.transform.Find("Points").GetComponent<TextMeshProUGUI>().text = data.currentPoints.ToString();
    entry.transform.Find("Pos").GetComponent<TextMeshProUGUI>().text = pos.ToString();
    entry.transform.Find("Played").GetComponent<TextMeshProUGUI>().text = data.played.ToString();
    entry.transform.Find("ClubName").GetComponent<TextMeshProUGUI>().text = data.clubName;
    int num = 0;
    if (firstDraw)
      num = 1;
    if (data.currentPosition + num > data.StartPosition)
      entry.transform.Find("ArrowImage").GetComponent<Image>().sprite = global::UI.GetInstance().moraleSpriteData.Decline;
    else if (data.currentPosition + num < data.StartPosition)
      entry.transform.Find("ArrowImage").GetComponent<Image>().sprite = global::UI.GetInstance().moraleSpriteData.Developing;
    else
      entry.transform.Find("ArrowImage").GetComponent<Image>().sprite = global::UI.GetInstance().moraleSpriteData.NoChange;
  }
}
