// Decompiled with JetBrains decompiler
// Type: ReviewController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

#nullable disable
public class ReviewController : MonoBehaviour
{
  public static ReviewController Instance;
  private const int MatchplayedTargetNotFirstSes = 6;
  private const int MatchplayedTarget1stSes = 8;
  private const int MatchPlayedTarget = 5;

  public bool IsDisabled { get; set; }

  public void Awake()
  {
    if ((Object) ReviewController.Instance == (Object) null)
    {
      Object.DontDestroyOnLoad((Object) this.gameObject);
      ReviewController.Instance = this;
    }
    else
      Object.Destroy((Object) this.gameObject);
  }

  public int GetSessionCount() => PlayerPrefs.GetInt("sessions", 0);

  public int GetCurMatchPlayed()
  {
    if (!PlayerPrefs.HasKey("TotalMatchPlayedReview"))
      PlayerPrefs.SetInt("TotalMatchPlayedReview", 0);
    return PlayerPrefs.GetInt("TotalMatchPlayedReview", 0);
  }

  public void SetHasReviewed(bool Value)
  {
    PlayerPrefs.SetInt("RATE_DONT_SHOW_STATUS_1", Value ? 1 : 0);
  }

  public bool GetHasReviewd()
  {
    if (!PlayerPrefs.HasKey("RATE_DONT_SHOW_STATUS_1"))
      PlayerPrefs.SetInt("RATE_DONT_SHOW_STATUS_1", 0);
    return PlayerPrefs.GetInt("RATE_DONT_SHOW_STATUS_1", 0) == 1;
  }

  public void IncrementMatchPlayedTotal()
  {
    if (!PlayerPrefs.HasKey("TotalMatchPlayedReview"))
      PlayerPrefs.SetInt("TotalMatchPlayedReview", 0);
    PlayerPrefs.SetInt("TotalMatchPlayedReview", PlayerPrefs.GetInt("TotalMatchPlayedReview", 0) + 1);
  }

  public void ResetReviewData() => PlayerPrefs.SetInt("TotalMatchPlayedReview", 0);

  public void ShowReviewAndroid()
  {
  }

  public void CanShowReviewOrEnjoymentPrompt(bool wonMatch)
  {
    if (this.GetHasReviewd() || this.IsDisabled)
      return;
    if (CustomerDataController.Instance.CustomerDataHolder.Userdata.UserManagerProfile.ReviewFlag)
    {
      if (!this.ReviewPromptShowLogic(wonMatch))
        return;
      this.ResetReviewData();
    }
    else
    {
      if (!this.EnjoymentModalPromptLogic())
        return;
      ModalController.Instance().ShowEnjoymentModal();
    }
  }

  private bool EnjoymentModalPromptLogic() => false;

  private bool ReviewPromptShowLogic(bool wonMatch) => this.GetCurMatchPlayed() >= 5 && wonMatch;

  public void SetFlagOnProfile()
  {
    CustomerDataController.Instance.CustomerDataHolder.Userdata.UserManagerProfile.ReviewFlag = true;
    CustomerDataController.Instance.RequestSaveUserManagerProfile();
  }

  public void SendUpFeedback(string feedBackText)
  {
    AjaxRequest ajaxRequest = new AjaxRequest();
    Dictionary<string, object> dictionary = new Dictionary<string, object>();
    dictionary.Add("message", (object) feedBackText);
    if ((Object) UI.GetInstance() != (Object) null)
      UI.GetInstance().ShowGenericLoading();
    Dictionary<string, object> postData = dictionary;
    AjaxRequestUnityWebRequestCallback callback = new AjaxRequestUnityWebRequestCallback(this.SendUpFeedbackCallBack);
    ajaxRequest.PostAsync(postData, callback, AjaxRequest.DataTitles.sendFeedBack);
  }

  private void SendUpFeedbackCallBack(UnityWebRequest response)
  {
    if (CustomerDataController.JsonDataGetSuccess(JObject.Parse(response.downloadHandler.text)))
    {
      ModalController.Instance().CloseAllModals();
      Helpers.ShowToast(Translation.GetText("feedback-thank"));
    }
    else
      Helpers.ShowToast(Translation.GetText("error-server"));
    UI.GetInstance().HideGenericLoading();
  }
}
