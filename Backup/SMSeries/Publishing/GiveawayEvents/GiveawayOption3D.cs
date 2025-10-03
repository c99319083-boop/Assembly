// Decompiled with JetBrains decompiler
// Type: SMSeries.Publishing.GiveawayEvents.GiveawayOption3D
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace SMSeries.Publishing.GiveawayEvents;

public class GiveawayOption3D : MonoBehaviour
{
  [Header("Animations")]
  [SerializeField]
  private Animation animations;
  [SerializeField]
  private AnimationClip revealAnimation;

  public void PlayRevealAnimation() => this.animations.Play(this.revealAnimation.name);
}
