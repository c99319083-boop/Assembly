// Decompiled with JetBrains decompiler
// Type: CreateDataPackInstructionsModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class CreateDataPackInstructionsModal : MonoBehaviour
{
  private const string ExampleJson = "{\r\n\t\"PlayerData\": [\r\n\t\t{\r\n\t\t\t\"ID\": 1,\r\n\t\t\t\"Forename\": \"Player Forename\",\r\n\t\t\t\"Surname\": \"Player Surname\",\r\n\t\t\t\"ImageURL\": \"<insert imageurl>\"\r\n\t\t},\r\n\t\t{\r\n\t\t\t\"ID\": 2,\r\n\t\t\t\"Forename\": \"Player Forename\",\r\n\t\t\t\"Surname\": \"Player Surname\",\r\n\t\t\t\"ImageURL\": \"<insert imageurl>\"\r\n\t\t}\r\n\t],\r\n\t\"ClubData\": [\r\n\t\t{\r\n\t\t\t\"ID\": 1,\r\n\t\t\t\"Name\": \"Club Name\",\r\n\t\t\t\"ShortName\": \"MCN\",\r\n\t\t\t\"ImageURL\": \"<insert imageurl>\"\r\n\t\t}\r\n\t],\r\n\t\"LeagueData\": [\r\n\t\t{\r\n\t\t\t\"ID\": 28,\r\n\t\t\t\"Name\": \"League Name\",\r\n\t\t\t\"ImageURL\": \"<insert imageurl>\"\r\n\t\t}\r\n\t],\r\n\t\"CupData\": [\r\n\t\t{\r\n\t\t\t\"ID\": 2,\r\n\t\t\t\"Name\": \"Cup Name\",\r\n\t\t\t\"ImageURL\": \"<insert imageurl>\"\r\n\t\t}\r\n\t],\r\n\t\"StadiumData\": [\r\n\t\t{\r\n\t\t\t\"ID\": 1,\r\n\t\t\t\"Name\": \"Stadium Name\"\r\n\t\t}\r\n\t]\r\n}";
  [SerializeField]
  private GameObject textHelperRow;
  [SerializeField]
  private GameObject buttonHelperRow;
  [SerializeField]
  private GameObject stepHelperRow;
  private int currentStep;

  private void Start()
  {
    this.InitHelperRows();
    this.Populate();
  }

  private void InitHelperRows()
  {
    this.textHelperRow.gameObject.SetActive(false);
    this.buttonHelperRow.gameObject.SetActive(false);
    this.stepHelperRow.gameObject.SetActive(false);
    this.stepHelperRow.transform.Find("StepContentText").GetComponent<TMP_Text>().SetText(string.Empty);
  }

  private void Populate()
  {
    this.DrawSummary();
    this.DrawStepOne();
    this.DrawStepTwo();
    this.DrawStepThree();
    this.DrawStepFour();
    this.DrawExampleJson();
  }

  private void DrawSummary()
  {
    this.AddText(this.GetTranslationTextReplacingDataPackPlaceholder("dp-instruct-summary"));
  }

  private void DrawStepOne()
  {
    this.AddStepText(Translation.GetText("dp-instruct-step1a"), Translation.GetText("dp-instruct-step1b"));
  }

  private void DrawStepTwo()
  {
    this.AddStepText(Translation.GetText("dp-instruct-step2a"), Translation.GetText("dp-instruct-step2b"), Translation.GetText("dp-instruct-step2c"));
  }

  private void DrawStepThree() => this.AddStepText(Translation.GetText("dp-instruct-step3a"));

  private void DrawStepFour()
  {
    this.AddStepText(this.GetTranslationTextReplacingDataPackPlaceholder("dp-instruct-step4a"), this.GetTranslationTextReplacingDataPackPlaceholder("dp-instruct-step4b"));
  }

  private void DrawExampleJson()
  {
    this.AddText(Translation.GetText("dp-exampleformat"));
    this.AddText("{\r\n\t\"PlayerData\": [\r\n\t\t{\r\n\t\t\t\"ID\": 1,\r\n\t\t\t\"Forename\": \"Player Forename\",\r\n\t\t\t\"Surname\": \"Player Surname\",\r\n\t\t\t\"ImageURL\": \"<insert imageurl>\"\r\n\t\t},\r\n\t\t{\r\n\t\t\t\"ID\": 2,\r\n\t\t\t\"Forename\": \"Player Forename\",\r\n\t\t\t\"Surname\": \"Player Surname\",\r\n\t\t\t\"ImageURL\": \"<insert imageurl>\"\r\n\t\t}\r\n\t],\r\n\t\"ClubData\": [\r\n\t\t{\r\n\t\t\t\"ID\": 1,\r\n\t\t\t\"Name\": \"Club Name\",\r\n\t\t\t\"ShortName\": \"MCN\",\r\n\t\t\t\"ImageURL\": \"<insert imageurl>\"\r\n\t\t}\r\n\t],\r\n\t\"LeagueData\": [\r\n\t\t{\r\n\t\t\t\"ID\": 28,\r\n\t\t\t\"Name\": \"League Name\",\r\n\t\t\t\"ImageURL\": \"<insert imageurl>\"\r\n\t\t}\r\n\t],\r\n\t\"CupData\": [\r\n\t\t{\r\n\t\t\t\"ID\": 2,\r\n\t\t\t\"Name\": \"Cup Name\",\r\n\t\t\t\"ImageURL\": \"<insert imageurl>\"\r\n\t\t}\r\n\t],\r\n\t\"StadiumData\": [\r\n\t\t{\r\n\t\t\t\"ID\": 1,\r\n\t\t\t\"Name\": \"Stadium Name\"\r\n\t\t}\r\n\t]\r\n}");
    this.AddCopyExampleButton(Translation.GetText("dp-instruct-copyexample"));
  }

  private string GetTranslationTextReplacingDataPackPlaceholder(string key)
  {
    return Translation.TemplateReplace(Translation.GetText(key), new Dictionary<string, string>()
    {
      {
        "Data Pack",
        Translation.GetText("datapack")
      }
    });
  }

  private void AddText(string textString)
  {
    GameObject gameObject = Object.Instantiate<GameObject>(this.textHelperRow, this.textHelperRow.transform.parent);
    gameObject.GetComponentInChildren<TMP_Text>().SetText(textString);
    gameObject.SetActive(true);
  }

  private void AddStepText(params string[] strings)
  {
    GameObject gameObject = Object.Instantiate<GameObject>(this.stepHelperRow, this.stepHelperRow.transform.parent);
    TMP_Text component = gameObject.transform.Find("StepContentText").GetComponent<TMP_Text>();
    gameObject.transform.Find("StepNumberText").GetComponent<TMP_Text>().SetText("{0}", (float) ++this.currentStep);
    for (int index = 0; index < strings.Length; ++index)
    {
      if (index > 0)
        component.text += "<br><br>";
      component.text += strings[index];
    }
    gameObject.SetActive(true);
  }

  private void AddCopyExampleButton(string buttonText)
  {
    GameObject gameObject = Object.Instantiate<GameObject>(this.buttonHelperRow, this.buttonHelperRow.transform.parent);
    gameObject.GetComponentInChildren<TMP_Text>().SetText(buttonText);
    gameObject.GetComponentInChildren<Button>().onClick.AddListener((UnityAction) (() => Helpers.CopyToClipboard("{\r\n\t\"PlayerData\": [\r\n\t\t{\r\n\t\t\t\"ID\": 1,\r\n\t\t\t\"Forename\": \"Player Forename\",\r\n\t\t\t\"Surname\": \"Player Surname\",\r\n\t\t\t\"ImageURL\": \"<insert imageurl>\"\r\n\t\t},\r\n\t\t{\r\n\t\t\t\"ID\": 2,\r\n\t\t\t\"Forename\": \"Player Forename\",\r\n\t\t\t\"Surname\": \"Player Surname\",\r\n\t\t\t\"ImageURL\": \"<insert imageurl>\"\r\n\t\t}\r\n\t],\r\n\t\"ClubData\": [\r\n\t\t{\r\n\t\t\t\"ID\": 1,\r\n\t\t\t\"Name\": \"Club Name\",\r\n\t\t\t\"ShortName\": \"MCN\",\r\n\t\t\t\"ImageURL\": \"<insert imageurl>\"\r\n\t\t}\r\n\t],\r\n\t\"LeagueData\": [\r\n\t\t{\r\n\t\t\t\"ID\": 28,\r\n\t\t\t\"Name\": \"League Name\",\r\n\t\t\t\"ImageURL\": \"<insert imageurl>\"\r\n\t\t}\r\n\t],\r\n\t\"CupData\": [\r\n\t\t{\r\n\t\t\t\"ID\": 2,\r\n\t\t\t\"Name\": \"Cup Name\",\r\n\t\t\t\"ImageURL\": \"<insert imageurl>\"\r\n\t\t}\r\n\t],\r\n\t\"StadiumData\": [\r\n\t\t{\r\n\t\t\t\"ID\": 1,\r\n\t\t\t\"Name\": \"Stadium Name\"\r\n\t\t}\r\n\t]\r\n}")));
    gameObject.SetActive(true);
  }
}
