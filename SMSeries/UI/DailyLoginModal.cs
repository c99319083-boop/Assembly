// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.DailyLoginModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using TMPro;
using UnityEngine;

#nullable disable
namespace SMSeries.UI;

public class DailyLoginModal : MonoBehaviour
{
  [SerializeField]
  private TMP_Text daysLoggedInText;
  [SerializeField]
  private List<DailyRewardPanel> rewardPanels;
  private int daysLoggedIn;

  private void Awake()
  {
    CustomerDataController.OnDailyLoginRewardClaimed += new System.Action(this.OnDailyLoginRewardClaimed);
    AnalyticsController.LogEvent("viewDailyLogin");
    this.daysLoggedIn = CustomerDataController.Instance.ConsecutiveLoginDays;
    this.daysLoggedInText.SetText(Translation.SingularReplace("days-logged-in", this.daysLoggedIn.ToString()));
    this.PopulateRewardPanels();
  }

  private void OnDestroy()
  {
    CustomerDataController.OnDailyLoginRewardClaimed -= new System.Action(this.OnDailyLoginRewardClaimed);
  }

  private void OnDailyLoginRewardClaimed() => this.PopulateRewardPanels(true);

  private void PopulateRewardPanels(bool isRefresh = false)
  {
    int index = 0;
    foreach (KeyValuePair<string, DailyLoginRewardsContents> keyValuePair in CustomerDataController.Instance.DailyLoginConfig)
    {
      int milestone = int.Parse(keyValuePair.Key);
      bool claimed = CustomerDataController.Instance.ClaimedRewards.Contains(milestone);
      bool eligible = this.daysLoggedIn >= milestone;
      if (isRefresh)
        this.rewardPanels[index].ToggleClaimedState(eligible, claimed);
      else
        this.rewardPanels[index].Populate(milestone, keyValuePair.Value, eligible, claimed);
      ++index;
    }
  }
}
