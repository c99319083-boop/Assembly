// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.DailyRewardPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class DailyRewardPanel : MonoBehaviour
{
  [SerializeField]
  private Button claimButton;
  [SerializeField]
  private TMP_Text title;
  [SerializeField]
  private GameObject claimedPanel;
  [SerializeField]
  private GameObject lockedPanel;
  [Header("Gold")]
  [SerializeField]
  private GameObject goldParent;
  [SerializeField]
  private TMP_Text goldAmount;
  [Header("Boosts")]
  [SerializeField]
  private GameObject boostParent;
  [SerializeField]
  private TMP_Text boostAmount;
  [Header("Tokens")]
  [SerializeField]
  private GameObject cashTokenParent;
  [SerializeField]
  private TMP_Text cashTokenAmount;
  private bool claimClicked;

  public int Milestone { get; private set; }

  private void Awake()
  {
    this.claimButton.onClick.AddListener(new UnityAction(this.OnClickClaimRewardButton));
  }

  public void Populate(
    int milestone,
    DailyLoginRewardsContents contents,
    bool eligible,
    bool claimed)
  {
    this.Milestone = milestone;
    this.title.SetText(Translation.SingularReplace("day-number", milestone.ToString()));
    this.goldAmount.SetText("{0}", (float) contents.Credits);
    this.goldParent.SetActive(contents.Credits > 0L);
    this.boostParent.SetActive(contents.Boosts > 0L);
    this.boostAmount.SetText("{0}", (float) contents.Boosts);
    this.cashTokenParent.SetActive(contents.CashToken > 0L);
    this.cashTokenAmount.SetText("{0}", (float) contents.CashToken);
    this.ToggleClaimedState(eligible, claimed);
  }

  public void ToggleClaimedState(bool eligible, bool claimed)
  {
    this.lockedPanel.SetActive(!eligible);
    this.claimedPanel.SetActive(claimed);
    this.claimButton.gameObject.SetActive(eligible && !claimed);
    if (!this.claimClicked)
      return;
    this.GetComponent<Animation>().Play();
    this.claimClicked = false;
  }

  private void OnClickClaimRewardButton()
  {
    global::UI.GetInstance().ShowGenericLoading();
    this.claimClicked = true;
    CustomerDataController.Instance.ClaimDailyLoginReward(this.Milestone);
  }
}
