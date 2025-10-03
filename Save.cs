// Decompiled with JetBrains decompiler
// Type: Save
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Game_Logic.Competition;
using SQLite4Unity3d;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using UnityEngine;

#nullable disable
public class Save
{
  public const byte CreateClubDefaultSlot = 0;
  public const byte CareerDefaultSlot = 1;
  public const byte AdFreeSaveSlot = 2;
  public static System.Action OnSaveSuccess;
  public const string SaveFilePrefix = "SM25";
  public const string SaveGameFilenamePrefix = "SM25_save_";
  public const string ErrorLogFilename = "SM25_ErrorLog.txt";
  public const byte LatestSaveFileVersion = 20;
  public static int saveVersion = 20;
  public static string buildVersion;
  public static string saveUID;
  public static int DataPackID;
  public static int CurrentSlot = -1;
  public static bool saveInProgress = false;
  public static bool LoadGameFailure;
  private const string SaveGameTempFilename = "SM25_save_TEMP";
  private const string SaveGameTagMetadata = "?tag=metadata";
  private const string SaveGameTagGame = "?tag=game";
  private const string DatabaseDataIdentifier = "_data_";
  private const string EasySaveDataIdentifier = "_save_";
  private const string SaveDatabaseFilenamePrefix = "SM25_data_";
  private const string EasySaveFilenamePrefix = "SM25_save_";
  private static string saveFileUid;
  private static int fillMissingDataRetries;
  private static int SaveRetryAttempts;
  private static float saveStartTime;
  private static int lastSelectedSaveSlot = -1;

  public static bool AreSavesVIPLocked
  {
    get => VersionControl.IsAtLeastVersion(VersionControl.GameVersion.SM26);
  }

  public static Save.SaveVersions SaveVersion => (Save.SaveVersions) Save.saveVersion;

  public static bool SaveSlotLoaded => Save.CurrentSlot >= 0;

  public static bool EnableSaveSnapshots { get; set; } = false;

  public static int LastSelectedSaveSlot
  {
    get
    {
      if (Save.lastSelectedSaveSlot > -1)
        return Save.lastSelectedSaveSlot;
      KeyValuePair<int, SaveMetadata> saveFromAllModes = Save.GetMostRecentSaveFromAllModes();
      return saveFromAllModes.Value == null ? -1 : saveFromAllModes.Key;
    }
    private set => Save.lastSelectedSaveSlot = value;
  }

  public static async void WaitAndSave(int millisecondsDelay)
  {
    await Task.Delay(millisecondsDelay);
    Save.SaveData();
  }

  public static void SaveData() => Save.SaveData(Save.CurrentSlot);

  public static string SaveDatabaseFileName(int slotNum)
  {
    return $"{"SM25_data_"}{slotNum}_{Save.GetSaveFileUidFromSlotTracker(slotNum)}.db";
  }

  public static string SaveFileName(int slotNum)
  {
    return $"{"SM25_save_"}{slotNum}_{Save.GetSaveFileUidFromSlotTracker(slotNum)}";
  }

  public static string SnapshotFolderPath
  {
    get => $"{Application.persistentDataPath}/{Save.SaveFileName(Save.CurrentSlot)}_snapshots/";
  }

  public static void ResetSlot(int slot) => Save.CreateNewSlotSaveFileUid(slot);

  private static Dictionary<int, string> GetSlotsDictionary()
  {
    string trackingFilePath = Save.GetSlotTrackingFilePath();
    return !ES2.Exists(trackingFilePath) ? new Dictionary<int, string>() : ES2.LoadDictionary<int, string>(trackingFilePath);
  }

  private static void SetSaveFileUid(int slot)
  {
    Dictionary<int, string> slotsDictionary = Save.GetSlotsDictionary();
    if (slotsDictionary.ContainsKey(slot))
    {
      Save.saveFileUid = slotsDictionary[slot];
    }
    else
    {
      Save.saveFileUid = Guid.NewGuid().ToString().Substring(0, 8);
      slotsDictionary.Add(slot, Save.saveFileUid);
      ES2.Save<int, string>(slotsDictionary, Save.GetSlotTrackingFilePath());
    }
  }

  private static void RemoveSlotFromSlotTracker(int slot)
  {
    string trackingFilePath = Save.GetSlotTrackingFilePath();
    Dictionary<int, string> dictionary = ES2.Exists(trackingFilePath) ? ES2.LoadDictionary<int, string>(trackingFilePath) : new Dictionary<int, string>();
    if (!dictionary.ContainsKey(slot))
      return;
    dictionary.Remove(slot);
    ES2.Save<int, string>(dictionary, trackingFilePath);
  }

  private static string GetSaveFileUidFromSlotTracker(int slot)
  {
    string uidFromSlotTracker = (string) null;
    string trackingFilePath = Save.GetSlotTrackingFilePath();
    Dictionary<int, string> dictionary = ES2.Exists(trackingFilePath) ? ES2.LoadDictionary<int, string>(trackingFilePath) : new Dictionary<int, string>();
    if (dictionary.ContainsKey(slot))
      uidFromSlotTracker = dictionary[slot];
    return uidFromSlotTracker;
  }

  private static void UpdateDeleteList(string easySaveFilePath, string databaseFilePath)
  {
    string deleteListFilePath = Save.GetDeleteListFilePath();
    List<string> stringList = ES2.Exists(deleteListFilePath) ? ES2.LoadList<string>(deleteListFilePath) : new List<string>();
    stringList.Add(easySaveFilePath);
    stringList.Add(databaseFilePath);
    ES2.Save<string>(stringList, deleteListFilePath);
  }

  private static void CreateNewSlotSaveFileUid(int slot)
  {
    if (Save.GetSaveFileUidFromSlotTracker(slot) == null)
      return;
    string easySaveFilePath = Save.GetEasySaveFilePath(slot);
    string databaseFilePath = Save.GetDatabaseFilePath(slot);
    if (File.Exists(easySaveFilePath) && File.Exists(databaseFilePath))
      Save.UpdateDeleteList(easySaveFilePath, databaseFilePath);
    File.Delete(easySaveFilePath);
    File.Delete(databaseFilePath);
    Save.RemoveSlotFromSlotTracker(slot);
    Save.SetSaveFileUid(slot);
  }

  private static string GetSlotPartOfSaveFile(string filename)
  {
    int length = filename.LastIndexOf('_');
    return length == 4 ? filename.Remove(0, length + 1).Replace(".db", string.Empty) : Regex.Replace(filename.Substring(0, length), "SM25_data_", string.Empty, RegexOptions.IgnoreCase);
  }

  private static string GetCorrespondingDroppedEasySaveFile(string databaseFilename)
  {
    int num = databaseFilename.LastIndexOf('_');
    return num == 4 ? "SM25_save_" + databaseFilename.Remove(0, num + 1).Replace(".db", string.Empty) : databaseFilename.Replace("_data_", "_save_").Replace(".db", string.Empty);
  }

  private static void EnsureTrackingExistingFilesOnly()
  {
    foreach (int slot in Save.GetSlotsDictionary().Keys.ToArray<int>())
    {
      if (!File.Exists(Save.GetDatabaseFilePath(slot)))
        Save.RemoveSlotFromSlotTracker(slot);
    }
  }

  public static void CheckForNewlyDroppedSaveFiles()
  {
    Save.EnsureTrackingExistingFilesOnly();
    string str = Application.persistentDataPath + "/";
    Dictionary<int, string> slotsDictionary = Save.GetSlotsDictionary();
    foreach (FileInfo fileInfo in ((IEnumerable<FileInfo>) new DirectoryInfo(Application.persistentDataPath).GetFiles()).Where<FileInfo>((Func<FileInfo, bool>) (x => Regex.IsMatch(x.Name, "SM25.*\\.db", RegexOptions.IgnoreCase))))
    {
      string slotPartOfSaveFile = Save.GetSlotPartOfSaveFile(fileInfo.Name);
      int result = -1;
      int.TryParse(slotPartOfSaveFile, out result);
      if (!slotsDictionary.ContainsKey(result))
      {
        Save.SetSaveFileUid(result);
        string saveFileUid = Save.saveFileUid;
        if (!File.Exists($"{str}SM25_data_{slotPartOfSaveFile}_{saveFileUid}.db"))
        {
          File.Move(str + fileInfo.Name, $"{str}SM25_data_{slotPartOfSaveFile}_{saveFileUid}.db");
          string droppedEasySaveFile = Save.GetCorrespondingDroppedEasySaveFile(fileInfo.Name);
          if (File.Exists(str + droppedEasySaveFile))
            File.Move(str + droppedEasySaveFile, $"{str}SM25_save_{slotPartOfSaveFile}_{saveFileUid}");
        }
      }
    }
  }

  private static void CleanUpOldSaveFiles()
  {
    bool flag = true;
    string deleteListFilePath = Save.GetDeleteListFilePath();
    List<string> stringList = ES2.Exists(deleteListFilePath) ? ES2.LoadList<string>(deleteListFilePath) : new List<string>();
    if (stringList == null || stringList.Count <= 0)
      return;
    foreach (string path in stringList)
    {
      try
      {
        File.Delete(path);
      }
      catch
      {
        if (File.Exists(path))
          flag = false;
      }
    }
    if (!flag)
      return;
    ES2.Delete(deleteListFilePath);
  }

  private static string GetSlotTrackingFilePath() => Application.persistentDataPath + "/spath";

  private static string GetDeleteListFilePath() => Application.persistentDataPath + "/dlist";

  public static string GetDatabaseFilePath(int slot)
  {
    return $"{Application.persistentDataPath}/{Save.GetDatabaseFileName(slot)}";
  }

  public static string GetDatabaseFileName(int slotNum)
  {
    Save.SetSaveFileUid(slotNum);
    return $"SM25_data_{slotNum.ToString()}_{Save.saveFileUid}.db";
  }

  public static string GetEasySaveFilePath(int slot)
  {
    return $"{Application.persistentDataPath}/{Save.GetEasySaveFileName(slot)}";
  }

  public static string GetEasySaveFileName(int slotNum)
  {
    Save.SetSaveFileUid(slotNum);
    return $"SM25_save_{slotNum.ToString()}_{Save.saveFileUid}";
  }

  public static void SaveData(int slotNumber, bool showAnimation = true, bool firstSave = false)
  {
    if (Save.TrySaveGame(slotNumber, showAnimation, firstSave))
    {
      Save.SaveRetryAttempts = 0;
      System.Action onSaveSuccess = Save.OnSaveSuccess;
      if (onSaveSuccess != null)
        onSaveSuccess();
    }
    else
    {
      ++Save.SaveRetryAttempts;
      if (Save.SaveRetryAttempts >= 3)
      {
        App.instance.ExitGame();
      }
      else
      {
        Game.instance.sqLiteService.RecreateSavedGameDatabase(slotNumber);
        Save.SaveData(slotNumber, showAnimation, firstSave);
      }
    }
    GC.Collect();
    GC.WaitForPendingFinalizers();
  }

  public static bool TrySaveGame(int slotNumber, bool showAnimation, bool firstSave)
  {
    if (Save.saveInProgress && (double) Time.realtimeSinceStartup - (double) Save.saveStartTime > 5.0)
      Save.saveInProgress = false;
    if (Save.saveInProgress)
    {
      Helpers.ShowToast(Translation.GetText("saving-please-wait"));
      return false;
    }
    bool flag = false;
    Save.SaveGameState saveState = Save.SaveGameState.StartDatabaseSave;
    try
    {
      Save.saveInProgress = true;
      Save.saveStartTime = Time.realtimeSinceStartup;
      long ticks = CustomerDataController.Instance.ServerTime.Ticks;
      int num = Game.instance.sqLiteService.StartTransactionAndPersist(ticks) ? 1 : 0;
      saveState = Save.SaveGameState.StartEasySave;
      Save.PerformEasySave(slotNumber, showAnimation, firstSave, ticks);
      flag = num != 0;
    }
    catch (Exception ex)
    {
      Save.HandleSaveErrorUserInterface();
      Save.LogSaveError(ex);
    }
    finally
    {
      if (flag)
      {
        Save.EndTransactionAndClearDown();
        Save.MakeSaveSnapshotIfRequired(slotNumber);
      }
      else
        Save.HandleFailedSave(slotNumber, saveState);
      Save.saveInProgress = false;
    }
    return flag;
  }

  private static void EndTransactionAndClearDown()
  {
    Game.instance.sqLiteService.EndTransaction();
    Game.instance.g_season.Schedule.ClearPlayedFixtures();
    Game.instance.g_injuredPlayers.Clear();
  }

  private static void HandleSaveErrorUserInterface()
  {
    ModalController.Instance().CloseAllModals();
    Helpers.ShowSaveToast();
    Helpers.ShowSaveToastFailed();
  }

  private static void LogSaveError(Exception ex)
  {
    string message = $"Save Game Failed {ex.Message} {ex.StackTrace}";
    for (Exception innerException = ex.InnerException; innerException != null; innerException = innerException.InnerException)
      message = $"{message} {innerException.Message} {innerException.StackTrace}";
    Debug.LogError((object) message);
  }

  private static void HandleFailedSave(int slotNumber, Save.SaveGameState saveState)
  {
    if (saveState != Save.SaveGameState.StartEasySave)
      ;
    Game.instance.sqLiteService.CloseConnection();
  }

  private static void MakeSaveSnapshotIfRequired(int slotNumber)
  {
    if (!App.instance.DEBUG_TOOLS_PROCESSING && !App.instance.DEBUG_TOOLS_PROCESSING_MATCH_ENGINE && !Save.EnableSaveSnapshots)
      return;
    Save.MakeSaveSnapshot(slotNumber);
  }

  private static void MakeSaveSnapshot(int slotNumber)
  {
    string str1 = Application.persistentDataPath + "/";
    string sourceFileName1 = str1 + Save.SaveFileName(slotNumber);
    string sourceFileName2 = str1 + Save.SaveDatabaseFileName(slotNumber);
    DateTime currentDate = Game.instance.CurrentDate;
    string str2 = $"_{currentDate.Year.ToString()}_{currentDate.Month.ToString("D2")}_{currentDate.Day.ToString("D2")}";
    string snapshotFolderPath = Save.SnapshotFolderPath;
    if (!Directory.Exists(snapshotFolderPath))
      Directory.CreateDirectory(snapshotFolderPath);
    string path = snapshotFolderPath + str2;
    Directory.CreateDirectory(path);
    string destFileName1 = $"{path}/{Save.SaveFileName(slotNumber)}";
    string destFileName2 = $"{path}/{Save.SaveDatabaseFileName(slotNumber).Replace(".db", "")}.db";
    File.Copy(sourceFileName1, destFileName1, true);
    File.Copy(sourceFileName2, destFileName2, true);
  }

  public static void DeleteOldSnapshots(int keepLatestNumSaves = 4)
  {
    int count = keepLatestNumSaves * 2;
    if (!Directory.Exists(Save.SnapshotFolderPath))
      return;
    foreach (string path in ((IEnumerable<string>) Directory.GetFiles(Save.SnapshotFolderPath)).OrderByDescending<string, DateTime>((Func<string, DateTime>) (s => new FileInfo(s).CreationTime)).Skip<string>(count))
      File.Delete(path);
  }

  private static void PerformEasySave(
    int slotNumber,
    bool showToast,
    bool firstSave,
    long serverTimeTicks)
  {
    Save.saveVersion = 20;
    if (showToast)
      Helpers.ShowSaveToast();
    Game.instance.transfersControllerInstance = TransfersController.GetInstance();
    try
    {
      Save.PerformMetaDataSave(firstSave);
      App.instance.LastSaveServerTimeTicks = serverTimeTicks.ToString();
      if (Save.PerformEasySaveInBackgroundThread())
      {
        Save.SaveSuccess(showToast, slotNumber);
      }
      else
      {
        Helpers.ShowSaveToastFailed();
        throw new Exception("ES2 Save failed");
      }
    }
    catch (IOException ex)
    {
      throw new Exception("ES2 Save failed IO", (Exception) ex);
    }
    catch (Exception ex)
    {
      CrashReportLogging.LogToConsole($"Save::SaveGame() - failed to save data - {ex.Message} - {ex.StackTrace}");
      Helpers.ShowSaveToastFailed();
      ES2.Delete("SM25_save_TEMP");
      throw new Exception("ES2 Save failed", ex);
    }
  }

  private static string GetClubBadge(short managedClubId)
  {
    if (App.instance.IsCreateClubSave)
      return Game.instance.g_ClubData[(int) managedClubId].photoFile.FileName;
    return Game.instance.g_ClubData[(int) managedClubId].LogoFilename == null ? string.Empty : Game.instance.g_ClubData[(int) managedClubId].LogoFilename;
  }

  private static void PerformMetaDataSave(bool firstSave)
  {
    short currentUserClubId = Game.GetCurrentUserClubID();
    SaveMetadata saveMetadata1 = Save.LoadMetaData(Save.CurrentSlot);
    int num1 = saveMetadata1 == null | firstSave ? 1 : 0;
    string str = num1 != 0 ? Save.saveFileUid : saveMetadata1.SaveUID;
    int num2 = num1 != 0 ? App.instance.LoadedDataPackId : saveMetadata1.DataPackID;
    string clubBadge = Save.GetClubBadge(currentUserClubId);
    Club club = Game.instance.g_ClubData[(int) currentUserClubId];
    SaveMetadata saveMetadata2 = new SaveMetadata();
    saveMetadata2.Balance = (int) Game.instance.CurrentManagedClub.Balance;
    saveMetadata2.BuildVersion = Save.buildVersion;
    saveMetadata2.ClubBadge = clubBadge;
    saveMetadata2.SaveUID = str;
    saveMetadata2.GameDate = Game.instance.CurrentDate;
    saveMetadata2.LeaguePosition = (short) (byte) LeagueList.GetLeaguePosition(currentUserClubId);
    saveMetadata2.Name = club.Name;
    saveMetadata2.SaveDate = DateTime.Now;
    saveMetadata2.ClubID = currentUserClubId;
    saveMetadata2.WikiId = club.WikiId;
    saveMetadata2.PrimaryColour = club.HomeColour1;
    saveMetadata2.DataPackID = num2;
    saveMetadata2.CreateAClubSave = App.instance.IsCreateClubSave;
    Save.DataPackID = num2;
    Save.saveUID = str;
    ES2.Save<SaveMetadata>(saveMetadata2, "SM25_save_TEMP?tag=metadata".Replace("&#34;", string.Empty));
  }

  private static bool PerformEasySaveInBackgroundThread()
  {
    try
    {
      ES2.Save<Game>(Game.instance, "SM25_save_TEMP?tag=game");
      return true;
    }
    catch (Exception ex)
    {
      CrashReportLogging.Log($"Save::SaveInBackgroundThread() - failed to save data - {ex.Message} - {ex.StackTrace}");
      Helpers.ShowSaveToastFailed();
      ES2.Delete("SM25_save_TEMP");
      throw;
    }
  }

  private static void SaveSuccess(bool showToast, int slotNumber)
  {
    if (ES2.Exists("SM25_save_TEMP?tag=metadata"))
    {
      string easySaveFileName = Save.GetEasySaveFileName(slotNumber);
      if (ES2.Exists(easySaveFileName))
        ES2.Delete(easySaveFileName);
      ES2.Rename("SM25_save_TEMP", easySaveFileName);
      if (!showToast)
        return;
      Helpers.ShowSaveToastDone();
    }
    else
      Helpers.ShowSaveToastFailed();
  }

  public static void ReopenDatabaseConnection()
  {
    if (Save.CurrentSlot < 0)
      return;
    Game.instance.sqLiteService.OpenConnection(Save.CurrentSlot);
  }

  public static Dictionary<int, SaveMetadata> GetSaveGameSlotMetadata()
  {
    Dictionary<int, SaveMetadata> gameSlotMetadata = new Dictionary<int, SaveMetadata>();
    try
    {
      int num = 10;
      if (PlayerPrefs.HasKey("prefserversaveslots") && PlayerPrefs.GetString("prefserversaveslots") != "")
        num = Convert.ToInt32(PlayerPrefs.GetString("prefserversaveslots"));
      for (int index = 0; index < num; ++index)
      {
        SaveMetadata saveMetadata = Save.LoadMetaData(index);
        if (saveMetadata != null)
          gameSlotMetadata.Add(index, saveMetadata);
      }
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ("Save::GetSaveGameSlotMetadata() - exception " + ex.Message));
    }
    return gameSlotMetadata;
  }

  public static bool IsSaveSlotOccupied(int saveSlot)
  {
    return Save.GetSaveGameSlotMetadata().ContainsKey(saveSlot);
  }

  public static void DeleteSaveGame(int slotNumber)
  {
    try
    {
      string easySaveFileName = Save.GetEasySaveFileName(slotNumber);
      if (!ES2.Exists(easySaveFileName))
        return;
      ES2.Delete(easySaveFileName);
      Game.instance.sqLiteService.CloseConnectionWithGarbageCollection();
      Game.instance.sqLiteService.DeleteDatabase(slotNumber);
    }
    catch (Exception ex)
    {
      Debug.LogError((object) $"Save::DeleteSaveGame() - failed to delete from slot {slotNumber.ToString()} - {ex.Message}");
    }
  }

  public static SaveMetadata LoadMetaData(int slotNumber)
  {
    SaveMetadata saveMetadata = (SaveMetadata) null;
    string easySaveFileName = Save.GetEasySaveFileName(slotNumber);
    try
    {
      if (ES2.Exists(easySaveFileName))
        saveMetadata = ES2.Load<SaveMetadata>(easySaveFileName + "?tag=metadata");
    }
    catch
    {
    }
    return saveMetadata;
  }

  public static async Task LoadData(int slotNumber)
  {
    Save.CleanUpOldSaveFiles();
    Save.LastSelectedSaveSlot = slotNumber;
    string saveFilename = Save.GetEasySaveFileName(slotNumber);
    CrashReportLogging.LogToConsole("App::Load() - loading game data from filename: " + saveFilename);
    if (ES2.Exists(saveFilename))
    {
      Constants.isGameLoading = true;
      SaveMetadata saveMetadata = ES2.Load<SaveMetadata>(saveFilename + "?tag=metadata");
      Save.buildVersion = saveMetadata.BuildVersion;
      Save.saveUID = saveMetadata.SaveUID;
      Save.DataPackID = saveMetadata.DataPackID;
      Save.ConfigurePlayerWageCalculation(Save.buildVersion);
      if (saveMetadata.CreateAClubSave)
        App.instance.IsCreateClubSave = true;
      ImageController.GetInstance().SetupImageCacheDirectories(saveMetadata.DataPackID);
      await Task.Delay(50);
      (float, string)[] loadingInfo = new (float, string)[5]
      {
        (10f, string.Empty),
        (20f, Translation.GetText("downloading-game-data")),
        (40f, Translation.GetText("loading-images")),
        (60f, Translation.GetText("loading-league")),
        (80f, Translation.GetText("loading-schedule-data"))
      };
      for (int i = 0; i < loadingInfo.Length; ++i)
      {
        if (!Save.LoadGameFailure)
        {
          try
          {
            ES2.Load<Game>(saveFilename + "?tag=game");
            LoadingProgress.Report(loadingInfo[i].Item1, loadingInfo[i].Item2);
          }
          catch (Exception ex)
          {
            Save.LoadGameFailure = true;
            Save.LogSaveError(ex);
          }
          await Task.Delay(1);
        }
      }
      await Task.Delay(1);
      if (!Save.LoadGameFailure)
      {
        try
        {
          Game.instance.sqLiteService.LoadGameOpenConnection(slotNumber);
          Game.instance.sqLiteService.RestoreAll();
          Save.CheckEasySaveAndDatabaseSynchronised();
        }
        catch (SQLiteException ex)
        {
          Debug.LogError((object) "SQLiteService.LoadData(). Detected corrupt saved database.  Creating new database for slot.");
          Save.LogSaveError((Exception) ex);
          Game.instance.sqLiteService.RecreateSavedGameDatabase(slotNumber);
        }
        catch (Exception ex)
        {
          Save.LogSaveError(ex);
          Game.instance.sqLiteService.RecreateSavedGameDatabase(slotNumber);
        }
      }
      if (Save.LoadGameFailure)
      {
        Constants.isGameLoading = false;
        saveFilename = (string) null;
        return;
      }
      try
      {
        App.instance.GameStart();
        int num = Save.CurrentSlot != -1 ? 1 : 0;
        Save.CurrentSlot = slotNumber;
        Game.instance.sqLiteDataService.Restore();
        Save.FillMissingData(num != 0);
        TransfersController.instance.FreeAgentManager.RebuildLists();
        Stadium.yourGrassCut = PlayerPrefs.GetInt("GrassCutType" + Save.CurrentSlot.ToString());
        if (!UI.GetInstance().instantMatchMode)
          AnalyticsController.LogEvent("loadGame", new Dictionary<string, string>()
          {
            {
              "dataPackName",
              DataPackController.GetInstance().GetSelectedDataPackName()
            },
            {
              "currencyClubCash",
              Game.instance.CurrentManagedClub.Balance.ToString()
            },
            {
              "saveID",
              FirebaseEventParam.GetsaveUIDParamValue()
            },
            {
              "gameMode",
              FirebaseEventParam.GetGameModeParamValue()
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
        App.CheckManagedClubPlayers();
      }
      catch (Exception ex)
      {
        Save.LoadGameFailure = true;
        Save.LogSaveError(ex);
      }
      if (Save.LoadGameFailure)
      {
        Constants.isGameLoading = false;
        saveFilename = (string) null;
        return;
      }
      Constants.isGameLoading = false;
      App.instance.OnSaveGameStartedOrLoaded();
      loadingInfo = ((float, string)[]) null;
    }
    GC.Collect();
    GC.WaitForPendingFinalizers();
    saveFilename = (string) null;
  }

  private static void ConfigurePlayerWageCalculation(string buildVersion)
  {
    System.Version result;
    if (System.Version.TryParse(buildVersion, out result))
    {
      PlayerData.SetUseFixedWageCalculation(result.Major == 0 || result >= new System.Version(2, 2, 10));
    }
    else
    {
      CrashReportLogging.Log($"Save.LoadData - SaveMetadata.buildVersion invalid ({buildVersion})");
      UnityEngine.Debug.LogError((object) "Loading save - invalid buildVersion");
      PlayerData.SetUseFixedWageCalculation(false);
    }
  }

  private static void CheckEasySaveAndDatabaseSynchronised()
  {
    if (!(App.instance.LastSaveServerTimeTicks != Game.instance.sqLiteService.saveInfoTbl.GetLastSaveServerTimeTicks()))
      return;
    Debug.LogError((object) "Save.CheckEasySaveAndDatabaseAreSynchronised() failed check.");
  }

  public static void FillMissingData(bool saveSlotIsSet)
  {
    try
    {
      LeagueList.LoadStaticSQLiteData();
      Game.instance.g_PlayerData.PostLoad();
      Game.instance.g_ClubData.PostLoad();
      TransfersController.instance = Game.instance.transfersControllerInstance;
      TransfersController.instance.PostLoad();
      Game.instance.eventSystemController.CleanUpEventsForInvalidPlayers();
      PlayerConcernsScheduler.Instance.SetupTriggers();
      AssociationList.BuildCupLists();
      Game.instance.ManagerController.PostLoad();
      Game.instance.g_season.Schedule.RemoveUnplayedCupGames();
      Cup.RefreshScheduleAfterGameLoad();
      global::Competition.RefreshScheduleAfterGameLoad();
      FormationData.MakeGridPos();
      CustomFormationController.LoadSavedFormations();
      if (Game.instance.ChosenCountries.Contains(CountryAssociationID.USA))
        MLSPlayoffs.Instance.LoadMLSFixtureReferences();
      if (saveSlotIsSet)
      {
        UI.GetInstance().topBar.gameObject.SetActive(true);
        UI.GetInstance().CheckForAndCreateScreenIfNeeded(14);
      }
      GameHealthCheck.FixMultiSquadPlayersBug();
      if (Save.SaveVersion < Save.SaveVersions.TransferAI)
        ClubList.InitTransferAI();
      Save.fillMissingDataRetries = 0;
    }
    catch (Exception ex)
    {
      Save.LogUsefulGameInfo();
      Save.LogSaveError(ex);
      Debug.LogError((object) "Save.FillMissingData(). Detected corrupt saved database.  Creating new database for slot.");
      if (++Save.fillMissingDataRetries <= 3)
      {
        Game.instance.sqLiteService.RecreateSavedGameDatabase(Save.CurrentSlot);
        Save.FillMissingData(saveSlotIsSet);
      }
      else
      {
        Save.fillMissingDataRetries = 0;
        throw;
      }
    }
  }

  private static void LogUsefulGameInfo()
  {
    if ((UnityEngine.Object) Game.instance == (UnityEngine.Object) null)
      CrashReportLogging.LogToConsole("Save.LogUsefulGameInfo(). Game.instance is NULL");
    else
      CrashReportLogging.LogToConsole($"Save.LogUsefulGameInfo(). The managed club ID is: {(Game.instance.managedClub != null ? Game.instance.CurrentManagedClubId : Game.instance.g_startClubID).ToString()}, current date: {Game.instance.CurrentDate.ToString("U")}");
  }

  public static KeyValuePair<int, SaveMetadata> GetMostRecentSaveFromAllModes()
  {
    Dictionary<int, SaveMetadata> source = new Dictionary<int, SaveMetadata>();
    Dictionary<int, SaveMetadata> gameSlotMetadata = Save.GetSaveGameSlotMetadata();
    for (int index = 0; index < gameSlotMetadata.Count; ++index)
    {
      Dictionary<int, SaveMetadata> dictionary = source;
      KeyValuePair<int, SaveMetadata> keyValuePair = gameSlotMetadata.ElementAt<KeyValuePair<int, SaveMetadata>>(index);
      int key = keyValuePair.Key;
      keyValuePair = gameSlotMetadata.ElementAt<KeyValuePair<int, SaveMetadata>>(index);
      SaveMetadata saveMetadata = keyValuePair.Value;
      dictionary.Add(key, saveMetadata);
    }
    KeyValuePair<int, SaveMetadata> saveFromAllModes = new KeyValuePair<int, SaveMetadata>();
    if (source.Count != 0)
    {
      saveFromAllModes = source.First<KeyValuePair<int, SaveMetadata>>();
      foreach (KeyValuePair<int, SaveMetadata> keyValuePair in source)
      {
        if (saveFromAllModes.Value.SaveDate < keyValuePair.Value.SaveDate)
          saveFromAllModes = keyValuePair;
      }
    }
    return saveFromAllModes;
  }

  public enum SaveVersions
  {
    LoanRecallFix = 11, // 0x0000000B
    MOTM = 12, // 0x0000000C
    TrainingReports = 13, // 0x0000000D
    WorldNewsContinentalImages = 14, // 0x0000000E
    ObjectivesClaiming = 15, // 0x0000000F
    RecordTransferFee = 16, // 0x00000010
    ManagerTraits = 17, // 0x00000011
    YouthAcademy = 18, // 0x00000012
    ScoutChemistry = 19, // 0x00000013
    TransferAI = 20, // 0x00000014
  }

  public enum SaveGameState
  {
    StartEasySave,
    StartDatabaseSave,
  }
}
