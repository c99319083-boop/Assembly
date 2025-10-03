// Decompiled with JetBrains decompiler
// Type: NewUserStarterPackClaimModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class NewUserStarterPackClaimModal : MonoBehaviour
{
  private const float CooldownTime = 3f;
  private Transform panel;
  private Button claimPackButton;
  private int creditsAmount;
  private int boostsAmount;

  public static bool LaunchIfRequired()
  {
    if (App.instance.NumGamesPlayedThisSession != 1)
      return false;
    string productID = RemoteConfig.GetValue(RemoteKeys.NewUserRewardID, "sm25_newuser_reward");
    CustomerDataController.Instance.ConsumeNewUserReward(productID);
    return true;
  }

  private void OnEnable() => global::UI.GetInstance().backButtonEnabled = false;

  private void OnDisable() => global::UI.GetInstance().backButtonEnabled = true;

  public void PopulateModal(int creditsAmount, int boostsAmount)
  {
    this.creditsAmount = creditsAmount;
    this.boostsAmount = boostsAmount;
    this.panel = this.transform.Find("Container/BottomPanel/LeftPanel/Panel");
    this.TranslateModal();
    this.SetupClaimButton();
    this.StartCoroutine(this.ClaimButtonCooldown());
  }

  private void TranslateModal()
  {
    this.TranslateBottomPanel();
    this.TranslateTopPanel();
  }

  private void TranslateTopPanel()
  {
    this.panel.Find("Credits/Text").GetComponent<TMP_Text>().text = $"x{this.creditsAmount}";
    this.panel.Find("Boosts/Text").GetComponent<TMP_Text>().text = $"x{this.boostsAmount}";
  }

  private void TranslateBottomPanel()
  {
    Transform transform = this.transform.Find("Container/BottomPanel/RightPanel");
    transform.Find("Description/DescriptionText01").GetComponent<Text>().text = Translation.GetText("claim-starter-pack");
    transform.Find("AdviceList/AdviceText01").GetComponent<Text>().text = Translation.GetText("tut-definition-O3-b");
    transform.Find("AdviceList/AdviceText02").GetComponent<Text>().text = Translation.GetText("tooltip-loading-6");
  }

  private void SetupClaimButton()
  {
    this.claimPackButton = this.transform.Find("Container/BottomPanel/RightPanel/ClaimButton").GetComponent<Button>();
    this.claimPackButton.transform.Find("Text").GetComponent<TMP_Text>().text = Translation.GetText("loading");
    this.claimPackButton.interactable = false;
    this.claimPackButton.onClick.AddListener((UnityAction) (() => this.ClaimPack()));
  }

  private void ClaimPack()
  {
    ModalController.Instance().CloseModal();
    ModalController.Instance().ShowShopModal(ShopModalController.ScreenTypes.Spotlight);
  }

  private IEnumerator ClaimButtonCooldown()
  {
    yield return (object) new WaitForSeconds(3f);
    this.EnableClaimButton();
  }

  private void EnableClaimButton()
  {
    this.claimPackButton.transform.Find("Text").GetComponent<TMP_Text>().text = Translation.GetText("claim-reward");
    this.claimPackButton.interactable = true;
  }
}
