// Decompiled with JetBrains decompiler
// Type: PostMatch
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

#nullable disable
public class PostMatch : MonoBehaviour
{
  private bool startedUnload;
  private ProgressBar progBar;

  private void Awake()
  {
    GameObject.Find("OverlayCanvasMatch").GetComponent<Canvas>().worldCamera = GameObject.Find("SceneManager/CameraAnchor/GameCamera").GetComponent<Camera>();
    this.progBar = this.transform.Find("OverlayCanvasMatch/LoadSpinner/LoadingPanel/ProgressBar").GetComponent<ProgressBar>();
    this.progBar.gameObject.SetActive(true);
    this.progBar.currentAmount = 0.0f;
    this.progBar.targetAmount = 0.0f;
    this.progBar.maxAmount = 0.0f;
    GameObject gameObject = GameObject.Find("OverlayCanvasMatch").transform.Find("LoadSpinner").gameObject;
    gameObject.transform.Find("LoadingPanel/Text").GetComponent<TMP_Text>().text = Translation.GetText("loading");
    gameObject.transform.Find("LoadingPanel/Logo").gameObject.SetActive(true);
    gameObject.GetComponent<CanvasGroup>().alpha = 1f;
  }

  private void Update()
  {
    if (SceneManager.sceneCount != 1 || this.startedUnload)
      return;
    this.startedUnload = true;
    this.StartCoroutine(this.UnloadMatchDataAndReturnToMainMenu());
  }

  private IEnumerator UnloadMatchDataAndReturnToMainMenu()
  {
    AsyncOperation unloading = UnityEngine.Resources.UnloadUnusedAssets();
    while (!unloading.isDone)
    {
      this.progBar.targetAmount = unloading.progress;
      yield return (object) null;
    }
    yield return (object) new WaitForSeconds(0.2f);
    AsyncOperation async = SceneManager.LoadSceneAsync("SP_Generated_Scene", LoadSceneMode.Single);
    async.allowSceneActivation = false;
    while ((double) async.progress < 0.89999997615814209)
      yield return (object) null;
    async.allowSceneActivation = true;
    yield return (object) async;
  }
}
