// Decompiled with JetBrains decompiler
// Type: DataRequestModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;
using UnityEngine.UI;

#nullable disable
public class DataRequestModal : MonoBehaviour
{
  private const int MinWorkingDays = 5;
  private const int MaxWorkingDays = 10;
  [SerializeField]
  private TMP_Text text1;
  [SerializeField]
  private TMP_Text text2;
  [SerializeField]
  private TMP_Text text3;
  [SerializeField]
  private TMP_InputField inputField;
  [Header("Buttons")]
  [SerializeField]
  private Button submitButton;
  [SerializeField]
  private Button closeButton;

  private void OnEnable()
  {
    this.inputField.text = "";
    this.closeButton.onClick.AddListener(new UnityAction(ModalController.Instance().CloseModal));
    if (!CustomerDataController.Instance.CustomerDataHolder.Userdata.GDPRDataRequested)
      this.AssignOnClickLogic();
    else
      this.TranslateModalPostRequest();
  }

  private void TranslateModalPostRequest()
  {
    string str;
    if (string.IsNullOrEmpty(this.inputField.text))
      str = Translation.GetText("datadeleteprocessing-body2a");
    else
      str = Translation.TemplateReplace(Translation.GetText("datadeleteprocessing-body2"), new Dictionary<string, string>()
      {
        {
          "emailaddress",
          this.inputField.text
        }
      });
    this.inputField.gameObject.SetActive(false);
    this.submitButton.gameObject.SetActive(false);
    this.closeButton.gameObject.SetActive(true);
    this.text1.text = $"{Translation.GetText("gdpr-request-submit")}\n{str}";
    this.text2.text = this.inputField.text;
    this.text3.gameObject.SetActive(true);
    this.text3.text = Translation.TemplateReplace(Translation.GetText("gdpr-request-workday"), new Dictionary<string, string>()
    {
      {
        "number one",
        5.ToString()
      },
      {
        "number two",
        10.ToString()
      }
    });
  }

  private void AssignOnClickLogic()
  {
    this.inputField.onValueChanged.AddListener((UnityAction<string>) (inputText => this.submitButton.interactable = Helpers.IsValidEmail(inputText)));
    this.submitButton.onClick.AddListener((UnityAction) (() => this.SubmitDataRequest(this.inputField)));
  }

  private void SubmitDataRequest(TMP_InputField inputField)
  {
    CustomerDataController.Instance.RequestData(inputField.text, new AjaxRequestUnityWebRequestCallback(this.RequestDataCallback));
  }

  public void RequestDataCallback(UnityWebRequest response)
  {
    bool flag = JObject.Parse(response.downloadHandler.text).ContainsKey("GDPRDataRequested");
    CustomerDataController.Instance.CustomerDataHolder.Userdata.GDPRDataRequested = flag;
    AnalyticsController.LogEvent(flag ? "gdprDataRequestSuccess" : "gdprDataRequestFailed");
    if (!flag)
      return;
    this.TranslateModalPostRequest();
  }
}
