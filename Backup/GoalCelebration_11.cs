// Decompiled with JetBrains decompiler
// Type: GoalCelebration_11
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

#nullable disable
public class GoalCelebration_11 : GoalCelebrationBase
{
  public override void SetCelebrationData()
  {
    this.GetRandomID();
    this.goalCelebrationPlayers[GoalCelebrationBase.PlayerType.Scorer] = new CutscenePlayer(this.playerData[this.scorerID], this.TeamID);
  }

  public override void BindPlayersToCamera()
  {
    this.virtualCameras[0].LookAt = this.goalCelebrationPlayers[GoalCelebrationBase.PlayerType.Scorer].PlayerModel.transform;
  }

  public override void BindPlayersToTimeline(PlayableDirector playableDirector, TrackAsset track)
  {
    List<TrackAsset> list = track.GetChildTracks().ToList<TrackAsset>();
    list[0].GetChildTracks().ToList<TrackAsset>();
    playableDirector.SetGenericBinding((Object) list[0], (Object) this.GetAnimator(GoalCelebrationBase.PlayerType.Scorer));
  }
}
