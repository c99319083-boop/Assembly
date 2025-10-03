// Decompiled with JetBrains decompiler
// Type: ScheduleDebugScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class ScheduleDebugScreen : MonoBehaviour
{
  public int CurrentYear;
  public int CurrentMonth;

  private void Start()
  {
    this.CurrentYear = Game.instance.CurrentDate.Year;
    this.CurrentMonth = Game.instance.CurrentDate.Month;
    this.DrawScheduleDebugScreen();
  }

  public void UpdateHeader()
  {
    Text component = global::UI.GetInstance().GameCanvas.transform.Find(nameof (ScheduleDebugScreen)).gameObject.transform.Find("CalenderContainer").gameObject.transform.Find("MonthText").gameObject.GetComponent<Text>();
    if (this.CurrentMonth == 0 || this.CurrentYear == 0)
    {
      DateTime currentDate = Game.instance.CurrentDate;
      this.CurrentYear = currentDate.Year;
      currentDate = Game.instance.CurrentDate;
      this.CurrentMonth = currentDate.Month;
    }
    string str = new DateTime(this.CurrentYear, this.CurrentMonth, 1).ToString("Y");
    component.text = str;
  }

  public void PrevMonth()
  {
    DateTime dateTime = new DateTime(this.CurrentYear, this.CurrentMonth, 1);
    dateTime = dateTime.AddMonths(-1);
    this.CurrentYear = dateTime.Year;
    this.CurrentMonth = dateTime.Month;
    this.DrawScheduleDebugScreen();
  }

  public void NextMonth()
  {
    DateTime dateTime = new DateTime(this.CurrentYear, this.CurrentMonth, 1);
    dateTime = dateTime.AddMonths(1);
    this.CurrentYear = dateTime.Year;
    this.CurrentMonth = dateTime.Month;
    this.DrawScheduleDebugScreen();
  }

  public void DrawScheduleDebugScreen()
  {
    Game instance = Game.instance;
    GameObject gameObject1 = global::UI.GetInstance().GameCanvas.transform.Find(nameof (ScheduleDebugScreen)).gameObject;
    GameObject gameObject2 = gameObject1.transform.Find("CalenderContainer/Content").gameObject.transform.Find("ScrollView").gameObject.transform.Find("Calender").gameObject;
    GameObject gameObject3 = gameObject2.transform.Find("DayHelper").gameObject;
    this.UpdateHeader();
    gameObject1.transform.Find("FixtureList/CalenderBtn").GetComponent<Button>().onClick.RemoveAllListeners();
    gameObject1.transform.Find("FixtureList/CalenderBtn").GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.switchScreens()));
    gameObject1.transform.Find("CalenderContainer/PrevButton").GetComponent<Button>().onClick.RemoveAllListeners();
    gameObject1.transform.Find("CalenderContainer/PrevButton").GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.PrevMonth()));
    gameObject1.transform.Find("CalenderContainer/NextButton").GetComponent<Button>().onClick.RemoveAllListeners();
    gameObject1.transform.Find("CalenderContainer/NextButton").GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.NextMonth()));
    List<GameObject> gameObjectList = new List<GameObject>();
    foreach (Transform transform in gameObject2.transform)
    {
      if (transform.name != "DayHelper")
        gameObjectList.Add(transform.gameObject);
    }
    gameObjectList.ForEach((Action<GameObject>) (child => UnityEngine.Object.Destroy((UnityEngine.Object) child)));
    for (int day = 1; day <= DateTime.DaysInMonth(this.CurrentYear, this.CurrentMonth); ++day)
    {
      DateTime currentDate = new DateTime(this.CurrentYear, this.CurrentMonth, day);
      currentDate.AddDays(1.0).AddSeconds(-1.0);
      GameObject gameObject4 = UnityEngine.Object.Instantiate<GameObject>(gameObject3);
      gameObject4.transform.SetParent(gameObject2.transform);
      gameObject4.transform.localScale = gameObject3.transform.localScale;
      gameObject4.name = "Day " + day.ToString();
      gameObject4.SetActive(true);
      gameObject4.transform.Find("Date").GetComponent<Text>().text = currentDate.ToString("dddd d");
      List<Fixture> fixturesByDate = this.getFixturesByDate(currentDate);
      gameObject4.transform.Find("NumFixtures").GetComponent<Text>().text = fixturesByDate.Count.ToString();
      if (fixturesByDate.Count > 0)
      {
        gameObject4.GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.drawFixturesList(currentDate)));
        List<eCompetitionType> eCompetitionTypeList = new List<eCompetitionType>();
        for (int index = 0; index < fixturesByDate.Count; ++index)
        {
          if (!eCompetitionTypeList.Contains(fixturesByDate[index].competitiontype))
            eCompetitionTypeList.Add(fixturesByDate[index].competitiontype);
        }
        if (eCompetitionTypeList.Count > 1)
          gameObject4.transform.Find("CompType").GetComponent<Text>().text = "Various";
        else
          gameObject4.transform.Find("CompType").GetComponent<Text>().text = Helpers.GetCompetitionTypeName(eCompetitionTypeList[0]);
      }
    }
  }

  public void drawFixturesList(DateTime currentDate)
  {
    GameObject gameObject1 = global::UI.GetInstance().GameCanvas.transform.Find(nameof (ScheduleDebugScreen)).gameObject.transform.Find("FixtureList/ScrollView/ScrollContent").gameObject;
    GameObject gameObject2 = gameObject1.transform.Find("Panel").gameObject;
    GameObject gameObject3 = gameObject1.transform.Find("Panel/HelperRow").gameObject;
    int childCount = gameObject2.transform.childCount;
    for (int index = 1; index < childCount; ++index)
      UnityEngine.Object.Destroy((UnityEngine.Object) gameObject2.transform.GetChild(index).gameObject);
    List<Fixture> fixturesByDate = this.getFixturesByDate(currentDate);
    int num = 0;
    float y = gameObject3.GetComponent<RectTransform>().sizeDelta.y;
    foreach (Fixture fixture in fixturesByDate)
    {
      GameObject gameObject4 = UnityEngine.Object.Instantiate<GameObject>(gameObject3);
      gameObject4.transform.SetParent(gameObject2.transform);
      gameObject4.transform.localScale = gameObject3.transform.localScale;
      gameObject4.name = "Fixture " + num.ToString();
      gameObject4.SetActive(true);
      gameObject4.transform.Find("CompType").GetComponent<Text>().text = Helpers.GetCompetitionName(fixture.competitiontype, fixture.CompetitionID);
      gameObject4.transform.Find("HomeTeam").GetComponent<Text>().text = Club.GetName(fixture.HomeTeamID);
      gameObject4.transform.Find("AwayTeam").GetComponent<Text>().text = Club.GetName(fixture.AwayTeamID);
      ++num;
    }
    RectTransform component = gameObject1.GetComponent<RectTransform>();
    component.sizeDelta = new Vector2(component.sizeDelta.x, (float) num * y);
    this.switchScreens();
  }

  private void switchScreens()
  {
    GameObject gameObject1 = global::UI.GetInstance().GameCanvas.transform.Find(nameof (ScheduleDebugScreen)).gameObject;
    GameObject gameObject2 = gameObject1.transform.Find("FixtureList").gameObject;
    GameObject gameObject3 = gameObject1.transform.Find("CalenderContainer").gameObject;
    gameObject2.SetActive(!gameObject2.activeSelf);
    gameObject3.SetActive(!gameObject3.activeSelf);
  }

  private List<Fixture> getFixturesByDate(DateTime date)
  {
    Game instance = Game.instance;
    DateTime dateTime = date.AddDays(1.0).AddSeconds(-1.0);
    List<Fixture> fixturesByDate = new List<Fixture>();
    foreach (FixtureSet fixtureSet in instance.g_season.Schedule.schedule.List)
    {
      if (fixtureSet.Date > date && fixtureSet.Date < dateTime)
        fixturesByDate.AddRange((IEnumerable<Fixture>) fixtureSet.Fixtures);
    }
    return fixturesByDate;
  }
}
