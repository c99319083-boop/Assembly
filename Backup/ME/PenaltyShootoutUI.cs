// Decompiled with JetBrains decompiler
// Type: ME.PenaltyShootoutUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;

#nullable disable
namespace ME;

public class PenaltyShootoutUI : MonoBehaviour
{
  private static PenaltyShootoutUI instance;
  public GameObject BigUI;
  public GameObject SmallUI;
  public TextMeshProUGUI smallHome;
  public TextMeshProUGUI bigHome;
  public TextMeshProUGUI bigAway;

  public static PenaltyShootoutUI Instance
  {
    get
    {
      if ((Object) PenaltyShootoutUI.instance == (Object) null)
        PenaltyShootoutUI.instance = Object.FindObjectOfType<PenaltyShootoutUI>(true);
      return PenaltyShootoutUI.instance;
    }
  }

  public void SetUIActive(bool val) => this.SmallUI.SetActive(val);

  public void UpdatePenaltyShootoutScores(int home, int away)
  {
    this.smallHome.text = $"{home.ToString()} - {away.ToString()}";
  }
}
