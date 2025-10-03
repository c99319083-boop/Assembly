// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.DailyLoginButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class DailyLoginButton : MonoBehaviour
{
  [SerializeField]
  private GameObject notificationBlob;

  private void Awake()
  {
    CustomerDataController.OnDailyLoginRewardClaimed += new System.Action(this.Populate);
    this.GetComponent<Button>().onClick.AddListener(new UnityAction(ModalController.Instance().ShowDailyLoginModal));
  }

  private void OnDestroy()
  {
    CustomerDataController.OnDailyLoginRewardClaimed -= new System.Action(this.Populate);
  }

  private void OnEnable() => this.Populate();

  private void Populate()
  {
    this.notificationBlob.SetActive(CustomerDataController.Instance.HasUnclaimedDailyReward);
  }
}
