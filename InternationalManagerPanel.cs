// Decompiled with JetBrains decompiler
// Type: InternationalManagerPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class InternationalManagerPanel : MonoBehaviour
{
  [SerializeField]
  private Image managerImage;
  [SerializeField]
  private TMP_Text managerName;
  [Header("Manager Level")]
  [SerializeField]
  private TMP_Text currentBadgeName;
  [SerializeField]
  private Image currentBadgeImage;
  [SerializeField]
  private ManagerProgressionBar managerProgressionBar;
  [SerializeField]
  private TMP_Text objective;
  [Header("Buttons")]
  [SerializeField]
  private Button editButton;
  [SerializeField]
  private Button changeTeamButton;

  private void OnEnable()
  {
    ChangeUsernameModal.OnUsernameChanged += new System.Action(this.SetCurrentUsername);
    this.ToggleButtons();
  }

  private void OnDisable()
  {
    ChangeUsernameModal.OnUsernameChanged -= new System.Action(this.SetCurrentUsername);
  }

  private void Awake()
  {
    this.DrawManager();
    this.PopulateCurrentBadge();
    this.objective.SetText(TranslationHelpers.GetManagedInternationalExpectation(Game.instance.CurrentManagedInternationalTeam));
    this.changeTeamButton.onClick.AddListener(new UnityAction(this.OnClickChangeTeamButton));
  }

  private void DrawManager()
  {
    this.SetManagerImage();
    this.SetCurrentUsername();
    this.editButton.onClick.AddListener(new UnityAction(this.OnClickEditButton));
  }

  private void PopulateCurrentBadge()
  {
    ManagerBadge managerBadge = ManagerList.GetManagerBadge(0);
    this.currentBadgeName.SetText(managerBadge.GetTranslation());
    this.managerProgressionBar.Populate(UserManagerProfileController.GetLevel(CustomerDataController.Instance.CustomerDataHolder.Userdata.ManagerLevel));
    if (managerBadge != ManagerBadge.None)
    {
      this.currentBadgeImage.sprite = managerBadge.GetSprite();
      UserManagerProfileContainer managerProfileCurrent = UserManagerProfileController.GetUserManagerProfileCurrent();
      TMP_Text currentBadgeName = this.currentBadgeName;
      currentBadgeName.text = $"{currentBadgeName.text}: {TranslationHelpers.GetManagerTypeString(managerProfileCurrent.BaseManagerType)}";
    }
    this.currentBadgeImage.gameObject.SetActive(managerBadge != 0);
  }

  private void OnClickEditButton() => ModalController.Instance().ShowManagerCreationModal();

  public void SetManagerImage()
  {
    this.managerImage.sprite = ImageController.GetInstance().LoadUserManagerImage();
  }

  private void SetCurrentUsername() => this.managerName.SetText(ManagerList.GetName(0));

  private void OnClickChangeTeamButton()
  {
    ModalController.Instance().ShowInternationalTeamSelectModal();
  }

  private void ToggleButtons()
  {
    this.changeTeamButton.gameObject.SetActive(CustomerDataController.Instance.IsUltimateEditionUser);
  }
}
