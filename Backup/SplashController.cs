// Decompiled with JetBrains decompiler
// Type: SplashController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections;
using System.Globalization;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

#nullable disable
public class SplashController : MonoBehaviour
{
  public GameObject reporterObj;
  private Transform loadingBar;
  private Image loadingBarFill;
  private TextMeshProUGUI loadingBarText;

  private void Awake()
  {
    if (!(Thread.CurrentThread.CurrentCulture.Calendar.GetType() != typeof (GregorianCalendar)))
      return;
    CrashReportLogging.LogToConsole("Changing CurrentCulture to en-GB");
    CultureInfo specificCulture = CultureInfo.CreateSpecificCulture("en-GB");
    Thread.CurrentThread.CurrentCulture = specificCulture;
    Thread.CurrentThread.CurrentUICulture = specificCulture;
    CultureInfo.DefaultThreadCurrentCulture = specificCulture;
    CultureInfo.DefaultThreadCurrentUICulture = specificCulture;
  }

  private void Start()
  {
    Screen.sleepTimeout = -1;
    GameObject.Find("Canvas/LoadSpinner").GetComponent<CanvasGroup>().alpha = 0.0f;
    GameObject gameObject = GameObject.Find("Canvas");
    this.loadingBar = gameObject.transform.Find("LoadingBar");
    this.loadingBarFill = this.loadingBar.Find("FillImage").GetComponent<Image>();
    this.loadingBarText = this.loadingBar.Find("Text").GetComponent<TextMeshProUGUI>();
    gameObject.transform.Find("SoccerManager").gameObject.SetActive(true);
    this.StartCoroutine(this.LoadingScreenLoadMainScene());
    Application.backgroundLoadingPriority = UnityEngine.ThreadPriority.High;
  }

  private IEnumerator LoadingScreenLoadMainScene()
  {
    SplashController splashController = this;
    splashController.StartCoroutine(splashController.MoveLoadingBar(0.25f));
    while (!InitGameSplashScreen.InitialiseFlag.InitialisingDone())
      yield return (object) new WaitForSeconds(0.2f);
    splashController.StartCoroutine(splashController.MoveLoadingBar(0.35f));
    splashController.StartCoroutine(splashController.MoveLoadingBar(0.5f));
    splashController.StartCoroutine(splashController.LoadMainScene());
  }

  public IEnumerator LoadMainScene()
  {
    AsyncOperation ao = SceneManager.LoadSceneAsync("SP_Generated_Scene");
    while (!ao.isDone)
    {
      float fillAmount = this.loadingBarFill.fillAmount;
      this.loadingBarFill.fillAmount = Mathf.Lerp(this.loadingBarFill.fillAmount, 1f, Time.deltaTime * 2.5f);
      this.loadingBarText.text = Util.NumberFormatter(Mathf.Round(Mathf.Lerp(fillAmount * 100f, this.loadingBarFill.fillAmount * 100f, Time.deltaTime * 2.5f))) + "%";
      yield return (object) null;
    }
  }

  private IEnumerator MoveLoadingBar(float value)
  {
    while ((double) this.loadingBarFill.fillAmount < (double) value)
    {
      yield return (object) new WaitForEndOfFrame();
      float fillAmount = this.loadingBarFill.fillAmount;
      this.loadingBarFill.fillAmount = Mathf.Lerp(this.loadingBarFill.fillAmount, this.loadingBarFill.fillAmount + 0.1f, Time.deltaTime * 2.5f);
      this.loadingBarText.text = Util.NumberFormatter(Mathf.Round(Mathf.Lerp(fillAmount * 100f, this.loadingBarFill.fillAmount * 100f, Time.deltaTime * 2.5f))) + "%";
    }
    yield return (object) null;
  }
}
