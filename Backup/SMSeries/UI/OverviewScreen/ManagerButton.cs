// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.OverviewScreen.ManagerButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ManagerCreation;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.OverviewScreen;

public class ManagerButton : PanelButton
{
  [SerializeField]
  private Image managerImage;
  [SerializeField]
  private TMP_Text managerName;
  [SerializeField]
  private Image levelImage;
  [SerializeField]
  private ManagerProgressionBar managerProgressionBar;
  private ManagerBadge managerBadge;

  private void Awake() => this.PopulateButton();

  private void OnEnable()
  {
    this.managerBadge = ManagerList.GetManagerBadge(0);
    this.PopulateManagerName();
    this.PopulateManagerCreationImage();
    this.PopulateManagerRank();
    ChangeUsernameModal.OnUsernameChanged += new System.Action(this.PopulateManagerName);
    ScreenshotCamera.OnScreenshotTaken += new System.Action(this.PopulateManagerCreationImage);
  }

  private void OnDisable()
  {
    ChangeUsernameModal.OnUsernameChanged -= new System.Action(this.PopulateManagerName);
    ScreenshotCamera.OnScreenshotTaken -= new System.Action(this.PopulateManagerCreationImage);
  }

  private void PopulateManagerCreationImage()
  {
    this.managerImage.sprite = ImageController.GetInstance().LoadUserManagerImage();
  }

  private void PopulateManagerName()
  {
    this.managerName.SetText($"{CustomerDataController.Instance.CustomerDataHolder.Userdata.UserManagerProfile.ManagerUserName} - {this.managerBadge.GetTranslation()}");
  }

  private void PopulateManagerRank()
  {
    this.managerProgressionBar.Populate(UserManagerProfileController.GetLevel(CustomerDataController.Instance.CustomerDataHolder.Userdata.ManagerLevel));
  }

  protected override void OnClickButton()
  {
    if (global::UI.IsClubMode)
      global::UI.GetInstance().ChangeScreen(15);
    else
      global::UI.GetInstance().ChangeScreen(208 /*0xD0*/);
  }
}
