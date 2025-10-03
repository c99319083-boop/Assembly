// Decompiled with JetBrains decompiler
// Type: HideIfTacticsConfirmVisible
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME;
using UnityEngine;

#nullable disable
public class HideIfTacticsConfirmVisible : MonoBehaviour
{
  private CanvasGroup cg;
  public bool HideAtNormalSpeed;
  public bool HideInReplay;
  public bool AllowToShowObject = true;

  private void Start() => this.cg = this.GetComponent<CanvasGroup>();

  private void Update()
  {
    if ((Object) OverviewTabSelection.Instance == (Object) null || (Object) SeController.instance == (Object) null || SeController.instance.match == null || SeController.instance.match.IsCutsceneState() || !SeController.instance.matchRunning)
      return;
    if (this.HideAtNormalSpeed && SeController.instance.match.highlightState == 1)
      this.cg.alpha = 0.0f;
    else if (this.HideInReplay && SeController.instance.IsInReplay)
    {
      this.cg.alpha = 0.0f;
    }
    else
    {
      if (!this.AllowToShowObject)
        return;
      this.cg.alpha = 1f - OverviewTabSelection.Instance.GetConfirmButtonAlpha();
    }
  }
}
