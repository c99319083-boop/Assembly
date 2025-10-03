// Decompiled with JetBrains decompiler
// Type: LevelUpScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class LevelUpScreen : MonoBehaviour
{
  [SerializeField]
  private TextMeshProUGUI randomNumber;
  [SerializeField]
  private List<GameObject> XPItems;
  [SerializeField]
  private TMP_Text matchTotalXP;
  [SerializeField]
  private TMP_Text playedBonusXP;
  [SerializeField]
  private TMP_Text totalXP;
  [SerializeField]
  private GameObject MultiplierPanel;
  [SerializeField]
  private GameObject ContinueButton;
  [SerializeField]
  private GameObject ManagerXPPanel;
  [SerializeField]
  private Animator StatsAnimator;
  [Header("Sprites")]
  [SerializeField]
  private Sprite Spr_MatchPlayed;
  [SerializeField]
  private Sprite Spr_GoalsScored;
  [SerializeField]
  private Sprite Spr_CleanSheet;
  [SerializeField]
  private Sprite Spr_Hatrick;
  [SerializeField]
  private Sprite Spr_Win;
  [SerializeField]
  private Sprite Spr_Draw;
  [SerializeField]
  private Sprite Spr_GoalsConceded;
  private MatchXPReward matchXPReward;
  private ManagerXPUpdate managerXPUpdate;
  private ManagerXPSlider progressBar;
  private bool animationFinished;

  public void ShowPostMatchScreen()
  {
    ManagerXPController managerXpController = UserManagerProfileController.ManagerXPController;
    this.matchXPReward = managerXpController.MatchXPReward;
    this.managerXPUpdate = managerXpController.ManagerXPUpdate;
    this.progressBar = this.transform.Find("MatchRewardPoints/Buttons/ManagerXPSilder").GetComponent<ManagerXPSlider>();
    this.SetXPBreakdown();
    this.SetTotalAmounts();
    this.SetInitialXPProgress();
    this.SetCloseButton();
    this.StatsAnimator.Play("LevelUpAnimationStats");
  }

  public void ShowLevelUpScreen(int newLevel)
  {
    this.managerXPUpdate = new ManagerXPUpdate();
    this.managerXPUpdate.SetNewLevel(newLevel);
    this.StatsAnimator.Play("LevelUpAnimation");
    this.ShowRewardsPanel();
  }

  public void OnEnable() => global::UI.GetInstance().backButtonEnabled = false;

  public void OnDisable() => global::UI.GetInstance().backButtonEnabled = true;

  private void Update()
  {
    if (this.animationFinished || !this.StatsAnimator.GetCurrentAnimatorStateInfo(0).IsName("LevelUpAnimationStats") || (double) this.StatsAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1.0 || this.managerXPUpdate.LevelBeforeReward >= 500)
      return;
    this.animationFinished = true;
    this.IncreaseProgBar(this.matchXPReward.Total);
  }

  public void PlayParticlesSound() => AudioController.Instance.PlayTopBarCurrencyUpdate();

  public void PlayLevelUpSound() => AudioController.Instance.PlayLevelUpSound();

  public void PlayRewardsShow() => AudioController.Instance.PlayRewardsSound();

  public void GenerateRandomValues()
  {
    this.randomNumber.SetText("{0}", (float) Random.Range(15, 25));
  }

  private void SetCloseButton()
  {
    this.ContinueButton.transform.Find("Text").GetComponent<TextMeshProUGUI>().SetText(Translation.GetText("continue"));
    Button component = this.ContinueButton.GetComponent<Button>();
    component.onClick.RemoveAllListeners();
    component.onClick.AddListener((UnityAction) (() =>
    {
      if (this.managerXPUpdate.HasLevelledUp)
      {
        this.StatsAnimator.Play("LevelUpAnimation");
        this.ShowRewardsPanel();
      }
      else
        ModalController.Instance().CloseModal();
    }));
  }

  private void ShowRewardsPanel()
  {
    this.transform.Find("MatchRewardPoints").gameObject.SetActive(false);
    this.transform.Find("BottomPanel").gameObject.SetActive(true);
    this.transform.Find("MatchRewardPoints").gameObject.SetActive(false);
    this.SetUpRewardsText();
  }

  private void SetXPBreakdown()
  {
    int drawn = 0;
    if (this.matchXPReward.GoalsForPreMod > 0)
      this.DrawXPRow(Translation.GetText("goals-scored"), this.matchXPReward.GoalsForPreMod, this.Spr_GoalsScored, ref drawn);
    if (this.matchXPReward.GoalsAgainstPreMod > 0)
      this.DrawXPRow(Translation.GetText("goals-conceded"), this.matchXPReward.GoalsAgainstPreMod * -1, this.Spr_GoalsConceded, ref drawn);
    if (this.matchXPReward.CleanSheetPreMod > 0)
      this.DrawXPRow(Translation.GetText("clean-sheet"), this.matchXPReward.CleanSheetPreMod, this.Spr_CleanSheet, ref drawn);
    if (this.matchXPReward.HatrickPreMod > 0)
      this.DrawXPRow(Translation.GetText("hattrick"), this.matchXPReward.HatrickPreMod, this.Spr_Hatrick, ref drawn);
    if (this.matchXPReward.MatchResultPreMod > 0)
      this.DrawXPRow(Translation.GetText("match-result"), this.matchXPReward.MatchResultPreMod, this.matchXPReward.MatchResult == 10 ? this.Spr_Win : this.Spr_Draw, ref drawn);
    this.DisableUnusedRows(drawn);
  }

  private void DisableUnusedRows(int drawn)
  {
    for (int index = drawn; index < this.XPItems.Count; ++index)
      this.XPItems[index].SetActive(false);
  }

  private void DrawXPRow(string XPName, int bonus, Sprite sprite, ref int drawn)
  {
    this.XPItems[drawn].transform.Find("Image").GetComponent<Image>().sprite = sprite;
    this.XPItems[drawn].transform.Find("Title").GetComponent<TextMeshProUGUI>().SetText(XPName);
    this.XPItems[drawn].transform.Find("Value").GetComponent<TextMeshProUGUI>().SetText("{0} " + Translation.GetText("abbr-xp"), (float) bonus);
    ++drawn;
  }

  private void SetTotalAmounts()
  {
    if (this.matchXPReward.IsAway)
      this.MultiplierPanel.transform.Find("AwayBonus/Value").GetComponent<TextMeshProUGUI>().SetText("x{0.00}", this.matchXPReward.AwayForMultiplier);
    else
      this.MultiplierPanel.transform.Find("AwayBonus").gameObject.SetActive(false);
    this.MultiplierPanel.transform.Find("OppositionBonus/Value").GetComponent<TextMeshProUGUI>().SetText("x{0.00}", this.matchXPReward.OppStrengthForMod);
    this.totalXP.SetText("{0} " + Translation.GetText("abbr-xp"), (float) this.matchXPReward.Total);
    this.matchTotalXP.SetText("{0} " + Translation.GetText("abbr-xp"), (float) this.matchXPReward.PerformanceTotal);
    this.playedBonusXP.SetText("+{0} " + Translation.GetText("abbr-xp"), (float) this.matchXPReward.MatchPlayedAmount);
  }

  private void SetInitialXPProgress()
  {
    this.progressBar.Populate(this.managerXPUpdate.LevelBeforeReward);
    this.progressBar.SetInstantValue((float) this.managerXPUpdate.XPBeforeReward);
  }

  private void IncreaseProgBar(int matchXP)
  {
    int num = int.MaxValue;
    UserManagerLevel level = UserManagerProfileController.GetLevel(this.managerXPUpdate.LevelBeforeReward);
    if (level.LevelID < 500)
      num = level.NextLevelXPRequired;
    float xpAmountPostMatch = (float) (this.managerXPUpdate.XPBeforeReward + matchXP);
    this.progressBar.AddPostMatchXP(xpAmountPostMatch);
    if ((double) xpAmountPostMatch < (double) num)
      return;
    this.LevelUpIfRequired();
  }

  private void LevelUpIfRequired()
  {
    if (!this.managerXPUpdate.HasLevelledUp)
      return;
    this.StartCoroutine(this.ShowLevelUpRewardPanelAfterDelay());
  }

  private IEnumerator ShowLevelUpRewardPanelAfterDelay()
  {
    yield return (object) new WaitForSeconds(5f);
    this.StatsAnimator.Play("LevelUpAnimation");
    this.ShowRewardsPanel();
  }

  private void SetUpRewardsText()
  {
    UserManagerLevel level = UserManagerProfileController.GetLevel(this.managerXPUpdate.LevelAfterReward);
    if (level.LevelID <= 500)
    {
      UserManagerLevelReward levelReward = level.LevelReward;
      Transform transform = this.transform.Find("BottomPanel/RewardsPanel/Panel");
      transform.Find("TraitPoints").gameObject.SetActive(levelReward.ManagerPoints > 0);
      transform.Find("TraitPoints/MPAmount").GetComponent<TMP_Text>().SetText("+ {0}", (float) levelReward.ManagerPoints);
      transform.Find("Credits").gameObject.SetActive(levelReward.Credits > 0);
      transform.Find("Credits/Amount").GetComponent<TMP_Text>().SetText("+ {0}", (float) levelReward.Credits);
      transform.Find("Boosts").gameObject.SetActive(levelReward.Boosts > 0);
      transform.Find("Boosts/Amount").GetComponent<TMP_Text>().SetText("+ {0}", (float) levelReward.Boosts);
      this.transform.Find("BottomPanel/Panel/Close/Text").GetComponent<TextMeshProUGUI>().SetText(Translation.GetText("continue"));
      TextMeshProUGUI component1 = this.transform.Find("BottomPanel/ManagerXPBar/CurrentLevel/LevelBackGround/LevelOuter/NextLevel").GetComponent<TextMeshProUGUI>();
      TextMeshProUGUI component2 = this.transform.Find("BottomPanel/ManagerXPBar/NextLevel/LevelBackGround/LevelOuter/NextLevel").GetComponent<TextMeshProUGUI>();
      if (this.managerXPUpdate.LevelAfterReward <= 500)
      {
        component1.SetText("{0}", (float) this.managerXPUpdate.LevelBeforeReward);
        component2.SetText("{0}", (float) this.managerXPUpdate.LevelAfterReward);
      }
      if (this.managerXPUpdate.LevelAfterReward == 500)
      {
        this.transform.Find("BottomPanel/ManagerXPBar/NextLevel/LevelBackGround/LevelOuter").GetComponent<Image>().color = (Color) new Color32(byte.MaxValue, (byte) 180, (byte) 0, byte.MaxValue);
        component2.SetText(Translation.GetText("max"));
      }
    }
    Button component = this.transform.Find("BottomPanel/Panel/Close").GetComponent<Button>();
    component.onClick.RemoveAllListeners();
    component.onClick.AddListener(new UnityAction(ModalController.Instance().CloseModal));
  }
}
