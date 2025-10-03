// Decompiled with JetBrains decompiler
// Type: FirebaseEventLogger
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

#nullable disable
public static class FirebaseEventLogger
{
  private static string[] FlattenDict(Dictionary<string, string> myDict)
  {
    string[] strArray = new string[myDict.Count * 2];
    int index = 0;
    foreach (KeyValuePair<string, string> keyValuePair in myDict)
    {
      strArray[index] = keyValuePair.Key;
      strArray[index + 1] = keyValuePair.Value;
      index += 2;
    }
    return strArray;
  }

  public static bool IsLoggingEnabled() => true;

  public static string GetMatchPlayedString()
  {
    return "MatchesPlayed_" + PlayerPrefs.GetInt("gamesplayed", 0).ToString();
  }

  public static void LogInGamePurchaseEvent(string itemName, int creditsSpent)
  {
    Dictionary<string, string> parameters = new Dictionary<string, string>()
    {
      {
        "purchaseItemName",
        itemName
      },
      {
        "shopLocation",
        FirebaseEventLogger.GetScreenName(App.instance.ui.g_currentscreen)
      },
      {
        nameof (creditsSpent),
        creditsSpent.ToString()
      },
      {
        "saveID",
        FirebaseEventParam.GetsaveUIDParamValue()
      },
      {
        "initialCredits",
        (CustomerDataController.Instance.GoldBalance + creditsSpent).ToString()
      }
    };
    if (Save.CurrentSlot != -1)
    {
      parameters.Add("clubName", FirebaseEventParam.GetClubNameParamValue());
      parameters.Add("startingLeague", FirebaseEventParam.GetStartingLeagueParamValue());
    }
    bool track = SKAdNetworkController.Instance.IsAbleToTrack();
    AnalyticsController.LogEvent("inGamePurchase", parameters, track);
  }

  public static void LogEvent(
    string eventName,
    Dictionary<string, string> parameters,
    bool logSingular = false)
  {
  }

  public static void LogEvent(
    string eventName,
    string paramName,
    string paramVal,
    bool logSingular = false)
  {
  }

  public static void LogEvent(string eventName, bool logSingular = false)
  {
  }

  public static void LogScreenChange(int screenId)
  {
    AnalyticsController.LogEvent("showScreen", "screenName", ((ScreenId) screenId).ToPreComputeString());
  }

  public static void LogEvent(eNotifyableEvent WhichEvent)
  {
  }

  public static void TrackNewGameEvent()
  {
    AnalyticsController.LogEvent("newGame", new Dictionary<string, string>()
    {
      {
        "clubName",
        FirebaseEventParam.GetClubNameParamValue()
      },
      {
        "leagueName",
        FirebaseEventParam.GetLeagueNameParamValue()
      },
      {
        "gameMode",
        FirebaseEventParam.GetGameModeParamValue()
      },
      {
        "saveID",
        FirebaseEventParam.GetsaveUIDParamValue()
      },
      {
        "gameLanguage",
        App.instance.CustomerLang
      },
      {
        "userGold",
        CustomerDataController.Instance.GoldBalance.ToString()
      },
      {
        "userBoosts",
        CustomerDataController.Instance.BoostsBalance.ToString()
      },
      {
        "userCashTokens",
        CustomerDataController.Instance.CashTokenBalance.ToString()
      },
      {
        "averageRating",
        Game.CurrentUserClubData.AverageRating.ToString()
      }
    }, (SKAdNetworkController.Instance.IsAbleToTrack() ? 1 : 0) != 0);
  }

  public static void TrackPlayerSignedTransfer(
    PlayerData playerData,
    short clubToID,
    short clubFromID,
    int value,
    string goldProductName,
    eType type)
  {
    AnalyticsController.LogEvent("playerSigned", new Dictionary<string, string>()
    {
      {
        "saveID",
        FirebaseEventParam.GetsaveUIDParamValue()
      },
      {
        "age",
        playerData.Age.ToString()
      },
      {
        "playerName",
        playerData.Name
      },
      {
        "position",
        Helpers.GetBasicPositionAnalyticString(playerData.Position)
      },
      {
        "agentFee",
        playerData.CalculateAgentFee().ToString()
      },
      {
        "transferFee",
        value.ToString()
      },
      {
        "transferType",
        goldProductName == "" ? type.ToString() : goldProductName
      }
    });
  }

  public static void TrackPlayerSoldTransfer(
    PlayerData playerData,
    short clubToID,
    short clubFromID,
    int value,
    string goldProductName,
    eType type)
  {
    AnalyticsController.LogEvent("playerSold", new Dictionary<string, string>()
    {
      {
        "cashGained",
        value.ToString()
      },
      {
        "age",
        playerData.Age.ToString()
      },
      {
        "position",
        Helpers.GetPlayerPositionString(playerData.PreferredPosition)
      },
      {
        "transferFeePaid",
        value.ToString()
      },
      {
        "playerName",
        playerData.Name
      },
      {
        "saveID",
        FirebaseEventParam.GetsaveUIDParamValue()
      },
      {
        "transferType",
        type.ToString()
      }
    });
  }

  public static void TrackMatchCompleteEvents(Fixture fixture)
  {
    bool track = SKAdNetworkController.Instance.IsAbleToTrack();
    FirebaseEventLogger.TrackMatchCompleteEvent(fixture, track);
  }

  private static void TrackMatchCompleteEvent(Fixture fixture, bool ableToTrack)
  {
    AnalyticsController.LogEvent("matchComplete", new Dictionary<string, string>()
    {
      {
        "gameMode",
        FirebaseEventParam.GetGameModeParamValue()
      },
      {
        "ratingDifference",
        FirebaseEventLogger.GetMatchRatingDifference(fixture).ToString()
      },
      {
        "scoreLine",
        $"{fixture.homeScore}-{fixture.awayScore}"
      },
      {
        "saveID",
        FirebaseEventParam.GetsaveUIDParamValue()
      },
      {
        "matchResult",
        fixture.GetFixtureResultForTeam(Game.instance.GetUserTeamId(fixture)).ToString()
      },
      {
        "matchType",
        !fixture.IsInternationalMode ? "Club" : "International"
      }
    }, ableToTrack);
  }

  private static int GetMatchRatingDifference(Fixture fixture)
  {
    return !fixture.IsInternationalMode ? Game.CurrentUserClubData.squad.CompareTop15RatingWith(Game.clubData(fixture.OpponentId(Game.GetCurrentUserClubID())).squad) : Game.CurrentUserInternationalTeam.Squad.CompareTop15RatingWith(Game.GetInternationalTeam((int) fixture.OpponentId((short) Game.CurrentUserInternationalTeamId)).Squad);
  }

  public static string GetScreenName(int id) => ((ScreenId) id).ToPreComputeString();

  [StructLayout(LayoutKind.Sequential, Size = 1)]
  public struct EventName
  {
    public const string LoadGame = "loadGame";
    public const string MatchComplete = "matchComplete";
    public const string MatchStart = "matchStart";
    public const string MatchSkipped = "matchQuickPlay";
    public const string NewGame = "newGame";
    public const string StartChooseLeagues = "startChooseLeagues";
    public const string StartDataPack = "startDataPack";
    public const string StartNewGamePressed = "startNewGamePressed";
    public const string TransferWindowOpen = "transferWindowOpen";
    public const string TransferWindowShut = "transferWindowShut";
    public const string ManagerCustomise = "onboardingManagerCustomise";
    public const string VisitManagerCustomise = "visitOnboardingManagerCustomise";
    public const string CreditsOut = "creditsOut";
    public const string InternationalTournamentStart = "internationalTournamentStart";
    public const string InternationalTournamentComplete = "internationalTournamentComplete";
    public const string InternationalAccepted = "internationalAccepted";
    public const string NotificationAndroidOptIn = "notificationOptInAndroid";
    public const string ContinuePressed = "continuePressed";
    public const string VisitSaleModal = "shopVisitSaleModal";
    public const string ConnectionError = "connectionError";
    public const string CupWon = "cupWon";
  }
}
