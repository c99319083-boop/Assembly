// Decompiled with JetBrains decompiler
// Type: ShopHelpers
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;

#nullable disable
public class ShopHelpers : MonoBehaviour
{
  public const string ProductItemTypeGold = "Credits";
  public const string ProductItemTypeBoosts = "Boosts";
  public const string ProductItemTypeCash = "Cash";
  private const int YouthSpotlightCapRating = 88;
  private static PurchasedProductData missingPurchaseData;

  public static void PurchaseInAppProduct(string id, GameObject source = null)
  {
    if (!RemoteConfig.GetValue(RemoteKeys.ShopEnabled, true))
    {
      Helpers.ShowToast(Translation.GetText("beta-notavailable"));
    }
    else
    {
      if (!ShopController.Instance.UserAbleToPurchase(true))
        return;
      if (!Helpers.HasInternetConnection())
      {
        Helpers.ShowToast(Translation.GetText("error-server"));
      }
      else
      {
        UI.GetInstance().ShowGenericLoading(Translation.GetText("processing-purchase"));
        ShopController.Instance.PurchaseInAppProduct(id);
        AudioController.Instance.PlayBigPurchaseSFX();
      }
    }
  }

  public static void GiveCashInjection(double amount, int creditsToTake)
  {
    if (creditsToTake <= 0)
      return;
    string str = "";
    if ((long) creditsToTake == ShopProducts.InGameItems.SmCash1.Cost)
      str = "cashinjection1";
    else if ((long) creditsToTake == ShopProducts.InGameItems.SmCash2.Cost)
      str = "cashinjection2";
    else if ((long) creditsToTake == ShopProducts.InGameItems.SmCash3.Cost)
      str = "cashinjection3";
    else if ((long) creditsToTake == ShopProducts.InGameItems.SmCash4.Cost)
      str = "cashinjection4";
    else if ((long) creditsToTake == ShopProducts.InGameItems.SmCash5.Cost)
      str = "cashinjection5";
    else if ((long) creditsToTake == ShopProducts.InGameItems.SmCash6.Cost)
      str = "cashinjection6";
    if (str.Length > 0)
    {
      UI.GetInstance().ShowGenericLoading(Translation.GetText("processing-purchase"));
      Dictionary<string, object> callBackedVars = new Dictionary<string, object>()
      {
        {
          nameof (amount),
          (object) amount.ToString()
        },
        {
          "productName",
          (object) str
        }
      };
      CustomerDataController.Instance.ConsumeItem(0, creditsToTake, new AjaxRequestUnityWebRequestCallback(ShopHelpers.GiveCashInjectionCallback), callBackedVars);
    }
    else
      ModalController.Instance().ShowInsufficientInGameCurrencyModal(CurrencyType.Gold);
  }

  public static void GiveCashInjectionCallback(UnityWebRequest response)
  {
    UI.GetInstance().HideGenericLoading();
    JObject data = JObject.Parse(response.downloadHandler.text);
    JObject jobject = JObject.Parse(data["callback"].ToString());
    if (CustomerDataController.JsonDataGetSuccess(data))
    {
      AnalyticsController.LogInGamePurchaseEvent(jobject["productName"].ToString(), (int) data["originalinput"][(object) "Credits"]);
      ShopHelpers.UpdateCashInjection((int) data["updatedvalues"][(object) "Credits"], (double) jobject["amount"]);
    }
    else
      ModalController.Instance().ShowInsufficientInGameCurrencyModal(CurrencyType.Gold);
  }

  public static void UpdateCashInjection(int balance, double amount)
  {
    Game.instance.CurrentManagedClub.Balance += amount;
    Game.instance.CurrentManagedClub.BalanceSheet[Game.instance.CurrentManagedClub.CurrentBalanceSheet].CashInjection += amount;
    CustomerDataController.Instance.SetCreditAmount(balance, "cashInjection");
    AnalyticsController.TrackCashInEvent("CashInjection", amount);
    Save.SaveData();
  }

  public static void GiveCashConsumeCashToAdd(double amount)
  {
    float cashAmount = App.instance.GetCashAmount((long) amount);
    Game.instance.CurrentManagedClub.Balance += (double) cashAmount;
    Game.instance.CurrentManagedClub.BalanceSheet[Game.instance.CurrentManagedClub.CurrentBalanceSheet].CashInjection += (double) cashAmount;
    AnalyticsController.TrackCashInEvent("CashPurchase", (double) cashAmount);
    Save.SaveData();
  }

  public static void SendUpMissingPurchaseItem(PurchasedProductData sendupData)
  {
    AjaxRequest ajaxRequest = new AjaxRequest();
    ShopHelpers.missingPurchaseData = sendupData;
    Dictionary<string, object> postData = new Dictionary<string, object>()
    {
      {
        "purchaseinfo",
        (object) sendupData
      }
    };
    AjaxRequestUnityWebRequestCallback callback = new AjaxRequestUnityWebRequestCallback(ShopHelpers.SendUpMissingPurchaseItemCallBack);
    ajaxRequest.PostAsync(postData, callback, AjaxRequest.DataTitles.sendUpFailedRecoverItemTicket);
  }

  private static void SendUpMissingPurchaseItemCallBack(UnityWebRequest response)
  {
    if (CustomerDataController.JsonDataGetSuccess(JObject.Parse(response.downloadHandler.text)))
    {
      ShopHelpers.missingPurchaseData = (PurchasedProductData) null;
    }
    else
    {
      string error = "SendUpMissingPurchaseItemCallBack() Success == false, ticket failed to be sent, reposting again.";
      ServerRequestController.Instance.ShowRetryError(error, true, (UnityAction) (() => ShopHelpers.SendUpMissingPurchaseItem(ShopHelpers.missingPurchaseData)));
    }
  }

  public static double AverageTeamRatingForShopPricesOfClub(short clubID, int numPlayers = 15)
  {
    SortableClubPlayerList sortableListStatic = Game.clubData(clubID).squad.GetPlayersAsSortableListStatic();
    sortableListStatic.Sort(new Comparison<PlayerData>(CustomSort.SortByRatingQuickOnlyDesc));
    double num = 0.0;
    numPlayers = Math.Min(numPlayers, sortableListStatic.Count);
    for (int key = 0; key < numPlayers; ++key)
      num += (double) sortableListStatic[key].GetRating();
    return num / (double) numPlayers;
  }

  public static double AverageTeamRatingForShopPricesYouth(int numPlayers = 15)
  {
    SortableClubPlayerList sortableListStatic = Game.CurrentUserClubData.squad.GetPlayersAsSortableListStatic();
    sortableListStatic.Sort(new Comparison<PlayerData>(CustomSort.SortByRatingQuickOnlyDesc));
    double num1 = 0.0;
    numPlayers = Math.Min(numPlayers, sortableListStatic.Count);
    for (int key = 0; key < numPlayers; ++key)
      num1 += (double) sortableListStatic[key].GetRating();
    double num2 = num1 / (double) numPlayers;
    if (num2 > 88.0)
      num2 = 88.0;
    return num2;
  }
}
