// Decompiled with JetBrains decompiler
// Type: Constants
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public static class Constants
{
  public const string AuthType = "Steam";
  public const PlatformType PLATFORM_TYPE = PlatformType.Desktop;
  public const bool DEVELOPMENT_MODE = false;
  public const bool LOGGING_ENABLED = false;
  public static string ASSET_BUNDLE_BUILD_TYPE = "Steam";
  public static bool ZULU_MODE = false;
  public static bool LIVE_SCORES_ENABLED = true;
  public static bool IS_BETA = false;
  public const string WEST_AWS_SP_URL = "https://prod-sm25.invinciblesstudio.com/";
  public const string WEST_AWS_DEV_SP_URL = "https://dev-sm25.invinciblesstudio.com/";
  public const string WEST_AWS_SP_DATAPACKS_URL = "https://api.footballdatapacks.com/";
  public const string WEST_AWS_DEV_SP_DATAPACKS_URL = "https://dev-api.footballdatapacks.com/";
  public const string SERVER_PROCESS_PAYMENT = "ProcessAndroidPayment";
  public const string SP_URL = "https://prod-sm25.invinciblesstudio.com/";
  public const string SP_URL_Datapack = "https://api.footballdatapacks.com/";
  public const string SP_URL_DATAPACKS_UPLOAD = "https://api.footballdatapacks.com/v1/UploadDatapack";
  public const string SP_URL_DATAPACKS_RETRIEVE = "https://api.footballdatapacks.com/v1/RetrieveDatapackList";
  public const string SP_URL_DATAPACKS_SEARCH = "https://api.footballdatapacks.com/v1/SearchDatapacks";
  public const string SP_URL_DATAPACKS_UPLOADURL = "https://prod-sm25.invinciblesstudio.com/CreateDatapackURL";
  public const string SP_URL_GIVEFREEPACK = "https://prod-sm25.invinciblesstudio.com/GiveFreePack";
  public const string SP_URL_STARTER_REWARD_BUNDLE_CLAIM = "https://prod-sm25.invinciblesstudio.com/RewardStarterUserBundle";
  public const string SP_URL_DAILYLOGIN_REWARD_CLAIM = "https://prod-sm25.invinciblesstudio.com/ClaimDailyLoginReward";
  public const string SP_URL_PREORDER_REWARD_CLAIM = "https://prod-sm25.invinciblesstudio.com/GiveReleaseDayRewards";
  public const string SP_URL_RETRIEVE_SUPPORT_TICKETS = "https://prod-sm25.invinciblesstudio.com/RetrieveSupportTickets";
  public const string SP_URL_SEND_SUPPORT_TICKET = "https://prod-sm25.invinciblesstudio.com/CreateSupportTicket";
  public const string SP_URL_SEND_SUPPORT_TICKET_REPLY = "https://prod-sm25.invinciblesstudio.com/SendReply";
  public const string SP_URL_SEND_FEEDBACK = "https://prod-sm25.invinciblesstudio.com/SubmitFeedback";
  public const string SP_URL_GET_S3SIGNEDURL = "https://prod-sm25.invinciblesstudio.com/GetS3SignedURL";
  public const string SP_URL_SEND_CRASHREPORT = "https://prod-sm25.invinciblesstudio.com/CreateCrashReport";
  public const string SP_URL_PROCESS_PAYMENT = "https://prod-sm25.invinciblesstudio.com/ProcessAndroidPayment";
  public const string SP_URL_BUY_NONIAP_ITEM = "https://prod-sm25.invinciblesstudio.com/BuyNonIapItems";
  public const string SP_URL_SEND_FAILEDRECOVER_PURCHASE_TICKET = "https://prod-sm25.invinciblesstudio.com/CreateFailedPayment";
  public const string SP_URL_CONSUME_CASH_TO_ADD = "https://prod-sm25.invinciblesstudio.com/ConsumeCashToAdd";
  public const string SP_URL_CAREERHISTORY_RETRIEVE = "https://prod-sm25.invinciblesstudio.com/RetrieveUserCareerHistory";
  public const string SP_URL_SERVER_CONSUMEITEM = "https://prod-sm25.invinciblesstudio.com/ConsumeItems";
  public const string SP_URL_SERVER_AUTH = "https://prod-sm25.invinciblesstudio.com/AuthenticateFirebaseUser";
  public const string SP_URL_SERVER_RETRIEVEDATA = "https://prod-sm25.invinciblesstudio.com/RetrieveUserData";
  public const string SP_URL_SERVER_CLAIMOBJECTIVE = "https://prod-sm25.invinciblesstudio.com/ClaimObjectiveReward";
  public const string SP_URL_SERVER_REWARD_XP = "https://prod-sm25.invinciblesstudio.com/RewardXP";
  public const string SP_URL_SERVER_SAVEDATA = "https://prod-sm25.invinciblesstudio.com/SaveUserManagerProfile";
  public const string SP_URL_GDPR_DATA_REQUEST = "https://prod-sm25.invinciblesstudio.com/GDPRRequestData";
  public const string SP_URL_GDPR_DATA_DELETION = "https://prod-sm25.invinciblesstudio.com/GDPRRequestAccountDeletion";
  public const string SP_URL_IN_GAME_REWARD = "https://prod-sm25.invinciblesstudio.com/GiveIngameReward";
  public const string SP_URL_APPLY_CASH_TOKENS = "https://prod-sm25.invinciblesstudio.com/ApplyCashTokens";
  public const string SP_URL_CONFIRM_CASH_TOKENS = "https://prod-sm25.invinciblesstudio.com/ConfirmCashTokens";
  public const string SP_URL_REPORT_DATA_PACK = "https://prod-sm25.invinciblesstudio.com/ReportDatapack";
  public const string SP_URL_INITIALISE_STEAM_PURCHASE = "https://prod-sm25.invinciblesstudio.com/InitialiseSteamPayment";
  public const string SP_URL_FINALISE_STEAM_TRANSACTION = "https://prod-sm25.invinciblesstudio.com/FinaliseSteamPayment";
  public const string PREFS_LOGIN_ATTEMPT_DECLINED = "prefsloginattemptdeclined";
  public const string SP_URL_STEAM_SERVER_AUTH = "https://prod-sm25.invinciblesstudio.com/AuthenticateUser";
  public const string SP_URL_PurchaseManagerTrait = "https://prod-sm25.invinciblesstudio.com/PurchaseManagerTrait";
  public static List<string> AvailableLanguages = new List<string>()
  {
    "en_EN",
    "ar_EG",
    "es_ES",
    "fr_FR",
    "de_DE",
    "id_ID",
    "it_IT",
    "nl_NL",
    "pt_PT",
    "tr_TR",
    "ja_JP",
    "ko_KR",
    "ru_RU",
    "th_TH",
    "ms_MY",
    "pl_PL",
    "el_GR",
    "pt_BR",
    "zh_CN"
  };
  public static Dictionary<SystemLanguage, string> DEFAULT_LANGUAGE = new Dictionary<SystemLanguage, string>()
  {
    {
      SystemLanguage.English,
      "en_EN"
    },
    {
      SystemLanguage.Arabic,
      "ar_EG"
    },
    {
      SystemLanguage.Spanish,
      "es_ES"
    },
    {
      SystemLanguage.French,
      "fr_FR"
    },
    {
      SystemLanguage.German,
      "de_DE"
    },
    {
      SystemLanguage.Indonesian,
      "id_ID"
    },
    {
      SystemLanguage.Italian,
      "it_IT"
    },
    {
      SystemLanguage.Dutch,
      "nl_NL"
    },
    {
      SystemLanguage.Portuguese,
      "pt_PT"
    },
    {
      SystemLanguage.Turkish,
      "tr_TR"
    },
    {
      SystemLanguage.Japanese,
      "ja_JP"
    },
    {
      SystemLanguage.Korean,
      "ko_KR"
    },
    {
      SystemLanguage.Russian,
      "ru_RU"
    },
    {
      SystemLanguage.Thai,
      "th_TH"
    },
    {
      SystemLanguage.Greek,
      "el_GR"
    },
    {
      SystemLanguage.Polish,
      "pl_PL"
    },
    {
      SystemLanguage.Chinese,
      "zh_CN"
    },
    {
      SystemLanguage.ChineseSimplified,
      "zh_CN"
    },
    {
      SystemLanguage.ChineseTraditional,
      "zh_CN"
    }
  };
  public const int FreePackWaitTimeHours = 4;
  public static DateTime UnixEpochTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
  public const string GameNameLong = "Soccer Manager 2026";
  public const string GameNameShort = "SM26";
  public const string APPLE_STORE_PREFIX = "https://itunes.apple.com/app/soccer-manager-";
  public const string APPLE_STORE_LINK = "2025/id6449935779";
  public const string PLAYER_USERNAME_KEY = "playerusernamekey1234";
  public const string PREFS_DOB_MONTH = "prefsdobmonth1";
  public const string PREFS_DOB_YEAR = "prefsdobyear1";
  public const int MANAGER_NAME_SIZE_LIMIT = 20;
  public const string PREFS_ANALYTICS_ACQUIRE_INTERSTITIAL_ADVERT = "analyticsAcquireInterstitialAdvert";
  public const string IRONSRC_ANDROID = "1d51d901d";
  public const string IRONSRC_IOS = "1d51e032d";
  public const short CONST_CURRENCY_GBP = 1;
  public const short CONST_CURRENCY_EURO = 2;
  public const short CONST_CURRENCY_DOLLAR = 3;
  public static readonly Dictionary<short, string> AvailableCurrencies = new Dictionary<short, string>()
  {
    {
      (short) 1,
      "£"
    },
    {
      (short) 2,
      "€"
    },
    {
      (short) 3,
      "$"
    }
  };
  public static readonly Dictionary<short, double> CONST_CURRENCY_CONVERSION = new Dictionary<short, double>()
  {
    {
      (short) 1,
      1.0
    },
    {
      (short) 2,
      1.0
    },
    {
      (short) 3,
      1.0
    }
  };
  public const string BUTTON_ON_COLOUR = "009D05FF";
  public const string BUTTON_OFF_COLOUR = "8B0000FF";
  public const byte PLAYER_MAX_MORALE = 10;
  public const byte PLAYER_MAX_TEAM_CHEMISTRY = 100;
  public const string PREFS_HIGHLIGHT_MODE = "HighlightMode_1.0.5";
  public const string PREFS_LAST_HIGHLIGHT_MODE = "LastHighlightMode_1.0.5";
  public const string PREFS_MATCH_SPEED = "MatchSpeed";
  public const string PREFS_LAST_MATCH_SPEED = "LastMatchSpeed";
  public const string PREFS_MATCH_QUICK_GOALS = "MatchQuickGoals";
  public const string PREFS_MATCH_QUICK_REPLAYS = "MatchQuickReplays";
  public const string PREFS_MATCH_GRAPHICS_QUALITY_LEVEL = "MatchGraphicsQualityLevel";
  public const string PREFS_MATCH_GRAPHICS_MANUALLY_SET = "MatchGraphicsManuallySet";
  public const string PREF_LANG = "PrefLang";
  public const string PREF_CULTUREINFO_DEBUG = "PrefCultureInfoDebug";
  public const string PREFS_SERVER_SAVE_SLOTS = "prefserversaveslots";
  public const string PREFS_MATCHES_WITHOUT_REWARD_AD = "matcheswithoutrewardad";
  public const string PREFS_REWARD_ADS_WATCHED = "rewardadswatched";
  public const string PREF_SEEN_NOTIFICATION_PROMPT = "prefseenprompt";
  public const string PREFS_DATE_VISTED_TRAINING = "prefdatevisitedtraining";
  public const string PREFS_CURRENCY = "prefcurrency";
  public const string PREFS_SESSIONS = "sessions";
  public const string PREFS_GAMES_PLAYED = "gamesplayed";
  public const string PREFS_LAST_LOGIN_DATE = "lastlogindate";
  public const string PREF_HAS_SCHEDULED_NOTIFICATIONS = "HasScheduledNotifications";
  public const string PREFS_LOCAL_PLATFORM_CID = "prefscid";
  public const string PREFS_LOCAL_PLATFORM_USERNAME = "prefusername";
  public const string PREFS_ANALYTICS_VISITED_FACILITIES = "prefanalyticsvisitedfacilities";
  public const string PREFS_ANALYTICS_RUN_TRAINING = "prefanalyticsruntraining";
  public const string PREFS_ANALYTICS_RUN_SCOUT = "prefanalyticsrunscout";
  public const string PREFS_APPLE_USER_ID = "prefappleid";
  public const byte CONST_MAX_INBOX_MESSAGE_AGE_DAYS = 14;
  public const byte CONST_MINIMUM_NUMBER_OF_AVAILABLE_PLAYERS_POST_MATCH = 18;
  public const byte OG_PLAYER_INDEX_MODIFIER = 100;
  public const int DEFAULT_AJAX_TIMEOUT_AMOUNT = 25;
  public static bool runOnce = true;
  public static bool usingRTL = false;
  public static bool isGameLoading = false;
  public const byte FIRST_FREE_PACK = 1;
  public const byte EXTRA_FREE_PACK = 3;
  public const short SPOTLIGHT_REFRESH_PRICE = 100;
  public const string RATE_DONT_SHOW_STATUS_KEY = "RATE_DONT_SHOW_STATUS";
  public const string RATE_DONT_SHOW_STATUS_KEY_1 = "RATE_DONT_SHOW_STATUS_1";
  public const string GOOGLE_PLAY_LINK_PREFIX = "market://details?id=";
  public const string GameDisplayNameLong = "Soccer Manager 2026";
  public const string GameDisplayNameShort = "SM26";
  public const string TextHighlightColour = "#EFAD3F";
  public const string TextHighlightColourOpenTag = "<color=#EFAD3F>";
  public static readonly Color32 attributeRedColour = new Color32(byte.MaxValue, (byte) 0, (byte) 0, byte.MaxValue);
  public static readonly Color32 attributeGreenColour = new Color32((byte) 22, (byte) 90, (byte) 0, byte.MaxValue);
  public static readonly Color32 red = (Color32) Color.red;
  public static readonly Color32 green = new Color32((byte) 0, (byte) 169, (byte) 8, byte.MaxValue);
  public const int NO_SCREEN = -1;
  public const byte SPLASH_SCREEN = 0;
  public const byte CLUB_PICKER_SCREEN = 2;
  public const byte WORLD_NEWS_SCREEN = 3;
  public const byte CLUB_OVERVIEW_SCREEN = 4;
  public const byte SEARCH_SCREEN = 6;
  public const byte SQUAD_LIST_SCREEN = 9;
  public const byte TRAINING_SCREEN = 13;
  public const byte TACTICS_SCREEN = 14;
  public const byte MANAGER_SCREEN = 15;
  public const byte MATCHDAY_RESULTS_SCREEN = 19;
  public const byte SCOUT_SCREEN = 20;
  public const byte COUNTRY_PICKER_SCREEN = 22;
  public const byte MANAGER_TRAITS_SCREEN = 23;
  public const byte INBOX_SCREEN = 26;
  public const byte MATCHDAY_PREVIEW_SCREEN = 28;
  public const byte MATCHDAY_LINEUPS_SCREEN = 29;
  public const byte MATCH_PREVIEW_SCREEEN = 34;
  public const byte MATCH_REPORT_SCREEN = 35;
  public const byte CUP_DRAW_SCREEN = 36;
  public const byte CLUB_TRANSFERS_SCREEN = 40;
  public const byte YOUTH_SCREEN = 41;
  public const byte STADIUM_SCREEN = 43;
  public const byte FACILITIES_OVERVIEW_SCREEN = 45;
  public const byte SHORT_LIST_SCREEN = 46;
  public const byte CLUB_SEARCH_SCREEN = 50;
  public const byte SQUAD_STATS_SCREEN = 51;
  public const byte SQUAD_REPORTS_SCREEN = 52;
  public const byte BOARD_SCREEN = 53;
  public const byte MANAGER_STATS_SCREEN = 54;
  public const byte JOB_OFFERS_SCREEN = 56;
  public const byte TACTICS_INSTRUCTIONS_SCREEN = 60;
  public const byte TACTICS_SQUAD_SCREEN = 61;
  public const byte YOUTH_UPGRADES_SCREEN = 62;
  public const byte YOUTH_PLAYERS_SCREEN = 63 /*0x3F*/;
  public const byte SCOUT_ASSIGNMENTS_SCREEN = 64 /*0x40*/;
  public const byte SCOUT_UPGRADES_SCREEN = 65;
  public const byte SCOUT_REPORTS_SCREEN = 66;
  public const byte TRAINING_DRILLS_SCREEN = 67;
  public const byte TRAINING_UPGRADES_SCREEN = 68;
  public const byte TRAINING_REPORTS_SCREEN = 69;
  public const byte TRANSFERS_WORLD_SCREEN = 71;
  public const byte YOUTH_REPORTS_SCREEN = 72;
  public const byte CLUBZONE_UPGRADE_SCREEN = 73;
  public const byte CLUBZONE_ACTIONS_SCREEN = 74;
  public const byte CLUBZONE_REPORTS_SCREEN = 75;
  public const byte LEAGUE_SCHEDULE_SCREEN = 76;
  public const byte LEAGUE_TABLE_SCREEN = 77;
  public const byte LEAGUE_STATS_SCREEN = 78;
  public const byte DOMESTICCUP_SCHEDULE_SCREEN = 79;
  public const byte DOMESTICCUP_RESULTS_SCREEN = 80 /*0x50*/;
  public const byte DOMESTICCUP_STATS_SCREEN = 81;
  public const byte CONTINENTALCUP_SCHEDULE_SCREEN = 82;
  public const byte CONTINENTALCUP_TABLE_SCREEN = 83;
  public const byte CONTINENTALCUP_STATS_SCREEN = 84;
  public const byte CONTINENTALCUP_HISTORY_SCREEN = 85;
  public const byte DOMESTICCUP_HISTORY_SCREEN = 86;
  public const byte LEAGUE_HISTORY_SCREEN = 87;
  public const byte TRANSFER_PLAYER_SEARCH_SCREEN = 92;
  public const byte SCHEDULE_GRID_SCREEN = 95;
  public const byte FINANCE_SCREEN = 96 /*0x60*/;
  public const byte END_OF_SEASON_SCREEN = 97;
  public const byte SACKING_SCREEN = 98;
  public const byte OPPOSITION_CLUB_OVERVIEW_SCREEN = 155;
  public const byte CLUBZONE_SCREEN = 102;
  public const byte DEBUG_TOOLS_PANEL = 101;
  public const byte CREATE_CLUB_SCREEN = 103;
  public const byte LIVE_BIDS_SEND = 104;
  public const byte LIVE_BIDS_RECEIVE = 105;
  public const byte INTERNATIONAL_OVERVIEW_SCREEN = 106;
  public const byte INTERNATIONAL_INBOX_SCREEN = 107;
  public const byte INTERNATIONAL_WORLD_NEWS_SCREEN = 108;
  public const byte INTERNATIONAL_SQUAD_SCREEN = 109;
  public const byte PRESEASON_COMP_SCREEN = 200;
  public const byte INVESTOR_OBJECTIVE_SCREEN = 201;
  public const byte INTERNATIONAL_SQUAD_SELECTION_SCREEN = 202;
  public const byte INTERNATIONALCUP_SCHEDULE_SCREEN = 203;
  public const byte INTERNATIONALCUP_TABLE_SCREEN = 204;
  public const byte INTERNATIONALCUP_STATS_SCREEN = 205;
  public const byte INTERNATIONALCUP_HISTORY_SCREEN = 206;
  public const byte INTERNATIONAL_COMP_OVERVIEW = 207;
  public const byte INTERNATIONAL_MANAGER_SCREEN = 208 /*0xD0*/;
  public const byte INTERNATIONAL_TACTICS_SCREEN = 209;
  public const byte INTERNATIONAL_TACTICS_INSTRUCTIONS_SCREEN = 210;
  public const byte INTERNATIONAL_SQUAD_REPORTS_SCREEN = 211;
  public const byte INTERNATIONAL_SQUAD_STATS_SCREEN = 212;
  public const byte INTERNATIONAL_TACTICS_SQUAD_SCREEN = 213;
  public const byte ADVANCED_SEARCH_SCREEN = 214;
  public const byte LEAGUE_AWARDS_SCREEN = 215;
  public const string COLOUR_GREY = "898989FF";
  public const string COLOUR_WHITE = "FFFFFFFF";
  public const string COLOUR_RED = "b24026";
  public const string COLOUR_GREEN = "74c500";
  public const string COLOUR_BLUE = "0085F7";
  public const string COLOUR_GOLD = "EFAD41";
  public const string COLOUR_LIGHT_GREEN = "a2c500";
  public const string COLOUR_DARK_GREEN = "0ac550";
  public const string COLOUR_RELEGATION_RED = "b24026";
  public const string COLOUR_RESULT_RED = "b24026";
  public const string COLOUR_RESULT_GREEN = "0ac550";
  public const string COLOUR_RESULT_BLUE = "0085F7";
  public const int MAX_SEED = 32768 /*0x8000*/;
  public const bool DEBUG_LOG = true;
  public const short RESET_FACILITIES_COST = 500;
  public const bool SUSPENSIONS_ENABLED = true;
  public const bool INJURIES_ENABLED = true;
  public const int SecondsInDay = 86400;
  public const int SecondsInYear = 31536000;
  public const int AverageSecondsInYear = 31557600;
  public const int SecondsInWeek = 604800;
  public const byte KickOffTimeNoon = 12;
  public const byte KickOffTimeThree = 15;
  public const byte KickOffTimeFour = 16 /*0x10*/;
  public const byte KickOffTimeFive = 17;
  public const byte KickOffTimeEight = 20;
  public const int CONST_STADIUM_SIZE_ACHIEVEMENT_REQUIREMENT = 100000;
  public const byte CONST_NUM_OUTFIELD_PLYS = 11;
  public const byte CONST_NUM_SUB_PLYS = 7;
  public const byte CONST_NUM_TEAM_PLYS = 18;
  public const byte NumFirstTeamPlayers = 25;
  public const byte MinNumFirstTeamPlayers = 20;
  public const string CONST_DEFAULT_FORMATION = "4-2-3-1";
  public const byte NumPreSeasonFriendlies = 3;
  public const byte MaxClubsPerLeague = 29;
  public const byte MaxClubsPerCupGroup = 4;
  public const byte MaxTurnsPerCupGroup = 6;
  public const byte MaxTeamsRelegatedPerLeague = 4;
  public const byte NumTeamsToStoreInTopDivPromotionLOG = 8;
  public const byte CONST_SCOUT_FACILITY = 0;
  public const byte CONST_COACHING_FACILITY = 1;
  public const byte CONST_FACILITY_TECH_TREE_SCREEN = 1;
  public const byte CONST_FACILITY_ACTIVITY_SCREEN = 2;
  public const int CONST_FACILITY_COST_TRAINING = 500000;
  public const int CONST_FACILITY_COST_STADIUM = 2000000;
  public const int CONST_FACILITY_COST_SCOUTING = 1000000;
  public const int CONST_FACILITY_COST_YOUTH = 1000000;
  public const byte CONST_FACILITIES_STADIUM_CAPACITY = 0;
  public const byte CONST_FACILITIES_YOUTH_ACADEMY = 1;
  public const byte CONST_FACILITIES_TRAINING_GROUND = 2;
  public const byte CONST_FACILITIES_SCOUTING_NETWORK = 4;
  public const float TV_PREC = 0.5f;
  public const float GATE_PERC = 0.5f;
  public const byte PRIZEMONEY_PERC = 14;
  public const byte DescAny = 0;
  public const byte DescKeeper = 1;
  public const byte DescModernKeeper = 2;
  public const byte DescStopper = 10;
  public const byte DescGeneralDef = 11;
  public const byte DescBallPlayingDef = 12;
  public const byte DescFullback = 13;
  public const byte DescWingback = 14;
  public const byte DescBallWinningMid = 20;
  public const byte DescDeepPlaymaker = 21;
  public const byte DescBoxToBoxMid = 22;
  public const byte DescGeneralMid = 23;
  public const byte DescPlayMaker = 24;
  public const byte DescWideMid = 25;
  public const byte DescWinger = 27;
  public const byte DescAdvPlaymaker = 28;
  public const byte DescSupportStriker = 29;
  public const byte DescTargetMan = 40;
  public const byte DescFinisher = 41;
  public const byte DescWideFwd = 42;
  public const byte DescDeepFwd = 43;
  public const byte DescGeneralFwd = 44;
  public static int DefensivePosMask = (int) sbyte.MaxValue;
  public static int AttackingPosMask = 65408;

  public static int DefenceRightMask { get; } = 72;

  public static int DefenceLeftMask { get; } = 18;

  public static int MidfieldRightMask { get; } = 37440;

  public static int MidfieldCentreMask { get; } = 2336;

  public static int MidfieldLeftMask { get; } = 9360;

  public static int ForwardCentreMask { get; } = 57344 /*0xE000*/;

  public static byte[] GetGoalkeeperPlayerDescriptions()
  {
    return new byte[2]{ (byte) 1, (byte) 2 };
  }

  public static byte[] GetOutfieldPlayerDescriptions()
  {
    return new byte[19]
    {
      (byte) 10,
      (byte) 11,
      (byte) 12,
      (byte) 13,
      (byte) 14,
      (byte) 20,
      (byte) 21,
      (byte) 22,
      (byte) 23,
      (byte) 24,
      (byte) 25,
      (byte) 27,
      (byte) 28,
      (byte) 29,
      (byte) 40,
      (byte) 41,
      (byte) 42,
      (byte) 43,
      (byte) 44
    };
  }

  public static byte[] GetAllPlayerDescriptions()
  {
    return new byte[21]
    {
      (byte) 1,
      (byte) 2,
      (byte) 10,
      (byte) 11,
      (byte) 12,
      (byte) 13,
      (byte) 14,
      (byte) 20,
      (byte) 21,
      (byte) 22,
      (byte) 23,
      (byte) 24,
      (byte) 25,
      (byte) 27,
      (byte) 28,
      (byte) 29,
      (byte) 40,
      (byte) 41,
      (byte) 42,
      (byte) 43,
      (byte) 44
    };
  }

  public static int[] outfieldPos { get; } = new int[3]
  {
    14,
    8176,
    57344 /*0xE000*/
  };

  public class RatingColours
  {
    public static readonly Color32 DefaultGrey = new Color32((byte) 60, (byte) 60, (byte) 60, byte.MaxValue);
    public static readonly Color32 DarkOrange = new Color32((byte) 125, (byte) 32 /*0x20*/, (byte) 0, byte.MaxValue);
    public static readonly Color32 LightGreen = new Color32((byte) 141, (byte) 210, (byte) 38, byte.MaxValue);
    public static readonly Color32 Green = new Color32((byte) 71, (byte) 140, (byte) 49, byte.MaxValue);
    public static readonly Color32 DarkGreen = new Color32((byte) 22, (byte) 90, (byte) 0, byte.MaxValue);
    public static readonly Color32 Orange = new Color32(byte.MaxValue, (byte) 132, (byte) 0, byte.MaxValue);
    public static readonly Color32 Gold = new Color32((byte) 178, (byte) 129, (byte) 4, byte.MaxValue);
  }

  public enum OverlayElement
  {
    TOP_BAR,
    MODAL_CONTROLLER,
    DesktopCanvas,
    SideBar,
  }
}
