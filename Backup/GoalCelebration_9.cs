// Decompiled with JetBrains decompiler
// Type: GoalCelebration_9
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
public class GoalCelebration_9 : GoalCelebrationBase
{
  public override void SetCelebrationData()
  {
    int randomId = this.GetRandomID();
    this.goalCelebrationPlayers[GoalCelebrationBase.PlayerType.Scorer] = new CutscenePlayer(this.playerData[this.scorerID], this.TeamID);
    this.goalCelebrationPlayers[GoalCelebrationBase.PlayerType.Assister] = new CutscenePlayer(this.playerData[this.assisterID], this.TeamID);
    this.goalCelebrationPlayers[GoalCelebrationBase.PlayerType.Random] = new CutscenePlayer(this.playerData[randomId], this.TeamID);
  }

  public override void BindPlayersToCamera()
  {
    Transform transform = this.goalCelebrationPlayers[GoalCelebrationBase.PlayerType.Scorer].PlayerModel.transform;
    for (int index = 0; index < this.virtualCameras.Length; ++index)
    {
      this.virtualCameras[index].Follow = transform;
      this.virtualCameras[index].LookAt = transform;
    }
  }

  public override void BindPlayersToTimeline(PlayableDirector playableDirector, TrackAsset track)
  {
    List<TrackAsset> list = track.GetChildTracks().ToList<TrackAsset>();
    playableDirector.SetGenericBinding((Object) list[0], (Object) this.GetAnimator(GoalCelebrationBase.PlayerType.Scorer));
    playableDirector.SetGenericBinding((Object) list[1], (Object) this.GetAnimator(GoalCelebrationBase.PlayerType.Assister));
    playableDirector.SetGenericBinding((Object) list[2], (Object) this.GetAnimator(GoalCelebrationBase.PlayerType.Random));
  }
}
