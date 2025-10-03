// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.MatchScreens.MatchReport.LineUpScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.MatchScreens.MatchReport;

public class LineUpScreen : MonoBehaviour
{
  [Header("Home")]
  [SerializeField]
  private FormationGrid homeFormation;
  [SerializeField]
  private List<MatchReportSub> homeSubs;
  [Header("Away")]
  [SerializeField]
  private FormationGrid awayFormation;
  [SerializeField]
  private List<MatchReportSub> awaySubs;
  private Fixture fixture;
  private FixtureKitHelper fixtureKitHelper;

  public void Populate(Fixture fixture)
  {
    this.fixture = fixture;
    this.fixtureKitHelper = new FixtureKitHelper(fixture);
    this.PopulateTeam(fixture.tm1, this.homeFormation, true);
    this.homeFormation.Populate(FormationData.Formations[(int) fixture.homeFormationId]);
    this.PopulateSubs(fixture.tm1, this.homeSubs);
    this.PopulateTeam(fixture.tm2, this.awayFormation, false);
    this.awayFormation.Populate(FormationData.Formations[(int) fixture.awayFormationId]);
    this.PopulateSubs(fixture.tm2, this.awaySubs);
  }

  private void PopulateTeam(
    FixturePlayer[] fixturePlayers,
    FormationGrid formationGrid,
    bool isHomeTeam)
  {
    TeamShirtData shirtData = !isHomeTeam ? new TeamShirtData(this.fixtureKitHelper.awayColour1, this.fixtureKitHelper.awayColour2, this.fixtureKitHelper.awayKitStyle) : new TeamShirtData(this.fixtureKitHelper.homeColour1, this.fixtureKitHelper.homeColour2, this.fixtureKitHelper.homeKitStyle);
    for (int index = 0; index < formationGrid.Players.Count; ++index)
    {
      FixturePlayer fixturePlayer = fixturePlayers[index];
      formationGrid.Players[index].GetComponent<MatchReportPlayer>().Populate(Game.playerData(fixturePlayer.Id), (int) fixturePlayer.performance, shirtData, this.WasPlayerSubbed(fixturePlayer));
    }
  }

  private bool WasPlayerSubbed(FixturePlayer player)
  {
    for (int index = 0; index < this.fixture.sub.Count; ++index)
    {
      if (this.fixture.sub[index].playeroffid == player.Id)
        return true;
    }
    return false;
  }

  private void PopulateSubs(FixturePlayer[] fixturePlayers, List<MatchReportSub> subs)
  {
    int index1 = 0;
    int index2 = 11;
    while (index1 < subs.Count)
    {
      FixturePlayer fixturePlayer = fixturePlayers[index2];
      bool subbedOn = false;
      for (int index3 = 0; index3 < this.fixture.sub.Count; ++index3)
      {
        if (this.fixture.sub[index3].playeronid == fixturePlayer.Id)
        {
          subbedOn = true;
          break;
        }
      }
      subs[index1].Populate(Game.playerData(fixturePlayer.Id), (int) fixturePlayer.performance, subbedOn);
      ++index1;
      ++index2;
    }
  }
}
