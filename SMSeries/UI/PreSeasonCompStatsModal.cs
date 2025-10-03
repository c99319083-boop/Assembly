// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.PreSeasonCompStatsModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI.CompetitionScreen;
using System;
using TMPro;
using UnityEngine;

#nullable disable
namespace SMSeries.UI;

public class PreSeasonCompStatsModal : MonoBehaviour
{
  [SerializeField]
  private TMP_Text headerText;
  [SerializeField]
  private ScheduleMiniScreen schedulePanel;
  [SerializeField]
  private PreSeasonCompetitionPanel infoPanel;

  public void Show(bool firstTime)
  {
    this.headerText.SetText(Translation.GetText(firstTime ? "joined-preseason" : "preseason-competition-progress"));
    DateTime finalMatchDateTime = PreSeason.preSeasonSelectedEvent.finalMatchDateTime;
    this.schedulePanel.Populate(Game.instance.g_season.Schedule.GetPreSeasonCompetitionFixtures(finalMatchDateTime));
    this.infoPanel.Populate(PreSeason.preSeasonSelectedEvent);
  }
}
