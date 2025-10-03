// Decompiled with JetBrains decompiler
// Type: TrophyCutscene
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME;
using ME.Data;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Timeline;

#nullable disable
public class TrophyCutscene : CutsceneBase
{
  private const int MAX_TROPHIES = 6;
  private bool HomeWin;
  private FixtureInformation.TeamData HomePlayers;
  private FixtureInformation.TeamData AwayPlayers;
  private CutscenePlayer[] CutscenePlayers;
  private GameObject[] PitchPlayers;
  private Transform PitchPlayersParent;
  private int TrophyID;
  private string[] TrackNames = new string[6]
  {
    "America",
    "America",
    "Africa",
    "Asia",
    "Euro",
    "World"
  };

  protected override void InitReferences()
  {
    base.InitReferences();
    this.TrophyID = (int) FixtureHelperFactory.GetFixtureHelper(Game.instance.g_matchday_nextfix).GetTrophyType();
    this.CutscenePlayers = new CutscenePlayer[11];
    this.fixtureInformation = SeController.instance.fixtureInfo;
    this.HomePlayers = this.fixtureInformation.Data.home;
    this.AwayPlayers = this.fixtureInformation.Data.away;
    this.PitchPlayersParent = this.transform.Find("Characters/HomeTeam");
    this.timeline = this.transform.Find("Timeline");
    this.PitchPlayers = new GameObject[this.PitchPlayersParent.childCount];
    for (int index = 0; index < 11; ++index)
      this.PitchPlayers[index] = this.PitchPlayersParent.GetChild(index).gameObject;
  }

  public override void SetupPrefab(CutsceneData cutsceneData)
  {
    this.InitReferences();
    base.SetupPrefab(cutsceneData);
    this.HomeWin = this.homeWin;
    this.PopulateCutsceneData();
    this.SelectTrophyTracks();
    this.BindCinemachineCamera(CutsceneBase.TimelineTrackRoot.Trophy);
    this.playableDirector.Play();
  }

  private void PopulateCutsceneData()
  {
    List<int> intList = !this.HomeWin ? CutSceneUtil.GetLineupIndices(this.AwayPlayers) : CutSceneUtil.GetLineupIndices(this.HomePlayers);
    for (int index = 0; index < 11; ++index)
    {
      this.CutscenePlayers[index] = !this.HomeWin ? new CutscenePlayer(this.AwayPlayers.players[intList[index] + 1], TeamID.AWAY) : new CutscenePlayer(this.HomePlayers.players[intList[index] + 1], TeamID.HOME);
      this.CutscenePlayers[index].PopulatePlayerModel(this.PitchPlayers[index]);
    }
  }

  public void EnableTracks(string enabled, string[] disabled)
  {
    if ((Object) this.playableDirector == (Object) null || (Object) this.playableDirector.playableAsset == (Object) null)
      return;
    foreach (TrackAsset rootTrack in (this.playableDirector.playableAsset as TimelineAsset).GetRootTracks())
    {
      foreach (TrackAsset childTrack1 in rootTrack.GetChildTracks())
      {
        if (childTrack1.name == enabled)
          childTrack1.muted = false;
        else if (((IEnumerable<string>) disabled).Contains<string>(childTrack1.name))
          childTrack1.muted = true;
        foreach (TrackAsset childTrack2 in childTrack1.GetChildTracks())
        {
          if (childTrack2.name == enabled)
            childTrack2.muted = false;
          else if (((IEnumerable<string>) disabled).Contains<string>(childTrack2.name))
            childTrack2.muted = true;
        }
      }
    }
  }

  private void SelectTrophyTracks()
  {
    string[] disabled = new string[5];
    int index = 0;
    int num = 0;
    for (; index < 6; ++index)
    {
      if (this.TrophyID != index)
        disabled[num++] = this.TrackNames[index];
    }
    this.EnableTracks(this.TrackNames[this.TrophyID], disabled);
    this.playableDirector.RebuildGraph();
  }
}
