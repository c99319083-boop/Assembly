// Decompiled with JetBrains decompiler
// Type: UnityEngine.Timeline.VideoPlayableBehaviour
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine.Playables;
using UnityEngine.Video;

#nullable disable
namespace UnityEngine.Timeline;

public class VideoPlayableBehaviour : PlayableBehaviour
{
  public VideoPlayer videoPlayer;
  public VideoClip videoClip;
  public bool mute;
  public bool loop = true;
  public double preloadTime = 0.3;
  public double clipInTime;
  private bool playedOnce;
  private bool preparing;

  public void PrepareVideo()
  {
    if ((Object) this.videoPlayer == (Object) null || (Object) this.videoClip == (Object) null)
      return;
    this.videoPlayer.targetCameraAlpha = 0.0f;
    if ((Object) this.videoPlayer.clip != (Object) this.videoClip)
      this.StopVideo();
    if (this.videoPlayer.isPrepared || this.preparing)
      return;
    this.videoPlayer.source = VideoSource.VideoClip;
    this.videoPlayer.clip = this.videoClip;
    this.videoPlayer.playOnAwake = false;
    this.videoPlayer.waitForFirstFrame = true;
    this.videoPlayer.isLooping = this.loop;
    for (ushort trackIndex = 0; (int) trackIndex < (int) this.videoClip.audioTrackCount; ++trackIndex)
    {
      if (this.videoPlayer.audioOutputMode == VideoAudioOutputMode.Direct)
        this.videoPlayer.SetDirectAudioMute(trackIndex, this.mute || !Application.isPlaying);
      else if (this.videoPlayer.audioOutputMode == VideoAudioOutputMode.AudioSource)
      {
        AudioSource targetAudioSource = this.videoPlayer.GetTargetAudioSource(trackIndex);
        if ((Object) targetAudioSource != (Object) null)
          targetAudioSource.mute = this.mute || !Application.isPlaying;
      }
    }
    this.videoPlayer.loopPointReached += new VideoPlayer.EventHandler(this.LoopPointReached);
    this.videoPlayer.time = this.clipInTime;
    this.videoPlayer.Prepare();
    this.preparing = true;
  }

  private void LoopPointReached(VideoPlayer vp) => this.playedOnce = !this.loop;

  public override void PrepareFrame(Playable playable, FrameData info)
  {
    if ((Object) this.videoPlayer == (Object) null || (Object) this.videoClip == (Object) null)
      return;
    this.videoPlayer.timeReference = Application.isPlaying ? VideoTimeReference.ExternalTime : VideoTimeReference.Freerun;
    if (this.videoPlayer.isPlaying && Application.isPlaying)
    {
      this.videoPlayer.externalReferenceTime = playable.GetTime<Playable>();
    }
    else
    {
      if (Application.isPlaying)
        return;
      this.SyncVideoToPlayable(playable);
    }
  }

  public override void OnBehaviourPlay(Playable playable, FrameData info)
  {
    if ((Object) this.videoPlayer == (Object) null || this.playedOnce)
      return;
    this.PlayVideo();
    this.SyncVideoToPlayable(playable);
  }

  public override void OnBehaviourPause(Playable playable, FrameData info)
  {
    if ((Object) this.videoPlayer == (Object) null)
      return;
    if (Application.isPlaying)
      this.PauseVideo();
    else
      this.StopVideo();
  }

  public override void ProcessFrame(Playable playable, FrameData info, object playerData)
  {
    if ((Object) this.videoPlayer == (Object) null || (Object) this.videoPlayer.clip == (Object) null)
      return;
    this.videoPlayer.targetCameraAlpha = info.weight;
    if (!Application.isPlaying)
      return;
    for (ushort trackIndex = 0; (int) trackIndex < (int) this.videoPlayer.clip.audioTrackCount; ++trackIndex)
    {
      if (this.videoPlayer.audioOutputMode == VideoAudioOutputMode.Direct)
        this.videoPlayer.SetDirectAudioVolume(trackIndex, info.weight);
      else if (this.videoPlayer.audioOutputMode == VideoAudioOutputMode.AudioSource)
      {
        AudioSource targetAudioSource = this.videoPlayer.GetTargetAudioSource(trackIndex);
        if ((Object) targetAudioSource != (Object) null)
          targetAudioSource.volume = info.weight;
      }
    }
  }

  public override void OnGraphStart(Playable playable) => this.playedOnce = false;

  public override void OnGraphStop(Playable playable)
  {
    if (Application.isPlaying)
      return;
    this.StopVideo();
  }

  public override void OnPlayableDestroy(Playable playable) => this.StopVideo();

  public void PlayVideo()
  {
    if ((Object) this.videoPlayer == (Object) null)
      return;
    this.videoPlayer.Play();
    this.preparing = false;
    if (Application.isPlaying)
      return;
    this.PauseVideo();
  }

  public void PauseVideo()
  {
    if ((Object) this.videoPlayer == (Object) null)
      return;
    this.videoPlayer.Pause();
    this.preparing = false;
  }

  public void StopVideo()
  {
    if ((Object) this.videoPlayer == (Object) null)
      return;
    this.playedOnce = false;
    this.videoPlayer.Stop();
    this.preparing = false;
  }

  private void SyncVideoToPlayable(Playable playable)
  {
    if ((Object) this.videoPlayer == (Object) null || (Object) this.videoPlayer.clip == (Object) null)
      return;
    this.videoPlayer.time = (this.clipInTime + playable.GetTime<Playable>() * (double) this.videoPlayer.playbackSpeed) % this.videoPlayer.clip.length;
  }
}
