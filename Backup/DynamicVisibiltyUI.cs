// Decompiled with JetBrains decompiler
// Type: DynamicVisibiltyUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
[RequireComponent(typeof (RectTransform))]
public class DynamicVisibiltyUI : MonoBehaviour, IDynamicVisibilty
{
  [SerializeField]
  private bool runInUpdate;
  [SerializeField]
  private int cornersVisible = 4;
  private RectTransform rectTransform;
  private CanvasGroup canvasGroup;
  private Camera cam;

  protected bool IsFullyVisible
  {
    get => this.rectTransform.IsFullyVisibleFrom(this.cornersVisible, this.cam);
  }

  private void OnEnable()
  {
    this.rectTransform = this.GetComponent<RectTransform>();
    this.canvasGroup = this.GetComponent<CanvasGroup>();
    this.cam = Camera.main;
  }

  private void Update()
  {
    if (!this.runInUpdate)
      return;
    this.CheckVisiblity();
  }

  public virtual void CheckVisiblity()
  {
    if (this.IsFullyVisible)
      this.OnVisible();
    else
      this.OnInvisible();
  }

  public virtual void OnVisible()
  {
    if (!((Object) this.canvasGroup != (Object) null))
      return;
    this.canvasGroup.alpha = 1f;
  }

  public virtual void OnInvisible()
  {
    if (!((Object) this.canvasGroup != (Object) null))
      return;
    this.canvasGroup.alpha = 0.0f;
  }
}
