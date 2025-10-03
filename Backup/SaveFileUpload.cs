// Decompiled with JetBrains decompiler
// Type: SaveFileUpload
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

#nullable disable
public class SaveFileUpload
{
  public void StartTicketFileUpload(List<SignedUrlPassBack> signedURLS, bool silentUpload = false)
  {
    App.instance.StartCoroutine(this.UploadTicketFile(signedURLS, silentUpload));
  }

  public IEnumerator UploadTicketFile(List<SignedUrlPassBack> signedURLS, bool silentUpload = false)
  {
    if ((Object) UI.GetInstance() != (Object) null && !App.instance.ReturningFromMatchday)
      UI.GetInstance().ShowGenericLoading();
    yield return (object) new WaitForEndOfFrame();
    int selectedSaveSlot1 = Save.LastSelectedSaveSlot;
    string easySaveFileName = Save.GetEasySaveFileName(selectedSaveSlot1);
    string databaseFileName = Save.GetDatabaseFileName(selectedSaveSlot1);
    string str = "SM25_ErrorLog.txt";
    string signedUrl1 = "test";
    string signedUrl2 = "test";
    string signedUrl3 = "test";
    bool shouldUploadLogFile = false;
    foreach (SignedUrlPassBack signedUrlPassBack in signedURLS)
    {
      if (signedUrlPassBack.SignedName.Contains("SM25_save_"))
        signedUrl1 = signedUrlPassBack.SignedURL;
      else if (signedUrlPassBack.SignedName.Contains(".db"))
        signedUrl2 = signedUrlPassBack.SignedURL;
      else if (signedUrlPassBack.SignedName.Contains(str))
      {
        signedUrl3 = signedUrlPassBack.SignedURL;
        shouldUploadLogFile = true;
      }
    }
    int selectedSaveSlot2 = Save.LastSelectedSaveSlot;
    byte[] uploadData1 = File.ReadAllBytes($"{Application.persistentDataPath}/{easySaveFileName}");
    Game.instance.sqLiteService.CloseConnectionWithGarbageCollection();
    byte[] uploadData2 = File.ReadAllBytes($"{Application.persistentDataPath}/{databaseFileName}");
    Save.ReopenDatabaseConnection();
    byte[] uploadData3 = (byte[]) null;
    if (shouldUploadLogFile)
      uploadData3 = File.ReadAllBytes(Application.persistentDataPath + "/outputlog.txt");
    Coroutine coroutine = App.instance.StartCoroutine(this.UploadPart(signedUrl1, uploadData1, silentUpload, 1));
    Coroutine part2 = App.instance.StartCoroutine(this.UploadPart(signedUrl2, uploadData2, silentUpload, 2));
    Coroutine part3 = (Coroutine) null;
    if (shouldUploadLogFile)
      part3 = App.instance.StartCoroutine(this.UploadPart(signedUrl3, uploadData3, silentUpload, 3));
    yield return (object) coroutine;
    yield return (object) part2;
    if (shouldUploadLogFile)
      yield return (object) part3;
    if ((Object) UI.GetInstance() != (Object) null && !App.instance.ReturningFromMatchday)
      UI.GetInstance().HideGenericLoading();
  }

  private IEnumerator UploadPart(
    string signedUrl,
    byte[] uploadData,
    bool silentUpload,
    int partNum)
  {
    using (UnityWebRequest www = UnityWebRequest.Put(signedUrl, uploadData))
    {
      yield return (object) www.SendWebRequest();
      if (!silentUpload)
      {
        if (www.isNetworkError || www.isHttpError)
          Helpers.ShowToast(Translation.GetText("msg-save-failed"));
        else
          Helpers.ShowToast($"{Translation.GetText("upload-complete")} # {partNum.ToString()}");
      }
      else if (!www.isNetworkError)
      {
        int num = www.isHttpError ? 1 : 0;
      }
      yield return (object) ("Finished #" + partNum.ToString());
      www.Dispose();
    }
  }
}
