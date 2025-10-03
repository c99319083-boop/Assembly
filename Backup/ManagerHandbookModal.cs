// Decompiled with JetBrains decompiler
// Type: ManagerHandbookModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class ManagerHandbookModal : MonoBehaviour
{
  [SerializeField]
  private Transform faqView;
  [SerializeField]
  private GameObject questionView;
  [SerializeField]
  private GameObject infoPanelScreen;
  [SerializeField]
  private TextMeshProUGUI headerText;
  [SerializeField]
  private Transform backButton;
  [SerializeField]
  private Button helperButton;
  private List<ManagersHandbookEntry> handbookEntries = new List<ManagersHandbookEntry>();
  private List<string> topics = new List<string>();
  private string tempString;
  private string tempStringTitle;

  private void OnEnable()
  {
    this.backButton = this.faqView.Find("FaqReturnBtn");
    this.AssignBackButtonOnClickLogic();
    this.headerText.text = Translation.GetText("manager-handbook");
    this.PopulateManagerHandbook();
    this.PopulateTopicButtons();
  }

  private void AssignBackButtonOnClickLogic()
  {
    this.backButton.GetComponent<Button>().onClick.AddListener((UnityAction) (() =>
    {
      if (this.infoPanelScreen.activeInHierarchy)
      {
        ModalController.Instance().CloseModal();
      }
      else
      {
        this.infoPanelScreen.SetActive(true);
        this.questionView.SetActive(false);
        this.headerText.text = Translation.GetText("manager-handbook");
      }
    }));
  }

  private void PopulateTopicButtons()
  {
    for (int topicIndex = 0; topicIndex < this.topics.Count; ++topicIndex)
      this.PopulateTopicButton(topicIndex);
    this.helperButton.gameObject.SetActive(false);
  }

  private void PopulateTopicButton(int topicIndex)
  {
    Button button = UnityEngine.Object.Instantiate<Button>(this.helperButton, this.infoPanelScreen.transform);
    string categoryTitle = this.topics[topicIndex];
    button.GetComponentInChildren<TextMeshProUGUI>().SetText(categoryTitle);
    button.onClick.AddListener((UnityAction) (() =>
    {
      this.headerText.SetText(categoryTitle);
      AnalyticsController.LogEvent("faqShown", "faqName", categoryTitle);
      this.PopulateManagerHandBookEntry(topicIndex);
      this.infoPanelScreen.SetActive(false);
      this.questionView.SetActive(true);
    }));
  }

  private void PopulateManagerHandBookEntry(int entryIndex)
  {
    Transform transform1 = this.faqView.transform.Find("QuestionsView");
    for (int index = 0; index < 7; ++index)
    {
      Transform transform2 = transform1.Find("Scrollview/QuestionContainer/Question" + index.ToString());
      if (index < this.handbookEntries[entryIndex].sectionTitles.Count)
      {
        transform2.gameObject.SetActive(true);
        transform2.Find("QText").GetComponent<TextMeshProUGUI>().text = this.handbookEntries[entryIndex].sectionTitles[index];
        transform2.Find("AText").GetComponent<TextMeshProUGUI>().text = this.handbookEntries[entryIndex].sectionTexts[index];
      }
      else
        transform2.gameObject.SetActive(false);
    }
  }

  private void PopulateManagerHandbook()
  {
    this.NewGameHandbook();
    this.HomeHandbook();
    this.SquadHandbook();
    this.ManagerHandbook();
    this.ScheduleHandbook();
    this.FinancesHandbook();
    this.TacticsHandbook();
    this.CompetitionsHandbook();
    this.TransfersHandbook();
    this.StadiumHandbook();
    this.TrainingHandbook();
    this.ScoutingHandbook();
    this.ClubZoneHandbook();
    this.YouthHandbook();
    this.MatchdayHandbook();
    this.ShopHandbook();
    this.ProfileHandbook();
    this.GlossaryHandbook();
  }

  private void NewGameHandbook()
  {
    ManagersHandbookEntry managersHandbookEntry = new ManagersHandbookEntry();
    this.tempStringTitle = Translation.GetText("datapack");
    this.tempString = Translation.TemplateReplace(Translation.GetText("data-pack-info2"), new Dictionary<string, string>()
    {
      {
        "Soccer Manager",
        "Soccer Manager 2026"
      },
      {
        "Data Pack",
        Translation.GetText("datapack")
      }
    }) + Environment.NewLine;
    this.tempString = this.tempString + Translation.TemplateReplace(Translation.GetText("data-pack-info3"), new Dictionary<string, string>()
    {
      {
        "Data Pack",
        Translation.GetText("datapack")
      }
    }) + Environment.NewLine;
    managersHandbookEntry.sectionTitles.Add(this.tempStringTitle);
    managersHandbookEntry.sectionTexts.Add(this.tempString);
    this.tempStringTitle = Translation.GetText("club-select-screen");
    this.tempString = Translation.GetText("tut-definition-N0-a") + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-N0-b") + Environment.NewLine;
    managersHandbookEntry.sectionTitles.Add(this.tempStringTitle);
    managersHandbookEntry.sectionTexts.Add(this.tempString);
    this.topics.Add(Translation.GetText("ctrl-1"));
    this.handbookEntries.Add(managersHandbookEntry);
  }

  private void HomeHandbook()
  {
    ManagersHandbookEntry managersHandbookEntry = new ManagersHandbookEntry();
    this.tempStringTitle = Translation.GetText("overview");
    this.tempString = Translation.SingularReplace("tut-definition-A0-a", "SM26") + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-A0-b") + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-A0-c") + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-3-1b") + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-3-1c") + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-task-list") + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-extra-help") + Environment.NewLine;
    managersHandbookEntry.sectionTitles.Add(this.tempStringTitle);
    managersHandbookEntry.sectionTexts.Add(this.tempString);
    this.tempStringTitle = Translation.GetText("inbox");
    this.tempString = Translation.GetText("tut-definition-A0-d") + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-A0-e") + Environment.NewLine;
    managersHandbookEntry.sectionTitles.Add(this.tempStringTitle);
    managersHandbookEntry.sectionTexts.Add(this.tempString);
    this.tempStringTitle = Translation.GetText("world-news");
    this.tempString = Translation.GetText("tut-definition-A0-f") + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-A0-g") + Environment.NewLine;
    managersHandbookEntry.sectionTitles.Add(this.tempStringTitle);
    managersHandbookEntry.sectionTexts.Add(this.tempString);
    this.topics.Add(Translation.GetText("home"));
    this.handbookEntries.Add(managersHandbookEntry);
  }

  private void SquadHandbook()
  {
    ManagersHandbookEntry managersHandbookEntry = new ManagersHandbookEntry();
    this.tempStringTitle = Translation.GetText("squad");
    this.tempString = Translation.GetText("tut-definition-B0-a") + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-B0-b") + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-B0-c") + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-4-2b") + Environment.NewLine;
    managersHandbookEntry.sectionTitles.Add(this.tempStringTitle);
    managersHandbookEntry.sectionTexts.Add(this.tempString);
    this.tempStringTitle = Translation.GetText("stats");
    this.tempString = Translation.GetText("tut-definition-B0-d") + Environment.NewLine;
    managersHandbookEntry.sectionTitles.Add(this.tempStringTitle);
    managersHandbookEntry.sectionTexts.Add(this.tempString);
    this.tempStringTitle = Translation.GetText("reports");
    this.tempString = Translation.GetText("tut-definition-B0-e") + Environment.NewLine;
    managersHandbookEntry.sectionTitles.Add(this.tempStringTitle);
    managersHandbookEntry.sectionTexts.Add(this.tempString);
    this.topics.Add(Translation.GetText("squad"));
    this.handbookEntries.Add(managersHandbookEntry);
  }

  private void ManagerHandbook()
  {
    ManagersHandbookEntry managersHandbookEntry = new ManagersHandbookEntry();
    this.tempStringTitle = Translation.GetText("manager");
    this.tempString = Translation.GetText("tut-definition-C0-a") + Environment.NewLine;
    managersHandbookEntry.sectionTitles.Add(this.tempStringTitle);
    managersHandbookEntry.sectionTexts.Add(this.tempString);
    this.tempStringTitle = Translation.GetText("profile");
    this.tempString = Translation.GetText("tut-definition-C1-a") + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-C1-b") + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-C1-c") + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-C1-d") + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-C1-e") + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-sm22-b") + Environment.NewLine;
    managersHandbookEntry.sectionTitles.Add(this.tempStringTitle);
    managersHandbookEntry.sectionTexts.Add(this.tempString);
    this.tempStringTitle = Translation.GetText("approval-ratings");
    this.tempString = Translation.GetText("tut-definition-C2-a") + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-C2-b") + Environment.NewLine;
    managersHandbookEntry.sectionTitles.Add(this.tempStringTitle);
    managersHandbookEntry.sectionTexts.Add(this.tempString);
    this.tempStringTitle = Translation.GetText("objectives");
    this.tempString = Translation.GetText("tut-definition-C2-c") + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-C2-d") + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-C3-a") + Environment.NewLine;
    managersHandbookEntry.sectionTitles.Add(this.tempStringTitle);
    managersHandbookEntry.sectionTexts.Add(this.tempString);
    this.tempStringTitle = Translation.GetText("mantype-suit");
    this.tempString = Translation.GetText("mantype-suit-desc") + Environment.NewLine;
    managersHandbookEntry.sectionTitles.Add(this.tempStringTitle);
    managersHandbookEntry.sectionTexts.Add(this.tempString);
    this.tempStringTitle = Translation.GetText("mantype-tact");
    this.tempString = Translation.GetText("mantype-tact-desc") + Environment.NewLine;
    managersHandbookEntry.sectionTitles.Add(this.tempStringTitle);
    managersHandbookEntry.sectionTexts.Add(this.tempString);
    this.tempStringTitle = Translation.GetText("mantype-train");
    this.tempString = Translation.GetText("mantype-train-desc") + Environment.NewLine;
    managersHandbookEntry.sectionTitles.Add(this.tempStringTitle);
    managersHandbookEntry.sectionTexts.Add(this.tempString);
    this.topics.Add(Translation.GetText("manager"));
    this.handbookEntries.Add(managersHandbookEntry);
  }

  private void ScheduleHandbook()
  {
    ManagersHandbookEntry managersHandbookEntry = new ManagersHandbookEntry();
    this.tempStringTitle = Translation.GetText("schedule");
    this.tempString = Translation.GetText("tut-definition-D0-a") + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-D0-b") + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-D0-c") + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-D0-d") + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-D0-e") + Environment.NewLine;
    managersHandbookEntry.sectionTitles.Add(this.tempStringTitle);
    managersHandbookEntry.sectionTexts.Add(this.tempString);
    this.topics.Add(Translation.GetText("schedule"));
    this.handbookEntries.Add(managersHandbookEntry);
  }

  private void FinancesHandbook()
  {
    ManagersHandbookEntry managersHandbookEntry = new ManagersHandbookEntry();
    this.tempStringTitle = Translation.GetText("finances");
    this.tempString = Translation.GetText("tut-definition-E0-a") + Environment.NewLine;
    managersHandbookEntry.sectionTitles.Add(this.tempStringTitle);
    managersHandbookEntry.sectionTexts.Add(this.tempString);
    this.tempStringTitle = Translation.GetText("income");
    this.tempString = Translation.GetText("tut-definition-E0-b") + Environment.NewLine;
    managersHandbookEntry.sectionTitles.Add(this.tempStringTitle);
    managersHandbookEntry.sectionTexts.Add(this.tempString);
    this.tempStringTitle = Translation.GetText("expenditure");
    this.tempString = Translation.GetText("tut-definition-E0-c") + Environment.NewLine;
    managersHandbookEntry.sectionTitles.Add(this.tempStringTitle);
    managersHandbookEntry.sectionTexts.Add(this.tempString);
    this.topics.Add(Translation.GetText("finances"));
    this.handbookEntries.Add(managersHandbookEntry);
  }

  private void TacticsHandbook()
  {
    ManagersHandbookEntry managersHandbookEntry = new ManagersHandbookEntry();
    this.tempStringTitle = Translation.GetText("tactics");
    this.tempString = Translation.GetText("tut-definition-F0-a") + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-F0-b") + Environment.NewLine;
    managersHandbookEntry.sectionTitles.Add(this.tempStringTitle);
    managersHandbookEntry.sectionTexts.Add(this.tempString);
    this.tempStringTitle = Translation.GetText("squad-chemistry");
    this.tempString = Translation.GetText("tut-definition-F1-a") + Environment.NewLine;
    managersHandbookEntry.sectionTitles.Add(this.tempStringTitle);
    managersHandbookEntry.sectionTexts.Add(this.tempString);
    this.tempStringTitle = Translation.GetText("boosts");
    this.tempString = Translation.GetText("tut-definition-F1-b") + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-F1-c") + Environment.NewLine;
    managersHandbookEntry.sectionTitles.Add(this.tempStringTitle);
    managersHandbookEntry.sectionTexts.Add(this.tempString);
    this.tempStringTitle = Translation.GetText("Formation");
    this.tempString = Translation.GetText("tut-definition-F1-d-1") + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-F1-d-2") + Environment.NewLine;
    managersHandbookEntry.sectionTitles.Add(this.tempStringTitle);
    managersHandbookEntry.sectionTexts.Add(this.tempString);
    this.tempStringTitle = Translation.GetText("player-roles");
    this.tempString = Translation.GetText("tut-definition-F1-e") + Environment.NewLine;
    managersHandbookEntry.sectionTitles.Add(this.tempStringTitle);
    managersHandbookEntry.sectionTexts.Add(this.tempString);
    this.tempStringTitle = Translation.GetText("save-tactics");
    this.tempString = Translation.GetText("tut-definition-F1-f") + Environment.NewLine;
    managersHandbookEntry.sectionTitles.Add(this.tempStringTitle);
    managersHandbookEntry.sectionTexts.Add(this.tempString);
    this.tempStringTitle = Translation.GetText("tactics-instructions");
    this.tempString = Translation.GetText("tut-definition-F2-a") + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-F2-b") + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-F2-c") + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-F2-d") + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-F2-e") + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-F2-f") + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-F3-a") + Environment.NewLine;
    managersHandbookEntry.sectionTitles.Add(this.tempStringTitle);
    managersHandbookEntry.sectionTexts.Add(this.tempString);
    this.topics.Add(Translation.GetText("tactics"));
    this.handbookEntries.Add(managersHandbookEntry);
  }

  private void CompetitionsHandbook()
  {
    ManagersHandbookEntry managersHandbookEntry = new ManagersHandbookEntry();
    this.tempStringTitle = Translation.GetText("competitions");
    this.tempString = Translation.GetText("tut-definition-G0-a-1") + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-G0-a-2") + Environment.NewLine;
    managersHandbookEntry.sectionTitles.Add(this.tempStringTitle);
    managersHandbookEntry.sectionTexts.Add(this.tempString);
    this.tempStringTitle = Translation.GetText("schedule");
    this.tempString = Translation.GetText("tut-definition-G0-b") + Environment.NewLine;
    managersHandbookEntry.sectionTitles.Add(this.tempStringTitle);
    managersHandbookEntry.sectionTexts.Add(this.tempString);
    this.tempStringTitle = Translation.GetText("tables");
    this.tempString = Translation.GetText("tut-definition-G0-c") + Environment.NewLine;
    managersHandbookEntry.sectionTitles.Add(this.tempStringTitle);
    managersHandbookEntry.sectionTexts.Add(this.tempString);
    this.tempStringTitle = Translation.GetText("results");
    this.tempString = Translation.GetText("tut-definition-G0-d") + Environment.NewLine;
    managersHandbookEntry.sectionTitles.Add(this.tempStringTitle);
    managersHandbookEntry.sectionTexts.Add(this.tempString);
    this.tempStringTitle = Translation.GetText("stats");
    this.tempString = Translation.GetText("tut-definition-G0-e") + Environment.NewLine;
    managersHandbookEntry.sectionTitles.Add(this.tempStringTitle);
    managersHandbookEntry.sectionTexts.Add(this.tempString);
    this.tempStringTitle = Translation.GetText("history");
    this.tempString = Translation.GetText("tut-definition-G0-f") + Environment.NewLine;
    managersHandbookEntry.sectionTitles.Add(this.tempStringTitle);
    managersHandbookEntry.sectionTexts.Add(this.tempString);
    this.topics.Add(Translation.GetText("competitions"));
    this.handbookEntries.Add(managersHandbookEntry);
  }

  private void TransfersHandbook()
  {
    ManagersHandbookEntry managersHandbookEntry = new ManagersHandbookEntry();
    this.tempStringTitle = Translation.GetText("transfers");
    this.tempString = Translation.GetText("tut-definition-H0-a") + Environment.NewLine;
    managersHandbookEntry.sectionTitles.Add(this.tempStringTitle);
    managersHandbookEntry.sectionTexts.Add(this.tempString);
    this.tempStringTitle = Translation.GetText("club-transfers");
    this.tempString = Translation.GetText("tut-definition-H0-b") + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-H0-c") + Environment.NewLine;
    managersHandbookEntry.sectionTitles.Add(this.tempStringTitle);
    managersHandbookEntry.sectionTexts.Add(this.tempString);
    this.tempStringTitle = Translation.GetText("player-search");
    this.tempString = Translation.GetText("tut-definition-H0-d") + Environment.NewLine;
    managersHandbookEntry.sectionTitles.Add(this.tempStringTitle);
    managersHandbookEntry.sectionTexts.Add(this.tempString);
    this.tempStringTitle = Translation.GetText("world-transfers");
    this.tempString = Translation.GetText("tut-definition-H0-e") + Environment.NewLine;
    managersHandbookEntry.sectionTitles.Add(this.tempStringTitle);
    managersHandbookEntry.sectionTexts.Add(this.tempString);
    this.topics.Add(Translation.GetText("transfers"));
    this.handbookEntries.Add(managersHandbookEntry);
  }

  private void StadiumHandbook()
  {
    ManagersHandbookEntry managersHandbookEntry = new ManagersHandbookEntry();
    this.tempStringTitle = Translation.GetText("stadium");
    this.tempString = Translation.GetText("tut-definition-J0-a") + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-J0-b") + Environment.NewLine;
    managersHandbookEntry.sectionTitles.Add(this.tempStringTitle);
    managersHandbookEntry.sectionTexts.Add(this.tempString);
    this.topics.Add(Translation.GetText("stadium"));
    this.handbookEntries.Add(managersHandbookEntry);
  }

  private void TrainingHandbook()
  {
    ManagersHandbookEntry managersHandbookEntry = new ManagersHandbookEntry();
    this.tempStringTitle = Translation.GetText("training");
    this.tempString = Translation.GetText("tut-definition-I0-a-1") + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-I0-a-2") + Environment.NewLine + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-I1-a") + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-I1-b") + Environment.NewLine + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-I2-a") + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-I2-b") + Environment.NewLine + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-I3-a-1") + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-I3-a-2") + Environment.NewLine;
    managersHandbookEntry.sectionTitles.Add(this.tempStringTitle);
    managersHandbookEntry.sectionTexts.Add(this.tempString);
    this.topics.Add(Translation.GetText("training"));
    this.handbookEntries.Add(managersHandbookEntry);
  }

  private void ScoutingHandbook()
  {
    ManagersHandbookEntry managersHandbookEntry = new ManagersHandbookEntry();
    this.tempStringTitle = Translation.GetText("scouting");
    this.tempString = Translation.GetText("tut-definition-K0-a-1") + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-K0-a-2") + Environment.NewLine + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-K2-a") + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-K2-b") + Environment.NewLine;
    managersHandbookEntry.sectionTitles.Add(this.tempStringTitle);
    managersHandbookEntry.sectionTexts.Add(this.tempString);
    this.tempStringTitle = Translation.GetText("start-scout-report");
    this.tempString = Translation.GetText("tut-definition-K2-a") + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-K2-b") + Environment.NewLine;
    managersHandbookEntry.sectionTitles.Add(this.tempStringTitle);
    managersHandbookEntry.sectionTexts.Add(this.tempString);
    this.tempStringTitle = Translation.GetText("facility-effects");
    this.tempString = Translation.GetText("tut-definition-K2-c") + Environment.NewLine + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-K3-a") + Environment.NewLine;
    managersHandbookEntry.sectionTitles.Add(this.tempStringTitle);
    managersHandbookEntry.sectionTexts.Add(this.tempString);
    this.topics.Add(Translation.GetText("scouting"));
    this.handbookEntries.Add(managersHandbookEntry);
  }

  private void ClubZoneHandbook()
  {
    ManagersHandbookEntry managersHandbookEntry = new ManagersHandbookEntry();
    this.tempStringTitle = Translation.GetText("club-zone");
    this.tempString = Translation.GetText("tut-definition-L0-a") + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-L0-b") + Environment.NewLine + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-L1-a") + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-L1-b") + Environment.NewLine + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-L2-a") + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-L2-b") + Environment.NewLine + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-L3-a") + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-L3-b") + Environment.NewLine + Environment.NewLine;
    managersHandbookEntry.sectionTitles.Add(this.tempStringTitle);
    managersHandbookEntry.sectionTexts.Add(this.tempString);
    this.topics.Add(Translation.GetText("club-zone"));
    this.handbookEntries.Add(managersHandbookEntry);
  }

  private void YouthHandbook()
  {
    ManagersHandbookEntry managersHandbookEntry = new ManagersHandbookEntry();
    this.tempStringTitle = Translation.GetText("youth");
    this.tempString = Translation.GetText("tut-definition-M0-a") + Environment.NewLine + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-M1-a") + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-M1-b") + Environment.NewLine + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-M2-a-1") + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-M2-a-2") + Environment.NewLine + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-M3-a") + Environment.NewLine;
    managersHandbookEntry.sectionTitles.Add(this.tempStringTitle);
    managersHandbookEntry.sectionTexts.Add(this.tempString);
    this.topics.Add(Translation.GetText("youth"));
    this.handbookEntries.Add(managersHandbookEntry);
  }

  private void MatchdayHandbook()
  {
    ManagersHandbookEntry managersHandbookEntry = new ManagersHandbookEntry();
    this.tempStringTitle = Translation.GetText("faq-9-t");
    this.tempString = Translation.GetText("tut-definition-X0-b") + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-X0-c") + Environment.NewLine;
    managersHandbookEntry.sectionTitles.Add(this.tempStringTitle);
    managersHandbookEntry.sectionTexts.Add(this.tempString);
    this.topics.Add(Translation.GetText("faq-9-t"));
    this.handbookEntries.Add(managersHandbookEntry);
  }

  private void ShopHandbook()
  {
    ManagersHandbookEntry managersHandbookEntry = new ManagersHandbookEntry();
    this.tempStringTitle = Translation.GetText("shop");
    this.tempString = Translation.GetText("tut-10-1a") + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-10-1c") + Environment.NewLine;
    managersHandbookEntry.sectionTitles.Add(this.tempStringTitle);
    managersHandbookEntry.sectionTexts.Add(this.tempString);
    this.tempStringTitle = Translation.GetText("bundles");
    this.tempString = Translation.TemplateReplace(Translation.GetText("tut-definition-O1-a"), new Dictionary<string, string>()
    {
      {
        "SM Credits",
        "upgrades-sm-credits"
      }
    }) + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-O1-b") + Environment.NewLine;
    managersHandbookEntry.sectionTitles.Add(this.tempStringTitle);
    managersHandbookEntry.sectionTexts.Add(this.tempString);
    this.tempStringTitle = Translation.GetText("credits");
    this.tempString = Translation.GetText("tut-10-1d") + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-10-1b") + Environment.NewLine;
    managersHandbookEntry.sectionTitles.Add(this.tempStringTitle);
    managersHandbookEntry.sectionTexts.Add(this.tempString);
    this.tempStringTitle = Translation.GetText("cash");
    this.tempString = Translation.GetText("tut-definition-O3-a") + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-O3-b") + Environment.NewLine;
    managersHandbookEntry.sectionTitles.Add(this.tempStringTitle);
    managersHandbookEntry.sectionTexts.Add(this.tempString);
    this.tempStringTitle = Translation.GetText("spotlight");
    this.tempString = Translation.GetText("tut-definition-O4-a") + Environment.NewLine;
    this.tempString = this.tempString.Replace("{SM Credits}", Translation.GetText("upgrades-sm-credits"));
    this.tempString = this.tempString + Translation.GetText("tut-definition-O4-b") + Environment.NewLine;
    managersHandbookEntry.sectionTitles.Add(this.tempStringTitle);
    managersHandbookEntry.sectionTexts.Add(this.tempString);
    this.tempStringTitle = Translation.GetText("boosts");
    this.tempString = Translation.GetText("tut-definition-F1-b") + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-F1-c") + Environment.NewLine;
    managersHandbookEntry.sectionTitles.Add(this.tempStringTitle);
    managersHandbookEntry.sectionTexts.Add(this.tempString);
    this.tempStringTitle = Translation.GetText("save-slots");
    this.tempString = Translation.GetText("tut-definition-sm22-c") + Environment.NewLine;
    this.tempString = Translation.GetText("tut-10-1c") + Environment.NewLine;
    managersHandbookEntry.sectionTitles.Add(this.tempStringTitle);
    managersHandbookEntry.sectionTexts.Add(this.tempString);
    this.topics.Add(Translation.GetText("shop"));
    this.handbookEntries.Add(managersHandbookEntry);
  }

  private void ProfileHandbook()
  {
    ManagersHandbookEntry managersHandbookEntry = new ManagersHandbookEntry();
    this.tempStringTitle = Translation.GetText("profile");
    this.tempString = Translation.GetText("tut-definition-T0-a-1") + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-T0-a-2") + Environment.NewLine;
    this.tempString = this.tempString + Translation.GetText("tut-definition-T0-a-3") + Environment.NewLine;
    managersHandbookEntry.sectionTitles.Add(this.tempStringTitle);
    managersHandbookEntry.sectionTexts.Add(this.tempString);
    this.topics.Add(Translation.GetText("profile"));
    this.handbookEntries.Add(managersHandbookEntry);
  }

  private void GlossaryHandbook()
  {
    ManagersHandbookEntry managersHandbookEntry = new ManagersHandbookEntry();
    this.tempStringTitle = Translation.GetText("glossary");
    this.tempString = $"{Translation.GetText("p")} : {Translation.GetText("glossary-P")}{Environment.NewLine}{Environment.NewLine}";
    this.tempString = $"{this.tempString}{Translation.GetText("w")} : {Translation.GetText("glossary-W")}{Environment.NewLine}{Environment.NewLine}";
    this.tempString = $"{this.tempString}{Translation.GetText("d")} : {Translation.GetText("glossary-D")}{Environment.NewLine}{Environment.NewLine}";
    this.tempString = $"{this.tempString}{Translation.GetText("l")} : {Translation.GetText("glossary-L")}{Environment.NewLine}{Environment.NewLine}";
    this.tempString = $"{this.tempString}{Translation.GetText("gf")} : {Translation.GetText("glossary-GF")}{Environment.NewLine}{Environment.NewLine}";
    this.tempString = $"{this.tempString}{Translation.GetText("ga")} : {Translation.GetText("glossary-GA")}{Environment.NewLine}{Environment.NewLine}";
    this.tempString = $"{this.tempString}{Translation.GetText("gd")} : {Translation.GetText("glossary-GD")}{Environment.NewLine}{Environment.NewLine}";
    this.tempString = $"{this.tempString}{Translation.GetText("pts")} : {Translation.GetText("glossary-pts")}{Environment.NewLine}{Environment.NewLine}";
    this.tempString = $"{this.tempString}{Translation.GetText("Squad-Position")} : {Translation.GetText("glossary-pos")}{Environment.NewLine}{Environment.NewLine}";
    this.tempString = $"{this.tempString}{Translation.GetText("no")} : {Translation.GetText("glossary-no")}{Environment.NewLine}{Environment.NewLine}";
    this.tempString = $"{this.tempString}{Translation.GetText("Squad-Rating")} : {Translation.GetText("glossary-rating")}{Environment.NewLine}{Environment.NewLine}";
    this.tempString = $"{this.tempString}{Translation.GetText("Squad-Info")} : {Translation.GetText("glossary-info")}{Environment.NewLine}{Environment.NewLine}";
    this.tempString = $"{this.tempString}{Translation.GetText("Squad-Value")} : {Translation.GetText("glossary-value")}{Environment.NewLine}{Environment.NewLine}";
    this.tempString = $"{this.tempString}{Translation.GetText("Squad-Con")} : {Translation.GetText("glossary-con")}{Environment.NewLine}{Environment.NewLine}";
    this.tempString = $"{this.tempString}{Translation.GetText("Squad-Mor")} : {Translation.GetText("glossary-mor")}{Environment.NewLine}{Environment.NewLine}";
    this.tempString = $"{this.tempString}{Translation.GetText("squad-chemistry")} : {Translation.GetText("glossary-chem")}{Environment.NewLine}{Environment.NewLine}";
    this.tempString = $"{this.tempString}{Translation.GetText("Squad-Apps")} : {Translation.GetText("glossary-app")}{Environment.NewLine}{Environment.NewLine}";
    managersHandbookEntry.sectionTitles.Add(this.tempStringTitle);
    managersHandbookEntry.sectionTexts.Add(this.tempString);
    this.topics.Add(Translation.GetText("glossary"));
    this.handbookEntries.Add(managersHandbookEntry);
  }
}
