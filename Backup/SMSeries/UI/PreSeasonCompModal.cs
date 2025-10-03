// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.PreSeasonCompModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class PreSeasonCompModal : MonoBehaviour
{
  [SerializeField]
  private List<PreSeasonCompetitionPanel> competitionPanels;
  [SerializeField]
  private Button refreshButton;
  [SerializeField]
  private Button closeButton;

  private void Awake()
  {
    this.closeButton.onClick.AddListener(new UnityAction(this.OnClickCloseButton));
    this.PopulateRefreshButton();
    this.PopulateTournamentOptions();
  }

  private void OnDestroy()
  {
    AdMobController.PreseasonRefereshAdWatched -= new System.Action(this.RefreshPreSeasonOptions);
  }

  private void PopulateTournamentOptions()
  {
    for (int index = 0; index < this.competitionPanels.Count; ++index)
      this.competitionPanels[index].Populate(PreSeason.preSeasonCompetitionList[index]);
  }

  private void PopulateRefreshButton()
  {
    AdMobController.PreseasonRefereshAdWatched += new System.Action(this.RefreshPreSeasonOptions);
    this.refreshButton.onClick.AddListener((UnityAction) (() => AdsController.Instance.ShowRewardVideo(RewardVideoType.RefreshPreSeasonOptions)));
  }

  private void RefreshPreSeasonOptions()
  {
    PreSeason.GeneratePreSeasonCompetitionOptions();
    this.PopulateTournamentOptions();
  }

  private void OnClickCloseButton()
  {
    PreSeason.ResetPreseasonStaticValues();
    PreSeason.isPreseasonModalShownThisSeason = true;
    ModalController.Instance().CloseAllModals();
  }
}
