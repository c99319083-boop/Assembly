// Decompiled with JetBrains decompiler
// Type: DataPackDownloader
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

#nullable disable
public class DataPackDownloader : MonoBehaviour
{
  private const short DownloadTimeout = 120;
  private const string DataPackCachePath = "/DataPacks";
  private int packId;
  private string packName;
  private string packUrl;
  private string cacheDirectoryPath;

  public bool IsDisabled { get; private set; }

  public bool Success { get; private set; }

  public DataPackDownloader.ErrorReason Reason { get; private set; }

  private void Start() => this.cacheDirectoryPath = Application.persistentDataPath + "/DataPacks";

  public bool IsPackCached(int packId)
  {
    return new FileInfo($"{this.cacheDirectoryPath}/{packId.ToString()}.json").Exists;
  }

  public void ClearDataPacksCache()
  {
    try
    {
      foreach (FileSystemInfo file in new DirectoryInfo(this.cacheDirectoryPath).GetFiles())
      {
        string path = $"{this.cacheDirectoryPath}/{file.Name}";
        if (File.Exists(path))
          File.Delete(path);
      }
    }
    catch (Exception ex)
    {
    }
  }

  public bool AttemptToLoadFromCache(int packId)
  {
    try
    {
      if (!this.IsPackCached(packId))
        return false;
      using (FileStream s = File.Open($"{this.cacheDirectoryPath}/{packId.ToString()}.json", FileMode.Open))
        DataPackParser.ProcessNamePackData((Stream) s);
      GC.Collect();
      GC.WaitForPendingFinalizers();
      return true;
    }
    catch (Exception ex)
    {
      return false;
    }
  }

  public IEnumerator DownloadPack(int packId, string packName, string packURL)
  {
    DataPackDownloader dataPackDownloader = this;
    dataPackDownloader.packId = packId;
    dataPackDownloader.packName = packName;
    dataPackDownloader.packUrl = packURL;
    dataPackDownloader.InitRequest();
    if (dataPackDownloader.packUrl != "" && dataPackDownloader.packUrl != null)
      yield return (object) dataPackDownloader.StartCoroutine(dataPackDownloader.DownloadDataPackThenCache());
    else
      dataPackDownloader.Success = false;
  }

  public void ToggleDisable() => this.IsDisabled = !this.IsDisabled;

  private void InitRequest() => this.Success = false;

  private IEnumerator DownloadDataPackThenCache()
  {
    using (UnityWebRequest www = UnityWebRequest.Get(this.packUrl))
    {
      www.timeout = 120;
      yield return (object) www.SendWebRequest();
      byte[] data = www.downloadHandler.data;
      if (this.IsDisabled)
        this.Reason = DataPackDownloader.ErrorReason.Unknown;
      else if (www.isHttpError || www.error == "SSL CA certificate error" || www.error == "Unable to complete SSL connection")
      {
        this.Reason = DataPackDownloader.ErrorReason.InvalidPack;
      }
      else
      {
        if (!www.isNetworkError)
        {
          if (data.Length != 0)
          {
            try
            {
              using (MemoryStream s = new MemoryStream(data))
              {
                DataPackParser.ProcessNamePackData((Stream) s);
                this.CacheDownloadedDataPack(data);
                this.Success = true;
              }
            }
            catch (Exception ex)
            {
              this.Success = false;
              this.Reason = DataPackDownloader.ErrorReason.InvalidPack;
            }
            Resources.UnloadUnusedAssets();
            goto label_16;
          }
        }
        this.Reason = DataPackDownloader.ErrorReason.Network;
      }
label_16:;
    }
    GC.Collect();
    GC.WaitForPendingFinalizers();
  }

  private void CacheDownloadedDataPack(byte[] data)
  {
    try
    {
      this.CreateDataPacksDirectoryIfRequired();
      this.ClearDataPacksCache();
      this.SaveDataPackToDisk(data);
    }
    catch (Exception ex)
    {
    }
  }

  private void CreateDataPacksDirectoryIfRequired()
  {
    try
    {
      if (Directory.Exists(this.cacheDirectoryPath))
        return;
      Directory.CreateDirectory(this.cacheDirectoryPath);
    }
    catch (Exception ex)
    {
    }
  }

  private void SaveDataPackToDisk(byte[] data)
  {
    try
    {
      FileInfo fileInfo = new FileInfo($"{this.cacheDirectoryPath}/{this.packId.ToString()}.json");
      if (fileInfo.Exists)
        return;
      using (StreamWriter text = fileInfo.CreateText())
        text.BaseStream.Write(data, 0, data.Length);
    }
    catch (Exception ex)
    {
    }
  }

  public enum ErrorReason
  {
    Network,
    InvalidPack,
    Unknown,
  }
}
