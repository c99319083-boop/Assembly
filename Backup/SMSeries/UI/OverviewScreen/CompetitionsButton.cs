// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.OverviewScreen.CompetitionsButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI.CompetitionScreen;
using SMSeries.UI.CompetitionScreen.Tables;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.OverviewScreen;

public class CompetitionsButton : PanelButton
{
  [SerializeField]
  private LeaguePreviewPanel leaguePreviewPanel;
  [SerializeField]
  private LeaguePreviewPanel preSeasonPreviewPanel;
  private bool displayPreSeason;

  private void Awake() => this.PopulateButton();

  private void OnEnable()
  {
    CreateClubScreen.OnConfirmChanges += new System.Action(this.Populate);
    this.Populate();
  }

  private void OnDisable() => CreateClubScreen.OnConfirmChanges -= new System.Action(this.Populate);

  private void Populate()
  {
    PreSeasonCompetition seasonSelectedEvent = PreSeason.preSeasonSelectedEvent;
    this.displayPreSeason = seasonSelectedEvent != null && !seasonSelectedEvent.IsCompetitionOver && !seasonSelectedEvent.IsUserKnockedOutOfTournament;
    if (this.displayPreSeason)
      this.preSeasonPreviewPanel.Populate(seasonSelectedEvent);
    else
      this.leaguePreviewPanel.Populate(Game.CurrentUserClubData);
    this.leaguePreviewPanel.gameObject.SetActive(!this.displayPreSeason);
    this.preSeasonPreviewPanel.gameObject.SetActive(this.displayPreSeason);
  }

  protected override void OnClickButton()
  {
    if (this.displayPreSeason)
    {
      ModalController.Instance().ShowPreSeasonCompetitionStatusModal(false);
    }
    else
    {
      CompetitionScreenAutoSelectData opts = new CompetitionScreenAutoSelectData(Game.CurrentUserClubData.AssociationId, Game.CurrentUserClubData.LeagueID);
      global::UI.GetInstance().ChangeScreen(77, (object) opts);
    }
  }
}
