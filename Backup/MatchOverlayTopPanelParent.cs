// Decompiled with JetBrains decompiler
// Type: MatchOverlayTopPanelParent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME;
using UnityEngine;

#nullable disable
public class MatchOverlayTopPanelParent : MonoBehaviour
{
  private static MatchOverlayTopPanelParent instance;
  public CanvasGroup ScorePanel;
  public CanvasGroup HomeTeam;
  public CanvasGroup AwayTeam;

  public static MatchOverlayTopPanelParent Instance
  {
    get
    {
      if ((Object) MatchOverlayTopPanelParent.instance == (Object) null)
        MatchOverlayTopPanelParent.instance = Object.FindObjectOfType<MatchOverlayTopPanelParent>();
      return MatchOverlayTopPanelParent.instance;
    }
  }

  private void Update()
  {
    if ((Object) SeController.instance == (Object) null)
      return;
    if (SeController.instance.IsInReplay || SeController.instance.CutsceneBridge.IsCutscenePlaying())
      this.SetAlpha(0.0f);
    else
      this.SetAlpha(1f);
  }

  private void SetAlpha(float v)
  {
    this.ScorePanel.alpha = v;
    this.HomeTeam.alpha = v;
    this.AwayTeam.alpha = v;
  }
}
