// Decompiled with JetBrains decompiler
// Type: UnityEngine.Timeline.VideoScriptPlayableTrack
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using UnityEngine.Playables;

#nullable disable
namespace UnityEngine.Timeline;

[TrackClipType(typeof (VideoScriptPlayableAsset))]
[TrackColor(0.008f, 0.698f, 0.655f)]
[Serializable]
public class VideoScriptPlayableTrack : TrackAsset
{
  public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
  {
    PlayableDirector component = go.GetComponent<PlayableDirector>();
    ScriptPlayable<VideoSchedulerPlayableBehaviour> trackMixer = ScriptPlayable<VideoSchedulerPlayableBehaviour>.Create(graph, inputCount);
    VideoSchedulerPlayableBehaviour behaviour = trackMixer.GetBehaviour();
    if (behaviour != null)
    {
      behaviour.director = component;
      behaviour.clips = this.GetClips();
    }
    return (Playable) trackMixer;
  }
}
