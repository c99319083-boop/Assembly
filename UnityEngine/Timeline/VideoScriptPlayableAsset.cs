// Decompiled with JetBrains decompiler
// Type: UnityEngine.Timeline.VideoScriptPlayableAsset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using UnityEngine.Playables;
using UnityEngine.Video;

#nullable disable
namespace UnityEngine.Timeline;

[Serializable]
public class VideoScriptPlayableAsset : PlayableAsset
{
  public ExposedReference<VideoPlayer> videoPlayer;
  [SerializeField]
  [NotKeyable]
  public VideoClip videoClip;
  [SerializeField]
  [NotKeyable]
  public bool mute;
  [SerializeField]
  [NotKeyable]
  public bool loop = true;
  [SerializeField]
  [NotKeyable]
  public double preloadTime = 0.3;
  [SerializeField]
  [NotKeyable]
  public double clipInTime;

  public override Playable CreatePlayable(PlayableGraph graph, GameObject go)
  {
    ScriptPlayable<VideoPlayableBehaviour> playable = ScriptPlayable<VideoPlayableBehaviour>.Create(graph);
    VideoPlayableBehaviour behaviour = playable.GetBehaviour();
    behaviour.videoPlayer = this.videoPlayer.Resolve(graph.GetResolver());
    behaviour.videoClip = this.videoClip;
    behaviour.mute = this.mute;
    behaviour.loop = this.loop;
    behaviour.preloadTime = this.preloadTime;
    behaviour.clipInTime = this.clipInTime;
    return (Playable) playable;
  }
}
