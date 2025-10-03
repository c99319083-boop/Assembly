// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Animations.PurchasedProductAnimation
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace SMSeries.UI.Animations;

public class PurchasedProductAnimation : MonoBehaviour
{
  [SerializeField]
  private Transform target;
  [SerializeField]
  private float moveSpeed;
  [SerializeField]
  private Animation anim;
  [SerializeField]
  private Animation balanceAnim;
  private bool startMoving;

  private void Awake() => this.GetComponent<RectTransform>().CenterObject();

  public void PlayTopBarFlash()
  {
    this.balanceAnim.Play();
    this.startMoving = false;
    this.GetComponent<RectTransform>().CenterObject();
    this.gameObject.SetActive(false);
  }

  public void HideObj() => this.anim.Play("HideFlyingObj");

  public void StartMovingObj() => this.startMoving = true;

  private void Update()
  {
    if (!this.startMoving)
      return;
    this.transform.position = (Vector3) Vector2.MoveTowards((Vector2) this.transform.position, (Vector2) this.target.position, this.moveSpeed);
  }
}
