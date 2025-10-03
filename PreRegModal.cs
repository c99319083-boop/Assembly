// Decompiled with JetBrains decompiler
// Type: PreRegModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class PreRegModal : MonoBehaviour
{
  private Transform bottomPanel;
  private SmPreReg product;

  private void Awake()
  {
    AnalyticsController.LogEvent("preRegReward");
    this.product = ShopProducts.InGameItems.SmPreReg;
    this.bottomPanel = this.transform.Find("BottomPanel");
    this.TranslateModal();
    this.PopulateClaimButton();
  }

  private void TranslateModal()
  {
    this.bottomPanel.Find("Text").GetComponent<TMP_Text>().text = Translation.GetText("pre-order-claim-thanks");
    this.bottomPanel.Find("ClaimText/Text").GetComponent<TMP_Text>().text = Translation.GetText("pre-order-claim-benefit").ToUpper();
    this.TranslateRewards();
  }

  private void TranslateRewards()
  {
    Transform transform = this.bottomPanel.transform.Find("Rewards");
    transform.Find("Reward1/TextPanel/Text").GetComponent<TMP_Text>().text = TranslationHelpers.GetTallyAmount(this.product.Boosts);
    transform.Find("Reward2/TextPanel/Text").GetComponent<TMP_Text>().text = Translation.GetText("Pre-order-create-club-kit-title");
    transform.Find("Reward2/TextPanel/WarningText").GetComponent<TMP_Text>().text = Translation.GetText("pre-order-cac-reward-info");
    transform.Find("Reward3/TextPanel/Text").GetComponent<TMP_Text>().text = TranslationHelpers.GetTallyAmount(this.product.Gold);
  }

  private void PopulateClaimButton()
  {
    Button component = this.bottomPanel.transform.Find("Claim").GetComponent<Button>();
    component.transform.Find("Text").GetComponent<TextMeshProUGUI>().text = Translation.GetText("claim-reward-button");
    component.onClick.AddListener((UnityAction) (() => this.ClaimPreRegReward()));
  }

  private void ClaimPreRegReward() => ModalController.Instance().CloseModal();
}
