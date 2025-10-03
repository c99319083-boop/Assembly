// Decompiled with JetBrains decompiler
// Type: PlayerProfileScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class PlayerProfileScreen : PlayerProfileBase
{
  public Animator anim;
  public GameObject ContractContent;

  public static int playerId { get; set; } = -1;

  private void OnEnable()
  {
    EventManager.Instance.Subscribe<OnPlayerAddedToShortlistEvent>(new Action<OnPlayerAddedToShortlistEvent>(this.OnPlayerAddedToShortList));
    ManagedClub.OnPlayerRemovedFromShortList += new Action<int>(this.OnPlayerRemovedFromShortList);
    PlayerData.OnPlayerAddedToTransferList += new Action<bool>(this.OnPlayerAddedToTransferList);
    PlayerData.OnPlayerMovedToFirstTeam += new Action<PlayerData, bool>(this.OnMovePlayerToFirstTeam);
    PlayerData.OnPlayerMovedToReserves += new Action<bool>(this.OnMovePlayerToReserves);
    ComparePlayerRow.OnClickComparePlayer += new Action<PlayerData>(((PlayerProfileBase) this).ComparePlayer);
    LoanOfferModal.OnLoanBidPlaced += new System.Action(((PlayerProfileBase) this).OnLoanBidPlaced);
  }

  private void OnDisable()
  {
    EventManager.Instance.Unsubscribe<OnPlayerAddedToShortlistEvent>(new Action<OnPlayerAddedToShortlistEvent>(this.OnPlayerAddedToShortList));
    ManagedClub.OnPlayerRemovedFromShortList -= new Action<int>(this.OnPlayerRemovedFromShortList);
    PlayerData.OnPlayerAddedToTransferList -= new Action<bool>(this.OnPlayerAddedToTransferList);
    PlayerData.OnPlayerMovedToFirstTeam -= new Action<PlayerData, bool>(this.OnMovePlayerToFirstTeam);
    PlayerData.OnPlayerMovedToReserves -= new Action<bool>(this.OnMovePlayerToReserves);
    ComparePlayerRow.OnClickComparePlayer -= new Action<PlayerData>(((PlayerProfileBase) this).ComparePlayer);
    LoanOfferModal.OnLoanBidPlaced -= new System.Action(((PlayerProfileBase) this).OnLoanBidPlaced);
  }

  private void OnMovePlayerToFirstTeam(PlayerData playerData, bool success)
  {
    if (success)
    {
      Helpers.ShowToast(Translation.GetText("sent-to-firstteam"));
      this.ToggleActionButtons();
    }
    else
    {
      Helpers.ShowToast(Translation.SingularReplace("first-team-max", (byte) 25.ToString()));
      ModalController.Instance().ShowMoveToFirstTeamModal(playerData.Id);
    }
  }

  private void OnMovePlayerToReserves(bool success)
  {
    if (success)
    {
      Helpers.ShowToast(Translation.GetText("sent-to-reserveteam"));
      this.ToggleActionButtons();
    }
    else
      Helpers.ShowToast(Translation.TemplateReplace(Translation.GetText("first-team-min"), new Dictionary<string, string>()
      {
        {
          "Num Players",
          (byte) 20.ToString()
        }
      }));
  }

  private void OnPlayerAddedToShortList(OnPlayerAddedToShortlistEvent eventArgs)
  {
    Helpers.ShowToast(Translation.GetText("added-to-shortlist"));
    this.ToggleActionButtons();
  }

  private void OnPlayerRemovedFromShortList(int playerId)
  {
    if (playerId != this.playerData.Id)
      return;
    Helpers.ShowToast(Translation.GetText("removed-from-shortlist"));
    this.ToggleActionButtons();
  }

  private void OnPlayerAddedToTransferList(bool success)
  {
    if (success)
    {
      Helpers.ShowToast(Translation.GetText("added-to-transfer-list"));
      this.ToggleActionButtons();
      if (TacticsController.IsMatchTactics)
        UnityEngine.Object.FindObjectOfType<PlayerProfileBoostPanel>().DrawMoraleInformation();
      else
        this.transform.Find("Container/Content/Container/ProfileContentBoosts/Boosts").GetComponent<PlayerProfileBoostPanel>().DrawMoraleInformation();
      this.RefreshPlayerProfile(false);
    }
    else
      Helpers.ShowToast(Translation.GetText("player-transfer-banned"));
  }

  public override void InitialisePlayerProfileScreen(
    int playerID,
    PlayerProfileBase.PlayerTabs tabToView = PlayerProfileBase.PlayerTabs.Profile)
  {
    CrashReportLogging.Log($"PlayerProfileScreen.InitialisePlayerProfileScreen - playerID: {playerID}");
    PlayerProfileScreen.playerId = playerID;
    base.InitialisePlayerProfileScreen(playerID, tabToView);
  }

  public void TurnOffActionsBtn()
  {
    if (!this.anim.GetBool("Open"))
      return;
    this.anim.SetBool("Open", false);
  }

  public void ToggleActionsMenu() => this.anim.SetBool("Open", !this.anim.GetBool("Open"));

  public override void RefreshPlayerProfile(bool switchToOverview = true)
  {
    this.TurnOffActionsBtn();
    base.RefreshPlayerProfile(switchToOverview);
  }
}
