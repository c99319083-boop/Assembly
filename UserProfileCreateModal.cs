// Decompiled with JetBrains decompiler
// Type: UserProfileCreateModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI.MainMenu;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class UserProfileCreateModal : MonoBehaviour
{
  public static UserProfileCreateModal Instance;
  public static bool StartOfGame = true;
  public Animator bottomPanel;
  private TextMeshProUGUI enterNameText;
  private InputField usernameInputField;
  private Text welcomeMsg;
  private Button closeBtn;
  private bool initComplete;
  private Button confirmBtn;
  private GameObject SplashLoadingScreen;

  public void Awake()
  {
    if ((Object) UserProfileCreateModal.Instance == (Object) null)
    {
      Object.DontDestroyOnLoad((Object) this.transform.gameObject);
      UserProfileCreateModal.Instance = this;
      AnalyticsController.LogEvent("visitManagerDetails");
    }
    else
      Object.Destroy((Object) this.transform.gameObject);
  }

  public IEnumerator HideSplashScreen()
  {
    yield return (object) new WaitForSeconds(1f);
    this.SplashLoadingScreen.SetActive(false);
  }

  private void OnEnable()
  {
    if (!this.initComplete)
    {
      this.InitReferences();
      this.AddOnClicks();
      this.SetupModal();
      this.bottomPanel.GetComponent<Animator>().Play("OpenUserNameModal");
      this.Translations();
    }
    this.initComplete = true;
  }

  private void InitReferences()
  {
    this.SplashLoadingScreen = Object.FindObjectOfType<GameLandingScreen>().gameObject;
    Transform transform = this.transform.Find("BottomPanel/InfoPanel");
    this.welcomeMsg = this.transform.Find("BottomPanel/WelcomeMsg").GetComponent<Text>();
    this.enterNameText = transform.Find("NameText").GetComponent<TextMeshProUGUI>();
    this.usernameInputField = transform.Find("NameInputField").GetComponent<InputField>();
    this.confirmBtn = transform.Find("Confirm").GetComponent<Button>();
    this.closeBtn = this.transform.Find("TopPanel/CloseBtn").GetComponent<Button>();
  }

  private void SetupModal()
  {
    if (!UserProfileCreateModal.StartOfGame && CustomerDataController.Instance.CustomerDataHolder.Userdata.UserManagerProfile != null)
      this.usernameInputField.text = CustomerDataController.Instance.CustomerDataHolder.Userdata.UserManagerProfile.ManagerUserName;
    this.welcomeMsg.gameObject.SetActive(false);
    this.closeBtn.gameObject.SetActive(!UserProfileCreateModal.StartOfGame);
  }

  private void AddOnClicks()
  {
    this.closeBtn.onClick.AddListener(new UnityAction(ModalController.Instance().CloseModal));
    this.confirmBtn.onClick.RemoveAllListeners();
    this.confirmBtn.onClick.AddListener(new UnityAction(this.StartGameConfirm));
  }

  private bool IsNameAllowed()
  {
    return (Object) this.usernameInputField != (Object) null && !string.IsNullOrWhiteSpace(this.usernameInputField.text) && this.usernameInputField.text.Length >= 3 && Helpers.StringInputIsValid(this.usernameInputField.text);
  }

  private void Translations()
  {
    this.transform.Find("BottomPanel/InfoPanel/ManagerTitle").GetComponent<TextMeshProUGUI>().text = Translation.GetText("enter-manager-details");
    this.transform.Find("BottomPanel/InfoPanel/DoBText").GetComponent<Text>().text = Translation.GetText("date-of-birth");
    this.enterNameText.text = Translation.GetText("enter-valid-name").Replace("{", "").Replace("}", "");
    this.transform.Find("BottomPanel/InfoPanel/Confirm/Text").GetComponent<TextMeshProUGUI>().text = Translation.GetText("confirm");
    if (!UserProfileCreateModal.StartOfGame)
      return;
    this.welcomeMsg.text = Translation.TemplateReplace(Translation.GetText("welcome-message"), new Dictionary<string, string>()
    {
      {
        "{Soccer Manager 2023}",
        "Soccer Manager 2026"
      }
    });
  }

  private void StartGameConfirm()
  {
    if (this.IsNameAllowed())
    {
      this.CreateNewManagerProfile();
      this.SplashLoadingScreen.SetActive(true);
      global::UI.GetInstance().OverlayCanvas.GetComponent<Canvas>().worldCamera = DontDestroySingleton<SceneController>.Instance.MainCamera;
      ModalController.Instance().CloseModal();
      CustomerDataController.Instance.FirstTimeUserProfile = false;
      ModalController.Instance().ShowDataPackModal(false);
    }
    else
      Helpers.ShowToast(Translation.GetText("name-not-allowed"));
  }

  public void CreateNewManagerProfile()
  {
    UserManagerProfileController.SetNewUserProfile(this.usernameInputField.text, ManagerType.Unselected, false);
    App.LogConsole($"Created a new manager!!! {CustomerDataController.Instance.CustomerDataHolder.Userdata.UserManagerProfile.ManagerUserName}  {CustomerDataController.Instance.CustomerDataHolder.Userdata.UserManagerProfile.BaseManagerType.ToString()}");
  }
}
