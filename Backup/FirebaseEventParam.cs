// Decompiled with JetBrains decompiler
// Type: FirebaseEventParam
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Runtime.InteropServices;
using UnityEngine;

#nullable disable
public static class FirebaseEventParam
{
  public static string GetClubNameParamValue()
  {
    return Save.SaveSlotLoaded ? Club.GetName(Game.instance.CurrentManagedClubId) : "No Save Loaded";
  }

  public static string GetTeamNameParamValue()
  {
    if (!Save.SaveSlotLoaded)
      return "No Save Loaded";
    return UI.IsClubMode ? Club.GetName(Game.instance.CurrentManagedClubId) : Game.instance.CurrentManagedInternationalTeam.Name;
  }

  public static string GetGameTypeParamValue() => !App.instance.SkipMatch ? "standard" : "quick";

  public static string GetOpponentClubNameParamValue(short clubID) => Club.GetName(clubID);

  public static string GetLeagueNameParamValue()
  {
    LeagueData leagueData = Game.instance.g_LeagueData[Club.GetLeagueDataId(Game.instance.CurrentManagedClubId)];
    return $"{leagueData.Country.Code}Div{leagueData.Division}";
  }

  public static string GetOpponentClubLeagueParamValue(short clubID)
  {
    Club club = Game.clubData(clubID);
    return $"{club.Country.Code}_{LeagueData.GetName(club.LeagueID)}";
  }

  public static string GetGameModeParamValue()
  {
    if (!Save.SaveSlotLoaded)
      return "noSaveLoaded";
    return App.instance.IsCreateClubSave ? (UI.Mode != GameMode.Club ? "CaCInternational" : "CaC") : (UI.Mode != GameMode.Club ? "ClubInternational" : "Club");
  }

  public static string GetsaveUIDParamValue()
  {
    return Save.SaveSlotLoaded ? Save.saveUID : "noSaveLoaded";
  }

  public static string GetGameDateParamValue() => Game.instance.CurrentDate.ToString("yyyy-MM-dd");

  public static string GetMatchesPlayedParamValue()
  {
    return PlayerPrefs.GetInt("gamesplayed", 0).ToString();
  }

  public static string GetStartingLeagueParamValue()
  {
    if (!Save.SaveSlotLoaded)
      return "noSaveLoaded";
    LeagueData leagueData = Game.instance.g_LeagueData[Game.instance.g_startLeagueID];
    return $"{leagueData.Country.Code}Div{leagueData.Division}";
  }

  public static string GetGameLanguageParamValue()
  {
    return (Object) App.instance != (Object) null ? App.instance.CustomerLang : PlayerPrefs.GetString("PrefLang");
  }

  [StructLayout(LayoutKind.Sequential, Size = 1)]
  public struct ParamKey
  {
    public const string BadgeID = "badgeID";
    public const string Boosts = "boosts";
    public const string CashTokens = "cashTokens";
    public const string CurrentLeague = "currentLeague";
    public const string ClubName = "clubName";
    public const string Credits = "credits";
    public const string CreditsOut = "creditsOut";
    public const string Datapack = "datapack";
    public const string GameType = "gameType";
    public const string GameLanguage = "gameLanguage";
    public const string GameMode = "gameMode";
    public const string GraphicsDeviceName = "graphicsDeviceName";
    public const string GraphicsDeviceVersion = "graphicsDeviceVersion";
    public const string GraphicsDeviceVendor = "graphicsDeviceVendor";
    public const string InternationalTeam = "internationalTeam";
    public const string KitChoice = "kitChoice";
    public const string LeagueName = "leagueName";
    public const string MatchesPlayed = "matchesPlayed";
    public const string Number = "number";
    public const string RatingDifference = "ratingDifference";
    public const string SaveID = "saveID";
    public const string Saves = "saves";
    public const string ScoreLine = "scoreLine";
    public const string SeasonNumber = "seasonNumber";
    public const string Source = "source";
    public const string StartingLeague = "startingLeague";
    public const string Team = "team";
    public const string Tournament = "tournament";
    public const string Type = "type";
    public const string VipStatus = "vipStatus";
    public const string WinningTeam = "winningTeam";
    public const string ManagerBeard = "beard";
    public const string ManagerHair = "hairCut";
    public const string CupName = "cupName";
    public const string GameDate = "gameDate";
  }
}
