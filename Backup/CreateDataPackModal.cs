// Decompiled with JetBrains decompiler
// Type: CreateDataPackModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;
using UnityEngine.UI;

#nullable disable
public class CreateDataPackModal : MonoBehaviour
{
  public System.Action OnCreateDataPackSuccess;
  [SerializeField]
  private TMP_InputField nameInputField;
  [SerializeField]
  private TMP_InputField urlInputField;
  [SerializeField]
  private ToggleExtended publicToggle;
  [SerializeField]
  private TMP_Text publicText;
  [SerializeField]
  private Button submitButton;
  [SerializeField]
  private Button footerButton;
  private bool isPublic;

  private void Start()
  {
    this.AddButtonClicks();
    this.DrawFooterText();
    this.SetPublicToggle(true);
  }

  private void AddButtonClicks()
  {
    this.publicToggle.onValueChanged.AddListener(new UnityAction<bool>(this.SetPublicToggle));
    this.submitButton.onClick.AddListener(new UnityAction(this.SubmitNewDataPack));
  }

  private void SetPublicToggle(bool setPublic)
  {
    this.isPublic = setPublic;
    this.publicText.text = this.isPublic ? Translation.GetText("yes") : Translation.GetText("no");
  }

  private void SubmitNewDataPack()
  {
    global::UI.GetInstance().ShowGenericLoading();
    if (!this.ValidateDataPackName() || !this.ValidateURL())
      global::UI.GetInstance().HideGenericLoading();
    else
      this.SubmitNewDataPackURL();
  }

  private bool ValidateDataPackName()
  {
    if (this.nameInputField.text.Length >= 8)
      return true;
    Helpers.ShowToast(Regex.Replace(Translation.GetText("enter-valid-name"), "\\{3\\}", (byte) 8.ToString()));
    return false;
  }

  private bool ValidateURL()
  {
    Uri result;
    if ((!Uri.TryCreate(this.urlInputField.text, UriKind.Absolute, out result) ? 0 : (result.Scheme == Uri.UriSchemeHttp ? 1 : (result.Scheme == Uri.UriSchemeHttps ? 1 : 0))) == 0)
    {
      Helpers.ShowToast(Translation.GetText("enter-valid-url"));
      return false;
    }
    if (!(result.Scheme == Uri.UriSchemeHttp))
      return true;
    Helpers.ShowToast(Translation.GetText("enter-valid-url") + " (HTTPS)");
    return false;
  }

  private async void SubmitNewDataPackURL()
  {
    CreateDataPackModal createDataPackModal = this;
    await AjaxRequest.SimplePost(new Dictionary<string, object>()
    {
      {
        "name",
        (object) createDataPackModal.nameInputField.text
      },
      {
        "url",
        (object) createDataPackModal.urlInputField.text
      },
      {
        "userid",
        (object) DataPackController.instance.DataPackUserId
      }
    }, new AjaxRequestUnityWebRequestCallback(createDataPackModal.SubmitNewDataPackURLCallback), AjaxRequest.DataTitles.datapacksUploadURL);
  }

  private void SubmitNewDataPackURLCallback(UnityWebRequest response)
  {
    global::UI.GetInstance().HideGenericLoading();
    JObject data = JObject.Parse(response.downloadHandler.text);
    if (CustomerDataController.JsonDataGetSuccess(data))
    {
      ModalController.Instance().CloseModal();
      Helpers.ShowToast(Translation.GetText("complete"));
      System.Action createDataPackSuccess = this.OnCreateDataPackSuccess;
      if (createDataPackSuccess == null)
        return;
      createDataPackSuccess();
    }
    else if (data.ContainsKey("error"))
      Helpers.ShowToast($"{Translation.GetText("dialog-error")} - {data["error"].ToString()}");
    else
      Helpers.ShowToast(Translation.GetText("error-server"));
  }

  private void DrawFooterText()
  {
    this.footerButton.GetComponentInChildren<TMP_Text>().text = Translation.TemplateReplace(Translation.GetText("data-pack-info-link"), new Dictionary<string, string>()
    {
      {
        "Click here",
        Translation.GetText("click-here")
      },
      {
        "Data Packs",
        Translation.GetText("data-packs")
      }
    });
    this.footerButton.gameObject.SetActive(true);
    this.footerButton.onClick.AddListener(new UnityAction(this.OpenCreateDataPackInstructionsModal));
  }

  private void OpenCreateDataPackInstructionsModal()
  {
    ModalController.Instance().ShowCreateDataPackInstructionsModal();
  }
}
