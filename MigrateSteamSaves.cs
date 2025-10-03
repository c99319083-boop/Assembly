// Decompiled with JetBrains decompiler
// Type: MigrateSteamSaves
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections;
using System.IO;
using UnityEngine;

#nullable disable
public class MigrateSteamSaves : MonoBehaviour
{
  private const string OldProductName = "SM25 - Windows";
  private const string NewProductName = "SM26 - Windows";
  private const string SavesMigratedMarkerName = "SavesMigrated";

  private IEnumerator Start()
  {
    yield return (object) null;
    if (Application.productName == "SM26 - Windows")
      this.MigrateSaveFiles();
  }

  private void MigrateSaveFiles()
  {
    string str = Application.persistentDataPath.Replace(Application.productName, "SM25 - Windows");
    string persistentDataPath = Application.persistentDataPath;
    string path = Path.Combine(persistentDataPath, "SavesMigrated");
    if (!Directory.Exists(str) || File.Exists(path))
      return;
    if (!Directory.Exists(persistentDataPath))
      Directory.CreateDirectory(persistentDataPath);
    this.DirectoryCopy(str, persistentDataPath);
    File.WriteAllText(path, string.Empty);
  }

  private void DirectoryCopy(string sourceDirectory, string destinationDirectory)
  {
    DirectoryInfo directoryInfo = new DirectoryInfo(sourceDirectory);
    foreach (FileInfo file in directoryInfo.GetFiles())
    {
      string str = Path.Combine(destinationDirectory, file.Name);
      if (!File.Exists(str))
        file.CopyTo(str, false);
    }
    foreach (DirectoryInfo directory in directoryInfo.GetDirectories())
    {
      string str = Path.Combine(destinationDirectory, directory.Name);
      if (!Directory.Exists(str))
      {
        Directory.CreateDirectory(str);
        this.DirectoryCopy(directory.FullName, str);
      }
    }
  }
}
