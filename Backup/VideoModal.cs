// Decompiled with JetBrains decompiler
// Type: VideoModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine.Video;

#nullable disable
public class VideoModal : MonoBehaviour
{
  [SerializeField]
  private VideoPlayer videoPlayer;
  private Button playPanel;
  private bool musicEnabled;

  private void OnEnable()
  {
    this.AssignPlayFunctionality();
    this.AssignPauseFunctionality();
    this.AssignVideoAudio();
    this.videoPlayer.loopPointReached += (VideoPlayer.EventHandler) (_param1 => this.OnVideoPlaybackFinished());
  }

  private void OnDisable() => this.EnableUserAudioSettings(true);

  public void PlayVideo()
  {
    this.videoPlayer.gameObject.SetActive(true);
    this.videoPlayer.Play();
    this.EnableUserAudioSettings(false);
    this.playPanel.gameObject.SetActive(false);
  }

  public void PauseVideo()
  {
    this.videoPlayer.Pause();
    this.playPanel.gameObject.SetActive(true);
  }

  private void OnVideoPlaybackFinished()
  {
    this.PauseVideo();
    this.EnableUserAudioSettings(true);
  }

  private void AssignPlayFunctionality()
  {
    this.playPanel = this.transform.Find("Container/PlayPanel").GetComponent<Button>();
    this.playPanel.onClick.AddListener((UnityAction) (() => this.PlayVideo()));
  }

  private void AssignPauseFunctionality()
  {
    this.videoPlayer.GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.PauseVideo()));
  }

  public void AssignVideoPath(string videoPath) => this.videoPlayer.url = videoPath;

  private void AssignVideoAudio()
  {
    this.musicEnabled = PlayerPrefs.GetInt("Music") == 1;
    if (this.musicEnabled)
      return;
    this.videoPlayer.audioOutputMode = VideoAudioOutputMode.None;
  }

  private void EnableUserAudioSettings(bool enable)
  {
    int num = enable ? 1 : 0;
    if (this.musicEnabled)
      PlayerPrefs.SetInt("Music", num);
    AudioController.Instance.LoadBackgroundMusic(AudioController.SoundToPlay.MENU_BACKGROUND);
  }
}
