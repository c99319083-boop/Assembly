// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TopBar
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI.Desktop;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class TopBar : MonoBehaviour
{
  public Action<bool> OnToggleSideBar;
  [Header("Home & Back Button")]
  [SerializeField]
  private Button backButton;
  [SerializeField]
  private Toggle sideBarToggle;
  [Header("Settings")]
  [SerializeField]
  private Button settingsButton;
  [Header("Managed Club")]
  [SerializeField]
  private Button teamButton;
  [SerializeField]
  private Image teamLogo;
  [SerializeField]
  private Image teamLogoAnim;
  [SerializeField]
  private TMP_Text teamName;
  [SerializeField]
  private TMP_Text inGameDate;
  [Header("Continue")]
  [SerializeField]
  private Button continueButton;
  [SerializeField]
  private Animation topBarAnim;

  private void Awake()
  {
    this.PopulateManagedClub();
    this.PopulateDate();
    this.backButton.onClick.AddListener(new UnityAction(BackButtonAction.ButtonPressed));
    this.settingsButton.onClick.AddListener(new UnityAction(ModalController.Instance().ShowSettingsModal));
    this.PopulateContinueButton();
    this.teamButton.onClick.AddListener(new UnityAction(this.OnClickTeamIcon));
  }

  private void OnEnable()
  {
    EventManager.Instance.Subscribe<OnModalOpenedEvent>(new Action<OnModalOpenedEvent>(this.OnModalOpened));
    GameLoopController.OnGameLoopPaused += new System.Action(this.PopulateDate);
    CreateClubScreen.OnConfirmChanges += new System.Action(this.OnCreateClubChanged);
    global::UI.OnGameModeSwitched += new Action<GameMode>(this.OnGameModeSwitched);
    ManagedClub.OnManageNewClub += new System.Action(this.PopulateManagedClub);
    DesktopCanvas.OnToggleSideBar += new Action<bool>(this.ToggleSideBar);
    this.ToggleSideBar(DesktopCanvas.SideBarEnabled);
  }

  private void OnDisable()
  {
    EventManager.Instance.Unsubscribe<OnModalOpenedEvent>(new Action<OnModalOpenedEvent>(this.OnModalOpened));
    GameLoopController.OnGameLoopPaused -= new System.Action(this.PopulateDate);
    CreateClubScreen.OnConfirmChanges -= new System.Action(this.OnCreateClubChanged);
    global::UI.OnGameModeSwitched -= new Action<GameMode>(this.OnGameModeSwitched);
    ManagedClub.OnManageNewClub -= new System.Action(this.PopulateManagedClub);
    DesktopCanvas.OnToggleSideBar -= new Action<bool>(this.ToggleSideBar);
  }

  private void ToggleSideBar(bool enable)
  {
    this.settingsButton.gameObject.SetActive(!DesktopCanvas.SideBarEnabled);
  }

  private void OnScreenChanged(int screenId, object opts) => this.OnSideBarClosed();

  public void OnSideBarClosed()
  {
    this.sideBarToggle.SetIsOnWithoutNotify(false);
    this.backButton.gameObject.SetActive(true);
  }

  private void OnModalOpened(OnModalOpenedEvent eventArgs) => this.sideBarToggle.isOn = false;

  private void OnGameModeSwitched(GameMode gameMode)
  {
    if (gameMode == GameMode.Club)
      this.topBarAnim.Play("ChangeModeShowClub");
    else
      this.topBarAnim.Play("ChangeModeShowInter");
  }

  private void OnCreateClubChanged()
  {
    if (!global::UI.IsClubMode)
      return;
    this.PopulateManagedClub();
  }

  public void PopulateManagedClub()
  {
    Club currentUserClubData = Game.CurrentUserClubData;
    ImageController.GetInstance().LoadImage((int) currentUserClubData.ID, this.teamLogo, ImageType.Club);
    this.teamName.SetText(currentUserClubData.ShortName);
  }

  public void PopulateManagedInternational()
  {
    InternationalTeam internationalTeam = Game.instance.CurrentManagedInternationalTeam;
    ImageController.GetInstance().LoadInternationalTeamImage(internationalTeam, this.teamLogo);
    ImageController.GetInstance().LoadInternationalTeamImage(internationalTeam, this.teamLogoAnim);
    this.teamName.SetText(internationalTeam.ShortName);
  }

  private void OnClickTeamIcon() => global::UI.GetInstance().ChangeScreen(global::UI.IsClubMode ? 4 : 106);

  private void PopulateDate()
  {
    this.inGameDate.text = Game.instance.CurrentDate.Format("HH:mm") + " - " + Game.instance.CurrentDate.DateMonthAbbrvShortYear();
  }

  private void PopulateContinueButton()
  {
    this.continueButton.onClick.AddListener((UnityAction) (() => global::UI.GetInstance().ContinueButtonClick(this.continueButton)));
  }
}
