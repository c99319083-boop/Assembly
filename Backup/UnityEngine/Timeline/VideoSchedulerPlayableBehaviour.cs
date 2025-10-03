// Decompiled with JetBrains decompiler
// Type: UnityEngine.Timeline.VideoSchedulerPlayableBehaviour
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine.Playables;

#nullable disable
namespace UnityEngine.Timeline;

public sealed class VideoSchedulerPlayableBehaviour : PlayableBehaviour
{
  private IEnumerable<TimelineClip> m_Clips;
  private PlayableDirector m_Director;

  internal PlayableDirector director
  {
    get => this.m_Director;
    set => this.m_Director = value;
  }

  internal IEnumerable<TimelineClip> clips
  {
    get => this.m_Clips;
    set => this.m_Clips = value;
  }

  public override void ProcessFrame(Playable playable, FrameData info, object playerData)
  {
    if (this.m_Clips == null)
      return;
    int inputPort = 0;
    foreach (TimelineClip clip in this.m_Clips)
    {
      VideoPlayableBehaviour behaviour = ((ScriptPlayable<VideoPlayableBehaviour>) playable.GetInput<Playable>(inputPort)).GetBehaviour();
      if (behaviour != null)
      {
        double num = Math.Max(0.0, behaviour.preloadTime);
        if (this.m_Director.time >= clip.start + clip.duration || this.m_Director.time <= clip.start - num)
          behaviour.StopVideo();
        else if (this.m_Director.time > clip.start - num)
          behaviour.PrepareVideo();
      }
      ++inputPort;
    }
  }
}
