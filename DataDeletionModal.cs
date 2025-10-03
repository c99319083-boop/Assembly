// Decompiled with JetBrains decompiler
// Type: DataDeletionModal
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
public class DataDeletionModal : MonoBehaviour
{
  [Header("Pre Request")]
  [SerializeField]
  private GameObject preRequestPanel;
  [SerializeField]
  private Toggle toggle;
  [SerializeField]
  private TMP_InputField inputField;
  [SerializeField]
  private TMP_Text text1;
  [SerializeField]
  private TMP_Text text2;
  [SerializeField]
  private TMP_Text text3;
  [Header("Post Request")]
  [SerializeField]
  private GameObject postRequestPanel;
  [SerializeField]
  private TMP_Text postRequestText;
  [Header("Buttons")]
  [SerializeField]
  private Button submitButton;
  [SerializeField]
  private Button cancelButton;

  private void OnEnable()
  {
    this.inputField.text = "";
    this.cancelButton.onClick.AddListener(new UnityAction(ModalController.Instance().CloseModal));
    bool deletionRequested = CustomerDataController.Instance.CustomerDataHolder.Userdata.AccountDeletionRequested;
    if (!deletionRequested)
    {
      this.TranslateModal();
      this.inputField.onValueChanged.AddListener(new UnityAction<string>(this.OnInputFieldValueChanged));
      this.toggle.onValueChanged.AddListener(new UnityAction<bool>(this.OnToggleValueChanged));
      this.submitButton.onClick.AddListener(new UnityAction(this.OnClickSubmitButton));
    }
    else
      this.PopulateModalPostDeletionRequest();
    this.preRequestPanel.SetActive(!deletionRequested);
    this.postRequestPanel.SetActive(deletionRequested);
  }

  private void TranslateModal()
  {
    this.text2.text = Translation.GetText("gdpr-delete-body2");
    TMP_Text text2 = this.text2;
    text2.text = $"{text2.text}\n{Translation.GetText("gdpr-delete-body3")}";
  }

  private void OnInputFieldValueChanged(string input)
  {
    this.submitButton.interactable = Helpers.IsValidEmail(input) && this.toggle.isOn;
  }

  private void OnToggleValueChanged(bool enable)
  {
    this.submitButton.interactable = enable && Helpers.IsValidEmail(this.inputField.text);
  }

  private void OnClickSubmitButton()
  {
    CustomerDataController.Instance.RequestDataDeletion(this.inputField.text, new AjaxRequestUnityWebRequestCallback(this.DeleteDataCallback));
  }

  public void DeleteDataCallback(UnityWebRequest response)
  {
    bool flag = JObject.Parse(response.downloadHandler.text).ContainsKey("AccountDeletionRequested");
    CustomerDataController.Instance.CustomerDataHolder.Userdata.AccountDeletionRequested = flag;
    if (flag)
    {
      AnalyticsController.LogEvent("gdprDataDeletionSuccess");
      this.PopulateModalPostDeletionRequest();
      this.preRequestPanel.SetActive(false);
      this.postRequestPanel.SetActive(true);
    }
    else
    {
      AnalyticsController.LogEvent("gdprDataDeletionFailed");
      Helpers.ShowToast("error-server");
    }
  }

  private void PopulateModalPostDeletionRequest()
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
    this.postRequestText.text = str;
    TMP_Text postRequestText = this.postRequestText;
    postRequestText.text = $"{postRequestText.text}\n\n{Translation.GetText("datadeleteprocessing-body3")}";
    this.submitButton.gameObject.SetActive(false);
    this.cancelButton.GetComponentInChildren<TMP_Text>().text = Translation.GetText("Close");
  }
}
