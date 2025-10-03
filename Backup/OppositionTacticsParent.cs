// Decompiled with JetBrains decompiler
// Type: OppositionTacticsParent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;

#nullable disable
public class OppositionTacticsParent : MonoBehaviour
{
  private static OppositionTacticsParent instance;
  private CanvasGroup cg;
  public GameObject OpenButton;
  public GameObject CloseButton;
  public GameObject SubsParent;
  public GameObject PlayersOnPitchParent;
  public TextMeshProUGUI formationNameText;

  public static OppositionTacticsParent Instance
  {
    get
    {
      if ((Object) OppositionTacticsParent.instance == (Object) null)
      {
        OppositionTacticsParent.instance = Object.FindObjectOfType<OppositionTacticsParent>(true);
        if ((Object) OppositionTacticsParent.instance != (Object) null && (bool) (Object) OppositionTacticsParent.instance.GetComponent<CanvasGroup>())
          OppositionTacticsParent.instance.cg = OppositionTacticsParent.instance.gameObject.GetComponent<CanvasGroup>();
      }
      return OppositionTacticsParent.instance;
    }
  }

  public void OpenOppositionTactics()
  {
    this.transform.parent.gameObject.SetActive(true);
    this.cg.alpha = 1f;
    this.PlayersOnPitchParent.gameObject.SetActive(true);
    this.cg.blocksRaycasts = true;
  }

  public void CloseOppositionTactics()
  {
    this.cg.alpha = 0.0f;
    this.cg.blocksRaycasts = false;
  }

  public bool IsOppositionOpen()
  {
    return (double) this.cg.alpha == 1.0 && this.gameObject.activeInHierarchy;
  }
}
