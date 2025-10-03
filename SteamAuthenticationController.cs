// Decompiled with JetBrains decompiler
// Type: SteamAuthenticationController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json.Linq;
using Steamworks;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine.Events;
using UnityEngine.Networking;

#nullable disable
public static class SteamAuthenticationController
{
  public static TokenStorage cachedToken;

  public static async Task<string> GetAuthenticationToken()
  {
    if (SteamAuthenticationController.cachedToken != null)
      return SteamAuthenticationController.cachedToken.Token;
    for (int attempts = 0; attempts < 3; ++attempts)
    {
      AuthTicket sessionTicketAsync = await SteamUser.GetAuthSessionTicketAsync(30.0);
      if (sessionTicketAsync != null)
      {
        SteamAuthenticationController.cachedToken = new TokenStorage()
        {
          Token = Helpers.ByteArrayToString(sessionTicketAsync.Data),
          lastTokenTime = DateTime.UtcNow
        };
        return SteamAuthenticationController.cachedToken.Token;
      }
    }
    return string.Empty;
  }

  public static async void ValidateUser()
  {
    string str = await new AjaxRequest().PostAsync(new Dictionary<string, object>(), new AjaxRequestUnityWebRequestCallback(SteamAuthenticationController.ValidateUserCallBack), AjaxRequest.DataTitles.SteamServerAuth);
  }

  private static async void ValidateUserCallBack(UnityWebRequest response)
  {
    if (CustomerDataController.JsonDataGetSuccess(JObject.Parse(response.downloadHandler.text)))
    {
      string customerData = await CustomerDataController.Instance.GetCustomerData();
    }
    else
    {
      SteamAuthenticationController.cachedToken = (TokenStorage) null;
      ServerRequestController.Instance.ShowRetryError("User failed validation", false, (UnityAction) (() => SteamAuthenticationController.ValidateUser()));
    }
  }
}
