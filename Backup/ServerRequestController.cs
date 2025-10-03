// Decompiled with JetBrains decompiler
// Type: ServerRequestController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class ServerRequestController : MonoBehaviour
{
  public static ServerRequestController Instance;
  public int requestAttempts;
  private Text errorReasonText;
  public Transform LoginModal;
  private GameObject loginErrorModal;
  private GameObject LoginWarningModal;
  private GameObject UpdateModal;
  private Transform saveModal;
  private GameObject reloadModal;
  public GameObject loadSpinner;
  private GameObject loadingPanel;
  private Transform errorPanel;
  private GameObject customModal;
  private bool customRequiresReset;
  private bool customLoginHandlingRequired;

  public void Awake()
  {
    if ((UnityEngine.Object) ServerRequestController.Instance == (UnityEngine.Object) null)
    {
      UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) this.transform.gameObject);
      ServerRequestController.Instance = this;
    }
    else
      UnityEngine.Object.Destroy((UnityEngine.Object) this.transform.gameObject);
  }

  public void Start()
  {
    this.loadSpinner = this.transform.Find("LoadSpinner").gameObject;
    this.UpdateModal = this.transform.Find("UpdateModal").gameObject;
    this.loadingPanel = this.loadSpinner.transform.Find("LoadingPanel").gameObject;
    this.errorPanel = this.loadSpinner.transform.Find("ErrorPanel");
    this.saveModal = this.loadSpinner.transform.Find("SaveModal");
    this.reloadModal = this.loadSpinner.transform.Find("ReloadPanel").gameObject;
    this.loginErrorModal = this.transform.Find("LoginModalHandler").gameObject;
    this.LoginWarningModal = this.loginErrorModal.transform.Find("BottomPanel/LoginWarningModal").gameObject;
    this.LoginModal = this.loginErrorModal.transform.Find("BottomPanel/LoginModal");
    this.errorReasonText = this.errorPanel.Find("Text").GetComponent<Text>();
    this.LoginWarningModal.SetActive(false);
    this.loginErrorModal.SetActive(false);
    this.loadSpinner.SetActive(false);
    this.loadingPanel.SetActive(true);
    this.errorPanel.gameObject.SetActive(false);
    this.saveModal.gameObject.SetActive(false);
    this.reloadModal.SetActive(false);
    this.UpdateModal.SetActive(false);
  }

  public void Update()
  {
    if (!this.customLoginHandlingRequired)
      return;
    this.customLoginHandlingRequired = false;
  }

  public void UpdateRetryButton(bool forceLoadingScreen, UnityAction retryMethod)
  {
    Button retryButton = this.errorPanel.Find("Button").GetComponent<Button>();
    retryButton.onClick.RemoveAllListeners();
    retryButton.onClick.AddListener((UnityAction) (() =>
    {
      this.errorPanel.Find("CancelRetry").GetComponent<Button>().interactable = false;
      retryButton.interactable = false;
      this.errorPanel.gameObject.SetActive(false);
      if (forceLoadingScreen)
        this.loadingPanel.SetActive(true);
      else
        this.loadSpinner.SetActive(false);
      retryMethod();
    }));
  }

  public void ShowReloadGame()
  {
    this.loadSpinner.SetActive(true);
    this.errorPanel.gameObject.SetActive(false);
    this.loadingPanel.SetActive(false);
    this.reloadModal.SetActive(true);
    this.reloadModal.transform.Find("Text").GetComponent<Text>().text = Translation.GetText("reload-game");
    Button component = this.reloadModal.transform.Find("Button").GetComponent<Button>();
    component.transform.Find("Text").GetComponent<Text>().text = Translation.GetText("exit");
    component.onClick.RemoveAllListeners();
    component.onClick.AddListener((UnityAction) (() => Application.Quit()));
  }

  private void ClearCachedAuthToken()
  {
    SteamAuthenticationController.cachedToken = (TokenStorage) null;
  }

  public void ShowRetryError(string error, bool forceLoadingScreen, UnityAction retryMethod)
  {
    this.ClearCachedAuthToken();
    string screenName = "Unknown Screen";
    if ((UnityEngine.Object) global::UI.GetInstance() != (UnityEngine.Object) null)
      screenName = FirebaseEventLogger.GetScreenName(global::UI.GetInstance().g_currentscreen);
    this.TrackConnectionErrorEvent(screenName);
    this.loadSpinner.SetActive(true);
    this.errorPanel.gameObject.SetActive(true);
    this.loadingPanel.SetActive(false);
    Button cancelRetry = this.errorPanel.Find("CancelRetry").GetComponent<Button>();
    cancelRetry.gameObject.SetActive(this.requestAttempts > 3);
    cancelRetry.interactable = false;
    this.errorPanel.Find("Button").GetComponent<Button>().interactable = false;
    this.UpdateRetryButton(forceLoadingScreen, retryMethod);
    cancelRetry.transform.Find("Text").GetComponent<Text>().text = Translation.GetText("cancel");
    this.errorPanel.Find("Button/Text").GetComponent<Text>().text = Translation.GetText("endgame-popup-button");
    cancelRetry.onClick.RemoveAllListeners();
    cancelRetry.onClick.AddListener((UnityAction) (() =>
    {
      cancelRetry.interactable = false;
      this.errorPanel.Find("Button").GetComponent<Button>().interactable = false;
      if (Save.CurrentSlot > -1)
        this.ShowSaveModal(false);
      else
        Application.Quit();
    }));
    this.errorReasonText.text = Translation.GetText("error-server");
    this.StartCoroutine(this.CountDownShowRetryButton());
  }

  private void TrackConnectionErrorEvent(string screenName)
  {
  }

  private IEnumerator CountDownShowRetryButton()
  {
    Text text = this.errorPanel.Find("Button/Text").GetComponent<Text>();
    Animator animator = this.errorPanel.GetComponent<Animator>();
    for (int i = 3; i > 0; --i)
    {
      animator.Play("CountDown", 0, 0.0f);
      text.text = i.ToString();
      yield return (object) new WaitForSeconds(1f);
    }
    animator.Play("RevealPulse");
    text.text = Translation.GetText("endgame-popup-button");
  }

  public void ResetHideLoadingPanel()
  {
    this.loadingPanel.SetActive(false);
    this.loadSpinner.SetActive(false);
    this.requestAttempts = 0;
  }

  public void ShowSaveModal(bool isRetrySave, bool isProblem = false)
  {
    this.loadSpinner.SetActive(true);
    this.reloadModal.SetActive(false);
    this.errorPanel.gameObject.SetActive(false);
    this.saveModal.gameObject.SetActive(true);
    this.saveModal.Find("SavingSpin/SavingText").GetComponent<Text>().text = Translation.GetText("saving-please-wait");
    this.saveModal.Find("SavingSpin").gameObject.SetActive(false);
    if (isRetrySave)
    {
      this.saveModal.Find("SaveButton/Text").GetComponent<Text>().text = Translation.GetText("endgame-popup-button");
      this.saveModal.Find("Text").GetComponent<Text>().text = Translation.GetText("msg-save-failed");
    }
    else if (isProblem)
    {
      this.saveModal.Find("Text").GetComponent<Text>().text = Translation.GetText("reload-game-save");
    }
    else
    {
      this.saveModal.Find("SaveButton/Text").GetComponent<Text>().text = Translation.GetText("save");
      this.saveModal.Find("Text").GetComponent<Text>().text = Translation.GetText("save-before-quit");
    }
    this.saveModal.Find("QuitButton/Text").GetComponent<Text>().text = Translation.GetText("exit");
    this.saveModal.Find("SaveButton").gameObject.SetActive(true);
    this.saveModal.Find("QuitButton").gameObject.SetActive(true);
    this.saveModal.Find("Logo").gameObject.SetActive(true);
    this.saveModal.Find("Text").gameObject.SetActive(true);
    this.saveModal.Find("SavingSpin").gameObject.SetActive(false);
    this.saveModal.Find("SaveButton").GetComponent<Button>().onClick.RemoveAllListeners();
    this.saveModal.Find("QuitButton").GetComponent<Button>().onClick.RemoveAllListeners();
    this.saveModal.Find("SaveButton").GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.StartCoroutine(this.ShowSavingPanel(isProblem))));
    this.saveModal.Find("QuitButton").GetComponent<Button>().onClick.AddListener((UnityAction) (() => { }));
    this.errorPanel.gameObject.SetActive(false);
  }

  private IEnumerator ShowSavingPanel(bool isProblem)
  {
    this.saveModal.Find("SaveButton").gameObject.SetActive(false);
    this.saveModal.Find("QuitButton").gameObject.SetActive(false);
    this.saveModal.Find("Logo").gameObject.SetActive(false);
    this.saveModal.Find("Text").gameObject.SetActive(false);
    this.saveModal.Find("SavingSpin").gameObject.SetActive(true);
    bool saveSuccess = Save.TrySaveGame(Save.CurrentSlot, false, false);
    yield return (object) new WaitForSeconds(3f);
    if (saveSuccess)
    {
      this.saveModal.Find("SavingSpin/SavingText").GetComponent<Text>().text = Translation.GetText("exiting-game");
      yield return (object) new WaitForSeconds(2f);
    }
    else
      this.ShowSaveModal(true, isProblem);
  }

  private void CleanLoginModal(GameObject modal)
  {
    Transform transform1 = modal.transform.Find("TopPanel");
    Transform transform2 = modal.transform.Find("BottomPanel").transform.Find("LoginModal");
    Text component1 = transform2.Find("ModalText").GetComponent<Text>();
    Button component2 = transform2.Find("Buttons/LoginBtn").GetComponent<Button>();
    Button component3 = transform2.Find("Buttons/LinkBtn").GetComponent<Button>();
    Button component4 = transform2.Find("Buttons/ContinueBtn").GetComponent<Button>();
    Button component5 = transform1.transform.Find("CloseBtn").GetComponent<Button>();
    component1.text = "";
    component5.onClick.RemoveAllListeners();
    component2.onClick.RemoveAllListeners();
    component3.onClick.RemoveAllListeners();
    component4.onClick.RemoveAllListeners();
    this.loadSpinner.SetActive(false);
    this.requestAttempts = 0;
  }

  public void PopulateLoginPromptModal(bool requiresReset, bool error = false)
  {
    string text1 = Translation.GetText("account-create");
    string text2 = Translation.GetText("auth-login-error");
    GameObject gameObject1 = this.LoginModal.Find("IOSIcon").gameObject;
    GameObject gameObject2 = this.LoginModal.Find("AndroidIcon").gameObject;
    Text component = this.LoginModal.Find("ModalText").GetComponent<Text>();
    this.LoginModal.Find("ExtraText").GetComponent<Text>();
    this.LoginModal.Find("Buttons/LoginBtn").GetComponent<Button>();
    this.LoginModal.Find("Buttons/ContinueBtn").GetComponent<Button>();
    this.LoginModal.Find("Buttons/LinkBtn").gameObject.SetActive(false);
    GameObject loginErrorModal = this.loginErrorModal;
    loginErrorModal.transform.Find("TopPanel/CloseBtn").gameObject.SetActive(false);
    component.text = error ? text2 : text1;
    loginErrorModal.transform.Find("TopPanel/Text").GetComponent<Text>().text = Translation.GetText("auth-signin");
    loginErrorModal.SetActive(true);
  }

  public void ShowLoginModalPrompt(bool show)
  {
    try
    {
      this.loginErrorModal.SetActive(show);
    }
    catch (Exception ex)
    {
      this.loginErrorModal = this.transform.Find("LoginModalHandler").gameObject;
      this.loginErrorModal.SetActive(show);
      throw;
    }
  }

  public void showUpdateModal()
  {
    Transform transform = this.UpdateModal.transform;
    transform.gameObject.SetActive(true);
    Button component = transform.Find("BottomPanel/UpdateBtn").GetComponent<Button>();
    transform.Find("TopPanel/Text").GetComponent<Text>().text = Translation.GetText("update-title").ToUpper();
    transform.Find("BottomPanel/Text").GetComponent<Text>().text = Translation.GetText("update-message");
    component.transform.Find("Text").GetComponent<Text>().text = Translation.GetText("update-button").ToUpper();
    switch (Application.platform)
    {
      case RuntimePlatform.IPhonePlayer:
        component.onClick.AddListener((UnityAction) (() => Application.OpenURL("https://itunes.apple.com/app/soccer-manager-2025/id6449935779")));
        break;
      case RuntimePlatform.Android:
        component.onClick.AddListener((UnityAction) (() => Application.OpenURL("market://details?id=" + Application.identifier)));
        break;
    }
  }

  public void ValidateUser() => SteamAuthenticationController.ValidateUser();
}
