// Decompiled with JetBrains decompiler
// Type: ReportDataPackModal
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
public class ReportDataPackModal : MonoBehaviour
{
  [SerializeField]
  private TMP_Text infoText;
  [SerializeField]
  private TMP_InputField inputField;
  [SerializeField]
  private Button submitBtn;
  private int dataPackId;
  private string dataPackInfoString;

  public void Draw(DataPackMetaData metaData)
  {
    this.dataPackId = metaData.DataPackID;
    this.dataPackInfoString = $"{metaData.DataPackName} ({metaData.DataPackID})";
    this.infoText.SetText(this.dataPackInfoString);
    this.submitBtn.onClick.AddListener(new UnityAction(this.SubmitButtonOnClick));
  }

  private async void SubmitButtonOnClick()
  {
    ReportDataPackModal reportDataPackModal = this;
    global::UI.GetInstance().ShowGenericLoading(Translation.GetText("please-wait"));
    AjaxRequest ajaxRequest = new AjaxRequest();
    Dictionary<string, object> postData = new Dictionary<string, object>();
    postData.Add("datapackId", (object) reportDataPackModal.dataPackId);
    postData.Add("message", (object) reportDataPackModal.inputField.text);
    AjaxRequestUnityWebRequestCallback callback = new AjaxRequestUnityWebRequestCallback(reportDataPackModal.SubmitButtonCallback);
    string str = await ajaxRequest.PostAsync(postData, callback, AjaxRequest.DataTitles.ReportDataPack);
  }

  private void SubmitButtonCallback(UnityWebRequest response)
  {
    global::UI.GetInstance().HideGenericLoading();
    if (CustomerDataController.JsonDataGetSuccess(JObject.Parse(response.downloadHandler.text)))
    {
      ModalController.Instance().CloseModal();
      Helpers.ShowToast(Translation.TemplateReplace(Translation.GetText("bug-report-success"), new Dictionary<string, string>()
      {
        {
          "Bug Report",
          Translation.GetText("report")
        }
      }));
    }
    else
      Helpers.ShowToast(Translation.GetText("error-server"));
  }
}
