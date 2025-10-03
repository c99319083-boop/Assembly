// Decompiled with JetBrains decompiler
// Type: Toast
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class Toast : MonoBehaviour
{
  internal const float defaultRevealDuration = 2f;
  [SerializeField]
  [Range(0.1f, 1f)]
  private float speed;
  private float showDuration;
  private bool toastShowing;
  private CanvasGroup canvasGroup;
  private Text text;

  private void Awake()
  {
    this.canvasGroup = this.GetComponent<CanvasGroup>();
    this.text = this.transform.Find("Text").GetComponent<Text>();
  }

  public void ShowToast(string toastText)
  {
    this.showDuration = 2f;
    this.text.text = toastText;
    if (this.toastShowing)
      return;
    this.StartCoroutine(this.ToastEffects());
  }

  private IEnumerator ToastEffects()
  {
    this.toastShowing = true;
    while ((double) this.canvasGroup.alpha < 1.0)
    {
      this.canvasGroup.alpha += Time.unscaledDeltaTime / this.speed;
      yield return (object) null;
    }
    while ((double) this.showDuration > 0.0)
    {
      this.showDuration -= 1f * Time.unscaledDeltaTime;
      yield return (object) null;
    }
    while ((double) this.canvasGroup.alpha > 0.0)
    {
      this.canvasGroup.alpha -= Time.unscaledDeltaTime / this.speed;
      yield return (object) null;
    }
    this.toastShowing = false;
  }
}
