// Decompiled with JetBrains decompiler
// Type: AnimationsController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class AnimationsController : MonoBehaviour
{
  public System.Action OnAnimationFinished;
  [SerializeField]
  private Animation animClip;
  [SerializeField]
  private bool playOnEnable;
  [SerializeField]
  private GameObject objToSwitchOff;
  [SerializeField]
  private TextMeshProUGUI numberTextToChange;
  [SerializeField]
  private Image imageToSwap;
  [SerializeField]
  private Sprite newImage;

  public Animation Animation => this.animClip;

  private void OnEnable()
  {
    if (!this.playOnEnable)
      return;
    this.PlayAnimationClip();
  }

  public void ChangeImageOnGo() => this.imageToSwap.sprite = this.newImage;

  public void ChangeNumberText(int number)
  {
    this.numberTextToChange.SetText("{0}", (float) number);
  }

  public void SwitchOffObj() => this.objToSwitchOff.SetActive(false);

  public void PlayAnimationClip() => this.animClip.Play();

  public void TurnOffAnimator() => this.gameObject.GetComponent<Animator>().enabled = true;

  public void AnimationFinishedEvent()
  {
    System.Action animationFinished = this.OnAnimationFinished;
    if (animationFinished == null)
      return;
    animationFinished();
  }
}
