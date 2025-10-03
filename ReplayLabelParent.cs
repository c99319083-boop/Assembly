// Decompiled with JetBrains decompiler
// Type: ReplayLabelParent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;

#nullable disable
public class ReplayLabelParent : MonoBehaviour
{
  private static ReplayLabelParent instance;

  public static ReplayLabelParent Instance
  {
    get
    {
      if ((Object) ReplayLabelParent.instance == (Object) null)
        ReplayLabelParent.instance = Object.FindObjectOfType<ReplayLabelParent>(true);
      return ReplayLabelParent.instance;
    }
  }

  private void Awake()
  {
    this.transform.GetChild(0).gameObject.SetActive(true);
    this.transform.GetChild(0).GetChild(0).GetComponent<TextMeshProUGUI>().text = Translation.GetText("replay");
  }
}
