// Decompiled with JetBrains decompiler
// Type: CreateClub
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.CreateClub.UI;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

#nullable disable
public class CreateClub
{
  public const string CacBadgeTempImagePath = "CaC_TEMP";
  public static bool CaCBadgeIsDirty;
  public static System.Action OnUpdateCreateClubData;

  public static string CacBadgeSaveImagePath => "CaC_" + Save.CurrentSlot.ToString();

  public static void OverrideClubData(Club oldClub)
  {
    global::CreateClub.OverwriteClubName(oldClub);
    oldClub.photoFile = new PhotoFileURL();
    oldClub.photoFile.PhotoFileName = (string) null;
    global::CreateClub.ResetSquadNumbers(oldClub);
    global::CreateClub.OverwriteBadgeData(oldClub);
    global::CreateClub.OverwriteKitData(oldClub);
    oldClub.TeamFormation = (byte) 0;
    oldClub.BitterRivals = new List<short>();
    oldClub.YearFounded = (short) Game.instance.CurrentDate.Year;
    global::CreateClub.SendAnalyticEvents();
  }

  public static void ResetSquadNumbers(Club oldClub)
  {
    oldClub.AvailableSquadNo = new List<byte>();
    for (byte index = 1; index < (byte) 100; ++index)
      oldClub.AvailableSquadNo.Add(index);
  }

  public static void OverwriteClubName(Club oldClub)
  {
    oldClub.Name = CreateClubScreen.CaCData.ClubName;
    oldClub.ShortName = CreateClubScreen.CaCData.ClubAbbrName;
    System.Action updateCreateClubData = global::CreateClub.OnUpdateCreateClubData;
    if (updateCreateClubData == null)
      return;
    updateCreateClubData();
  }

  public static void OverwriteKitData(Club oldClub)
  {
    if (string.IsNullOrEmpty(CreateClubScreen.CaCData.HomeKit.CustomKitID))
    {
      oldClub.HomeColour1 = CreateClubScreen.CaCData.HomeKit.PrimColour;
      oldClub.HomeColour2 = CreateClubScreen.CaCData.HomeKit.SecColour;
      oldClub.KitID = CreateClubKitOptions.GetStyleIDFromIndex((KitStyleAssetID) CreateClubScreen.CaCData.HomeKit.Style);
      oldClub.HomeShortsColour1 = CreateClubScreen.CaCData.HomeKit.ShortsColour;
      oldClub.HomeShortsColour2 = CreateClubScreen.CaCData.HomeKit.SocksColour;
    }
    else
    {
      bool home = CreateClubScreen.CaCData.HomeKit.CustomKitID.Contains("Home");
      oldClub.HomeColour1 = KitLoader.GetPlaceholderKitData(CreateClubScreen.CaCData.HomeKit.CustomKitID, home).shirtPrimaryColour.ToHex();
    }
    if (string.IsNullOrEmpty(CreateClubScreen.CaCData.AwayKit.CustomKitID))
    {
      oldClub.AwayColour1 = CreateClubScreen.CaCData.AwayKit.PrimColour;
      oldClub.AwayColour2 = CreateClubScreen.CaCData.AwayKit.SecColour;
      oldClub.AwayKitID = CreateClubKitOptions.GetStyleIDFromIndex((KitStyleAssetID) CreateClubScreen.CaCData.AwayKit.Style);
      oldClub.AwayShortsColour1 = CreateClubScreen.CaCData.AwayKit.ShortsColour;
      oldClub.AwayShortsColour2 = CreateClubScreen.CaCData.AwayKit.SocksColour;
    }
    else
    {
      bool home = CreateClubScreen.CaCData.AwayKit.CustomKitID.Contains("Home");
      oldClub.AwayColour1 = KitLoader.GetPlaceholderKitData(CreateClubScreen.CaCData.AwayKit.CustomKitID, home).shirtPrimaryColour.ToHex();
    }
    System.Action updateCreateClubData = global::CreateClub.OnUpdateCreateClubData;
    if (updateCreateClubData == null)
      return;
    updateCreateClubData();
  }

  public static void OverwriteBadgeData(Club oldClub)
  {
    if (CreateClubScreen.HasSetBadge)
      oldClub.photoFile.FileName = global::CreateClub.CacBadgeSaveImagePath;
    else
      oldClub.photoFile.FileName = "SM23CaCBadgeDefault";
  }

  private static void SendAnalyticEvents()
  {
    AnalyticsController.LogEvent("selectTeamName", "name", CreateClubScreen.CaCData.ClubName);
    AnalyticsController.LogEvent("selectStadiumName", "name", CreateClubScreen.CaCData.StadiumName);
    AnalyticsController.LogEvent("selectHomeKit", new Dictionary<string, string>()
    {
      {
        "kitChoice",
        $"{$"{CreateClubScreen.CaCData.HomeKit.PrimColour}_{CreateClubScreen.CaCData.HomeKit.SecColour}_{(Enum) (KitStyleAssetID) CreateClubScreen.CaCData.HomeKit.Style}"}_{CreateClubScreen.CaCData.HomeKit.ShortsColour}_{CreateClubScreen.CaCData.HomeKit.SocksColour}"
      },
      {
        "saveID",
        FirebaseEventParam.GetsaveUIDParamValue()
      }
    });
    AnalyticsController.LogEvent("selectAwayKit", new Dictionary<string, string>()
    {
      {
        "kitChoice",
        $"{$"{CreateClubScreen.CaCData.AwayKit.PrimColour}_{CreateClubScreen.CaCData.AwayKit.SecColour}_{(Enum) (KitStyleAssetID) CreateClubScreen.CaCData.AwayKit.Style}"}_{CreateClubScreen.CaCData.AwayKit.ShortsColour}_{CreateClubScreen.CaCData.AwayKit.SocksColour}"
      },
      {
        "saveID",
        FirebaseEventParam.GetsaveUIDParamValue()
      }
    });
    AnalyticsController.LogEvent("selectBadge", new Dictionary<string, string>()
    {
      {
        "badgeID",
        $"{CreateClubScreen.CaCData.BadgeData.BadgePrimCol}_{CreateClubScreen.CaCData.BadgeData.BadgeSecCol}_style{CreateClubScreen.CaCData.BadgeData.BadgeStyle}"
      },
      {
        "saveID",
        FirebaseEventParam.GetsaveUIDParamValue()
      }
    });
  }

  public static bool IsClubCreatedClub(short clubID)
  {
    return App.instance.IsCreateClubSave && (int) clubID == (int) Game.GetCurrentUserClubID();
  }

  public static void CreateNewStadium(short clubID, string name)
  {
    int stadiumDataId = Club.GetStadiumDataID(clubID);
    StadiumData stadium = Game.instance.g_StadiumData[stadiumDataId];
    global::CreateClub.OverwriteStadiumName(stadium, name);
    global::CreateClub.ResetStadiumCapacity(clubID, stadium);
    Club club = Game.clubData(clubID);
    club.RecalcFanbaseSize();
    club.OrigFanbase = club.CurrentFanbase;
  }

  public static void OverwriteStadiumName(StadiumData stadium, string name)
  {
    stadium.Name = name;
    System.Action updateCreateClubData = global::CreateClub.OnUpdateCreateClubData;
    if (updateCreateClubData == null)
      return;
    updateCreateClubData();
  }

  private static void ResetStadiumCapacity(short clubID, StadiumData stadium)
  {
    StadiumPiece[] stadiumPieces = Game.instance.g_ClubFacilities[(int) clubID].StadiumPieces;
    int num = 0;
    for (int index = 0; index < stadiumPieces.Length; ++index)
    {
      stadiumPieces[index].pieceLevel = stadiumPieces[index].isCorner ? 0 : 1;
      num += StadiumStaticData.GetStadiumPieceCapacity(1, stadiumPieces[index].pieceLocation);
    }
    stadium.Size = num;
  }

  public static void ReleasePlayers(List<PlayerData> addedPlayers)
  {
    Club club = Game.instance.g_ClubData[(int) Game.instance.g_startClubID];
    for (int index = club.squad.Players.Count - 1; index >= 0; --index)
    {
      PlayerData player = club.squad.Players[index];
      if (!player.IsOnLoan && !addedPlayers.Contains(player))
        global::CreateClub.ReleasePlayer(player);
    }
  }

  public static void ReleasePlayer(PlayerData playerData)
  {
    Game.clubData(Game.instance.g_startClubID).squad.RemovePlayer(playerData, eSquadAction.Ignore);
    playerData.ClubId = (short) -1;
    TransfersController instance = TransfersController.instance;
    Transfer transfer = new Transfer();
    transfer.Type = eType.FreeAgent;
    transfer.ClubBidFromId = (short) 0;
    transfer.ClubBidToId = Game.instance.g_startClubID;
    transfer.PlayerId = playerData.Id;
    transfer.Amount = 0;
    transfer.Date = Game.instance.CurrentDate;
    transfer.SeasonId = Game.instance.g_season.SeasonID;
    instance.ReleasePlayer(transfer, false);
    playerData.ClearPreviousClubs();
    TransfersController.instance.HistoryManager.RemoveAllTransferHistoryForPlayer(playerData.Id);
  }

  public static void HandleLoanedPlayers()
  {
    List<PlayerData> playersInclLoanedOut = Game.instance.g_ClubData[(int) Game.instance.g_startClubID].GetPlayersInclLoanedOut();
    PlayerSquad players = Club.GetPlayers(Game.instance.g_startClubID);
    int count = playersInclLoanedOut.Count;
    for (int index = 0; index < count; ++index)
    {
      if (playersInclLoanedOut[index].IsOnLoan)
      {
        if ((int) playersInclLoanedOut[index].LoanParentClubId == (int) Game.instance.g_startClubID)
          global::CreateClub.RemoveLoanedOutPlayer(players, playersInclLoanedOut[index]);
        else
          global::CreateClub.RemoveLoanedInPlayer(players, playersInclLoanedOut[index]);
      }
    }
    global::CreateClub.RemoveLoanHistory();
  }

  private static void RemoveLoanedOutPlayer(PlayerSquad squad, PlayerData playerData)
  {
    global::CreateClub.RemoveOriginalPlayerFromSquad(Club.GetPlayers(playerData.ClubId), playerData);
    playerData.ReturnFromLoan(Game.instance.g_startClubID);
    global::CreateClub.RemoveOriginalPlayerFromSquad(squad, playerData);
    global::CreateClub.ReleasePlayer(playerData);
  }

  private static void RemoveLoanedInPlayer(PlayerSquad squad, PlayerData playerData)
  {
    Club.GetPlayers(playerData.LoanParentClubId).AddPlayer(playerData, eSquadAction.Ignore);
    playerData.ReturnFromLoan(playerData.LoanParentClubId);
    global::CreateClub.RemoveOriginalPlayerFromSquad(squad, playerData);
    TransfersController.instance.HistoryManager.RemoveAllTransferHistoryForPlayer(playerData.Id);
  }

  private static void RemoveLoanHistory()
  {
    LoanReturnManager returnManager = TransfersController.instance.LoanManager.ReturnManager;
    List<LoanReturn> loanReturnList = new List<LoanReturn>();
    for (int index = 0; index < returnManager.ReturnDates.Count; ++index)
    {
      if (returnManager.ReturnDates[index].IsManagedClubBidFrom || returnManager.ReturnDates[index].IsManagedClubBidTo)
        loanReturnList.Add(returnManager.ReturnDates[index]);
    }
    for (int index = 0; index < loanReturnList.Count; ++index)
      returnManager.ReturnDates.Remove(loanReturnList[index]);
  }

  private static void RemoveOriginalPlayerFromSquad(PlayerSquad squad, PlayerData playerData)
  {
    squad.RemovePlayer(playerData, eSquadAction.Ignore);
  }

  public static List<PlayerData> AddPlayersFromJson()
  {
    List<PlayerData> playerDataList = new List<PlayerData>();
    short gStartClubId = Game.instance.g_startClubID;
    byte rating = (byte) LeagueData.GetRating(Club.GetLeagueDataId(Game.instance.g_startClubID));
    CreateClubPlayerCollection playerCollection = JsonUtility.FromJson<CreateClubPlayerCollection>(Resources.Load<TextAsset>("CreateClubPlayers/Players" + Game.instance.g_CountryData[(int) Club.GetAssociationID(gStartClubId)].Code).text);
    PlayerSquad players = Club.GetPlayers(gStartClubId);
    PlayerContract playerContract = new PlayerContract();
    Club club = Game.clubData(gStartClubId);
    int maxValue = int.MaxValue;
    for (int index = 0; index < playerCollection.CreatedPlayers.Length; ++index)
    {
      CreateClubPlayer createdPlayer = playerCollection.CreatedPlayers[index];
      PlayerData playerData = createdPlayer.CreatePlayerData(gStartClubId, rating, maxValue);
      createdPlayer.SetHiddenAttributes(playerData);
      playerContract.Generate(playerData, club);
      playerData.Contract.Wage = playerContract.Wage;
      Game.instance.g_PlayerData.Add(playerData);
      players.AddPlayer(playerData, eSquadAction.Ignore);
      --maxValue;
      playerDataList.Add(playerData);
    }
    return playerDataList;
  }

  public static void ShowInvestors()
  {
    Association association = Game.clubData(Game.instance.CurrentManagedClubId).Association;
    DateTime dateTime1 = association.GetSeasonStartDate(Game.instance.g_season.SeasonID).AddDays(1.0);
    DateTime dateTime2 = association.GetSeasonStartDate(Game.instance.g_season.SeasonID).AddDays(6.0);
    if (!(Game.instance.CurrentDate > dateTime1) || !(Game.instance.CurrentDate <= dateTime2) || Game.instance.ManagedClubProfile.HasInvestor)
      return;
    GameLoopController.Instance.PauseGameLoopForInvestorObjectives();
  }

  public static void SaveBadgeImage()
  {
    string cbadgesDirectory = BadgeScreenshot.GetCaCBadgesDirectory();
    string sourceFileName = cbadgesDirectory + "/CaC_TEMP.png";
    string str = $"{cbadgesDirectory}/{global::CreateClub.CacBadgeSaveImagePath}.png";
    Game.instance.CurrentManagedClub.CacData.BadgeName = str;
    if (File.Exists(str))
      File.Delete(str);
    File.Move(sourceFileName, str);
    global::CreateClub.CaCBadgeIsDirty = true;
  }
}
