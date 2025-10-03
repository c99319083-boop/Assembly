// Decompiled with JetBrains decompiler
// Type: UserManagerProfileController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;

#nullable disable
public static class UserManagerProfileController
{
  private const int MaxCareerEntries = 15;
  private const int LevellingUpManagerPoints = 2;
  public const int MaxManagerLevels = 500;
  public const int XPBetweenLevels = 1000;
  public const int GamesNeedForCareerEntry = 10;
  public static System.Action OnManagerProfileUpdated;
  internal static ManagerXPController ManagerXPController = new ManagerXPController();

  public static Dictionary<int, UserManagerLevel> StaticManagerLevels { get; set; }

  public static UserManagerProfileContainer GetUserManagerProfileCurrent()
  {
    return CustomerDataController.Instance.CustomerDataHolder.Userdata.UserManagerProfile;
  }

  public static void PopulateUserManagerLevels()
  {
    UserManagerProfileController.StaticManagerLevels = JsonConvert.DeserializeObject<UserManagerLevels>(((TextAsset) Resources.Load("UserManagerLevelsJson", typeof (TextAsset))).text, new JsonSerializerSettings()
    {
      TypeNameHandling = TypeNameHandling.Objects
    }).Levels;
  }

  public static void SetNewUserProfile(string username, ManagerType baseType, bool isOver18)
  {
    UserManagerProfileContainer managerProfileCurrent = UserManagerProfileController.GetUserManagerProfileCurrent();
    managerProfileCurrent.ManagerUserName = username;
    managerProfileCurrent.BaseManagerType = baseType;
    managerProfileCurrent.IsOver18 = isOver18;
    CustomerDataController.Instance.RequestSaveUserManagerProfile();
  }

  public static void SetUserManagerType(ManagerType managerType)
  {
    UserManagerProfileController.GetUserManagerProfileCurrent().BaseManagerType = managerType;
    CustomerDataController.Instance.RequestSaveUserManagerProfile();
  }

  public static void AddOrUpdateTrophy(short clubID, Trophy trophy)
  {
    UserManagerProfileContainer managerProfileCurrent = UserManagerProfileController.GetUserManagerProfileCurrent();
    Trophy trophyCopy = trophy;
    if (!managerProfileCurrent.TrophiesEarned.ContainsKey(clubID))
      managerProfileCurrent.TrophiesEarned.Add(clubID, new TrophyList(trophyCopy));
    else if (!managerProfileCurrent.TrophiesEarned[clubID].Trophies.Any<Trophy>((Func<Trophy, bool>) (i => i.TrophyID == trophyCopy.TrophyID)))
    {
      managerProfileCurrent.TrophiesEarned[clubID].Trophies.Add(trophyCopy);
    }
    else
    {
      ++managerProfileCurrent.TrophiesEarned[clubID].Trophies.FirstOrDefault<Trophy>((Func<Trophy, bool>) (i => i.TrophyID == trophyCopy.TrophyID)).TimesWon;
      managerProfileCurrent.TrophiesEarned[clubID].Trophies.FirstOrDefault<Trophy>((Func<Trophy, bool>) (i => i.TrophyID == trophyCopy.TrophyID)).SeasonsWon.Add(Game.instance.g_season.SeasonID);
    }
    if (UserManagerProfileController.UserHasCareerEntry(Save.saveUID))
      UserManagerProfileController.UpdateCareerEntry(Save.saveUID, Game.instance.ManagedClubProfile.GetCurrentCareerEntry());
    else
      UserManagerProfileController.AddNewCareerEntry(Save.saveUID, Game.instance.ManagedClubProfile.GetCurrentCareerEntry());
  }

  public static bool UserHasCareerEntry(string UID)
  {
    return UserManagerProfileController.GetUserManagerProfileCurrent().CareerHistory.ContainsKey(UID);
  }

  public static void AddNewCareerEntry(string UID, CareerEntry careerEntry)
  {
    UserManagerProfileContainer managerProfileCurrent = UserManagerProfileController.GetUserManagerProfileCurrent();
    if (managerProfileCurrent.CareerHistory.Count >= 15)
      managerProfileCurrent.CareerHistory.Remove(managerProfileCurrent.CareerHistory.Keys.First<string>());
    if (!managerProfileCurrent.CareerHistory.ContainsKey(UID))
      managerProfileCurrent.CareerHistory.Add(UID, new CareerEntryList(careerEntry));
    CustomerDataController.Instance.RequestSaveUserManagerProfile();
  }

  public static void UpdateCareerEntry(string UID, CareerEntry careerEntry)
  {
    UserManagerProfileContainer managerProfileCurrent = UserManagerProfileController.GetUserManagerProfileCurrent();
    if (!managerProfileCurrent.CareerHistory[UID].CareerEntries.Any<CareerEntry>((Func<CareerEntry, bool>) (i => (int) i.ClubId == (int) careerEntry.ClubId)))
    {
      managerProfileCurrent.CareerHistory[UID].CareerEntries.Add(careerEntry);
    }
    else
    {
      int index = managerProfileCurrent.CareerHistory[UID].CareerEntries.FindIndex((Predicate<CareerEntry>) (i => (int) i.ClubId == (int) careerEntry.ClubId));
      managerProfileCurrent.CareerHistory[UID].CareerEntries[index] = careerEntry;
    }
    CustomerDataController.Instance.RequestSaveUserManagerProfile();
  }

  public static void SetDataPack(int packId, string packName, string packURL)
  {
    UserManagerProfileContainer managerProfileCurrent = UserManagerProfileController.GetUserManagerProfileCurrent();
    managerProfileCurrent.DataPackHolder.DataPackId = (long) packId;
    managerProfileCurrent.DataPackHolder.DataPackName = packName;
    managerProfileCurrent.DataPackHolder.DataPackUrl = packURL;
    managerProfileCurrent.DataPackHolder.ForceDataPackChange = ForceDataPackSelectionStatus.No;
  }

  public static string GetDataPackName()
  {
    return UserManagerProfileController.GetUserManagerProfileCurrent().DataPackHolder.DataPackName;
  }

  public static long GetDataPackID()
  {
    return UserManagerProfileController.GetUserManagerProfileCurrent().DataPackHolder.DataPackId;
  }

  public static string GetDataPackUrl()
  {
    return UserManagerProfileController.GetUserManagerProfileCurrent().DataPackHolder.DataPackUrl;
  }

  public static ForceDataPackSelectionStatus GetDataPackStatus()
  {
    return UserManagerProfileController.GetUserManagerProfileCurrent().DataPackHolder.ForceDataPackChange;
  }

  public static UserManagerLevel GetLevel(int level)
  {
    if (UserManagerProfileController.StaticManagerLevels.ContainsKey(level))
      return UserManagerProfileController.StaticManagerLevels[level];
    UserManagerLevel level1 = new UserManagerLevel()
    {
      LevelID = level,
      LevelReward = new UserManagerLevelReward()
    };
    level1.LevelReward.ManagerPoints = 2;
    return level1;
  }

  public static bool HasSpecialOfferExpired()
  {
    UserManagerProfileContainer managerProfileCurrent = UserManagerProfileController.GetUserManagerProfileCurrent();
    return Constants.UnixEpochTime.AddMilliseconds((double) managerProfileCurrent.SpecialOfferExpiryTime) <= CustomerDataController.Instance.ServerTime;
  }

  public static void SpecialofferSetLogic(bool CanSave = false)
  {
    UserManagerProfileContainer managerProfileCurrent = UserManagerProfileController.GetUserManagerProfileCurrent();
    DateTime dateTime = Constants.UnixEpochTime.AddMilliseconds((double) managerProfileCurrent.SpecialOfferExpiryTime);
    Constants.UnixEpochTime.AddMilliseconds((double) managerProfileCurrent.SpecialOfferEndTime);
    double num = CustomerDataController.Instance.CurUserSpentAmount();
    DateTime serverTime = CustomerDataController.Instance.ServerTime;
    if (!(dateTime <= serverTime))
      return;
    if (num == 0.0)
      UserManagerProfileController.SpecialOfferSetNew("sm25_bundle_super_offer", CanSave);
    else if (num > 5.0)
    {
      if (num > 15.0)
        UserManagerProfileController.SpecialOfferSetNew("sm25_bundle_champion_offer", CanSave);
      else
        UserManagerProfileController.SpecialOfferSetNew("sm25_bundle_ultimate_offer", CanSave);
    }
    else
      UserManagerProfileController.SpecialOfferSetNew("sm25_bundle_mega_offer", CanSave);
  }

  public static void SpecialOfferSetNew(string nextBundleID, bool canSave = false)
  {
    UserManagerProfileContainer managerProfileCurrent = UserManagerProfileController.GetUserManagerProfileCurrent();
    DateTimeOffset serverTime = (DateTimeOffset) CustomerDataController.Instance.ServerTime;
    managerProfileCurrent.SpecialOfferEndTime = serverTime.AddDays(1.0).ToUnixTimeMilliseconds();
    managerProfileCurrent.SpecialOfferExpiryTime = serverTime.AddDays(3.0).ToUnixTimeMilliseconds();
    managerProfileCurrent.SpecialOfferType = nextBundleID;
    if (!canSave)
      return;
    CustomerDataController.Instance.SaveUserManagerProfile(new AjaxRequestUnityWebRequestCallback(UserManagerProfileController.SpecialOfferSetNewCallback));
  }

  private static void SpecialOfferSetNewCallback(UnityWebRequest response)
  {
    if (string.IsNullOrEmpty(response.error))
    {
      if (CustomerDataController.JsonDataGetSuccess(JObject.Parse(response.downloadHandler.text)))
        return;
      DebugSM.LogError($"###SpecialOfferSetSave### -- Error from GetCustomerDataCallback -- {response.responseCode.ToString()} ----- {response.error}");
      ServerRequestController.Instance.ShowRetryError("Failed to retrieve customer data", true, (UnityAction) (() => CustomerDataController.Instance.SaveUserManagerProfile(new AjaxRequestUnityWebRequestCallback(UserManagerProfileController.SpecialOfferSetNewCallback))));
    }
    else
    {
      DebugSM.LogError($"###SpecialOfferSetSave### -- Error from GetCustomerDataCallback -- {response.responseCode.ToString()} ----- {response.error}");
      ServerRequestController.Instance.ShowRetryError($"Error from GetCustomerDataCallback -- {response.responseCode.ToString()} ----- {response.error}", true, (UnityAction) (() => CustomerDataController.Instance.SaveUserManagerProfile(new AjaxRequestUnityWebRequestCallback(UserManagerProfileController.SpecialOfferSetNewCallback))));
    }
  }

  public static bool CanClaimRewardVideoPack()
  {
    UserManagerProfileContainer managerProfileCurrent = UserManagerProfileController.GetUserManagerProfileCurrent();
    long num1 = 14400000;
    long num2 = CustomerDataController.Instance.CustomerDataHolder.Userdata.FreePackDate - num1;
    DateTime dateTime = CustomerDataController.Instance.minValue.AddMilliseconds((double) num2);
    if (managerProfileCurrent.RewardVideoFreePackDate <= 0L)
    {
      DateTimeOffset serverTime = (DateTimeOffset) CustomerDataController.Instance.ServerTime;
      managerProfileCurrent.RewardVideoFreePackDate = serverTime.ToUnixTimeMilliseconds();
    }
    return CustomerDataController.Instance.minValue.AddMilliseconds((double) managerProfileCurrent.RewardVideoFreePackDate) < dateTime;
  }

  public static void UpdateCareerEntryGamePlayed(CareerEntry careerEntry, string currentSeasonId)
  {
    if (!UserManagerProfileController.UserHasCareerEntry(Save.saveUID))
    {
      if (careerEntry.seasonHistory[currentSeasonId].GamesPlayed < (byte) 10)
        return;
      UserManagerProfileController.AddNewCareerEntry(Save.saveUID, careerEntry);
    }
    else
      UserManagerProfileController.UpdateCareerEntry(Save.saveUID, careerEntry);
  }

  public static void LocallyUpdateManagerLevelIfRequired(
    int updatedCurrentXP,
    int currentManagerLevel)
  {
    UserManagerLevel level = UserManagerProfileController.GetLevel(currentManagerLevel);
    if (updatedCurrentXP <= level.NextLevelXPRequired)
      return;
    CustomerDataController.Instance.CustomerDataHolder.Userdata.ManagerPoints += 2;
    int newLevel = ++CustomerDataController.Instance.CustomerDataHolder.Userdata.ManagerLevel;
    UserManagerProfileController.OnManagerLevelledUp(newLevel);
    ModalController.Instance().ShowLevelUpModal(newLevel);
  }

  public static void OnManagerLevelledUp(int newLevel)
  {
    AnalyticsController.LogEvent("managerLevelUp", new Dictionary<string, string>()
    {
      {
        "managerLevel",
        newLevel.ToString()
      },
      {
        "saveID",
        Save.saveUID
      }
    });
    System.Action managerProfileUpdated = UserManagerProfileController.OnManagerProfileUpdated;
    if (managerProfileUpdated == null)
      return;
    managerProfileUpdated();
  }
}
