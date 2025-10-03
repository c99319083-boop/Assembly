// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ManagerScreen.ManagerTraitsInfoPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.ManagerScreen;

public class ManagerTraitsInfoPanel : MonoBehaviour
{
  [SerializeField]
  private ManagerBanner managerBanner;
  [SerializeField]
  private Image managerImage;
  [SerializeField]
  private ManagerProgressionBar managerProgressionBar;
  [SerializeField]
  private Button editManagerButton;

  private void Awake()
  {
    EventManager.Instance.Subscribe<OnMangerScreenshotTakenEvent>(new Action<OnMangerScreenshotTakenEvent>(this.OnMangerScreenshotTaken));
    this.editManagerButton.onClick.AddListener(new UnityAction(ModalController.Instance().ShowManagerCreationModal));
  }

  private void OnDestroy()
  {
    EventManager.Instance.Unsubscribe<OnMangerScreenshotTakenEvent>(new Action<OnMangerScreenshotTakenEvent>(this.OnMangerScreenshotTaken));
  }

  private void OnMangerScreenshotTaken(OnMangerScreenshotTakenEvent eventArgs)
  {
    this.SetManagerImage();
  }

  public void Populate()
  {
    this.SetManagerImage();
    this.managerBanner.Populate(0);
    this.managerProgressionBar.Populate(UserManagerProfileController.GetLevel(CustomerDataController.Instance.ManagerLevel));
  }

  private void SetManagerImage()
  {
    this.managerImage.sprite = ImageController.GetInstance().LoadUserManagerImage();
  }
}
