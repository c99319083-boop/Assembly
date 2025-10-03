// Decompiled with JetBrains decompiler
// Type: AnalyticsController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public static class AnalyticsController
{
  private const bool DevTrackingEnabled = true;

  public static void LogEvent(string eventName, bool logToSingular = false)
  {
  }

  public static void LogEvent(
    string eventName,
    string parameter,
    string value,
    bool logToSingular = false)
  {
  }

  public static void LogEvent(
    string eventName,
    Dictionary<string, string> parameters,
    bool logToSingular = false)
  {
  }

  public static void LogEvent(eNotifyableEvent notifyableEvent)
  {
  }

  public static void LogInGamePurchaseEvent(string product, int creditsSpent)
  {
  }

  public static void LogCashOutEvent(double cashSpent, string source)
  {
  }

  public static void TrackBoostOutEvent(BoostType boostType, string source)
  {
    AnalyticsController.LogEvent("boostOut", new Dictionary<string, string>()
    {
      {
        "saveID",
        FirebaseEventParam.GetsaveUIDParamValue()
      },
      {
        nameof (source),
        source
      },
      {
        "type",
        boostType.Name()
      }
    });
  }

  public static void TrackCashInEvent(string source, double amount)
  {
    AnalyticsController.LogEvent("cashIn", new Dictionary<string, string>()
    {
      {
        "number",
        amount.ToString()
      },
      {
        nameof (source),
        source
      },
      {
        "saveID",
        FirebaseEventParam.GetsaveUIDParamValue()
      },
      {
        "currency",
        App.CurrencySymbol
      }
    });
  }

  public static void TrackLogInEvent(string method)
  {
    AnalyticsController.LogEvent("login", "loginMethod", method);
  }

  public static void TrackLogInFailedEvent(string method, string error)
  {
    AnalyticsController.LogEvent("loginFail", new Dictionary<string, string>()
    {
      {
        "loginMethod",
        method
      },
      {
        "authorisationError",
        error
      }
    });
  }

  public static void TrackCreditsInEvent(long amount, string source)
  {
    AnalyticsController.LogEvent("creditsIn", new Dictionary<string, string>()
    {
      {
        "creditsIn",
        amount.ToString()
      },
      {
        nameof (source),
        source
      },
      {
        "saveID",
        FirebaseEventParam.GetsaveUIDParamValue()
      }
    });
  }

  public static void TrackNewGameEvent(short clubId)
  {
    UserManagerProfileContainer managerProfileCurrent = UserManagerProfileController.GetUserManagerProfileCurrent();
    LeagueData leagueData = Game.instance.g_LeagueData[Club.GetLeagueDataId(clubId)];
    AnalyticsController.LogEvent("startChooseLeagues", new Dictionary<string, string>()
    {
      {
        "leagueName",
        $"leagueName_{CountryData.GetCode(leagueData.AssociationID)}Div{leagueData.Division}"
      },
      {
        "datapack",
        managerProfileCurrent.DataPackHolder.DataPackName
      }
    });
  }

  public static void TrackCupWonEvent(string competitionName)
  {
    AnalyticsController.LogEvent("cupWon", new Dictionary<string, string>()
    {
      {
        "cupName",
        competitionName
      },
      {
        "saveID",
        FirebaseEventParam.GetsaveUIDParamValue()
      }
    });
  }

  public static void TrackManagerTraitEvent(string traitName, int level)
  {
    AnalyticsController.LogEvent("managerTraitUpgrade", new Dictionary<string, string>()
    {
      {
        "managerTrait",
        traitName
      },
      {
        "traitLevel",
        level.ToString()
      },
      {
        "currentManagerLevel",
        CustomerDataController.Instance.ManagerLevel.ToString()
      },
      {
        "saveID",
        FirebaseEventParam.GetsaveUIDParamValue()
      }
    });
  }

  public static void TrackCreditsOutEvent(int creditAmount, string source)
  {
  }
}
