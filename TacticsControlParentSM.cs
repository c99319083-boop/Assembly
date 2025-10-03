// Decompiled with JetBrains decompiler
// Type: TacticsControlParentSM
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME;
using ME.Data;
using ME.MatchdayEvent;
using TMPro;
using UnityEngine;

#nullable disable
public class TacticsControlParentSM : MonoBehaviour
{
  public static TacticsControlParentSM Instance;
  public bool ForceDisplayConfirm;
  [SerializeField]
  public GameObject ConfirmBtn;
  [SerializeField]
  public GameObject ResetBtn;
  [SerializeField]
  public GameObject CancelBtn;
  private int lastEsForcedConfirm;

  private void Awake()
  {
    if (!((Object) TacticsControlParentSM.Instance == (Object) null))
      return;
    TacticsControlParentSM.Instance = this;
  }

  private bool ValidEngineStateForForceDisplayConfirm(int engineState)
  {
    return engineState == 218 || engineState == 215 || engineState == 53 || engineState == 213 || engineState == 55 || engineState == 211 || engineState == 212;
  }

  public void SetToForceConfirmDisplay(int currentEs)
  {
    if (!this.ValidEngineStateForForceDisplayConfirm(currentEs) || this.lastEsForcedConfirm == currentEs)
      return;
    this.ForceDisplayConfirm = true;
    this.lastEsForcedConfirm = currentEs;
  }

  public bool DoWeForceDisplayConfirm()
  {
    return this.ForceDisplayConfirm && this.ValidEngineStateForForceDisplayConfirm(SeController.instance.match.currentState.engineState);
  }

  private void Start()
  {
    this.ConfirmBtn.GetComponentInChildren<TextMeshProUGUI>().text = this.GetTacticsConfirmButtonText();
    this.ResetBtn.GetComponentInChildren<TMP_Text>().text = Translation.GetText("reset");
    this.CancelBtn.GetComponentInChildren<TMP_Text>().text = Translation.GetText("cancel");
  }

  private void Update() => this.SetButtonState();

  public bool AreControlsVisible() => this.ConfirmBtn.activeInHierarchy;

  public void SetButtonState()
  {
    this.ConfirmBtn.GetComponentInChildren<TextMeshProUGUI>().text = this.GetTacticsConfirmButtonText();
    bool flag1 = TacticsController.Instance.HaveTacticsBeenChanged();
    bool flag2 = this.DoWeForceDisplayConfirm() | flag1;
    bool flag3 = flag1;
    int num = flag2 ? 0 : (!flag3 ? 1 : 0);
    TacticsControlsParent.Instance.SetBlocksRaycast(flag2 | flag3);
    TacticsControlsParent.Instance.SetVisible(flag2 | flag3);
    this.ConfirmBtn.SetActive(flag2);
    this.ResetBtn.SetActive(flag3);
    this.CancelBtn.SetActive(flag3);
    if (num != 0)
      OverviewTabSelection.Instance.EnablePlayButton();
    else
      OverviewTabSelection.Instance.DisablePlayButton(true);
  }

  private void ConfirmChangesOnClick(bool isReset = false)
  {
    TacticsController.Instance.CacheModifiedTactics();
    MatchMinimap.instance.SetPlayerUIVisible(true);
    SeController.instance.ApplyTacticsChanges();
    this.OnOptionSelected();
    TacticsScreen.Instance.CustomFormationSetInMatch();
    for (int index = 0; index < TacticsController.GetInstance().TacticsPlayers.Count; ++index)
    {
      if (isReset)
        TacticsController.GetInstance().TacticsPlayers[index].ShouldSubOnBeOn();
      TacticsController.GetInstance().TacticsPlayers[index].CheckIfSubbed();
    }
    if (SeController.highlightMode == 5)
    {
      QuickMatchButtonParent.Instance.ShowButtons();
      OverviewTabSelection.Instance.showTactics.gameObject.SetActive(false);
    }
    SeController.instance.SetSendOffTacticsDone();
    SeController.instance.SkipRestOfSendOff();
    TacticsController.Instance.ClearTacticsCache();
    this.LeaveTactics();
  }

  public void ResetChangesOnClick()
  {
    this.ResetTactics();
    this.OnOptionSelected();
    TacticsScreen.Instance.setCustomFormation = false;
  }

  private void ResetTactics()
  {
    if (TacticsController.GetInstance().DoWeHaveCachedTactics())
    {
      this.ResetTacticsToCache();
      for (int index = 0; index < TacticsController.GetInstance().pendingSubs.Count; ++index)
        TacticsController.GetInstance().SetSubCancelled(TacticsController.GetInstance().pendingSubs[index]);
    }
    else
      this.CancelTactics();
    TacticsScreen.Instance.ReInitialiseTactics();
    TacticsController.GetInstance().SetPlayerYellowCards();
    TacticsController.GetInstance().SetPlayerSubs();
  }

  private void ResetTacticsToCache()
  {
    TacticsController.GetInstance().ResetTacticsToCache();
    this.ConfirmChangesOnClick(true);
  }

  public void CancelTactics() => TacticsController.GetInstance().CancelTactics();

  private void CancelChangesOnClick()
  {
    TacticsController.GetInstance().ResetModifiedTacticsToCache();
    this.CancelTacticsChanges();
    this.OnOptionSelected();
    TacticsScreen.Instance.setCustomFormation = false;
    TacticsScreen.Instance.ReInitialiseTactics();
    this.LeaveTactics();
  }

  private void CancelTacticsChanges()
  {
    if (TacticsController.Instance.DoWeHaveCachedTactics())
      TacticsController.GetInstance().ResetTacticsToCache();
    else
      TacticsController.GetInstance().CancelTactics();
  }

  private void OnOptionSelected()
  {
    TacticsController.Instance.hasFormationBeenAltered = false;
    TacticsController.Instance.hasLineupBeenChanged = false;
    TacticsController.Instance.haveInstructionsBeenChanged = false;
    TacticsController.Instance.havePositionsBeenChanged = false;
    this.SetButtonState();
  }

  private void LeaveTactics()
  {
    this.ForceDisplayConfirm = false;
    TacticsControlsParent.Instance.SetBlocksRaycast(false);
    OverviewTabSelection.Instance.EnablePlayButton();
    SeController.instance.UnPauseGame();
    MatchdayData.instance.TriggerTacticsClose();
    MatchdayData.instance.events.Emit((MatchdayEventBase) new ChangeView(MatchView.Pitch, true));
    OverviewTabSelection.Instance.Show();
    OverviewTabSelection.Instance.ForceOverviewTab();
  }

  private string GetTacticsConfirmButtonText()
  {
    return TacticsController.Instance.HasFormationBeenChanged() || TacticsController.Instance.HasInstructionsBeenChanged() || TacticsController.Instance.HasLineupBeenChanged() ? Translation.GetText("confirm") : Translation.GetText("continue");
  }
}
