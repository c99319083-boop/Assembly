// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.MatchDay.PreMatchPlayerBoostPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace SMSeries.UI.MatchDay;

public class PreMatchPlayerBoostPanel : MonoBehaviour
{
  private const string BoostAnimationTrigger = "Boosted";
  private const int BoostCost = 2;
  [SerializeField]
  private PlayerCard playerCard;
  [SerializeField]
  private RatingIcon playerCardRating;
  [SerializeField]
  private RatingIcon preBoostRating;
  [SerializeField]
  private RatingIcon postBoostRating;
  [SerializeField]
  private TextMeshProUGUI boostAmount;
  [Header("Boost Options Panel")]
  [SerializeField]
  private PurchaseButton boostButton;
  [SerializeField]
  private RewardAdButton watchAdButton;
  [SerializeField]
  private GameObject boostCompleteIcon;
  private byte postBoostRatingValue;
  private bool boostPlayerPressed;
  private bool watchAdPressed;
  private int index;

  private void OnEnable()
  {
    AdMobController.OnPreMatchBoostAdWatched += new System.Action(this.OnPreMatchBoostAdWatched);
    MatchdayBoost.OnBoostApplied += new System.Action(this.OnBoostApplied);
  }

  private void OnDisable()
  {
    AdMobController.OnPreMatchBoostAdWatched -= new System.Action(this.OnPreMatchBoostAdWatched);
    MatchdayBoost.OnBoostApplied -= new System.Action(this.OnBoostApplied);
  }

  private void OnPreMatchBoostAdWatched()
  {
    if (!this.watchAdPressed)
      return;
    this.TogglePlayerBoostedUI();
  }

  private void OnBoostApplied()
  {
    if (!this.boostPlayerPressed)
      return;
    this.TogglePlayerBoostedUI();
  }

  public void Populate(MatchdayBoostPlayer boostPlayer, int index)
  {
    this.index = index;
    PlayerData personData = Game.playerData(boostPlayer.PlayerID);
    this.playerCard.Populate(personData);
    this.boostAmount.SetText("{0}%", boostPlayer.BoostAmount);
    this.preBoostRating.Populate((float) personData.DisplayRating);
    this.postBoostRating.Populate((float) boostPlayer.NewRating);
    this.postBoostRatingValue = boostPlayer.NewRating;
    if (!boostPlayer.HasBeenBoosted)
    {
      this.boostButton.onClick.AddListener(new UnityAction(this.OnClickBoostButton));
      this.PopulateWatchAdButton();
    }
    this.boostButton.Populate(2);
    this.boostButton.interactable = !boostPlayer.HasBeenBoosted;
    this.watchAdButton.ToggleInteractable(!boostPlayer.HasBeenBoosted);
  }

  private void OnClickBoostButton()
  {
    if (CustomerDataController.Instance.BoostsBalance >= 2)
    {
      this.boostPlayerPressed = true;
      App.instance.matchdayBoost.BoostButtonClicked(this.index, 2);
    }
    else
      ModalController.Instance().ShowInsufficientInGameCurrencyModal(CurrencyType.Boosts, 2);
  }

  private void PopulateWatchAdButton()
  {
    this.watchAdButton.onClick.AddListener(new UnityAction(this.OnClickWatchAdButton));
  }

  private void OnClickWatchAdButton()
  {
    this.watchAdPressed = true;
    App.instance.matchdayBoost.WatchAdButtonClicked(this.index);
  }

  private void TogglePlayerBoostedUI()
  {
    this.GetComponent<Animator>().SetTrigger("Boosted");
    this.playerCardRating.Populate((float) this.postBoostRatingValue);
    this.boostAmount.transform.parent.gameObject.SetActive(false);
    this.boostButton.gameObject.SetActive(false);
    this.watchAdButton.gameObject.SetActive(false);
    this.boostCompleteIcon.gameObject.SetActive(true);
  }
}
