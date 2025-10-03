// Decompiled with JetBrains decompiler
// Type: AudioController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class AudioController : MonoBehaviour
{
  private const float MusicVolume = 0.12f;
  private const int SongCount = 7;
  private const string TrackOne = "BGMusic/Divisioner-DownToBusiness";
  private const string TrackTwo = "BGMusic/IvyStates-ThisIsMyTime";
  private const string TrackThree = "BGMusic/LNDO-TheGames";
  private const string TrackFour = "BGMusic/MattWigton-Rivlz";
  private const string TrackFive = "BGMusic/SamBarsh-CatchOfTheHour";
  private const string TrackSix = "BGMusic/TigerGang-555";
  private const string TrackSeven = "BGMusic/TheRemedies-MurderInKind";
  [Header("Audio Sources")]
  [SerializeField]
  private AudioSource audioSource;
  [SerializeField]
  private AudioSource vfxSource;
  [Header("SFX Clips")]
  [SerializeField]
  private AudioClip smallPurchase;
  [SerializeField]
  private AudioClip bigPurchase;
  [SerializeField]
  private AudioClip buttonOnclick;
  [SerializeField]
  private AudioClip playerDrop;
  [SerializeField]
  private AudioClip modalShow;
  [SerializeField]
  private AudioClip levelUp;
  [SerializeField]
  private AudioClip particles;
  [SerializeField]
  private AudioClip rewardsShow;
  [SerializeField]
  private AudioClip cashRegister;
  private bool menuBackgroundOn = true;
  private List<int> unplayedSongIndexes = new List<int>();
  private AudioClip currentSongPlaying;

  public static AudioController Instance { get; private set; }

  public bool MusicEnabled => PlayerPrefs.GetInt("Music") == 1;

  public bool SfxEnabled => PlayerPrefs.GetInt("SFX") == 0;

  private void Start()
  {
    if ((Object) AudioController.Instance == (Object) null)
    {
      AudioController.Instance = this;
      Object.DontDestroyOnLoad((Object) this);
      this.LoadBackgroundMusic(AudioController.SoundToPlay.MENU_BACKGROUND);
    }
    else
    {
      if (!((Object) AudioController.Instance != (Object) this))
        return;
      Object.Destroy((Object) this.gameObject);
    }
  }

  private int GetRandomIndex()
  {
    if (this.unplayedSongIndexes.Count == 0)
    {
      for (int index = 0; index < 7; ++index)
        this.unplayedSongIndexes.Add(index);
    }
    int index1 = Game.Rand.Next(this.unplayedSongIndexes.Count);
    int unplayedSongIndex = this.unplayedSongIndexes[index1];
    this.unplayedSongIndexes.RemoveAt(index1);
    return unplayedSongIndex;
  }

  private AudioClip LoadInSong(int index)
  {
    Resources.UnloadAsset((Object) this.currentSongPlaying);
    this.currentSongPlaying = this.LoadFromResources(index);
    return this.currentSongPlaying;
  }

  private AudioClip LoadFromResources(int index)
  {
    AudioClip audioClip;
    switch (index)
    {
      case 0:
        audioClip = Resources.Load<AudioClip>("BGMusic/Divisioner-DownToBusiness");
        break;
      case 1:
        audioClip = Resources.Load<AudioClip>("BGMusic/IvyStates-ThisIsMyTime");
        break;
      case 2:
        audioClip = Resources.Load<AudioClip>("BGMusic/LNDO-TheGames");
        break;
      case 3:
        audioClip = Resources.Load<AudioClip>("BGMusic/MattWigton-Rivlz");
        break;
      case 4:
        audioClip = Resources.Load<AudioClip>("BGMusic/SamBarsh-CatchOfTheHour");
        break;
      case 5:
        audioClip = Resources.Load<AudioClip>("BGMusic/TigerGang-555");
        break;
      case 6:
        audioClip = Resources.Load<AudioClip>("BGMusic/TheRemedies-MurderInKind");
        break;
      default:
        audioClip = (AudioClip) null;
        break;
    }
    return audioClip;
  }

  private void Update()
  {
    if (!this.menuBackgroundOn || this.audioSource.isPlaying)
      return;
    this.audioSource.clip = this.LoadInSong(this.GetRandomIndex());
    this.audioSource.Play();
  }

  private IEnumerator FadeOut(AudioSource audioSource, float FadeTime)
  {
    float startVolume = audioSource.volume;
    while ((double) audioSource.volume > 0.0)
    {
      audioSource.volume -= startVolume * Time.deltaTime / FadeTime;
      yield return (object) null;
    }
    audioSource.Stop();
    audioSource.volume = startVolume;
  }

  public void ChangeStateForAdvert(bool adShowing)
  {
    if (!this.MusicEnabled)
      return;
    AudioListener.pause = adShowing;
  }

  public void ChangeVolume(bool enable)
  {
    this.menuBackgroundOn = enable;
    this.audioSource.volume = enable ? 0.12f : 0.0f;
  }

  public void LoadBackgroundMusic(AudioController.SoundToPlay sound)
  {
    if (!this.MusicEnabled)
    {
      this.menuBackgroundOn = false;
      this.audioSource.Stop();
    }
    else if (sound == AudioController.SoundToPlay.MENU_BACKGROUND || sound != AudioController.SoundToPlay.MATCH_BACKGROUND)
    {
      this.audioSource.clip = this.LoadInSong(this.GetRandomIndex());
      this.audioSource.Play();
      this.menuBackgroundOn = true;
    }
    else
    {
      this.StartCoroutine(this.FadeOut(this.audioSource, 2f));
      this.menuBackgroundOn = false;
    }
  }

  public void PlayBigPurchaseSFX() => this.PlaySFX(this.bigPurchase);

  public void PlaySmallPurchaseSFX() => this.PlaySFX(this.smallPurchase);

  public void PlayLevelUpSound() => this.PlaySFX(this.levelUp);

  public void PlayTopBarCurrencyUpdate() => this.PlaySFX(this.particles);

  public void PlayRewardsSound() => this.PlaySFX(this.rewardsShow);

  public void PlayButtonOnclick() => this.PlaySFX(this.buttonOnclick);

  public void PlayTacticsPlayerDrop() => this.PlaySFX(this.playerDrop);

  public void PlayModalShow() => this.PlaySFX(this.modalShow);

  public void PlayCashRegister() => this.PlaySFX(this.cashRegister);

  private void PlaySFX(AudioClip clip, float volume = 1f)
  {
    if (!this.SfxEnabled)
      return;
    this.vfxSource.PlayOneShot(clip, volume);
  }

  public enum SoundToPlay
  {
    MENU_BACKGROUND,
    MATCH_BACKGROUND,
  }
}
