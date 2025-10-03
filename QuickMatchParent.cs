// Decompiled with JetBrains decompiler
// Type: QuickMatchParent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class QuickMatchParent : MonoBehaviour
{
  private static QuickMatchParent instance;
  [SerializeField]
  private CanvasGroup group;

  public static QuickMatchParent Instance
  {
    get
    {
      if ((Object) QuickMatchParent.instance == (Object) null)
        QuickMatchParent.instance = Object.FindObjectOfType<QuickMatchParent>(true);
      return QuickMatchParent.instance;
    }
  }

  public void ShowQuickMatchScreen()
  {
    this.group.alpha = 1f;
    this.group.interactable = true;
    this.group.blocksRaycasts = true;
    this.transform.localScale = Vector3.one;
  }

  public void HideQuickMatchScreen()
  {
    this.group.alpha = 0.0f;
    this.group.interactable = false;
    this.group.blocksRaycasts = false;
    this.transform.localScale = Vector3.zero;
  }
}
