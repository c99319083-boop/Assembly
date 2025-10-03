// Decompiled with JetBrains decompiler
// Type: TrophyCabinetScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class TrophyCabinetScreen : MonoBehaviour
{
  private Transform trophyCabinet;
  private Transform trophyHistoryContainer;
  private GameObject trophyHistoryRow;
  private GameObject noTrophiesRow;
  private bool initialised;

  private void Start()
  {
    this.trophyHistoryContainer = this.transform.Find("ScreenContainer/ContentContainerWhite/TrophyHistory/Viewport/TrophyHistoryPanel");
    this.trophyCabinet = this.transform.Find("ScreenContainer/ContentContainerWhite/TrophyCabinet").Find("ScrollView/Viewport/OptionsPanel");
    this.trophyHistoryRow = this.trophyHistoryContainer.Find("TableRow").gameObject;
    this.noTrophiesRow = this.trophyHistoryContainer.Find("NoStats").gameObject;
    this.InitTrophyScreen();
    this.TranslateScreen();
    this.initialised = true;
  }

  private void OnEnable()
  {
    if (!this.initialised)
      return;
    this.ClearScreen();
    this.InitTrophyScreen();
  }

  private void InitTrophyScreen()
  {
    int trophyCount = 0;
    int index1 = 0;
    Dictionary<short, TrophyList> wonTrophies = global::UI.GetInstance().CurrentTeamProfile.WonTrophies;
    bool flag = wonTrophies.Count > 0;
    this.noTrophiesRow.SetActive(!flag);
    if (!flag)
      return;
    foreach (KeyValuePair<short, TrophyList> keyValuePair in wonTrophies)
    {
      for (int index2 = 0; index2 < keyValuePair.Value.Trophies.Count; ++index2)
      {
        Trophy trophy = keyValuePair.Value.Trophies[index2];
        short key = keyValuePair.Key;
        for (int index3 = 0; index3 < trophy.SeasonsWon.Count; ++index3)
        {
          GameObject gameObject = Object.Instantiate<GameObject>(this.trophyHistoryRow, this.trophyHistoryRow.transform.parent);
          gameObject.transform.Find("Season").GetComponent<TextMeshProUGUI>().text = trophy.SeasonsWon[index3];
          gameObject.transform.Find("Club").GetComponent<TextMeshProUGUI>().text = global::UI.Mode == GameMode.Club ? Club.GetName(key) : Game.GetInternationalTeam((int) key).Name;
          gameObject.transform.Find("Trophies").GetComponent<TextMeshProUGUI>().text = this.GetTrophyName(trophy);
          gameObject.SetActive(true);
          GameObject trophyShelf = this.GetTrophyShelf(trophyCount);
          trophyShelf.transform.GetChild(index1).GetComponent<Image>().sprite = trophy.GetTrophyImage();
          trophyShelf.transform.GetChild(index1).GetComponent<Image>().color = Color.white;
          if (index1 == 6)
            index1 = 0;
          else
            ++index1;
          ++trophyCount;
        }
      }
    }
  }

  private void TranslateScreen()
  {
    Transform transform1 = this.transform.Find("ScreenContainer/ContentContainerWhite");
    transform1.Find("ContentHeader/Text").GetComponent<TextMeshProUGUI>().text = Translation.GetText("trophy-cabinet").ToUpper();
    transform1.Find("TrophyHistory/HeaderRow/ContentHeader/SeasonHeader").GetComponent<TextMeshProUGUI>().text = Translation.GetText("gn-Season").ToUpper();
    transform1.Find("TrophyHistory/Viewport/TrophyHistoryPanel/NoStats/Text").GetComponent<TextMeshProUGUI>().text = Translation.GetText("None");
    Transform transform2 = transform1.Find("TrophyHistory/HeaderRow/ContentHeader");
    transform2.Find("ClubHeader").GetComponent<TextMeshProUGUI>().text = Translation.GetText("Squad-Club").ToUpper();
    transform2.Find("TrophiesHeader").GetComponent<TextMeshProUGUI>().text = Translation.GetText("trophies").ToUpper();
  }

  private string GetTrophyName(Trophy trophy)
  {
    string trophyName;
    switch (trophy.Type)
    {
      case Trophy.TrophyType.League:
        trophyName = LeagueData.GetName((eLeagueDataId) trophy.CompID);
        break;
      case Trophy.TrophyType.Cup:
        trophyName = CupData.GetName((int) trophy.CompID);
        break;
      case Trophy.TrophyType.Continental:
        trophyName = Competition.GetName(trophy.CompID);
        break;
      default:
        trophyName = "";
        break;
    }
    return trophyName;
  }

  private GameObject GetTrophyShelf(int trophyCount)
  {
    return trophyCount > 13 ? (trophyCount <= 20 ? this.trophyCabinet.Find("Shelf3").gameObject : Object.Instantiate<Transform>(this.trophyCabinet.Find("Shelf1"), this.trophyCabinet.Find("Shelf1").parent, false).gameObject) : (trophyCount <= 6 ? this.trophyCabinet.Find("Shelf1").gameObject : this.trophyCabinet.Find("Shelf2").gameObject);
  }

  private void ClearScreen()
  {
    for (int index = 2; index < this.trophyHistoryContainer.childCount; ++index)
      Object.Destroy((Object) this.trophyHistoryContainer.GetChild(index).gameObject);
  }
}
