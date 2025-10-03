// Decompiled with JetBrains decompiler
// Type: HalfTimeCutscene
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME;
using ME.Data;
using UnityEngine;
using UnityEngine.Playables;

#nullable disable
public class HalfTimeCutscene : CutsceneBase
{
  private GameObject[] winningPlayers;
  private GameObject[] loosingPlayers;
  private GameObject[] refs;
  private FixtureInformation.TeamData homePlayers;
  private FixtureInformation.TeamData awayPlayers;
  private Transform winningPlayersParent;
  private Transform loosingPlayersParent;
  private Transform officialsParent;
  private CutscenePlayer[] winners;
  private CutscenePlayer[] losers;
  private CutscenePlayer[] officials;

  protected override void InitReferences()
  {
    base.InitReferences();
    this.winningPlayersParent = this.transform.Find("Characters/HomeTeam Player");
    this.loosingPlayersParent = this.transform.Find("Characters/AwayTeam Player");
    this.officialsParent = this.transform.Find("Officals");
    this.winners = new CutscenePlayer[11];
    this.losers = new CutscenePlayer[11];
    this.fixtureInformation = SeController.instance.fixtureInfo;
    this.homePlayers = this.fixtureInformation.Data.home;
    this.awayPlayers = this.fixtureInformation.Data.away;
    this.timeline = this.transform.Find("Timeline");
    this.cameraParent = this.transform.Find("Camera");
    this.winningPlayers = new GameObject[this.winningPlayersParent.childCount];
    this.loosingPlayers = new GameObject[this.loosingPlayersParent.childCount];
    for (int index = 0; index < 11; ++index)
    {
      this.winningPlayers[index] = this.winningPlayersParent.GetChild(index).gameObject;
      this.loosingPlayers[index] = this.loosingPlayersParent.GetChild(index).gameObject;
    }
  }

  public override void SetupPrefab(CutsceneData cutsceneData)
  {
    this.InitReferences();
    base.SetupPrefab(cutsceneData);
    this.PopulateCutsceneData();
    this.BindCinemachineCamera(CutsceneBase.TimelineTrackRoot.HalfTime);
    this.playableDirector.Play();
  }

  private void PopulateCutsceneData()
  {
    for (int index = 0; index < 11; ++index)
    {
      this.winners[index] = new CutscenePlayer(this.homePlayers.players[index + 1], TeamID.HOME);
      this.losers[index] = new CutscenePlayer(this.awayPlayers.players[index + 1], TeamID.AWAY);
      this.winners[index].PopulatePlayerModel(this.winningPlayers[index]);
      this.losers[index].PopulatePlayerModel(this.loosingPlayers[index]);
    }
  }

  protected override void OnAnimationEnd(PlayableDirector playableDirector)
  {
    base.OnAnimationEnd(playableDirector);
  }
}
