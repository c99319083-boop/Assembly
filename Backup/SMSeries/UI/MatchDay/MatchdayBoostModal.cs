// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.MatchDay.MatchdayBoostModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.MatchDay;

public class MatchdayBoostModal : MonoBehaviour
{
  [SerializeField]
  private List<PreMatchPlayerBoostPanel> playerPanels;
  [SerializeField]
  private Button closeButton;
  private MatchdayBoost matchdayBoost;

  private void Awake()
  {
    AdMobController.OnPreMatchBoostAdWatched += new System.Action(this.OnBoostApplied);
    MatchdayBoost.OnBoostApplied += new System.Action(this.OnBoostApplied);
    this.SetCloseModalButton();
    AnalyticsController.LogEvent("visitPreMatchBoost");
  }

  private void OnDestroy()
  {
    AdMobController.OnPreMatchBoostAdWatched -= new System.Action(this.OnBoostApplied);
    MatchdayBoost.OnBoostApplied -= new System.Action(this.OnBoostApplied);
  }

  private void OnBoostApplied()
  {
    this.matchdayBoost.ReshowBoost = false;
    for (int index = 0; index < this.matchdayBoost.BoostPlayers.Count; ++index)
    {
      if (!this.matchdayBoost.BoostPlayers[index].HasBeenBoosted)
        this.matchdayBoost.ReshowBoost = true;
    }
  }

  public void DrawPlayers(MatchdayBoost matchdayBoost)
  {
    this.matchdayBoost = matchdayBoost;
    List<MatchdayBoostPlayer> boostPlayers = matchdayBoost.BoostPlayers;
    for (int index = 0; index < this.playerPanels.Count; ++index)
      this.playerPanels[index].Populate(boostPlayers[index], index);
    matchdayBoost.ReshowBoost = CustomerDataController.Instance.BoostsBalance >= 0;
  }

  private void SetCloseModalButton()
  {
    this.closeButton.onClick.RemoveAllListeners();
    this.closeButton.onClick.AddListener((UnityAction) (() =>
    {
      this.matchdayBoost.ReshowBoost = false;
      global::UI.GetInstance().ContinueButtonClick((Button) null);
    }));
  }
}
