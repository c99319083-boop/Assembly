// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Modal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class Modal : MonoBehaviour
{
  [SerializeField]
  private bool allowBackgroundClickClose;
  [Tooltip("Disable this to prevent modals behind this one in the stack reducing their alpha for performance benefits")]
  [SerializeField]
  private bool ignoreModalStackOptimisation;
  [SerializeField]
  private bool isFullScreen = true;
  [SerializeField]
  private RectTransform container;
  [SerializeField]
  private Image backgroundImage;

  public bool AllowBackgroundClickClose => this.allowBackgroundClickClose;

  public bool IgnoreModalStackOptimisation => this.ignoreModalStackOptimisation;

  public bool IsFullScreen => this.isFullScreen;

  private void Awake()
  {
    if ((Object) this.container != (Object) null)
      this.container.StretchToParent();
    if (!((Object) this.backgroundImage != (Object) null))
      return;
    this.backgroundImage.enabled = false;
  }

  public void OnClickCloseModal() => ModalController.Instance().CloseModal();

  public void OnClickCloseMatchEngineModal() => this.gameObject.SetActive(false);
}
