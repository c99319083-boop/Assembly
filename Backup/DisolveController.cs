// Decompiled with JetBrains decompiler
// Type: DisolveController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class DisolveController : MonoBehaviour
{
  private Material material;
  [SerializeField]
  private bool isFadingIn;
  private float fadeAmount;
  public float valueToAddorSub;

  private void OnEnable()
  {
    this.InitReferences();
    this.InitValues();
  }

  private void InitReferences() => this.material = this.GetComponent<Image>().material;

  private void InitValues() => this.fadeAmount = this.isFadingIn ? 0.0f : 1f;

  private void Update()
  {
    if (!((Object) this.material != (Object) null))
      return;
    if (this.isFadingIn)
      this.FadeIn();
    else
      this.FadeOut();
  }

  private void FadeIn()
  {
    if ((double) this.fadeAmount >= 1.0)
      return;
    this.fadeAmount += this.valueToAddorSub * Time.deltaTime;
    this.material.SetFloat("_Fade", this.fadeAmount);
  }

  private void FadeOut()
  {
    if ((double) this.fadeAmount <= 0.0)
      return;
    this.fadeAmount -= this.valueToAddorSub * Time.deltaTime;
    this.material.SetFloat("_Fade", this.fadeAmount);
  }

  private void OnDisable() => this.material.SetFloat("_Fade", 0.0f);
}
