// Decompiled with JetBrains decompiler
// Type: DataPackController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

#nullable disable
public class DataPackController : MonoBehaviour
{
  public static DataPackController instance;
  public static readonly List<int> DefaultLeaguesForCustomLogos = new List<int>()
  {
    28
  };
  public static readonly List<short> DefaultClubsForCustomLogos = new List<short>()
  {
    (short) 9,
    (short) 1,
    (short) 2,
    (short) 11,
    (short) 12,
    (short) 15,
    (short) 21,
    (short) 27,
    (short) 31 /*0x1F*/,
    (short) 32 /*0x20*/,
    (short) 40,
    (short) 44,
    (short) 49,
    (short) 52,
    (short) 55,
    (short) 76,
    (short) 80 /*0x50*/,
    (short) 85,
    (short) 88
  };
  private static List<int> forceCustomLogoForLeagues = DataPackController.DefaultLeaguesForCustomLogos;
  private static List<short> forceCustomLogoForClubs = DataPackController.DefaultClubsForCustomLogos;
  private DataPackState dataPackState;
  private DataPackDownloader dataPackDownloader;

  public System.Action OnNamePackChange { get; set; }

  public System.Action OnNamePackChangeError { get; set; }

  public DataPackDownloader DataPackDownloader => this.dataPackDownloader;

  private void Awake()
  {
    if ((UnityEngine.Object) DataPackController.instance == (UnityEngine.Object) null)
    {
      DataPackController.instance = this;
      UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) this);
      this.Init();
    }
    else
    {
      if (!((UnityEngine.Object) DataPackController.instance != (UnityEngine.Object) this))
        return;
      UnityEngine.Object.Destroy((UnityEngine.Object) this.gameObject);
    }
  }

  private void Init()
  {
    this.dataPackState = new DataPackState();
    this.dataPackDownloader = this.GetComponent<DataPackDownloader>();
  }

  public static void ConfigureFromRemoteConfig()
  {
    DataPackController.forceCustomLogoForLeagues = JsonConvert.DeserializeObject<List<int>>(RemoteConfig.GetValue(RemoteKeys.CustomLogoLeagues, JsonConvert.SerializeObject((object) DataPackController.DefaultLeaguesForCustomLogos)));
    DataPackController.forceCustomLogoForClubs = JsonConvert.DeserializeObject<List<short>>(RemoteConfig.GetValue(RemoteKeys.CustomLogoClubs, JsonConvert.SerializeObject((object) DataPackController.DefaultClubsForCustomLogos)));
  }

  public static DataPackController GetInstance() => DataPackController.instance;

  public string DataPackUserId => "SM26-" + CustomerDataController.Instance.GetCurUserID();

  public void ApplyDefaultDataPack()
  {
    App.instance.LoadedDataPackId = 11;
    using (MemoryStream s = new MemoryStream((Resources.Load("default_datapack") as TextAsset).bytes))
      DataPackParser.ProcessNamePackData((Stream) s);
    DataPackParser.ApplyHardCodedDefaultPackData();
    DataPackParser.FillMissingNames();
    GC.Collect();
    GC.WaitForPendingFinalizers();
  }

  public bool ShouldForceDataPackSelection()
  {
    return this.dataPackState.GetForceDataPackSelectionStatus() != ForceDataPackSelectionStatus.No;
  }

  public void SetPackToDefaultPack()
  {
    this.StartCoroutine(this.ChangeNamePackCoroutine(11, Translation.GetText("defaultpack"), (string) null));
  }

  public IEnumerator ChangeNamePackCoroutine(int packID, string packName, string packURL)
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    DataPackController dataPackController = this;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      dataPackController.StartCoroutine(dataPackController.ChangeNamePack(packID, packName, packURL));
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    UI.GetInstance().ShowGenericLoading();
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) 0;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  public void UnsetSelectedPack()
  {
    UserManagerProfileController.SetDataPack(-1, "", "");
    CustomerDataController.Instance.RequestSaveUserManagerProfile();
    this.dataPackState.SetDataPack(-1, "", "");
  }

  public IEnumerator LoadSelectedNamePack()
  {
    DataPackController dataPackController = this;
    int packId = dataPackController.dataPackState.GetCurrentPackID();
    string packName = dataPackController.dataPackState.GetCurrentPackName();
    string packUrl = dataPackController.dataPackState.GetCurrentPackURL();
    if (!dataPackController.IsCorrectDataPackLoaded())
    {
      UI.GetInstance().ShowGenericLoading(Translation.GetText("loading-data-pack"));
      yield return (object) 0;
      if (App.instance.LoadedDataPackId != -1)
      {
        DataPackParser.UnloadLoadedDataPack();
        App.instance.LoadedDataPackId = -1;
      }
      yield return (object) dataPackController.StartCoroutine(dataPackController.ApplySelectedDataPack(packId, packName, packUrl));
      if (packId != 11)
      {
        yield return (object) 0;
        DataPackParser.FillUnsetNames();
      }
      UI.GetInstance().HideGenericLoading();
    }
  }

  private IEnumerator DownloadSelectedPack(int packId, string packName, string packUrl)
  {
    DataPackController dataPackController = this;
    if (App.instance.LoadedDataPackId != -1)
    {
      DataPackParser.UnloadLoadedDataPack();
      App.instance.LoadedDataPackId = -1;
    }
    yield return (object) dataPackController.StartCoroutine(dataPackController.DownloadDataPack(packId, packName, packUrl));
    if (App.instance.LoadedDataPackId == packId)
    {
      yield return (object) 0;
      DataPackParser.FillUnsetNames();
    }
  }

  public bool IsCorrectDataPackLoaded()
  {
    return App.instance.LoadedDataPackId == this.dataPackState.GetCurrentPackID() && this.IsDataPackIdValid(App.instance.LoadedDataPackId);
  }

  public bool IsDataPackOutOfDate()
  {
    return DataPackParser.MaxNamePackPlayerDataID < StaticDataParser.MaxStaticDataPlayerWikiId || (int) DataPackParser.MaxNamePackClubDataID < (int) StaticDataParser.MaxStaticDataClubWikiId;
  }

  public string GetSelectedDataPackName() => this.dataPackState.GetCurrentPackName();

  public int GetSelectedDataPackId() => this.dataPackState.GetCurrentPackID();

  public bool IsCustomLogoForLeague(eLeagueDataId leagueId)
  {
    return DataPackController.forceCustomLogoForLeagues.Contains((int) leagueId);
  }

  public bool IsCustomLogoForClub(short clubId)
  {
    return DataPackController.forceCustomLogoForClubs.Contains(clubId);
  }

  private IEnumerator ChangeNamePack(int packId, string packName, string packURL)
  {
    yield return (object) App.instance.ParseGameStaticDataIfNeeded(false);
    if (packId == 11)
    {
      this.OnChangeNamePackSuccess(packId, packName, (string) null);
      yield return (object) this.LoadSelectedNamePack();
    }
    else if (this.dataPackDownloader.IsPackCached(packId))
    {
      this.OnChangeNamePackSuccess(packId, packName, packURL);
      yield return (object) this.LoadSelectedNamePack();
    }
    else
      yield return (object) this.DownloadSelectedPack(packId, packName, packURL);
    UI.GetInstance().HideGenericLoading();
  }

  private IEnumerator ApplySelectedDataPack(int packID, string packName, string packURL)
  {
    DataPackController dataPackController = this;
    if (packID == 11)
    {
      dataPackController.ApplyDefaultDataPack();
      dataPackController.OnLoadNamePackSuccess(packID);
    }
    else if (dataPackController.dataPackDownloader.AttemptToLoadFromCache(packID))
      dataPackController.OnLoadNamePackSuccess(packID);
    else
      yield return (object) dataPackController.StartCoroutine(dataPackController.DownloadDataPack(packID, packName, packURL));
  }

  public void ApplyDFLPack()
  {
    TextAsset textAsset = !App.instance.IsGermanUser ? Resources.Load("dfl_global_datapack") as TextAsset : Resources.Load("dfl_datapack") as TextAsset;
    if (!((UnityEngine.Object) textAsset != (UnityEngine.Object) null))
      return;
    using (MemoryStream s = new MemoryStream(textAsset.bytes))
      DataPackParser.ProcessNamePackData((Stream) s, DataPackType.Dfl);
    GC.Collect();
    GC.WaitForPendingFinalizers();
  }

  private bool IsDataPackIdValid(int packId) => packId != -1;

  private IEnumerator DownloadDataPack(int packId, string packName, string packURL)
  {
    DataPackController dataPackController = this;
    yield return (object) dataPackController.StartCoroutine(dataPackController.dataPackDownloader.DownloadPack(packId, packName, packURL));
    if (dataPackController.dataPackDownloader.Success)
    {
      dataPackController.OnLoadNamePackSuccess(packId);
      dataPackController.OnChangeNamePackSuccess(packId, packName, packURL);
    }
    else
    {
      UI.GetInstance().HideGenericLoading();
      System.Action namePackChangeError = dataPackController.OnNamePackChangeError;
      if (namePackChangeError != null)
        namePackChangeError();
      if (Application.internetReachability == NetworkReachability.NotReachable)
        Helpers.ShowToast(Translation.GetText("error-server"));
      else
        Helpers.ShowToast(Translation.GetText("datapack-invalid-selection"));
    }
  }

  private void OnChangeNamePackSuccess(int packId, string packName, string packURL)
  {
    if ((long) packId != UserManagerProfileController.GetDataPackID())
      AnalyticsController.LogEvent("startDataPack", "datapack", packName);
    UserManagerProfileController.SetDataPack(packId, packName, packURL);
    CustomerDataController.Instance.RequestSaveUserManagerProfile();
    this.dataPackState.SetDataPack(packId, packName, packURL);
    UI.GetInstance().HideGenericLoading();
    ModalController.Instance().CloseAllModals();
    System.Action onNamePackChange = this.OnNamePackChange;
    if (onNamePackChange == null)
      return;
    onNamePackChange();
  }

  private void OnLoadNamePackSuccess(int packId) => App.instance.LoadedDataPackId = packId;
}
