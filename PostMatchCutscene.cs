// Decompiled with JetBrains decompiler
// Type: PostMatchCutscene
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME;
using ME.Data;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering.Universal;
using UnityEngine.Timeline;

#nullable disable
public class PostMatchCutscene : CutsceneBase
{
  private GameObject[] winningPlayers;
  private GameObject[] loosingPlayers;
  private FixtureInformation.TeamData homePlayers;
  private FixtureInformation.TeamData awayPlayers;
  private Transform winningPlayersParent;
  private Transform loosingPlayersParent;
  private CutscenePlayer[] winners;
  private CutscenePlayer[] losers;
  private bool homeWinResult;
  private bool drawResult;
  private TrackAsset drawTimelineAsset;
  private TrackAsset winlossTimelineAsset;
  private PostMatchCutscene.MatchResult matchResult;
  private TeamID userTeam;
  private TrackAsset parentTrack;
  private TrackAsset selectedTrackToPlay;
  [SerializeField]
  private bool debugEnabled;
  [SerializeField]
  private bool forceUserWin;
  [SerializeField]
  private bool forceUserLoss;
  [SerializeField]
  private bool forceDraw;

  protected override void InitReferences()
  {
    base.InitReferences();
    this.winners = new CutscenePlayer[11];
    this.losers = new CutscenePlayer[11];
    this.fixtureInformation = SeController.instance.fixtureInfo;
    this.homePlayers = this.fixtureInformation.Data.home;
    this.awayPlayers = this.fixtureInformation.Data.away;
    this.winningPlayersParent = this.transform.Find("Characters/WinningTeam");
    this.loosingPlayersParent = this.transform.Find("Characters/LoosingTeam");
    this.timeline = this.transform.Find("Timeline");
    this.cameraParent = this.transform.Find("Camera");
    this.winningPlayers = new GameObject[this.winningPlayersParent.childCount];
    this.loosingPlayers = new GameObject[this.loosingPlayersParent.childCount];
    for (int index = 0; index < 11; ++index)
    {
      this.winningPlayers[index] = this.winningPlayersParent.GetChild(index).gameObject;
      this.loosingPlayers[index] = this.loosingPlayersParent.GetChild(index).gameObject;
    }
    this.winlossTimelineAsset = this.timelineAsset.GetRootTrack(2);
    this.drawTimelineAsset = this.timelineAsset.GetRootTrack(3);
  }

  public override void SetupPrefab(CutsceneData cutsceneData)
  {
    this.InitReferences();
    base.SetupPrefab(cutsceneData);
    int score1 = (int) SeController.instance.match.matchStats.teams[TeamID.HOME].score;
    int score2 = (int) SeController.instance.match.matchStats.teams[TeamID.AWAY].score;
    if (this.fixtureInformation.Data.isLeg2)
    {
      score1 += this.fixtureInformation.Data.leg1AwayScore;
      score2 += this.fixtureInformation.Data.leg1HomeScore;
    }
    this.homeWinResult = score1 > score2;
    this.drawResult = score1 == score2;
    this.userTeam = SeController.instance.GetUserHomeAway();
    if (this.debugEnabled)
      this.OnDebug();
    else
      this.SetPlayerData();
    this.BindCinemachineCamera(CutsceneBase.TimelineTrackRoot.PreMatch);
    this.playableDirector.Play();
  }

  protected override void ConfigurePostProcessing()
  {
    bool flag = !MatchdayData.instance.IsGameInLowQuality();
    this.cinemachineBrain.transform.GetComponent<UniversalAdditionalCameraData>().renderPostProcessing = flag;
  }

  private void PopulateUserWin(ME.Data.PlayerData[] home, ME.Data.PlayerData[] away)
  {
    for (int index = 0; index < 11; ++index)
    {
      if (this.userTeam == TeamID.HOME)
      {
        this.winners[index] = new CutscenePlayer(home[index + 1], TeamID.HOME);
        this.losers[index] = new CutscenePlayer(away[index + 1], TeamID.AWAY);
      }
      else
      {
        this.winners[index] = new CutscenePlayer(away[index + 1], TeamID.AWAY);
        this.losers[index] = new CutscenePlayer(home[index + 1], TeamID.HOME);
      }
      this.winners[index].PopulatePlayerModel(this.winningPlayers[index]);
      this.losers[index].PopulatePlayerModel(this.loosingPlayers[index]);
    }
  }

  private void PopulateUserLoss(ME.Data.PlayerData[] home, ME.Data.PlayerData[] away)
  {
    for (int index = 0; index < 11; ++index)
    {
      if (this.userTeam == TeamID.HOME)
      {
        this.losers[index] = new CutscenePlayer(home[index + 1], TeamID.HOME);
        this.winners[index] = new CutscenePlayer(away[index + 1], TeamID.AWAY);
      }
      else
      {
        this.losers[index] = new CutscenePlayer(away[index + 1], TeamID.AWAY);
        this.winners[index] = new CutscenePlayer(home[index + 1], TeamID.HOME);
      }
      this.winners[index].PopulatePlayerModel(this.winningPlayers[index]);
      this.losers[index].PopulatePlayerModel(this.loosingPlayers[index]);
    }
  }

  public void InitDraw()
  {
    this.matchResult = PostMatchCutscene.MatchResult.Draw;
    this.drawTimelineAsset.muted = false;
    this.PopulateUserWin(this.homePlayers.players, this.awayPlayers.players);
  }

  public void InitUserWin()
  {
    this.matchResult = PostMatchCutscene.MatchResult.Win;
    this.winlossTimelineAsset.muted = false;
    this.PopulateUserWin(this.homePlayers.players, this.awayPlayers.players);
  }

  public void InitUserLoss()
  {
    this.matchResult = PostMatchCutscene.MatchResult.Loss;
    this.winlossTimelineAsset.muted = false;
    this.PopulateUserLoss(this.homePlayers.players, this.awayPlayers.players);
  }

  private void SetPlayerData()
  {
    if (this.drawResult)
      this.InitDraw();
    else if (this.userTeam == TeamID.HOME == this.homeWinResult)
      this.InitUserWin();
    else
      this.InitUserLoss();
  }

  protected override void BindCinemachineCamera(CutsceneBase.TimelineTrackRoot trackRootValue)
  {
    this.parentTrack = this.timelineAsset.GetRootTrack((int) trackRootValue).GetChildTracks().ToList<TrackAsset>()[(int) this.matchResult];
    this.parentTrack.muted = false;
    List<TrackAsset> list = this.parentTrack.GetChildTracks().ToList<TrackAsset>();
    int index = Random.Range(0, list.Count);
    this.selectedTrackToPlay = list[index];
    this.selectedTrackToPlay.muted = false;
    this.playableDirector.SetGenericBinding((Object) this.selectedTrackToPlay, (Object) this.cinemachineBrain);
  }

  protected override void OnAnimationEnd(PlayableDirector playableDirector)
  {
    this.parentTrack.muted = true;
    this.drawTimelineAsset.muted = true;
    this.winlossTimelineAsset.muted = true;
    this.selectedTrackToPlay.muted = true;
    base.OnAnimationEnd(playableDirector);
  }

  private void OnDebug()
  {
    if (this.forceUserWin)
      this.InitUserWin();
    else if (this.forceUserLoss)
    {
      this.InitUserLoss();
    }
    else
    {
      if (!this.forceDraw)
        return;
      this.InitDraw();
    }
  }

  private enum MatchResult
  {
    Win,
    Loss,
    Draw,
  }
}
