// Decompiled with JetBrains decompiler
// Type: MatchdayUIController_StatBarPossession
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME;
using ME.Data;
using UnityEngine;

#nullable disable
public class MatchdayUIController_StatBarPossession : MonoBehaviour
{
  [SerializeField]
  private MatchdayStatsBar bar;

  private void Start()
  {
    this.bar.SetName(Translation.GetText("possession"));
    this.ResetValues();
    MatchdayData.instance.uiEvents.AddListener<MatchdayPossessionEvent>(new MatchdayEventManager.EventDelegate<MatchdayPossessionEvent>(this.OnPossession));
    this.OnGetTeamVisuals();
  }

  private void OnDestroy()
  {
    MatchdayData.instance.uiEvents.RemoveListener<MatchdayPossessionEvent>(new MatchdayEventManager.EventDelegate<MatchdayPossessionEvent>(this.OnPossession));
  }

  public void ResetValues()
  {
    this.bar.IncHomeValue(0.0f);
    this.bar.IncAwayValue(0.0f);
  }

  public void OnPossession(MatchdayPossessionEvent pos)
  {
    if (pos.TeamInPos == TeamID.HOME)
      this.bar.IncHomeValue(pos.StateLength);
    else
      this.bar.IncAwayValue(pos.StateLength);
  }

  public void OnGetTeamVisuals()
  {
    this.bar.SetVisuals(MatchdayHelpers.HexToColour(MatchdayData.matchFixture.homeTeam.primaryColour), MatchdayHelpers.HexToColour(MatchdayData.matchFixture.awayTeam.primaryColour));
  }
}
