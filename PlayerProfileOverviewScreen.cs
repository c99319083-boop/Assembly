// Decompiled with JetBrains decompiler
// Type: PlayerProfileOverviewScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class PlayerProfileOverviewScreen : PlayerProfileBase
{
  [SerializeField]
  private PlayerStatsPanel statsPanel;
  [SerializeField]
  private PlayerFormPanel infoPanel;
  [SerializeField]
  private PlayerShirt playerShirt;
  [SerializeField]
  private Button editNumberButton;
  [Header("Boost Buttons")]
  [SerializeField]
  private Button moraleBoostButton;
  [SerializeField]
  private Button fitnessBoostButton;
  [SerializeField]
  private Button chemistryBoostButton;
  [SerializeField]
  private Button suspensionBoostButton;
  private new PlayerData playerData;
  private Animator boostsAnimator;
  private static PlayerProfileOverviewScreen overviewScreen;

  private void OnEnable()
  {
    this.boostsAnimator = this.GetComponent<Animator>();
    this.boostsAnimator.Play("Idle");
  }

  public static PlayerProfileOverviewScreen Instance()
  {
    if ((Object) PlayerProfileOverviewScreen.overviewScreen == (Object) null)
      PlayerProfileOverviewScreen.overviewScreen = Object.FindObjectOfType<PlayerProfileOverviewScreen>();
    return PlayerProfileOverviewScreen.overviewScreen;
  }

  public void SetUpAnimationBoostButtonClose()
  {
    Button component = this.transform.Find("BoostsExtended/Boost/HideBoosts").GetComponent<Button>();
    component.onClick.RemoveAllListeners();
    component.onClick.AddListener(new UnityAction(this.CloseBoostPanelAnimation));
  }

  public void CloseBoostPanelAnimation()
  {
    if (this.boostsAnimator.GetBool("Open"))
    {
      this.boostsAnimator.Play("CloseBoost");
      this.boostsAnimator.SetBool("Open", false);
    }
    this.transform.Find("Boosts").GetComponent<PlayerProfileBoostPanel>().InitialiseBoostPanel(this.playerData);
  }

  private void SetUpAnimationBoostButtonOpen(Button button)
  {
    button.onClick.RemoveAllListeners();
    button.onClick.AddListener((UnityAction) (() =>
    {
      if (!this.boostsAnimator.GetBool("Open"))
      {
        this.boostsAnimator.Play("OpenBoost");
        this.boostsAnimator.SetBool("Open", true);
      }
      this.transform.Find("Boosts").GetComponent<PlayerProfileBoostPanel>().InitialiseBoostPanel(this.playerData);
      this.transform.Find("BoostsExtended").GetComponent<PlayerProfileBoostPanel>().InitialiseBoostPanel(this.playerData);
    }));
  }

  public void DrawOverviewTab(PlayerData data)
  {
    this.boostsAnimator.SetBool("Open", false);
    this.playerData = data;
    bool flag = (int) this.playerData.ClubId == (int) Game.GetCurrentUserClubID();
    this.fitnessBoostButton.interactable = flag;
    this.moraleBoostButton.interactable = flag;
    this.chemistryBoostButton.interactable = flag;
    this.suspensionBoostButton.interactable = flag;
    if (flag)
    {
      this.transform.Find("Boosts").gameObject.SetActive(true);
      this.transform.Find("BoostsExtended").gameObject.SetActive(false);
      this.transform.Find("Boosts").GetComponent<PlayerProfileBoostPanel>().InitialiseBoostPanel(this.playerData);
      this.transform.Find("BoostsExtended").GetComponent<PlayerProfileBoostPanel>().InitialiseBoostPanel(this.playerData);
      this.SetUpAnimationBoostButtonClose();
      this.SetUpAnimationBoostButtonOpen(this.moraleBoostButton);
      this.SetUpAnimationBoostButtonOpen(this.fitnessBoostButton);
      this.SetUpAnimationBoostButtonOpen(this.chemistryBoostButton);
      this.SetUpAnimationBoostButtonOpen(this.suspensionBoostButton);
    }
    else
    {
      this.transform.Find("Boosts").gameObject.SetActive(true);
      this.transform.Find("BoostsExtended").gameObject.SetActive(false);
      this.transform.Find("Boosts").GetComponent<PlayerProfileBoostPanel>().InitialiseBoostPanel(this.playerData);
    }
    this.DrawStatisticsPanel();
    this.boostsAnimator.Play("Idle");
  }

  private void DrawStatisticsPanel()
  {
    this.statsPanel.Draw(this.playerData.Id);
    this.playerShirt.DisplayShirt(this.playerData);
    this.SetupChangeSquadNumberButton();
    this.infoPanel.Populate(this.playerData);
  }

  private void SetupChangeSquadNumberButton()
  {
    this.editNumberButton.onClick.RemoveAllListeners();
    this.editNumberButton.gameObject.SetActive((int) this.playerData.ClubId == (int) Game.GetCurrentUserClubID());
    if ((int) this.playerData.ClubId != (int) Game.GetCurrentUserClubID())
      return;
    this.editNumberButton.onClick.AddListener((UnityAction) (() => ModalController.Instance().ShowSquadNumberModal(this.playerData.SquadNo == (byte) 0 ? this.playerData.Id : -1)));
  }
}
