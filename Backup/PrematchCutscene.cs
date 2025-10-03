// Decompiled with JetBrains decompiler
// Type: PrematchCutscene
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME;
using ME.Data;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Playables;
using UnityEngine.Rendering.Universal;
using UnityEngine.Timeline;

#nullable disable
public class PrematchCutscene : CutsceneBase
{
  private GameObject[] homePlayers;
  private GameObject[] awayPlayers;
  private GameObject[] refs;
  private Transform homePlayersParent;
  private Transform awayPlayersParent;
  private Transform refParent;
  private SignalReceiver signalReceiver;

  protected override void InitReferences()
  {
    base.InitReferences();
    this.signalReceiver = this.transform.Find("TeamMatchDetails").GetComponent<SignalReceiver>();
    this.homePlayersParent = this.characterParent.Find("HomeTeam");
    this.awayPlayersParent = this.characterParent.Find("AwayTeam");
    this.refParent = this.characterParent.Find("Referees");
    this.homePlayers = new GameObject[this.homePlayersParent.childCount];
    this.awayPlayers = new GameObject[this.awayPlayersParent.childCount];
    this.refs = new GameObject[this.refParent.childCount];
    for (int index = 0; index < 11; ++index)
    {
      this.homePlayers[index] = this.homePlayersParent.GetChild(index).gameObject;
      this.awayPlayers[index] = this.awayPlayersParent.GetChild(index).gameObject;
    }
    for (int index = 0; index < this.refs.Length; ++index)
      this.refs[index] = this.refParent.GetChild(index).gameObject;
    this.fixtureInformation = SeController.instance.fixtureInfo;
  }

  public override void SetupPrefab(CutsceneData data)
  {
    this.InitReferences();
    base.SetupPrefab(data);
    this.BindCinemachineCamera(CutsceneBase.TimelineTrackRoot.CameraTracks);
    this.ConfigureTeamMatchDetails();
    FixtureInformation.TeamData home = this.fixtureInformation.Data.home;
    FixtureInformation.TeamData away = this.fixtureInformation.Data.away;
    CutscenePlayer[] cutscenePlayerArray1 = new CutscenePlayer[11];
    CutscenePlayer[] cutscenePlayerArray2 = new CutscenePlayer[11];
    CutscenePlayer[] cutscenePlayerArray3 = new CutscenePlayer[this.refs.Length];
    for (int index = 0; index < 11; ++index)
    {
      cutscenePlayerArray1[index] = new CutscenePlayer(home.players[index + 1], TeamID.HOME);
      cutscenePlayerArray2[index] = new CutscenePlayer(away.players[index + 1], TeamID.AWAY);
      cutscenePlayerArray1[index].PopulatePlayerModel(this.homePlayers[index]);
      cutscenePlayerArray2[index].PopulatePlayerModel(this.awayPlayers[index]);
    }
    for (int index = 0; index < this.refs.Length; ++index)
    {
      cutscenePlayerArray3[index] = new CutscenePlayer();
      cutscenePlayerArray3[index].PopulateRefereeModel(this.refs[index]);
    }
    this.cinemachineBrain.transform.GetComponent<UniversalAdditionalCameraData>().renderPostProcessing = true;
    this.playableDirector.Play();
  }

  private void ConfigureTeamMatchDetails()
  {
    UnityEvent reaction1 = new UnityEvent();
    reaction1.AddListener(new UnityAction(MatchOverlay.Instance.ShowClubLogos));
    this.signalReceiver.ChangeReactionAtIndex(1, reaction1);
    UnityEvent reaction2 = new UnityEvent();
    reaction2.AddListener(new UnityAction(MatchOverlay.Instance.ShowTeamLineUps));
    this.signalReceiver.ChangeReactionAtIndex(0, reaction2);
  }

  protected override void OnAnimationEnd(PlayableDirector playableDirector)
  {
    base.OnAnimationEnd(playableDirector);
    this.cinemachineBrain.transform.GetComponent<UniversalAdditionalCameraData>().renderPostProcessing = false;
    MatchOverlay.Instance.DestroyLineupObject();
  }
}
