// Decompiled with JetBrains decompiler
// Type: AnimationSoundHelper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class AnimationSoundHelper : MonoBehaviour
{
  public AudioSource aSource;
  public AudioClip playerBoostSound;
  public AudioClip playerCardShow;
  public AudioClip listOfItems;

  public void PlayShowListOfItems()
  {
    if (PlayerPrefs.GetInt("SFX") != 0 || !((Object) this.aSource != (Object) null) || !((Object) this.listOfItems != (Object) null))
      return;
    this.aSource.clip = this.listOfItems;
    this.aSource.Play();
  }

  public void PlayPlayerReveal()
  {
    if (PlayerPrefs.GetInt("SFX") != 0 || !((Object) this.aSource != (Object) null) || !((Object) this.playerCardShow != (Object) null))
      return;
    this.aSource.clip = this.playerCardShow;
    this.aSource.Play();
  }

  public void PlayPlayerBoostSound()
  {
    if (PlayerPrefs.GetInt("SFX") != 0 || !((Object) this.aSource != (Object) null) || !((Object) this.playerBoostSound != (Object) null))
      return;
    this.aSource.clip = this.playerBoostSound;
    this.aSource.Play();
  }
}
