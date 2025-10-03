// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.StartingBalanceModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class StartingBalanceModal : MonoBehaviour
{
  [SerializeField]
  private TMP_Text teamName;
  [SerializeField]
  private Image teamImage;
  [SerializeField]
  private GameObject optionsPanel;
  [SerializeField]
  private TMP_Text basicStartBalance;
  [SerializeField]
  private StartingBalanceProductPanel enhancedStart;
  [SerializeField]
  private StartingBalanceProductPanel legendaryStart;
  [Header("Purchased Product Animation")]
  [SerializeField]
  private AnimationsController purchasedAnimationPanel;
  [SerializeField]
  private TMP_Text oldBalanceText;
  [SerializeField]
  private TMP_Text newBalanceText;
  private double initialBalance;

  private void Awake()
  {
    this.initialBalance = Game.instance.CurrentManagedClub.Balance;
    Club currentUserClubData = Game.CurrentUserClubData;
    ImageController.GetInstance().LoadImage((int) currentUserClubData.ID, this.teamImage, ImageType.Club);
    this.teamName.SetText(currentUserClubData.Name);
    this.basicStartBalance.SetText(MonetaryHelpers.GetValueTextPrecise(Game.instance.CurrentManagedClub.Balance));
    this.enhancedStart.Populate("sm25_newgamecash_1");
    this.legendaryStart.Populate("sm25_newgamecash_2");
    StartingBalanceProductPanel.OnProductPurchased += new Action<SmBalanceBoost>(this.OnProductPurchased);
    this.purchasedAnimationPanel.OnAnimationFinished += new System.Action(this.OnAnimationFinished);
  }

  private void OnDestroy()
  {
    StartingBalanceProductPanel.OnProductPurchased -= new Action<SmBalanceBoost>(this.OnProductPurchased);
  }

  private void OnProductPurchased(SmBalanceBoost product)
  {
    double num = this.initialBalance * (double) product.Multiplier;
    this.oldBalanceText.SetText(MonetaryHelpers.GetValueTextPrecise(this.initialBalance));
    this.newBalanceText.SetText(MonetaryHelpers.GetValueTextPrecise(num));
    this.purchasedAnimationPanel.gameObject.SetActive(true);
    this.optionsPanel.SetActive(false);
    this.purchasedAnimationPanel.Animation.Play(product.ProductID == "sm25_newgamecash_1" ? "EnhancedBalanceShow" : "LegendaryBalanceShow");
  }

  public void OnAnimationFinished() => ModalController.Instance().CloseModal();
}
